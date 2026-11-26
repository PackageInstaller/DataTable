namespace Lens.Gameplay.Modules.BigWorld;

public interface IUpdate
{
	bool staticBeforeUpdateCondition { get; }

	bool staticLateUpdateCondition { get; }

	void OnBeforeUpdate();

	void OnUpdateDeltaTime(float deltaTime);

	void OnLateUpdate();
}
