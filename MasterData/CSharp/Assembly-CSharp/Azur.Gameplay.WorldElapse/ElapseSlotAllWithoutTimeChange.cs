using Azur.Gameplay.Core.Misc;

namespace Azur.Gameplay.WorldElapse;

public class ElapseSlotAllWithoutTimeChange : ElapseSlotBase
{
	protected override void OnCreate()
	{
		m_TimePauseFlag.set_Item(EWorldElapseState.Pause, ETimePauseFlag.AllWithoutTimeChange);
		m_TimePauseFlag.set_Item(EWorldElapseState.Scale, ETimePauseFlag.All);
	}

	protected override void OnDestroy()
	{
	}

	protected override void OnPause()
	{
		m_TimeManager.OnWorldElapsePause(ispause: true, this);
		m_TimeManager.OnServerPause(ispause: true);
		long nowTime = (long)TimeUtility.NowMillisecond;
		m_ElapseMgr.RequestWorldToPause((ulong)nowTime, isPause: true);
		m_Box.Translate(EElapseTranslateEvent.ChangeTargetState);
	}

	protected override void OnResume()
	{
		m_TimeManager.OnWorldElapsePause(ispause: false, this);
		m_TimeManager.OnServerPause(ispause: false);
		long nowTime = (long)TimeUtility.NowMillisecond;
		m_ElapseMgr.RequestWorldToPause((ulong)nowTime, isPause: false);
		m_Box.Translate(EElapseTranslateEvent.ChangeTargetState);
	}

	protected override void OnInScale()
	{
		m_TimeManager.OnWorldElapseScale(m_Scale, this);
	}

	protected override void OnOutScale()
	{
		m_TimeManager.OnWorldElapseScale(m_Scale, this);
	}

	protected override void OnRestoreDefault()
	{
	}
}
