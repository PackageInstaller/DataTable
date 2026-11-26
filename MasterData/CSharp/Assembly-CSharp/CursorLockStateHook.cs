using System;
using UnityEngine;

public static class CursorLockStateHook
{
	private static void Prefix(CursorLockMode value)
	{
		_ = $"[Hook] Cursor.lockState = {value}\n{Environment.StackTrace}";
	}
}
