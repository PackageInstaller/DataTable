public class SkillStatus401 : BaseSkillStatus
{
	private int _round;

	private int _addMoveValue;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_round = int.Parse(_statusInfo.ParamArr[0]);
		_addMoveValue = int.Parse(_statusInfo.ParamArr[1]);
		InitEventListenerInfo(0, OnBattleRound, this);
		InitEventListenerInfo(21, OnRoundEnd, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 0);
		AddEventListener(performData, 21);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 0);
		RemoveEventListener(performData, 21);
	}

	private void OnBattleRound(int id, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		if (_round == battleRoundEvtParam.currentRound)
		{
			RawChangeAttributeCommand.CreateAndExcute(battleRoundEvtParam.PerformData, Target.model.dynamicId, Target, AttributeType.MoveValue, _addMoveValue);
		}
	}

	private void OnRoundEnd(int id, IParam param)
	{
		if (_round == RoundManager.inst.CurRound)
		{
			RoundEndParam roundEndParam = param as RoundEndParam;
			RawRevertAttributeCommand.CreateAndExcute(roundEndParam.PerformData, Target.model.dynamicId, Target, AttributeType.MoveValue, _addMoveValue);
		}
	}
}
