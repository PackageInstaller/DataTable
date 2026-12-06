using System.Collections.Generic;

public class Skill45158 : PassiveSkillCtrl
{
	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(124, OnGetRealDamage, this);
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
		_unit.BuffContainer.AddPassiveTag(BuffTag.PreventControlTag);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 124);
		_skillEventListener.RawAddListener(performData, 85);
	}

	private void OnGetRealDamage(int id, IParam param)
	{
		AfterCalculateDamageParam afterCalculateDamageParam = param as AfterCalculateDamageParam;
		BaseUnitModel model = afterCalculateDamageParam.Target.model;
		if (model.dynamicId != _dynamicId && !_unit.model.IsEnemyForce(model) && model.BattleGroup == BattleGroup.Qishi)
		{
			afterCalculateDamageParam.PerformData.TryAddPreviewUnit(_unit);
			DamagePerformData battleData = BattleDataPool.Inst.GetBattleData<DamagePerformData>();
			battleData.DataType = PerformDataType.Damage;
			battleData.damageType = DamageType.DotDamage;
			afterCalculateDamageParam.PerformData.AppendPerform(battleData);
			battleData.Target = _unit;
			battleData.AttackerId = _dynamicId;
			battleData.SetDamage(afterCalculateDamageParam.PerformData, afterCalculateDamageParam.DamageValue, onlyHp: false, onlyArmor: false);
			battleData.damageShowType = DamageValueAnimType.DotNum;
			battleData.PreExcute();
			if ((int)_unit.model.Hp <= 0)
			{
				RawUnitDeadCommand.CreateAndExcute(afterCalculateDamageParam.PerformData, _unit, _dynamicId, DamageType.DotDamage, forceDead: false);
			}
			AfterCalculateDamageParam eventParamData = BattleDataPool.Inst.GetEventParamData<AfterCalculateDamageParam>();
			eventParamData.Attacker = _unit;
			eventParamData.AttackerUnitForces = _unit.model.unitForce;
			eventParamData.Target = _unit;
			eventParamData.DamageType = DamageType.DotDamage;
			eventParamData.PerformData = afterCalculateDamageParam.PerformData;
			eventParamData.DamageValue = afterCalculateDamageParam.DamageValue;
			BattleEventSystem.Inst.DispatchEvent(124, eventParamData);
			BattleDataPool.Inst.ClearEventParamData(eventParamData);
			OnAfterDamageEventParam eventParamData2 = BattleDataPool.Inst.GetEventParamData<OnAfterDamageEventParam>();
			eventParamData2.attacker = _unit;
			eventParamData2.target = _unit;
			eventParamData2.damageType = DamageType.DotDamage;
			eventParamData2.PerformData = afterCalculateDamageParam.PerformData;
			eventParamData2.hitPos = _unit.model.pos;
			BattleEventSystem.Inst.DispatchEvent(59, eventParamData2);
			BattleDataPool.Inst.ClearEventParamData(eventParamData2);
		}
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.Attacker.model.dynamicId != _dynamicId || battleUnitActEndAddBuff.Type == PerformProcessType.Attack)
		{
			return;
		}
		if (battleUnitActEndAddBuff.Type == PerformProcessType.Skill)
		{
			SkillCheckParam skillCheckParam = battleUnitActEndAddBuff.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillInfo.skBase.SkillType == SkillType.Attack)
			{
				return;
			}
		}
		if (battleUnitActEndAddBuff.Type == PerformProcessType.AttackBack || battleUnitActEndAddBuff.Type == PerformProcessType.SkillBack)
		{
			return;
		}
		List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(_unit.model, _skill.skBase, _unit.model.pos);
		foreach (BaseUnitCtrl item in skillTargets)
		{
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, item, _skill.skBase.BuffData.get_Item(0));
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, item, _skill.skBase.BuffData.get_Item(1));
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		_unit.BuffContainer.RemovePassiveTag(BuffTag.PreventControlTag);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		_unit.BuffContainer.AddPassiveTag(BuffTag.PreventControlTag);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 124);
		_skillEventListener.RawRemoveListener(performData, 85);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
