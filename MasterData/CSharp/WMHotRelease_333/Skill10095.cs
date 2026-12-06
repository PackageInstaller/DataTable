using System.Collections.Generic;
using UnityEngine;

public class Skill10095 : ActiveSkillCtrl
{
	private int _forcePercentToTarget;

	private int _forcePercentToAround;

	private int _aroundCircleRange;

	private int _aroundEnemyCount;

	private SkillSearchUnitAroundPos _aroundPos;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercentToTarget = int.Parse(skill.skBase.SkillParameter[0]);
		_aroundCircleRange = int.Parse(skill.skBase.SkillParameter[1]);
		_aroundEnemyCount = int.Parse(skill.skBase.SkillParameter[2]);
		_forcePercentToAround = int.Parse(skill.skBase.SkillParameter[3]);
		_aroundPos = new SkillSearchUnitAroundPos(_aroundCircleRange, skill.Lv == 4);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl target = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercentToTarget);
		DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, SkillInfo.skBase.DamageCount, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack: true, hitPos);
		List<int> list = _aroundPos.OnSearch(baseUnitCtrl.model.pos);
		if (list.Count == 0)
		{
			RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
			return;
		}
		List<BaseUnitCtrl> list2 = new List<BaseUnitCtrl>();
		foreach (int item in list)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(item);
			if (unitCtrl.model.IsEnemyForce(_unit.model) && unitCtrl.model.ArmyTypes.Contains(ArmyType.Air))
			{
				list2.Add(unitCtrl);
			}
		}
		if (list2.Count == 0)
		{
			RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
			return;
		}
		List<BaseUnitCtrl> list3 = new List<BaseUnitCtrl>();
		LogicUtils.GetRandomTargets(list2, list3, _aroundEnemyCount);
		int forcePercent = Mathf.FloorToInt((float)_forcePercentToAround / (float)list3.Count);
		bool needTimelineEvent = true;
		for (int i = 0; i < list3.Count; i++)
		{
			BaseUnitCtrl target2 = list3.get_Item(i);
			RawSplashAttackCommand.CreateAndExcute(data, _unit, target2, forcePercent, needTimelineEvent, "VFX_penhuo_hurt");
			needTimelineEvent = false;
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}
}
