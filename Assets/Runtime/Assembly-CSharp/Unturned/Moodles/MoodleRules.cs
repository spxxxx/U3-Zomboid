namespace SDG.Unturned
{
	public enum EMoodle
	{
		Hunger,
		Thirst,
		Sickness,
		Exertion,
	}

	/// <summary>
	/// Pure rules: converts vanilla stats (0 = worst, 100 = best) into severity 0..4.
	/// No Unity dependency, so the server can reuse it when gameplay penalties are added.
	/// </summary>
	public static class MoodleRules
	{
		public const int MAX_SEVERITY = 4;

		public static int GetSeverity(byte stat)
		{
			if (stat <= 10) return 4;
			if (stat <= 25) return 3;
			if (stat <= 50) return 2;
			if (stat <= 75) return 1;
			return 0;
		}
	}
}
