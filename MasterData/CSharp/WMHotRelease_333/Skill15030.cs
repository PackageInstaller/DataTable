using System.Collections.Generic;

public class Skill15030 : ActiveSkillCtrl
{
	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		BattleEventSystem.Inst.AddEventListener(57, OnBeforeSearchTarget, this);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		base.GetSkillPerform(data, targets, dynamicParam, hitPos);
	}

	private void OnBeforeSearchTarget(int eventId, IParam param)
	{
		BeforeSearchPararm beforeSearchPararm = param as BeforeSearchPararm;
		if (beforeSearchPararm.Attacker.dynamicId == _unit.model.dynamicId && beforeSearchPararm.SkillId == SkillInfo.skBase.ID)
		{
			beforeSearchPararm.IgnoreHide = true;
		}
	}

	public override void Clear()
	{
		base.Clear();
		BattleEventSystem.Inst.RemoveEventListener(57, OnBeforeSearchTarget, this);
	}
}
