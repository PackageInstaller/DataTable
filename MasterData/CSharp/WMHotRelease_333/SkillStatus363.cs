using System.Collections.Generic;

public class SkillStatus363 : BaseSkillStatus
{
	private int _chargePower = 1;

	private int _probability = 50;

	private SkillFlag _flag;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_chargePower = int.Parse(_statusInfo.ParamArr[0]);
		_probability = int.Parse(_statusInfo.ParamArr[1]);
		InitEventListenerInfo(59, OnAfterDamage, this);
		InitEventListenerInfo(50, OnAfterPerformCheck, this);
		InitEventListenerInfo(15, OnUnitActEnd, this);
		_flag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 59);
		AddEventListener(performData, 50);
		AddEventListener(performData, 15);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 59);
		RemoveEventListener(performData, 50);
		RemoveEventListener(performData, 15);
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (onAfterDamageEventParam.attacker == null || onAfterDamageEventParam.attacker.model.dynamicId != Target.model.dynamicId || onAfterDamageEventParam.damageType != DamageType.SkillDamage || onAfterDamageEventParam.SkillId == -1)
		{
			return;
		}
		bool flag = false;
		List<SkillInfo> activeSkill = Target.model.ActiveSkill;
		for (int i = 0; i < activeSkill.Count; i++)
		{
			if (onAfterDamageEventParam.SkillId == activeSkill.get_Item(i).ID)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			PreviewUnit previewUnit = onAfterDamageEventParam.PerformData.PreviewUnits.get_Item(onAfterDamageEventParam.attacker.model.dynamicId);
			if (!DamageHelper.IsDodge(previewUnit) && !previewUnit.IsImmune)
			{
				_flag.RawSetFlag(onAfterDamageEventParam.PerformData, value: true);
			}
		}
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.Type == PerformProcessType.Skill && performCheckParam.ProcessAttacker.model.dynamicId == Target.model.dynamicId && _flag.GetFlag())
		{
			SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
			ChargePower(performCheckParam.PerformData);
			ResetCD(performCheckParam.PerformData, skillCheckParam.SkillInfo.ID);
		}
	}

	private void ChargePower(PerformData performData)
	{
		List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(Target.model.unitForce, exceptBlock: true);
		for (int i = 0; i < allAliveUnitByType.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = allAliveUnitByType.get_Item(i);
			if (baseUnitCtrl.model.ActiveSkill.Count == 2 && baseUnitCtrl.model.ActiveSkill.get_Item(1).skBase.CDType != SkillCDType.CD)
			{
				int iD = baseUnitCtrl.model.ActiveSkill.get_Item(1).ID;
				ChargePowerData battleData = BattleDataPool.Inst.GetBattleData<ChargePowerData>();
				battleData.Init(baseUnitCtrl, iD, _chargePower);
				battleData.PreExcute();
				performData.AppendPerform(battleData);
			}
		}
	}

	private void ResetCD(PerformData performData, int skillId)
	{
		ActiveSkillCtrl activeSkill = Target.skillCtrl.GetActiveSkill(skillId);
		if (activeSkill.SkillInfo.skBase.CDType == SkillCDType.CD)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(performData);
			if (probabilityTriggerData.GetIsTriggerByProbability(_probability))
			{
				ChangeActiveSkillCDData battleData = BattleDataPool.Inst.GetBattleData<ChangeActiveSkillCDData>();
				battleData.Init(Target, setSkillReady: true, isChangeMaxCD: false, 1, skillId);
				battleData.PreExcute();
				performData.AppendPerform(battleData);
			}
		}
	}

	private void OnUnitActEnd(int id, IParam param)
	{
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		if (battleUnitActEndEvtParam.dynamicId == Target.model.dynamicId)
		{
			_flag.RawSetFlag(battleUnitActEndEvtParam.PerformData, value: false);
		}
	}

	public override void Destroy()
	{
		base.Destroy();
	}
}
