namespace Lens.Gameplay.Modules.BigWorld;

public abstract class BaseProperty
{
	protected int entityId;

	protected AliveData aliveData => entityHandle?.GetData<AliveData>();

	protected EntityHandle entityHandle => EntityManager.GetAliveEntity(entityId);

	public virtual void Initialize(AliveData data)
	{
		entityId = data.entityId;
	}

	public virtual void OnReset()
	{
		entityId = -1;
	}
}
