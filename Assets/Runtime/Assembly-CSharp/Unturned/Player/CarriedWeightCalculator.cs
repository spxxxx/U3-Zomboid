namespace SDG.Unturned
{
	/// <summary>
	/// Rules for the weight a player carries. Reads state only, so it has no effect on gameplay.
	/// Storage, vehicle trunks and nearby items are not carried.
	///
	/// Exactly one multiplier applies to each item: in hands, stowed in a weapon slot,
	/// inside worn clothing (its reduction), or otherwise full weight.
	/// </summary>
	public static class CarriedWeightCalculator
	{
		public const float IN_HANDS_MULTIPLIER = 0.3f;

		/// <summary>
		/// Primary slot is drawn on the back and secondary slot on the right hip and leg.
		/// </summary>
		public const float STOWED_SLOT_MULTIPLIER = 0.4f;

		public const float WORN_MULTIPLIER = 0.3f;

		public static float Calculate(Player player)
		{
			PlayerInventory inventory = player.inventory;
			PlayerClothing clothing = player.clothing;
			float total = 0.0f;

			for (byte page = 0; page < PlayerInventory.STORAGE; page++)
			{
				float pageMultiplier = GetPageMultiplier(clothing, page);
				foreach (ItemJar jar in inventory.items[page].items)
				{
					bool isInHands = player.equipment.checkSelection(page, jar.x, jar.y);
					total += GetInstanceWeightKg(jar) * (isInHands ? IN_HANDS_MULTIPLIER : pageMultiplier);
				}
			}

			total += GetWornWeightKg(clothing.shirtAsset);
			total += GetWornWeightKg(clothing.pantsAsset);
			total += GetWornWeightKg(clothing.hatAsset);
			total += GetWornWeightKg(clothing.backpackAsset);
			total += GetWornWeightKg(clothing.vestAsset);
			total += GetWornWeightKg(clothing.maskAsset);
			total += GetWornWeightKg(clothing.glassesAsset);

			return total;
		}

		/// <summary>
		/// Weight of an inventory item before any location multiplier.
		/// Item.amount is only used for magazines, where it is the number of rounds.
		/// </summary>
		public static float GetInstanceWeightKg(ItemJar jar)
		{
			ItemAsset asset = jar.GetAsset();
			if (asset == null)
				return ItemAsset.DEFAULT_WEIGHT_KG;

			Item item = jar.item;

			if (asset is ItemMagazineAsset)
				return asset.weightKg * item.amount;

			if (asset is ItemFuelAsset fuelAsset)
			{
				if (fuelAsset.fuel == 0 || item.state.Length < 2)
					return asset.weightKg;

				float fraction = (float) System.BitConverter.ToUInt16(item.state, 0) / fuelAsset.fuel;
				return asset.weightKg + fuelAsset.contentWeightKg * UnityEngine.Mathf.Clamp01(fraction);
			}

			if (asset is ItemRefillAsset refillAsset)
			{
				// Water containers are either empty or full.
				bool isFull = item.state.Length > 0 && item.state[0] != (byte) ERefillWaterType.EMPTY;
				return isFull ? asset.weightKg + refillAsset.contentWeightKg : asset.weightKg;
			}

			return asset.weightKg;
		}

		private static float GetPageMultiplier(PlayerClothing clothing, byte page)
		{
			if (page < PlayerInventory.SLOTS)
				return STOWED_SLOT_MULTIPLIER;

			ItemBagAsset container = null;
			if (page == PlayerInventory.BACKPACK)
				container = clothing.backpackAsset;
			else if (page == PlayerInventory.VEST)
				container = clothing.vestAsset;
			else if (page == PlayerInventory.SHIRT)
				container = clothing.shirtAsset;
			else if (page == PlayerInventory.PANTS)
				container = clothing.pantsAsset;

			return container != null ? 1.0f - container.weightReduction / 100.0f : 1.0f;
		}

		private static float GetWornWeightKg(ItemAsset asset)
		{
			return asset != null ? asset.weightKg * WORN_MULTIPLIER : 0.0f;
		}
	}
}
