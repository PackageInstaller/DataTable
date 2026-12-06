using System.Collections.Generic;

public class KeepTowerModeCtrl : BaseBattleModeCtrl
{
	private int _towerCount;

	private bool _towerDestroy;

	private List<UnitForcesData> _towerForcesDatas;

	public KeepTowerModeCtrl()
	{
		Init();
		_towerForcesDatas = UnitForcesManager.Inst.blockForcesDatas;
		BattleEventSystem.Inst.AddEventListener(48, OnBattleEndCheck, this);
		BattleEventSystem.Inst.AddEventListener(21, OnRoundEnd, this);
		BattleEventSystem.Inst.AddEventListener(4, OnUnitDead, this);
		_towerCount = UnitManager.Inst.GetAliveCountInCorps(_towerForcesDatas);
	}

	private void OnBattleEndCheck(int id, IParam param)
	{
		BattleEndCheckParam battleEndCheckParam = param as BattleEndCheckParam;
		if (_towerCount <= 0)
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
		if (_towerForcesDatas.Contains(unitCtrl.model.unitForcesData))
		{
			_towerCount--;
			_towerDestroy = true;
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
			BattleFinish(isCharacterWin: true, (!_towerDestroy) ? 3 : _towerCount);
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
