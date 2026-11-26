using System.Collections.Generic;

public static class HarmonyHookConfig
{
	public static List<HookEntry> GetDefaultEntries()
	{
		return new List<HookEntry>
		{
			new HookEntry
			{
				displayName = "Cursor.visible",
				typeName = "UnityEngine.Cursor",
				memberName = "visible",
				hookType = HookType.Setter,
				prefixTypeName = "CursorVisibleHook"
			},
			new HookEntry
			{
				displayName = "Cursor.lockState",
				typeName = "UnityEngine.Cursor",
				memberName = "lockState",
				hookType = HookType.Setter,
				prefixTypeName = "CursorLockStateHook"
			},
			new HookEntry
			{
				displayName = "Screen.SetResolution",
				typeName = "UnityEngine.Screen",
				memberName = "SetResolution",
				hookType = HookType.Method,
				prefixTypeName = "ScreenSetResolutionHook"
			}
		};
	}
}
