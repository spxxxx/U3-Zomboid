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
		/// See <see cref="ItemAsset.weightKg"/>.
		/// </summary>
		public static float GetInstanceWeightKg(ItemJar jar)
		{
			ItemAsset asset = jar.GetAsset();
			if (asset == null)
				return ItemAsset.DEFAULT_WEIGHT_KG;

			// For magazines the amount is the number of rounds.
			if (asset is ItemMagazineAsset)
				return asset.weightKg * jar.item.amount;

			// Fuel and water containers have no data for the mass of their content.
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
