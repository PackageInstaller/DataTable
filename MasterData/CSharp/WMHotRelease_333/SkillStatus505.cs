using System.Collections.Generic;

public class SkillStatus505 : SkillStatus109
{
	private int _targetStatusId = 504;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_targetStatusId = int.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 85);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 85);
		RawAddBuffCommand.CreateAndExcute(performData, Target, Target, _statusInfo.AppendStatus.get_Item(1));
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.Attacker.model.dynamicId != Target.model.dynamicId || battleUnitActEndAddBuff.Type != PerformProcessType.Idle)
		{
			return;
		}
		List<BaseUnitCtrl> allAliveEnemy = UnitManager.Inst.GetAllAliveEnemy(Target.model.unitForce);
		foreach (BaseUnitCtrl item in allAliveEnemy)
		{
			if (!item.BuffContainer.CheckHadBuff(_targetStatusId))
			{
				RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, Target, item, _statusInfo.AppendStatus.get_Item(0));
			}
		}
	}
}
