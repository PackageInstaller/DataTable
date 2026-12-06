using UnityEngine;

public class SkillStatus275 : BaseSkillStatus
{
	private int _percent = 10;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_percent = int.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(91, OnActedEndTriggerBuff, this);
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
		if (!GridTarget.hasUnit || !GridTarget.curUnit.ArmyTypes.Contains(ArmyType.Land) || battleUnitActEndAddBuff.ProcessAttacker == null || battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId != GridTarget.curUnit.dynamicId || battleUnitActEndAddBuff.Type == PerformProcessType.AttackBack || battleUnitActEndAddBuff.Type == PerformProcessType.SkillBack)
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
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(GridTarget.curUnit.dynamicId);
		int damageValue = Mathf.FloorToInt((float)((int)unitCtrl.model.MaxHp * _percent) * 0.01f);
		RawPassiveDamageCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, null, unitCtrl, DamageType.None, damageValue);
	}
}
