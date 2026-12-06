using System.Collections.Generic;

public class Skill10105 : ActiveSkillCtrl
{
	private int _normalForcePercent;

	private int _normalProbability;

	private int _forcePercentToMediumUnit;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_normalForcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_normalProbability = int.Parse(skill.skBase.SkillParameter[1]);
		_forcePercentToMediumUnit = int.Parse(skill.skBase.SkillParameter[2]);
		BattleEventSystem.Inst.AddEventListener(49, OnBeforePerformCheck, this);
	}

	private void OnBeforePerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId == _unit.model.dynamicId && performCheckParam.Type == PerformProcessType.Skill)
		{
			SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
			if (SkillInfo.ID == skillCheckParam.SkillInfo.ID)
			{
				RawAddBuffCommand.CreateAndExcute(performCheckParam.PerformData, _unit, _unit, SkillInfo.skBase.BuffData.get_Item(1));
			}
		}
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, targets.get_Item(0), SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		int num = ((baseUnitCtrl.model.ArmySpecify == ArmySpecify.Medium) ? _forcePercentToMediumUnit : _normalForcePercent);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, num);
		DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, SkillInfo.skBase.DamageCount, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack: true, hitPos);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		if (baseUnitCtrl.model.ArmySpecify != ArmySpecify.Medium)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
			if (probabilityTriggerData.GetIsTriggerByProbability(_normalProbability))
			{
				AddBuffCommand(data, _unit, baseUnitCtrl, SkillInfo.skBase.BuffData.get_Item(0));
			}
		}
		else
		{
			AddBuffCommand(data, _unit, baseUnitCtrl, SkillInfo.skBase.BuffData.get_Item(0));
		}
		if ((int)SkillInfo.skBase.Lv >= 4)
		{
			List<BaseSkillStatus> canDisperseStatus = baseUnitCtrl.BuffContainer.GetCanDisperseStatus(isPositive: true);
			if (canDisperseStatus.Count > 0)
			{
				ProbabilityTriggerData probabilityTriggerData2 = ProbabilityTriggerData.CreateAndExcute(data);
				int randomInt = probabilityTriggerData2.GetRandomInt(0, canDisperseStatus.Count);
				BaseSkillStatus baseSkillStatus = canDisperseStatus.get_Item(randomInt);
				RawRemoveBuffCommand.CreateAndExcute(data, baseUnitCtrl, null, baseSkillStatus.StatusId);
			}
		}
	}

	public override void Clear()
	{
		base.Clear();
		BattleEventSystem.Inst.RemoveEventListener(49, OnBeforePerformCheck, this);
	}
}
