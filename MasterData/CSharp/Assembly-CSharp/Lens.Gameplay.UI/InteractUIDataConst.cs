using UnityEngine;

namespace Lens.Gameplay.UI;

public static class InteractUIDataConst
{
	public enum PageInteract
	{
		BigWorld = 1,
		Story,
		Map,
		Dormitory,
		Gift,
		Custom
	}

	public const float LongPressPreVisualDuration = 0.4f;

	public const float LongPressVisualTickInterval = 0.02f;

	public const float CELL_HEIGHT = 54f;

	public const float LIST_SPACING = 14f;

	public const float CELL_SPACING = 68f;

	public const float DIVIDER_EXTRA_HEIGHT = 32f;

	public const float DIVIDER_LINE_OFFSET_Y = 1f;

	public const float DIVIDER_LINE_THICKNESS = 2f;

	public const float DIVIDER_LINE_ANCHOR_MIN_X = 0.15f;

	public const float DIVIDER_LINE_ANCHOR_MAX_X = 0.85f;

	public static Color dividerLineColor => new Color(1f, 1f, 1f, 0.3f);

	public static Color normalColor => new Color(74f / 255f, 86f / 255f, 113f / 255f, 1f);

	public static Color lockColor => new Color(52f / 255f, 52f / 255f, 52f / 255f, 0.6f);

	public static Color specialColor => new Color(152f / 255f, 72f / 255f, 72f / 255f, 1f);
}
