using Azur.Gameplay.Core.Misc;

namespace Azur.Gameplay.WorldElapse;

public class ElapseSlotCatchPet : ElapseSlotBase
{
	protected override void OnCreate()
	{
		m_TimePauseFlag.set_Item(EWorldElapseState.Pause, ETimePauseFlag.CatchPet);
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
		m_Box.Translate(EElapseTranslateEvent.ChangeTargetState);
		m_Box.Translate(EElapseTranslateEvent.PetCatchState);
	}

	protected override void OnResume()
	{
		m_TimeManager.OnServerPause(ispause: false);
		long nowTime = (long)TimeUtility.NowMillisecond;
		m_ElapseMgr.RequestWorldToPause((ulong)nowTime, isPause: false);
		m_Box.Translate(EElapseTranslateEvent.ChangeTargetState);
		m_Box.Translate(EElapseTranslateEvent.PetCatchState);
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
