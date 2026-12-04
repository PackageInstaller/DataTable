using UnityEngine;

public static class HudUtil
{
	public static readonly string ctColorStr1 = "389BFFFF";

	public static readonly string tColorStr1 = "FFD042FF";

	public static readonly string selfColorStr1 = "53FF39FF";

	public static readonly string defaultColorStr1 = "FFFFFFFF";

	private static string ctColorStr = "<color=#389BFF>{0}</color>";

	private static string tColorStr = "<color=#FFD042>{0}</color>";

	public static string selfColorStr = "<color=#53FF39>{0}</color>";

	private static string defaultColorStr = "<color=#FFFFFF>{0}</color>";

	public static readonly Color tColor = new Color(1f, 208f / 255f, 66f / 255f);

	public static readonly Color ctColor = new Color(56f / 255f, 155f / 255f, 1f);

	public static readonly Color selfColor = new Color(83f / 255f, 1f, 57f / 255f);

	public static readonly Color enemyColor = new Color(1f, 0.2392157f, 0.2392157f);

	public static readonly Color teammateOneColor = new Color(48f / 255f, 179f / 255f, 178f / 255f, 1f);

	public static readonly Color teammateTwoColor = new Color(13f / 15f, 160f / 255f, 38f / 255f, 1f);

	public static readonly Color teammateThreeColor = new Color(226f / 255f, 106f / 255f, 176f / 255f, 1f);

	public static readonly Color teammateFourColor = new Color(147f / 255f, 111f / 255f, 213f / 255f, 1f);
}
