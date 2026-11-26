using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Core.Settlement;

public class SkillEndCondition : ISettlementCondition
{
	public bool IsSatisfied
	{
		get
		{
			EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
			if (controllingHeroEntity == null || !controllingHeroEntity.IsValid())
			{
				return true;
			}
			if (controllingHeroEntity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillSlot != 4)
			{
				return true;
			}
			return false;
		}
	}
}
