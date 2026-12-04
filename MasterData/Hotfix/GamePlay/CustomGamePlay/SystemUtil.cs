using CSnap.Core;

namespace CustomGamePlay;

public class SystemUtil
{
	public static void SetSystemEnable<T>(SystemGroup systemGroup, bool value) where T : SystemBase
	{
		systemGroup.SetEnable<T>(value);
	}
}
