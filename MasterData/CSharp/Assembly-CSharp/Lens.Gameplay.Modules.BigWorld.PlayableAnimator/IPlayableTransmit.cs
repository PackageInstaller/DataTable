namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

internal interface IPlayableTransmit
{
	internal void OnTransmit(PlayableEventType eventType, PlayableEventArgs args);
}
