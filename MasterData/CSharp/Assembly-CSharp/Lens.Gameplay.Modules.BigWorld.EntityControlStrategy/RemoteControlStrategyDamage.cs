namespace Lens.Gameplay.Modules.BigWorld.EntityControlStrategy;

public class RemoteControlStrategyDamage : IEntityControlStrategy_Damage
{
	private EntityHandle m_EntityHandle;

	public RemoteControlStrategyDamage(EntityHandle entityHandle)
	{
		m_EntityHandle = entityHandle;
	}
}
