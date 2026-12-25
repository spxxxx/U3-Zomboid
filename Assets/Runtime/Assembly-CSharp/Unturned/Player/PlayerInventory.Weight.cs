namespace SDG.Unturned
{
	/// <summary>
	/// Server-side carried weight. Diagnostic only: it has no effect on gameplay.
	/// Counts inventory pages before STORAGE plus worn clothing.
	/// </summary>
	public partial class PlayerInventory
	{
		/// <summary>
		/// Total as of the last recalculation. Only maintained on the server.
		/// </summary>
		public float CarriedWeightKg { get; private set; }

		private bool isCarriedWeightDirty;
		private float loggedCarriedWeightKg = -1.0f;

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
			if (!isCarriedWeightDirty)
				return;

			isCarriedWeightDirty = false;
			CarriedWeightKg = CalculateCarriedWeightKg();

			if (UnityEngine.Mathf.Approximately(CarriedWeightKg, loggedCarriedWeightKg))
				return;

			loggedCarriedWeightKg = CarriedWeightKg;
			UnturnedLog.info($"[Weight] {channel.owner.playerID.characterName} ({channel.owner.playerID.steamID}): {CarriedWeightKg:F2} kg");
		}

		private float CalculateCarriedWeightKg()
		{
			float total = 0.0f;

			for (byte page = 0; page < STORAGE; page++)
			{
				foreach (ItemJar jar in items[page].items)
				{
					ItemAsset asset = jar.GetAsset();
					float unitWeightKg = asset != null ? asset.weightKg : ItemAsset.DEFAULT_WEIGHT_KG;
					// Amount is the number of units (e.g. rounds). An empty item still exists, so it counts as one.
					total += unitWeightKg * UnityEngine.Mathf.Max(jar.item.amount, 1);
				}
			}

			PlayerClothing clothing = player.clothing;
			total += GetWornWeightKg(clothing.shirtAsset);
			total += GetWornWeightKg(clothing.pantsAsset);
			total += GetWornWeightKg(clothing.hatAsset);
			total += GetWornWeightKg(clothing.backpackAsset);
			total += GetWornWeightKg(clothing.vestAsset);
			total += GetWornWeightKg(clothing.maskAsset);
			total += GetWornWeightKg(clothing.glassesAsset);

			return total;
		}

		private static float GetWornWeightKg(ItemAsset asset)
		{
			return asset != null ? asset.weightKg : 0.0f;
		}
	}
}
