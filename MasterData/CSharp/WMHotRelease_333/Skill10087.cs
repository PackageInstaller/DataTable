using System.Collections.Generic;

public class Skill10087 : ActiveSkillCtrl
{
	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		base.GetSkillPerform(data, targets, dynamicParam, hitPos);
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		if (((int)baseUnitCtrl.model.Hp <= 0 || baseUnitCtrl.model.IsDead) && _unit.model.CommandSkill != null)
		{
			int iD = _unit.model.CommandSkill.ID;
			ChangeActiveSkillCDData.RawSetActiveSkillReady(data, _unit, iD);
		}
	}
}
