namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

internal class StateNotifyEventArgs : PlayableEventArgs
{
	internal string stateName;

	public override void OnReset()
	{
		stateName = null;
		layerIndex = -1;
	}
}
