using UnityEngine;

public class SkillStatus20 : BaseSkillStatus
{
	private UnitForces _casterUnitForces;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(91, OnActedEndTriggerBuff, this);
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(CasterId);
		if (unitCtrl != null)
		{
			_casterUnitForces = unitCtrl.model.unitForce;
		}
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 91);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 91);
	}

	private void OnActedEndTriggerBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker == null || battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId != Target.model.dynamicId || battleUnitActEndAddBuff.Type == PerformProcessType.AttackBack || battleUnitActEndAddBuff.Type == PerformProcessType.SkillBack)
		{
			return;
		}
		if (battleUnitActEndAddBuff.Type == PerformProcessType.Skill)
		{
			SkillCheckParam skillCheckParam = battleUnitActEndAddBuff.CheckParm as SkillCheckParam;
			if (!skillCheckParam.SkillInfo.skBase.isReckonInAction)
			{
				return;
			}
		}
		ShowUnitTriggerBuffEffect();
		AddDamage(battleUnitActEndAddBuff.PerformData);
	}

	private void AddDamage(PerformData performData)
	{
		int dynamicId = Target.model.dynamicId;
		if (performData.PreviewUnits.ContainsKey(Target.model.dynamicId))
		{
			if (performData.PreviewUnits.get_Item(dynamicId).ArmorAndHp <= 0)
			{
				return;
			}
		}
		else
		{
			performData.TryAddPreviewUnit(Target);
		}
		performData.TryAddPreviewUnit(Target);
		DamagePerformData battleData = BattleDataPool.Inst.GetBattleData<DamagePerformData>();
		battleData.DataType = PerformDataType.Damage;
		battleData.damageType = DamageType.DotDamage;
		performData.AppendPerform(battleData);
		int num = Mathf.FloorToInt((float)(int)Target.model.MaxHp * float.Parse(_statusInfo.ParamArr[1]) * (float)_layer);
		battleData.Target = Target;
		battleData.AttackerId = CasterId;
		battleData.SetDamage(performData, num, onlyHp: false, onlyArmor: false);
		battleData.damageShowType = DamageValueAnimType.DotNum;
		battleData.PreExcute();
		DamageHelper.DispatchBattleEventOfFixedDamage(performData, null, _casterUnitForces, Target, num, Target.model.pos);
	}
}
