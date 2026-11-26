namespace Lens.Gameplay.Modules.BigWorld;

public interface IEvent
{
	void OnEvent(EEventType type, BaseEventArgs args);
}
