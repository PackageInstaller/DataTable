public class SkillStatus476 : BaseSkillStatus
{
	private float _probability;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_probability = float.Parse(_statusInfo.ParamArr[0]);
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
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId != Target.model.dynamicId || battleUnitActEndAddBuff.Type == PerformProcessType.SkillBack || battleUnitActEndAddBuff.Type == PerformProcessType.AttackBack)
		{
			return;
		}
		ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(battleUnitActEndAddBuff.PerformData);
		if (probabilityTriggerData.GetIsTriggerByProbability(_probability))
		{
			StatusData statusData = new StatusData(_statusInfo.AppendStatus.get_Item(0));
			if (battleUnitActEndAddBuff.PerformData.IsWarning)
			{
				statusData.Duration++;
			}
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, Target, Target, statusData);
		}
	}
}
