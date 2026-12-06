public class SkillStatus458 : BaseSkillStatus
{
	private UnitForces _attackerForce;

	private int _cardId = 10107;

	private int _elite;

	private int _level = 1;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_attackerForce = attacker.model.unitForce;
		_cardId = int.Parse(statusData.ParamFromSkill[0]);
		_elite = attacker.model.Info.Elite;
		_level = attacker.model.Info.level;
		InitEventListenerInfo(10, OnBattleTurnBegin, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 10);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 10);
	}

	public void OnBattleTurnBegin(int id, IParam param)
	{
		BattleTurnEvtParam battleTurnEvtParam = param as BattleTurnEvtParam;
		if (battleTurnEvtParam.turn == _attackerForce)
		{
			if (!GridTarget.hasUnit)
			{
				RawSummonCommand.CreateAndExcute(battleTurnEvtParam.PerformData, null, GridTarget.gridPos, -1, _cardId, isMonster: true, _elite, _level);
			}
			RawRemoveBuffCommand.CreateAndExcute(battleTurnEvtParam.PerformData, null, GridTarget, StatusId);
		}
	}
}
