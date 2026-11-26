using UnityEngine;

namespace Azur.Gameplay.UI.Interact;

public static class PageInteractiveDefine
{
	public const int showActiveBgMinListCount = 2;

	public static Vector2 GetButtonBgSize(int iShowCount)
	{
		return new Vector2(660f, 320f + (float)iShowCount * 63f);
	}

	public static Vector2 GetLine1Size(int iSelectedIndex)
	{
		return new Vector2(100f, (float)(iSelectedIndex + 1) * 63f - 10f);
	}

	public static Vector2 GetLine2Size(int iShowCount, int iSelectedIndex)
	{
		return new Vector2(100f, (float)(iShowCount - (iSelectedIndex + 1)) * 63f + 53f);
	}

	public static Vector2 GetPositionNodeLine(int isShowCount)
	{
		return new Vector2(-148.3f, (float)(isShowCount - 1) * 29.2f + -121.9f);
	}
}
