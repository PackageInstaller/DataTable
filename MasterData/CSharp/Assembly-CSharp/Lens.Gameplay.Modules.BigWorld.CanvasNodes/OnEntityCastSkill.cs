using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("当目标Entity施放技能时", 0)]
[Category("Entity/技能")]
[Description("当目标Entity施放技能时，仅一帧内返回成功")]
public class OnEntityCastSkill : ConditionTask
{
	[Name("目标Entity", 0)]
	public BBParameter<EntityWrap> targetEntity;

	[Name("指定槽位", 0)]
	public BBParameter<int> skillSlot;

	private EntityWrap _monitorEntityWrap;

	protected override void OnEnable()
	{
		_ = targetEntity.value;
		if (targetEntity.value.entity != null && targetEntity.value.entity.entity is AliveEntity aliveEntity)
		{
			aliveEntity.handler.onCastSkill.Add(OnCastSkill);
			_monitorEntityWrap.entity = targetEntity.value.entity;
		}
	}

	protected override void OnDisable()
	{
		_ = _monitorEntityWrap;
		if (_monitorEntityWrap.entity != null && _monitorEntityWrap.entity.entity is AliveEntity aliveEntity)
		{
			aliveEntity.handler.onCastSkill.Remove(OnCastSkill);
		}
	}

	private void OnCastSkill(SkillProperty.Skill skill)
	{
		_ = _monitorEntityWrap;
		if (_monitorEntityWrap.entity != null && _monitorEntityWrap.entity.entity is AliveEntity aliveEntity && aliveEntity.data.skillProperty.GetSkillBySlot(skillSlot.value).id == skill.id)
		{
			YieldReturn(value: true);
		}
	}

	protected override bool OnCheck()
	{
		return false;
	}
}
