using System.Collections.Generic;

public class Skill40148Buff : PassiveSkillCtrl
{
	private int _probability = 50;

	private int _addForcePercent = 25;

	private int _addBuffProbability = 15;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_probability = int.Parse(_skill.skBase.SkillParameter[0]);
		_addForcePercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener.AddEventInfo(103, OnCheckAddAttack, this);
		_addBuffProbability = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener.AddEventInfo(59, OnAfterDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 103);
		_skillEventListener.RawAddListener(performData, 59);
	}

	private void OnCheckAddAttack(int id, IParam param)
	{
		CheckAddAttackParam checkAddAttackParam = param as CheckAddAttackParam;
		if (checkAddAttackParam.Attacker.model.dynamicId != _unit.model.dynamicId || checkAddAttackParam.DamageType != DamageType.AttackDamage)
		{
			return;
		}
		if (_probability < 100)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(checkAddAttackParam.PerformData);
			if (!probabilityTriggerData.GetIsTriggerByProbability(_probability))
			{
				return;
			}
		}
		List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(_unit.model, _skill.skBase, _unit.model.pos);
		IReadOnlyList<BattlePerformData> performList = checkAddAttackParam.PerformData.GetPerformList();
		PlayTimeLineData playTimeLineData = null;
		for (int num = performList.Count - 1; num >= 0; num--)
		{
			if (performList.get_Item(num).DataType == PerformDataType.Timeline)
			{
				PlayTimeLineData playTimeLineData2 = performList.get_Item(num) as PlayTimeLineData;
				if (playTimeLineData2.Attacker.model.dynamicId == _unit.model.dynamicId)
				{
					playTimeLineData = playTimeLineData2;
					break;
				}
			}
		}
		if (playTimeLineData != null)
		{
			if (playTimeLineData.PhaseList.Count == 0)
			{
				playTimeLineData.AddPhase("Phase_1");
				playTimeLineData.AddPhase("Phase_add");
				playTimeLineData.AddPhase("Phase_end");
			}
			else
			{
				int num2 = playTimeLineData.IndexOfPhase("Phase_end");
				if (num2 >= 0)
				{
					playTimeLineData.InsertPhase(num2, "Phase_add");
				}
				else
				{
					playTimeLineData.AddPhase("Phase_add");
				}
			}
		}
		PreviewUnit previewUnit = checkAddAttackParam.PerformData.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _addForcePercent);
		if (skillTargets.Count == 1)
		{
			AddAttack(checkAddAttackParam.PerformData, previewUnit, checkAddAttackParam.Target, needCheckAddAttack: false);
			AddAttack(checkAddAttackParam.PerformData, previewUnit, checkAddAttackParam.Target, needCheckAddAttack: true);
			return;
		}
		if (skillTargets.Count == 2)
		{
			AddAttack(checkAddAttackParam.PerformData, previewUnit, skillTargets.get_Item(0), needCheckAddAttack: true);
			AddAttack(checkAddAttackParam.PerformData, previewUnit, skillTargets.get_Item(1), needCheckAddAttack: true);
			return;
		}
		if (skillTargets.Count == 3)
		{
			for (int i = 0; i < skillTargets.Count; i++)
			{
				BaseUnitCtrl baseUnitCtrl = skillTargets.get_Item(i);
				if (baseUnitCtrl.model.dynamicId != checkAddAttackParam.Target.model.dynamicId)
				{
					AddAttack(checkAddAttackParam.PerformData, previewUnit, baseUnitCtrl, needCheckAddAttack: true);
				}
			}
			return;
		}
		int count = skillTargets.Count;
		int num3 = 0;
		for (int j = 0; j < count; j++)
		{
			ProbabilityTriggerData probabilityTriggerData2 = ProbabilityTriggerData.CreateAndExcute(checkAddAttackParam.PerformData);
			int randomInt = probabilityTriggerData2.GetRandomInt(0, skillTargets.Count);
			BaseUnitCtrl baseUnitCtrl2 = skillTargets.get_Item(randomInt);
			if (baseUnitCtrl2.model.dynamicId == checkAddAttackParam.Target.model.dynamicId)
			{
				skillTargets.RemoveAt(randomInt);
				continue;
			}
			AddAttack(checkAddAttackParam.PerformData, previewUnit, baseUnitCtrl2, needCheckAddAttack: true);
			num3++;
			if (num3 == 2)
			{
				break;
			}
		}
	}

	private void AddAttack(PerformData data, PreviewUnit previewAttacker, BaseUnitCtrl target, bool needCheckAddAttack)
	{
		previewAttacker.RefreshAttribute(_unit);
		previewAttacker.SetAttribute(AttributeType.ForcePercent, _addForcePercent);
		DamageCheck.GetSkillDamageData(data, _unit, target, 1, isAoe: false, _skill.ID, "damage", needCheckAddAttack, GridVector.INVALID);
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (!(onAfterDamageEventParam.attacker == null) && onAfterDamageEventParam.attacker.model.dynamicId == _unit.model.dynamicId && (onAfterDamageEventParam.damageType == DamageType.AttackDamage || onAfterDamageEventParam.damageType == DamageType.SkillDamage || onAfterDamageEventParam.damageType == DamageType.AttackBackDamage || onAfterDamageEventParam.damageType == DamageType.AddDamage))
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(onAfterDamageEventParam.PerformData);
			if (probabilityTriggerData.GetIsTriggerByProbability(_addBuffProbability))
			{
				RawAddBuffCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, _unit, onAfterDamageEventParam.target, _skill.skBase.BuffData.get_Item(0));
			}
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 103);
		_skillEventListener.RawRemoveListener(performData, 59);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
