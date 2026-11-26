namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

internal class MontageInternalExitEventArgs : PlayableEventArgs
{
	internal RuntimeMontage montage;

	public override void OnReset()
	{
		montage = null;
	}
}
