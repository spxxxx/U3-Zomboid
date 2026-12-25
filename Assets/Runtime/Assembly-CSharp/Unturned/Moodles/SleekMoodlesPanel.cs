using UnityEngine;

namespace SDG.Unturned
{
	/// <summary>
	/// Vertical list of active moodles. Display only.
	/// </summary>
	public class SleekMoodlesPanel : SleekWrapper
	{
		private const int ROW_HEIGHT = 40;
		private const int ROW_SPACING = 6;

		// Indexed by EMoodle.
		private static readonly string[] ICON_NAMES = { "Starved", "Dehydrated", "Infected", "Stamina" };
		private static readonly string[][] TEXTS =
		{
			new[] { "Com fome", "Faminto", "Muito faminto", "Morrendo de fome" },
			new[] { "Com sede", "Sedento", "Desidratado", "Desidratação crítica" },
			new[] { "Indisposto", "Enjoado", "Doente", "Gravemente doente" },
			new[] { "Ofegante", "Cansado", "Exausto", "No limite" },
		};

		private readonly SleekBoxIcon[] rows;
		private readonly bool[] allowed = { true, true, true, true };
		// Skips relabelling on every stamina tick.
		private readonly int[] shownSeverity = new int[4];

		public SleekMoodlesPanel(IconsBundle icons) : base()
		{
			rows = new SleekBoxIcon[ICON_NAMES.Length];
			for (int index = 0; index < rows.Length; ++index)
			{
				SleekBoxIcon row = new SleekBoxIcon(icons.load<Texture2D>(ICON_NAMES[index]), 30);
				row.SizeScale_X = 1;
				row.SizeOffset_Y = ROW_HEIGHT;
				row.IsVisible = false;
				AddChild(row);
				rows[index] = row;
			}
		}

		public void SetAllowed(bool food, bool water, bool virus, bool stamina)
		{
			allowed[(int) EMoodle.Hunger] = food;
			allowed[(int) EMoodle.Thirst] = water;
			allowed[(int) EMoodle.Sickness] = virus;
			allowed[(int) EMoodle.Exertion] = stamina;
		}

		/// <summary>
		/// True only if the panel and this moodle's row are both on screen.
		/// </summary>
		public bool IsShowing(EMoodle moodle)
		{
			return IsVisible && rows[(int) moodle].IsVisible;
		}

		public void Refresh(PlayerLife life)
		{
			int offset = 0;
			SetRow(EMoodle.Hunger, life.food, ref offset);
			SetRow(EMoodle.Thirst, life.water, ref offset);
			SetRow(EMoodle.Sickness, life.virus, ref offset);
			SetRow(EMoodle.Exertion, life.stamina, ref offset);
		}

		private void SetRow(EMoodle moodle, byte stat, ref int offset)
		{
			SleekBoxIcon row = rows[(int) moodle];
			int severity = allowed[(int) moodle] ? MoodleRules.GetSeverity(stat) : 0;
			row.IsVisible = severity > 0;
			if (severity == 0)
				return;

			row.PositionOffset_Y = offset;
			offset += ROW_HEIGHT + ROW_SPACING;

			if (shownSeverity[(int) moodle] == severity)
				return;
			shownSeverity[(int) moodle] = severity;

			row.text = TEXTS[(int) moodle][severity - 1];
			// Yellow to red as severity rises.
			row.iconColor = Color.Lerp(Color.yellow, Color.red, (severity - 1) / (float) (MoodleRules.MAX_SEVERITY - 1));
		}
	}
}
