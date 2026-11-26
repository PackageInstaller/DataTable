namespace Azur.Gameplay.WorldElapse;

public class ElapseSlotCamera : ElapseSlotBase
{
	protected override void OnCreate()
	{
		m_TimePauseFlag.set_Item(EWorldElapseState.Pause, ETimePauseFlag.StoryTimeLine);
		m_TimePauseFlag.set_Item(EWorldElapseState.Scale, ETimePauseFlag.None);
	}

	protected override void OnDestroy()
	{
	}

	protected override void OnPause()
	{
		m_Box.Translate(EElapseTranslateEvent.ChangeTargetState);
	}

	protected override void OnResume()
	{
		m_Box.Translate(EElapseTranslateEvent.ChangeTargetState);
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
