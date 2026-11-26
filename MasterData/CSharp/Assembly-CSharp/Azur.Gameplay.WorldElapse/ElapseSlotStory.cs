using Azur.Gameplay.Core.Misc;

namespace Azur.Gameplay.WorldElapse;

public class ElapseSlotStory : ElapseSlotBase
{
	protected override void OnCreate()
	{
		m_TimePauseFlag.set_Item(EWorldElapseState.Pause, ETimePauseFlag.OnlyTime);
		m_TimePauseFlag.set_Item(EWorldElapseState.Scale, ETimePauseFlag.All);
	}

	protected override void OnDestroy()
	{
	}

	protected override void OnPause()
	{
		m_TimeManager.OnServerPause(ispause: true);
		long nowTime = (long)TimeUtility.NowMillisecond;
		m_ElapseMgr.RequestWorldToPause((ulong)nowTime, isPause: true);
	}

	protected override void OnResume()
	{
		m_TimeManager.OnServerPause(ispause: false);
		long nowTime = (long)TimeUtility.NowMillisecond;
		m_ElapseMgr.RequestWorldToPause((ulong)nowTime, isPause: false);
	}

	protected override void OnInScale()
	{
	}

	protected override void OnOutScale()
	{
	}

	protected override void OnRestoreDefault()
	{
	}
}
