namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

public interface IConfigAnimatorTimelineBehaviorData
{
	string behaviorType { get; }

	int startFrame { get; }

	int frameCount { get; }

	float canStartWeight { get; }

	float canStopWeight { get; }

	int delayEffectFrame { get; }

	int childMotionMask { get; }
}
