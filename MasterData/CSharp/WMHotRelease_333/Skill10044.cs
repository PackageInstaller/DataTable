using System.Collections.Generic;

public class Skill10044 : ActiveSkillCtrl
{
	private SkillSearchUnitAroundPos _searchComponent;

	private int _skillId = 20095;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_skillId = int.Parse(skill.skBase.SkillParameterValue[1]);
		_searchComponent = new SkillSearchUnitAroundPos(1, isManhattan: true);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		base.GetSkillPerform(data, targets, dynamicParam, hitPos);
		ChangeActiveSkillCDData.RawChangeActiveSkillCD(data, _unit, _skillId, -1);
		List<int> list = _searchComponent.OnSearch(_unit.model.pos);
		for (int i = 0; i < list.Count; i++)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(list.get_Item(i));
			if (!_unit.model.IsEnemyForce(unitCtrl.model) && unitCtrl.model.ArmyTypes.Contains(ArmyType.Land) && unitCtrl.model.ArmySpecify == ArmySpecify.Medium && unitCtrl.model.CommandSkill != null && unitCtrl.model.CommandSkill.ID == _skillId)
			{
				ChangeActiveSkillCDData.RawChangeActiveSkillCD(data, unitCtrl, _skillId, -1);
			}
		}
	}
}
