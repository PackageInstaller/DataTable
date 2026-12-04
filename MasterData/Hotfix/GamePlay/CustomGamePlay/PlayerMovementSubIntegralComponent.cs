using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class PlayerMovementSubIntegralComponent : BaseComponent
{
	public float StepSoundUpdateIntervalTime;

	public float StepSoundElapsedTime;

	public override void OnReset()
	{
		StepSoundUpdateIntervalTime = 0f;
		StepSoundElapsedTime = 0f;
	}
}
