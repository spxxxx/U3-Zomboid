namespace SDG.Unturned
{
	public partial class PlayerLifeUI
	{
		private static SleekMoodlesPanel moodlesPanel;
		// Height of the tracked quest objectives, measured from the top of trackedQuestBar.
		private static int trackedQuestConditionsHeight;

		private static void InitializeMoodles()
		{
			moodlesPanel = new SleekMoodlesPanel(icons);
			moodlesPanel.SizeOffset_X = 220;
			moodlesPanel.SizeOffset_Y = 178;
			UpdateMoodlesPosition();
			container.AddChild(moodlesPanel);
		}

		/// <summary>
		/// Top anchored, below the tracked quest and its objectives.
		/// Right edge of the screen, or left of the vehicle box while it is visible.
		/// </summary>
		private static void UpdateMoodlesPosition()
		{
			if (moodlesPanel == null)
				return;

			bool besideVehicleBox = vehicleBox != null && vehicleBox.IsVisible;
			moodlesPanel.PositionScale_X = besideVehicleBox ? vehicleBox.PositionScale_X : 1.0f;
			float rightEdge = besideVehicleBox ? vehicleBox.PositionOffset_X - 10 : 0;
			moodlesPanel.PositionOffset_X = rightEdge - moodlesPanel.SizeOffset_X;

			bool belowQuest = trackedQuestBar != null && trackedQuestBar.IsVisible;
			moodlesPanel.PositionOffset_Y = belowQuest ? trackedQuestBar.PositionOffset_Y + trackedQuestConditionsHeight + 5 : 250;
		}

		private static bool IsMoodleShowing(EMoodle moodle)
		{
			return moodlesPanel != null && moodlesPanel.IsShowing(moodle);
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
