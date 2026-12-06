using System.Collections.Generic;
using UnityEngine;

public class Skill15043 : ActiveSkillCtrl
{
	private int _forcePercent;

	private int _range;

	private SkillSearchUnitAroundPos _aroundPos;

	private BaseUnitCtrl _target;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_range = int.Parse(skill.skBase.SkillParameter[0]);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[1]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, targets.get_Item(0), SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		_target = targets.get_Item(0);
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		list.Add(_target);
		List<BaseUnitCtrl> list2 = list;
		_aroundPos = new SkillSearchUnitAroundPos(_range, isManhattan: true);
		List<int> list3 = _aroundPos.OnSearch(_target.model.pos);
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
		DamageCheck.GetSkillFieldDamageData(data, _unit, list2, _forcePercent, 0, SkillInfo.ID);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
		List<MapGridItemCtrl> list = _aroundPos.OnSearchGrid(_target.model.pos);
		foreach (MapGridItemCtrl item in list)
		{
			Debug.LogError(item.gridPos.ToString());
			GridAddBuffCommand(data, _unit, item, SkillInfo.skBase.BuffData.get_Item(0));
		}
	}
}
