using System.Collections.Generic;
using UnityEngine;

public class Skill10096 : ActiveSkillCtrl
{
	private int _forcePercentToTarget;

	private int _forcePercentToAround;

	private int _splashRange;

	private SkillSearchUnitAroundPos _aroundPos;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercentToTarget = int.Parse(skill.skBase.SkillParameter[0]);
		_forcePercentToAround = int.Parse(skill.skBase.SkillParameter[1]);
		_splashRange = int.Parse(skill.skBase.SkillParameter[2]);
		if ((int)skill.skBase.Lv == 4)
		{
			_aroundPos = new SkillSearchUnitAroundPos(_splashRange, isManhattan: false);
		}
		else
		{
			_aroundPos = new SkillSearchUnitAroundPos(_splashRange, isManhattan: true);
		}
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, targets.get_Item(0), SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		if (!baseUnitCtrl.model.isBigUnit)
		{
			GridBombPerformData battleData = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
			battleData.TimelineEvent = "bombOnGrids";
			List<GridVector> list = _aroundPos.OnSearchGridPos(baseUnitCtrl.model.pos);
			list.Add(baseUnitCtrl.model.pos);
			battleData.CreateRandomBomb(_unit, list, string.Empty);
			data.AppendPerform(battleData);
		}
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercentToTarget);
		CheckTargetAddBuff(previewUnit, baseUnitCtrl);
		DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, SkillInfo.skBase.DamageCount, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack: true, hitPos);
		List<int> list2 = _aroundPos.OnSearch(baseUnitCtrl.model.pos);
		if (list2.Count == 0)
		{
			RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
			return;
		}
		List<BaseUnitCtrl> list3 = new List<BaseUnitCtrl>();
		foreach (int item in list2)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(item);
			if (unitCtrl.model.IsEnemyForce(_unit.model) && unitCtrl.model.ArmyTypes.Contains(ArmyType.Land))
			{
				list3.Add(unitCtrl);
			}
		}
		if (list3.Count == 0)
		{
			RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
			return;
		}
		int num = Mathf.FloorToInt((float)_forcePercentToAround / (float)list3.Count);
		bool needTimelineEvent = true;
		for (int i = 0; i < list3.Count; i++)
		{
			BaseUnitCtrl target = list3.get_Item(i);
			previewUnit.RefreshAttribute(_unit);
			previewUnit.SetAttribute(AttributeType.ForcePercent, num);
			CheckTargetAddBuff(previewUnit, target);
			RawSplashAttackCommand.CreateAndExcute(data, _unit, target, needTimelineEvent, string.Empty);
			needTimelineEvent = false;
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private void CheckTargetAddBuff(PreviewUnit previewAttacker, BaseUnitCtrl target)
	{
		if (SkillInfo.Lv >= 3 && target.model.ArmySpecify == ArmySpecify.Light)
		{
			previewAttacker.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(0));
		}
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}
}
