namespace SDG.Unturned
{
	/// <summary>
	/// Server-side carried weight. Diagnostic only: it has no effect on gameplay.
	/// The rules are in <see cref="CarriedWeightCalculator"/>.
	/// </summary>
	public partial class PlayerInventory
	{
		/// <summary>
		/// Total as of the last recalculation. Only maintained on the server.
		/// </summary>
		public float CarriedWeightKg { get; private set; }

		private bool isCarriedWeightDirty;
		private float loggedCarriedWeightKg = -1.0f;

		private bool isTrackingCarriedWeight;
		private byte weighedEquippedPage;
		private byte weighedEquippedX;
		private byte weighedEquippedY;

		private void InitializeCarriedWeight()
		{
			player.clothing.onShirtUpdated += OnClothingChangedForWeight;
			player.clothing.onPantsUpdated += OnClothingChangedForWeight;
			player.clothing.onHatUpdated += OnClothingChangedForWeight;
			player.clothing.onBackpackUpdated += OnClothingChangedForWeight;
			player.clothing.onVestUpdated += OnClothingChangedForWeight;
			player.clothing.onMaskUpdated += OnClothingChangedForWeight;
			player.clothing.onGlassesUpdated += OnClothingChangedForWeight;

			// Loading does not raise inventory or clothing events.
			isCarriedWeightDirty = true;
			isTrackingCarriedWeight = true;
		}

		private void OnClothingChangedForWeight(ushort id, byte quality, byte[] state)
		{
			isCarriedWeightDirty = true;
		}

		private void MarkCarriedWeightDirty(byte page)
		{
			if (Provider.isServer && page < STORAGE)
			{
				isCarriedWeightDirty = true;
			}
		}

		/// <summary>
		/// Deferred so that one operation (e.g. swapping a backpack) is calculated once, in its final state.
		/// </summary>
		private void LateUpdate()
		{
			if (!isTrackingCarriedWeight)
				return;

			// Equipping does not move the item, so no inventory event is raised. Comparing here
			// also covers code which resets the equipped position without raising an event.
			PlayerEquipment equipment = player.equipment;
			if (equipment.equippedPage != weighedEquippedPage
				|| equipment.equipped_x != weighedEquippedX
				|| equipment.equipped_y != weighedEquippedY)
			{
				weighedEquippedPage = equipment.equippedPage;
				weighedEquippedX = equipment.equipped_x;
				weighedEquippedY = equipment.equipped_y;
				isCarriedWeightDirty = true;
			}

			if (!isCarriedWeightDirty)
				return;

			isCarriedWeightDirty = false;
			CarriedWeightKg = CarriedWeightCalculator.Calculate(player);

			if (UnityEngine.Mathf.Approximately(CarriedWeightKg, loggedCarriedWeightKg))
				return;

			loggedCarriedWeightKg = CarriedWeightKg;
			UnturnedLog.info($"[Weight] {channel.owner.playerID.characterName} ({channel.owner.playerID.steamID}): {CarriedWeightKg:F2} kg");
		}
	}
}
