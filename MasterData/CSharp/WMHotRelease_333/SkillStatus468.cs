public class SkillStatus468 : BaseSkillStatus, ITrigger
{
	private int _needGetValue = 5;

	private int _addViewValue;

	private bool _isIsEnemyUnit;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_needGetValue = int.Parse(_statusInfo.ParamArr[0]);
		_addViewValue = _needGetValue - Target.model.GetDynamic(AttributeType.FieldOfView);
		_isIsEnemyUnit = UnitForcesManager.Inst.IsEnemy(UnitForcesManager.Inst.playerUnitForces, Target.model.unitForce);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		RawTriggerCommand.CreateAndExcute(performData, Target, TriggerFrom.Buff, StatusId, 0, null, finishOnTrigger: false);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RawTriggerCommand.CreateAndExcute(performData, Target, TriggerFrom.Buff, StatusId, 1, null, finishOnTrigger: false);
		if (_isIsEnemyUnit)
		{
			BattleFogOfWarLogic.inst?.SharedFieldOfView(shared: false, _needGetValue, Target);
		}
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			if (!_isIsEnemyUnit)
			{
				Target.model.FieldOfViewChange(_addViewValue);
			}
		}
		else if (!_isIsEnemyUnit)
		{
			Target.model.FieldOfViewChange(_addViewValue * -1);
		}
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			if (!_isIsEnemyUnit)
			{
				Target.model.FieldOfViewChange(_addViewValue * -1);
			}
		}
		else if (!_isIsEnemyUnit)
		{
			Target.model.FieldOfViewChange(_addViewValue);
		}
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
		if (_isIsEnemyUnit)
		{
			BattleFogOfWarLogic.inst?.SharedFieldOfView(shared: true, _needGetValue, Target);
		}
	}
}
