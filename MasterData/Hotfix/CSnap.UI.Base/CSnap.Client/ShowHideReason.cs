using CSnap.Core;

namespace CSnap.Client;

public struct ShowHideReason
{
	private LockHideHUDFlag singleReason;

	private HudState globalReason;

	public void SetSingleReason(LockHideHUDFlag value, bool add)
	{
		LockHideHUDFlag lockHideHUDFlag = ((!add) ? (singleReason & ~value) : (singleReason | value));
		singleReason = lockHideHUDFlag;
	}

	public void SetGlobalReason(HudState value, bool add)
	{
		HudState hudState = ((!add) ? (globalReason & ~value) : (globalReason | value));
		globalReason = hudState;
	}

	public bool CheckCanShow()
	{
		if (MonoSingleton<UIViewManager>.Instance.GetHudStateMask().GetAnyHudState(globalReason))
		{
			return false;
		}
		return singleReason <= LockHideHUDFlag.None;
	}
}
