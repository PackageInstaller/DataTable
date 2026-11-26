namespace Lens.Gameplay.Modules.BigWorld.EntityControlStrategy;

public class MainControlStrategyDamage : IEntityControlStrategy_Damage
{
	private EntityHandle m_EntityHandle;

	public MainControlStrategyDamage(EntityHandle entity)
	{
		m_EntityHandle = entity;
	}
}
