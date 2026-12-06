public class SkillStatus245 : BaseSkillStatus
{
	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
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
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.pos != GridTarget.gridPos || !IsEnemyAirUnit(battleUnitActEndAddBuff.ProcessAttacker.model))
		{
			return;
		}
		foreach (StatusData item in _statusInfo.AppendStatus)
		{
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, null, battleUnitActEndAddBuff.ProcessAttacker, item);
		}
	}

	private bool IsEnemyAirUnit(BaseUnitModel model)
	{
		return _attacker.model.IsEnemyForce(model) && model.ArmyTypes.Contains(ArmyType.Air);
	}
}
