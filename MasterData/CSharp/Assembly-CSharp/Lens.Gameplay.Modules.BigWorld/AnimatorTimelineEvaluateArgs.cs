namespace Lens.Gameplay.Modules.BigWorld;

public class AnimatorTimelineEvaluateArgs : BaseTransmitArgs
{
	public float deltaTime;

	public override void OnReset()
	{
		deltaTime = 0f;
		base.OnReset();
	}
}
