////////////////////////////////////////////////////////////////////////////////////////
// This file is part of the U3 SDK: https://github.com/smartlydressedgames/u3-sdk/    //
// Please refer to the included LICENSE.txt for copyright notice and license details. //
////////////////////////////////////////////////////////////////////////////////////////
using UnityEngine;

namespace SDG.Unturned
{
	/// <summary>Presentation only. Coordinates and transfers remain owned by inventory UI.</summary>
	public class SleekNearbyItemRow : SleekWrapper
	{
		public const int Height = 40;
		public ItemJar jar { get; private set; }
		public SelectedNearbyItem onSelectedItem;
		public GrabbedNearbyItem onGrabbedItem;

		private ISleekButton button;
		private SleekItemIcon icon;
		private ISleekLabel nameLabel;
		private ISleekLabel amountLabel;

		public void setEnabled(bool enabled)
		{
			ValidateNotDestroyed();
			button.IsRaycastTarget = enabled;
			SleekColor background = button.BackgroundColor;
			background.SetAlpha(enabled ? 1.0f : 0.5f);
			button.BackgroundColor = background;
			SleekColor iconColor = icon.color;
			iconColor.SetAlpha(enabled ? 1.0f : 0.5f);
			icon.color = iconColor;
		}

		private void onClickedButton(ISleekElement element)
		{
			if (button.IsRaycastTarget)
				onGrabbedItem?.Invoke(jar);
		}

		private void onRightClickedButton(ISleekElement element)
		{
			if (button.IsRaycastTarget)
				onSelectedItem?.Invoke(jar);
		}

		public override void OnDestroy()
		{
			onSelectedItem = null;
			onGrabbedItem = null;
			jar = null;
		}

		public SleekNearbyItemRow(ItemJar newJar) : base()
		{
			jar = newJar;
			SizeScale_X = 1.0f;
			SizeOffset_Y = Height;

			button = Glazier.Get().CreateButton();
			button.PositionOffset_X = 1;
			button.PositionOffset_Y = 1;
			button.SizeOffset_X = -2;
			button.SizeOffset_Y = -2;
			button.SizeScale_X = 1.0f;
			button.SizeScale_Y = 1.0f;
			button.OnClicked += onClickedButton;
			button.OnRightClicked += onRightClickedButton;
			AddChild(button);

			icon = new SleekItemIcon();
			AddChild(icon);

			nameLabel = Glazier.Get().CreateLabel();
			nameLabel.PositionOffset_X = 44;
			nameLabel.SizeOffset_X = -124;
			nameLabel.SizeScale_X = 1.0f;
			nameLabel.SizeScale_Y = 1.0f;
			nameLabel.TextAlignment = TextAnchor.MiddleLeft;
			nameLabel.TextContrastContext = ETextContrastContext.InconspicuousBackdrop;
			AddChild(nameLabel);

			amountLabel = Glazier.Get().CreateLabel();
			amountLabel.PositionScale_X = 1.0f;
			amountLabel.PositionOffset_X = -78;
			amountLabel.SizeOffset_X = 70;
			amountLabel.SizeScale_Y = 1.0f;
			amountLabel.TextAlignment = TextAnchor.MiddleRight;
			amountLabel.TextContrastContext = ETextContrastContext.InconspicuousBackdrop;
			AddChild(amountLabel);

			ItemAsset asset = jar.GetAsset();
			if (asset == null)
			{
				nameLabel.Text = jar.item.id.ToString();
				amountLabel.IsVisible = false;
				return;
			}

			nameLabel.Text = asset.itemName;
			button.TooltipText = asset.itemName;
			Color rarityColor = ItemTool.getRarityColorUI(asset.rarity);
			button.BackgroundColor = SleekColor.BackgroundIfLight(rarityColor);
			nameLabel.TextColor = rarityColor;

			// Scale the widget, not the generated texture: use the normal cached icon request.
			float iconScale = 32.0f / Mathf.Max(1, Mathf.Max(asset.size_x, asset.size_y));
			icon.SizeOffset_X = asset.size_x * iconScale;
			icon.SizeOffset_Y = asset.size_y * iconScale;
			icon.PositionOffset_X = 4 + (32 - icon.SizeOffset_X) * 0.5f;
			icon.PositionOffset_Y = (Height - icon.SizeOffset_Y) * 0.5f;
			icon.Refresh(jar.item.id, jar.item.quality, jar.item.state, asset);

			if (asset.showQuality)
			{
				amountLabel.Text = jar.item.quality + "%";
				amountLabel.TextColor = ItemTool.getQualityColor(jar.item.quality / 100.0f);
			}
			else if (asset.MaxAmount > 1)
			{
				amountLabel.Text = "x" + jar.item.amount;
				amountLabel.TextColor = ESleekTint.FONT;
			}
			else
			{
				amountLabel.IsVisible = false;
			}
		}
	}
}
