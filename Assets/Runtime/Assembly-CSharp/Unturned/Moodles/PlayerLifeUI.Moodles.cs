namespace SDG.Unturned
{
	public partial class PlayerLifeUI
	{
		private static SleekMoodlesPanel moodlesPanel;

		private static void InitializeMoodles()
		{
			moodlesPanel = new SleekMoodlesPanel(icons);
			moodlesPanel.PositionScale_X = 1;
			moodlesPanel.PositionScale_Y = 0.3f;
			moodlesPanel.PositionOffset_X = -220;
			moodlesPanel.SizeOffset_X = 220;
			moodlesPanel.SizeOffset_Y = 240;
			container.AddChild(moodlesPanel);
		}

		private static void RefreshMoodles()
		{
			if (moodlesPanel == null)
				return;

			Player player = Player.LocalPlayer;
			moodlesPanel.IsVisible = player.isPluginWidgetFlagActive(EPluginWidgetFlags.ShowStatusIcons);
			moodlesPanel.Refresh(player.life);
		}
	}
}
