using System.Collections.Generic;

public class AddUnitModeCtrl : BaseBattleModeCtrl
{
	private bool _isPlayerUnitEntry;

	public AddUnitModeCtrl()
	{
		Init();
		BattleEventSystem.Inst.AddEventListener(48, OnBattleEndCheck, this);
		BattleEventSystem.Inst.AddEventListener(21, OnRoundEnd, this);
		BattleEventSystem.Inst.AddEventListener(102, OnUnitsPreEntry, this);
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in UnitManager.Inst.DicUnits)
		{
			if (UnitForcesManager.Inst.IsPlayerCorps(dicUnit.Value.model.unitForcesData))
			{
				list.Add(dicUnit.Value);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i).Remove(needDestroy: true);
		}
		BattleEventTrigger.inst.AddTriggerData(MapCtrl.inst.mapData.eventTrigger);
		BattleEventTrigger.inst.AddEventListener(21, OnBattleEventTrigger, this);
	}

	protected override void InitBattleState()
	{
		StateList.Add(BattleStateType.StoryState);
		StateList.Add(BattleStateType.InitUnitEnterState);
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		BattleEventTrigger.inst.RemoveEventListener(21, OnBattleEventTrigger, this);
		BattleEventSystem.Inst.RemoveEventListener(48, OnBattleEndCheck, this);
		BattleEventSystem.Inst.RemoveEventListener(21, OnRoundEnd, this);
		BattleEventSystem.Inst.RemoveEventListener(102, OnUnitsPreEntry, this);
	}

	private void OnBattleEventTrigger(int id, IParam param, CallBackVoid cb)
	{
		SelectGridManager.inst.ShowFormationGrids(FormationCtrl.inst.formationGrids);
		BattleUI.inst.OnFormationInBattle(cb);
		_isPlayerUnitEntry = true;
	}

	private void OnBattleEndCheck(int id, IParam param)
	{
		BattleEndCheckParam data = param as BattleEndCheckParam;
		if (!BattleEndCheckByBattleEdit(data))
		{
		}
	}

	protected override void AfterGoalUIFinished()
	{
		RoundManager.inst.SetNextTurn();
		BattleUI.inst.OnClickStartBattle();
	}

	private void OnUnitsPreEntry(int eventId, IParam param)
	{
		UnitsPreEnterParam unitsPreEnterParam = param as UnitsPreEnterParam;
		List<BaseUnitCtrl> units = unitsPreEnterParam.units;
		for (int num = units.Count - 1; num >= 0; num--)
		{
			BaseUnitModel model = units.get_Item(num).model;
			if (!UnitForcesManager.Inst.IsPlayerFriend(model.unitForce))
			{
				break;
			}
			if (UnitForcesManager.Inst.IsPlayerCorps(model.unitForcesData))
			{
				units.RemoveAt(num);
			}
		}
	}
}
