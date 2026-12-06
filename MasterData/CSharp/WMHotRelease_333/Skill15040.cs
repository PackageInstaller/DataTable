using System.Collections.Generic;
using UnityEngine;

public class Skill15040 : ActiveSkillCtrl
{
	private int _forcePercent;

	private int _range;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_range = int.Parse(skill.skBase.SkillParameter[0]);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[1]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, targets.get_Item(0), SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		list.Add(baseUnitCtrl);
		List<BaseUnitCtrl> list2 = list;
		SkillSearchUnitAroundPos skillSearchUnitAroundPos = new SkillSearchUnitAroundPos(_range, isManhattan: true);
		List<int> list3 = skillSearchUnitAroundPos.OnSearch(baseUnitCtrl.model.pos);
		foreach (int item in list3)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(item);
			if (unitCtrl.model.IsEnemyForce(_unit.model) && unitCtrl.model.ArmyTypes.Contains(ArmyType.Air))
			{
				list2.Add(unitCtrl);
			}
		}
		foreach (BaseUnitCtrl item2 in list2)
		{
			data.TryAddPreviewUnit(item2);
		}
		int forcePercent = Mathf.FloorToInt((float)_forcePercent / (float)list2.Count);
		DamageCheck.GetSkillFieldDamageData(data, _unit, list2, forcePercent, 0, SkillInfo.ID);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}
}
