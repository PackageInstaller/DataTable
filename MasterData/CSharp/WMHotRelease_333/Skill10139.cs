using UnityEngine;

public class Skill10139 : AssaultSkillCtrl
{
	private int _forcePercent = 100;

	private int _probability = 50;

	private int _backPercent = 50;

	private int _totalDamage;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_probability = int.Parse(skill.skBase.SkillParameter[1]);
		_backPercent = int.Parse(skill.skBase.SkillParameter[2]);
		BattleEventSystem.Inst.AddEventListener(124, OnGetRealDamge, this);
		BattleEventSystem.Inst.AddEventListener(59, OnAfterDamage, this);
	}

	protected override void GetAssaultPerform(PerformData data)
	{
		GetPhases(data, _targets, null);
		string skillPerform = SkillInfo.skBase.skillPerform;
		DamageType damageType = DamageType.SkillDamage;
		BaseUnitCtrl target = ((_targets == null || _targets.Count <= 0) ? null : _targets.get_Item(0));
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, skillPerform, damageType);
		_phaseList.Clear();
		PerformMoveData battleData = BattleDataPool.Inst.GetBattleData<PerformMoveData>();
		battleData.DataType = PerformDataType.None;
		battleData.TimelineEvent = "setMove";
		battleData.BeMovedUnit = _unit;
		GridVector pos = _unit.model.pos;
		GridVector moveToPos = _moveToPos;
		battleData.SetMovePos(pos, moveToPos);
		_unit.model.UpdatePosition(moveToPos);
		data.AppendPerform(battleData);
		if (_targets.Count == 0)
		{
			return;
		}
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		for (int i = 0; i < 4; i++)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
			previewUnit.RefreshAttribute(_unit);
			previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
			if (probabilityTriggerData.GetIsTriggerByProbability(_probability))
			{
				previewUnit.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(0));
			}
			DamageCheck.GetSkillDamageData(data, _unit, target, 1, isAoe: false, SkillInfo.ID, "damage", i == 3, GridVector.INVALID);
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private void OnGetRealDamge(int id, IParam param)
	{
		AfterCalculateDamageParam afterCalculateDamageParam = param as AfterCalculateDamageParam;
		if (!(afterCalculateDamageParam.Attacker == null) && afterCalculateDamageParam.Attacker.model.dynamicId == _unit.model.dynamicId && afterCalculateDamageParam.SkillId == SkillInfo.ID)
		{
			_totalDamage += afterCalculateDamageParam.DamageValue;
		}
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (onAfterDamageEventParam.attacker.model.dynamicId != _unit.model.dynamicId || onAfterDamageEventParam.SkillId != SkillInfo.ID)
		{
			return;
		}
		if (_totalDamage > 0)
		{
			int num = Mathf.FloorToInt((float)(_totalDamage * _backPercent) * 0.01f);
			if (num == 0)
			{
				return;
			}
			RawPassiveDamageCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, _unit, _unit, DamageType.None, num);
		}
		_totalDamage = 0;
	}

	public override void Clear()
	{
		base.Clear();
		BattleEventSystem.Inst.RemoveEventListener(124, OnGetRealDamge, this);
		BattleEventSystem.Inst.RemoveEventListener(59, OnAfterDamage, this);
	}
}
