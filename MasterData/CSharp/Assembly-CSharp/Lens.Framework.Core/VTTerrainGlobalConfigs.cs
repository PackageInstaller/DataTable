using System;

namespace Lens.Framework.Core;

public static class VTTerrainGlobalConfigs
{
	public static bool UseVT = false;

	public static bool UseFeedback = true;

	public static bool UseClipmap = true;

	public static Action<VTTerrainHelper> DebugAction = null;

	public static bool TriggerReload = false;

	public static bool TriggerUseVT = false;

	public static bool TriggerUnload = false;

	public static bool TriggerDebugAction = false;

	public static int GlobalDebugIndex = -1;
}
