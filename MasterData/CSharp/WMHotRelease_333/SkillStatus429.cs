public class SkillStatus429 : BaseSkillStatus
{
	private int _targetSkillId = 20094;

	private int _changeCDRound = -1;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_targetSkillId = int.Parse(_statusInfo.ParamArr[0]);
		_changeCDRound = int.Parse(_statusInfo.ParamArr[1]);
		InitEventListenerInfo(40, OnDodgeEnd, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 40);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 40);
	}

	public void OnDodgeEnd(int id, IParam param)
	{
		TwoIntNumberEvtParam twoIntNumberEvtParam = param as TwoIntNumberEvtParam;
		if (twoIntNumberEvtParam.param1 == Target.model.dynamicId)
		{
			ChangeActiveSkillCDData.RawChangeActiveSkillCD(twoIntNumberEvtParam.PerformData, Target, _targetSkillId, _changeCDRound);
		}
	}
}
