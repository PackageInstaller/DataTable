using System;
using UnityEngine;

public static class ScreenSetResolutionHook
{
	private static void Prefix(int width, int height, FullScreenMode fullscreenMode)
	{
		_ = $"[Hook] Screen.SetResolution({width}, {height}, {fullscreenMode})\n{Environment.StackTrace}";
	}
}
