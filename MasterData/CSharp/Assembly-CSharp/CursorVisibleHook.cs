using System;

public static class CursorVisibleHook
{
	private static void Prefix(bool value)
	{
		_ = $"[Hook] Cursor.visible = {value}\n{Environment.StackTrace}";
	}
}
