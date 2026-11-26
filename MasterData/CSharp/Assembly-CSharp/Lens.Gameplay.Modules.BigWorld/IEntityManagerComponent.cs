namespace Lens.Gameplay.Modules.BigWorld;

public interface IEntityManagerComponent
{
	EEntityManagerComponentType GetComponentType();

	void Init(IEntityDataManager data);

	void Start();

	void Update(float deltaTime);

	void Stop();
}
