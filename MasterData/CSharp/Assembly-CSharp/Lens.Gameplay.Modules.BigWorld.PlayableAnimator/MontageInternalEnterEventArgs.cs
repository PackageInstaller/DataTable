namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

internal class MontageInternalEnterEventArgs : PlayableEventArgs
{
	internal RuntimeMontage montage;

	internal float enterDuration;

	public override void OnReset()
	{
		montage = null;
		enterDuration = 0f;
	}
}
