public class AttackTowerModeCtrl : BaseBattleModeCtrl
{
	private UnitForces _towerForces;

	private SkillCounter _towerCount;

	public AttackTowerModeCtrl()
	{
		Init();
		BattleEventSystem.Inst.AddEventListener(48, OnBattleEndCheck, this);
		BattleEventSystem.Inst.AddEventListener(21, OnRoundEnd, this);
		BattleEventSystem.Inst.AddEventListener(4, OnUnitDead, this);
		_towerCount = SkillComponentManager.Inst.GetComponent<SkillCounter>();
	}

	private void OnBattleEndCheck(int id, IParam param)
	{
		BattleEndCheckParam battleEndCheckParam = param as BattleEndCheckParam;
		if (_towerCount.GetCounterTimes() <= 0)
		{
			battleEndCheckParam.IsEnd = true;
			battleEndCheckParam.IsVictory = true;
		}
		else if (!BattleEndCheckByBattleEdit(battleEndCheckParam))
		{
		}
	}

	private void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
		if (unitCtrl.model.unitForce == _towerForces)
		{
			_towerCount.RawChangeCount(battleUnitDeadEvtParam.PerformData, isSet: false, -1);
		}
	}

	protected override void OnRoundEnd(int id, IParam param)
	{
		if (RoundManager.inst.CurRound == RoundManager.inst.MaxRound)
		{
			BattleFinish(isCharacterWin: false);
		}
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		BattleEventSystem.Inst.RemoveEventListener(48, OnBattleEndCheck, this);
		BattleEventSystem.Inst.RemoveEventListener(21, OnRoundEnd, this);
	}
}
