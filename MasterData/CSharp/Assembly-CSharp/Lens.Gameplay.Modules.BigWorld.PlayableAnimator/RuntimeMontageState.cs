namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public struct RuntimeMontageState(RuntimeMontage montageState)
{
	internal RuntimeMontage montageState = montageState;

	private int m_version = montageState.version;

	public PlayableEventListHandler<MontageStatus> Event => montageState.Event;

	public MontageStatus status => montageState.m_Status;

	public double normalizedTime => montageState.normalizedTime;

	public double time => montageState.time;

	public double length => montageState.length;

	public bool isLooping => montageState.isLooping;

	public float speed => montageState.speed;

	public int hashCode => montageState.GetHashCode();

	public bool IsValid()
	{
		if (montageState != null)
		{
			return m_version == montageState.version;
		}
		return false;
	}

	public void SetSpeed(float speed)
	{
		if (IsValid())
		{
			montageState.SetSpeed(speed);
		}
	}

	public void SetSpeedParameterName(string speedParameterName)
	{
		if (IsValid())
		{
			montageState.SetSpeedParameterName(speedParameterName);
		}
	}

	public void Stop(float fadeOutDuration)
	{
		if (status == MontageStatus.PreEnter || status == MontageStatus.Enter || status == MontageStatus.Update)
		{
			montageState.Stop(fadeOutDuration);
		}
	}
}
