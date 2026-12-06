using UnityEngine;

public class SkillStatus194 : BaseSkillStatus
{
	private float _repairPercent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_repairPercent = float.Parse(_statusInfo.ParamArr[0]);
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
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == Target.model.dynamicId && battleUnitActEndAddBuff.Type != PerformProcessType.SkillBack && battleUnitActEndAddBuff.Type != PerformProcessType.AttackBack)
		{
			WMInt wMInt = Target.model.MaxArmor;
			if ((int)Target.model.MaxHp != (int)Target.model.Hp)
			{
				wMInt = Target.model.MaxHp;
			}
			ShowUnitTriggerBuffEffect();
			int value = Mathf.FloorToInt((float)(int)wMInt * _repairPercent * 0.01f);
			RawPassiveRepairCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, Target, Target, value, onlyArmor: false);
		}
	}
}
