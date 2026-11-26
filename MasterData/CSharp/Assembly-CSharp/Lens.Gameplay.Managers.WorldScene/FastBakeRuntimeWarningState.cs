using XLua;

namespace Lens.Gameplay.Managers.WorldScene;

[LuaCallCSharp(GenFlag.No)]
public static class FastBakeRuntimeWarningState
{
	public static bool HasWarning { get; private set; }

	public static int WarningChangeNumber { get; private set; }

	public static string WarningTime { get; private set; } = string.Empty;

	public static void SetWarning(bool hasWarning, int changeNumber, string warningTime)
	{
		HasWarning = hasWarning;
		WarningChangeNumber = changeNumber;
		WarningTime = warningTime ?? string.Empty;
	}
}
