namespace Lens.Gameplay.Modules.BigWorld;

public interface ITriggerHandler
{
	bool CanTrigger(ElementTriggerDataBase triggerData);

	void OnTrigger(ElementTriggerDataBase triggerData);

	void OnUpdate(float deltaTime);

	void OnReset();
}
