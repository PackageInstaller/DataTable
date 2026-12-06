using UnityEngine;

public class SkillStatus361 : BaseSkillStatus
{
	private int _percent = 20;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_percent = int.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(15, OnUnitActEnd, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 15);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 15);
	}

	private void OnUnitActEnd(int id, IParam param)
	{
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		if (battleUnitActEndEvtParam.dynamicId == Target.model.dynamicId)
		{
			int value = Mathf.FloorToInt((float)(((int)Target.model.MaxHp + (int)Target.model.MaxArmor) * _percent) * 0.01f);
			RawPassiveRepairCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, Target, Target, value, onlyArmor: false);
		}
	}
}
