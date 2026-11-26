namespace AzurEngine.Streaming.HLOD.Runtime;

internal static class HlodTransitionRules
{
	public static bool CanSwitchBrgToHlod0(byte requiredMask, byte requestedMask, byte readyMask, byte failedMask, bool waitForLoaded)
	{
		if (requiredMask == 0 || (requestedMask & requiredMask) != requiredMask)
		{
			return false;
		}
		return IsTargetGroupTerminal(requiredMask, readyMask, failedMask, waitForLoaded);
	}

	public static bool IsTargetGroupTerminal(byte requiredMask, byte readyMask, byte failedMask, bool waitForLoaded)
	{
		if (requiredMask == 0)
		{
			return false;
		}
		if (!waitForLoaded)
		{
			return true;
		}
		return ((byte)(readyMask | failedMask) & requiredMask) == requiredMask;
	}

	public static byte GetVisibleTargetMask(byte requiredMask, byte candidateMask, byte failedMask)
	{
		return (byte)(requiredMask & candidateMask & ~failedMask);
	}
}
