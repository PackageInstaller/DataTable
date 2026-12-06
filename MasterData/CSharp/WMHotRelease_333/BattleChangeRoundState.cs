using System.Collections.Generic;
using UnityEngine;

public class BattleChangeRoundState : BattleBaseState, IUndo
{
	private int _nextCheckBeforeChangeRound = 1;

	private List<int> _records = new List<int>();

	public BattleChangeRoundState()
	{
		UndoCtrl.inst.Add(this);
	}

	public override void Begin(BattleStateEventParam param)
	{
		RunType = StateRunType.Running;
		if (!CheckPerformBeforeChangeRound())
		{
			RoundManager.inst.SetNextRound();
			LogStackManager.LogRound(RoundManager.inst.CurRound, start: true);
			BattleUI.inst.ShowRoundTipUIAnimation();
			UnitManager.Inst.SetAllUnitsHpBarState(show: true);
		}
	}

	public override void End()
	{
		RunType = StateRunType.End;
	}

	public override void OnStateEvent(BattleStateEventType eventType, BattleStateEventParam param)
	{
		if (eventType != BattleStateEventType.RoundUIAnimationEnd)
		{
			return;
		}
		CheckNeedShowStory(() =>
		{
			PerformData performData = new PerformData();
			BattleRoundEvtParam param2 = new BattleRoundEvtParam
			{
				currentRound = RoundManager.inst.CurRound,
				PerformData = performData
			};
			BattleEventSystem.Inst.DispatchEvent(0, param2);
			if (performData.GetPerformList().Count > 0)
			{
				GameCtrl.inst.AddStateToQueue(BattleStateType.PerformState, performData);
				GameCtrl.inst.AddStateToQueue(BattleStateType.EndCheckState, performData);
			}
			if (MapCtrl.inst.mapData.battleMode == BattleMode.AdvancedWars)
			{
				GameCtrl.inst.AddStateToQueue(BattleStateType.AdvancedWarsSelectUnitState, null);
			}
			else
			{
				GameCtrl.inst.AddStateToQueue(BattleStateType.ChangeTurnState, null);
			}
			End();
		});
	}

	private void CheckNeedShowStory(CallBackVoid finishCallBack)
	{
		BaseBattleScene.inst.BattleStory.TriggerRoundEvent(0, BattleEventParam.BattleRoundParam, () =>
		{
			finishCallBack?.Invoke();
		});
	}

	private bool CheckPerformBeforeChangeRound()
	{
		if (RoundManager.inst.CurRound == 0)
		{
			return false;
		}
		if (_nextCheckBeforeChangeRound != RoundManager.inst.CurRound)
		{
			return false;
		}
		_nextCheckBeforeChangeRound = RoundManager.inst.CurRound + 1;
		BeforeChangeRoundParam beforeChangeRoundParam = new BeforeChangeRoundParam();
		PerformData performData = new PerformData();
		beforeChangeRoundParam.CurrentRound = RoundManager.inst.CurRound;
		beforeChangeRoundParam.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(88, beforeChangeRoundParam);
		if (performData.GetPerformList().Count > 0)
		{
			GameCtrl.inst.ClearStateQueue();
			GameCtrl.inst.AddStateToQueue(BattleStateType.PerformState, performData);
			GameCtrl.inst.AddStateToQueue(BattleStateType.EndCheckState, performData);
			GameCtrl.inst.AddStateToQueue(BattleStateType.ChangeRoundState, null);
			End();
			return true;
		}
		return false;
	}

	public void Record()
	{
		_records.Record(_nextCheckBeforeChangeRound);
	}

	public void Undo(PerformData performData)
	{
		int num = _records.Undo();
		if (num == -1)
		{
			this.RemoveUndo();
		}
		else
		{
			_nextCheckBeforeChangeRound = num;
		}
	}

	private void logss()
	{
		string text = string.Empty;
		for (int i = 0; i < _records.Count; i++)
		{
			text = text + " " + _records.get_Item(i);
		}
		Debug.LogError("records " + text);
	}
}
