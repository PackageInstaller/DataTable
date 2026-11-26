namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

internal class InternalCrossFadeEventArgs : PlayableEventArgs
{
	internal string fromStateName;

	internal string destStateName;

	internal RuntimeTransition transition;

	internal float dValue;

	internal float normalizedTransitionTime;

	public override void OnReset()
	{
		fromStateName = null;
		destStateName = null;
		transition = null;
		dValue = 0f;
		normalizedTransitionTime = 0f;
		layerIndex = -1;
	}
}
