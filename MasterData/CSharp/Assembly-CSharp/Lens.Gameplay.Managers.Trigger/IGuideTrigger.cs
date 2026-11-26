namespace Lens.Gameplay.Managers.Trigger;

public interface IGuideTrigger : IEventCondition
{
	int TriggerID { get; }

	void RegEvent();

	void UnRegEvent();
}
