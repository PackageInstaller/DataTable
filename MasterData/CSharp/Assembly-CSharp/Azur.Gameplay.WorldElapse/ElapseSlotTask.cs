namespace Azur.Gameplay.WorldElapse;

public class ElapseSlotTask : ElapseSlotBase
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
	}

	protected override void OnResume()
	{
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
