namespace Lens.Gameplay.Modules.BigWorld.UI;

public interface IEvent
{
	void OnEvent(EEventType type, BaseEventArgs args);
}
