using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetResponseBreakCondition : PetResponseConditionhBase
{
	private List<EntityHandle> m_responseEntitys = new List<EntityHandle>();

	public const int petSkillTagBreak = 300;

	protected override bool OnCheckCondition(PetResponseConditionArgs args, out SkillProperty.Skill _skill, out int eventId)
	{
		_skill = null;
		eventId = 300;
		if (args.skillEvent == 10 || args.skillEvent == 20 || args.skillEvent == 30 || args.skillEvent == 50 || args.skillEvent == 80)
		{
			EntityHandle lockTarget = m_petEntity.data.heroEntity.GetEntity<AliveEntity>().data.lockTarget;
			SkillProperty.Skill skillByHeroSkillEvent = GetSkillByHeroSkillEvent(300);
			if (lockTarget != null && lockTarget.GetEntity<AliveEntity>().data.controlProperty.inWeakState && !m_responseEntitys.Contains(lockTarget))
			{
				m_responseEntitys.Add(lockTarget);
				_skill = skillByHeroSkillEvent;
			}
		}
		return _skill != null;
	}

	public override void Update()
	{
		for (int num = m_responseEntitys.Count - 1; num >= 0; num--)
		{
			EntityHandle entityHandle = m_responseEntitys.get_Item(num);
			if (!entityHandle.IsValid() || !entityHandle.GetEntity<AliveEntity>().data.controlProperty.inWeakState)
			{
				m_responseEntitys.Remove(entityHandle);
			}
		}
	}
}
