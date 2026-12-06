public class FrontDefenseV2ModeCtrl : BaseBattleModeCtrl
{
	private int _selfDeadCount;

	public FrontDefenseV2ModeCtrl()
	{
		Init();
		BattleEventSystem.Inst.AddEventListener(48, OnBattleEndCheck, this);
		BattleEventSystem.Inst.AddEventListener(21, OnRoundEnd, this);
		BattleEventSystem.Inst.AddEventListener(4, OnUnitDead, this);
	}

	private void OnBattleEndCheck(int id, IParam param)
	{
		BattleEndCheckParam battleEndCheckParam = param as BattleEndCheckParam;
		if (_checkForceArmyAllDead.CheckArmyAllDead(UnitForcesManager.Inst.playerUnitForces))
		{
			battleEndCheckParam.IsEnd = true;
			battleEndCheckParam.IsVictory = false;
		}
		else if (!BattleEndCheckByBattleEdit(battleEndCheckParam))
		{
		}
	}

	public override void ExcuteTrigger(int index, TriggerParam param)
	{
		int dynamicId = param.IntList.get_Item(0);
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(dynamicId);
		if (UnitForcesManager.Inst.IsPlayerFriend(unitCtrl.model.unitForce))
		{
			_selfDeadCount++;
		}
	}

	private void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
		battleData.IntList.Add(battleUnitDeadEvtParam.victimDynamicId);
		RawTriggerCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, null, TriggerFrom.BattleModel, 0, 0, battleData, finishOnTrigger: false);
	}

	protected override void OnRoundEnd(int id, IParam param)
	{
		if (RoundManager.inst.CurRound == RoundManager.inst.MaxRound)
		{
			int stars = 3;
			if (_selfDeadCount == 0)
			{
				stars = 3;
			}
			else if (_selfDeadCount == 1)
			{
				stars = 2;
			}
			else if (_selfDeadCount >= 2)
			{
				stars = 1;
			}
			BattleFinish(isCharacterWin: true, stars);
		}
	}

	private void BattleFinish(bool isCharacterWin, int stars)
	{
		BattleCompleteEventParam battleCompleteEventParam = GameCtrl.inst.GetBattleCompleteEventParam(isCharacterWin, 1f, stars);
		GameCtrl.inst.SetBattleFinish(battleCompleteEventParam);
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		BattleEventSystem.Inst.RemoveEventListener(48, OnBattleEndCheck, this);
		BattleEventSystem.Inst.RemoveEventListener(21, OnRoundEnd, this);
	}
}
