namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

internal class StateSwitchEventArgs : PlayableEventArgs
{
	internal int LayerIndex;

	internal bool isNormalizedTime;

	internal RuntimeTransition transition;

	internal string fromState;

	internal string destState;

	internal float dValue;

	internal float transitionTime;

	public override void OnReset()
	{
		layerIndex = -1;
		isNormalizedTime = false;
		transition = null;
		fromState = "";
		destState = "";
		dValue = 0f;
		transitionTime = 0f;
	}
}
