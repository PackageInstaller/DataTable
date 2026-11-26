namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

internal class MontageInternalPreExitEventArgs : PlayableEventArgs
{
	internal RuntimeMontage montage;

	internal float exitDuration;

	public override void OnReset()
	{
		montage = null;
		exitDuration = 0f;
	}
}
