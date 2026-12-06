using System.Collections.Generic;

public class BattleChangeTurnState : BattleBaseState
{
	private UnitForcesData _lastfaction;

	private int _corpsIndex = -1;

	private bool _setNewNextTurn;

	public override void Begin(BattleStateEventParam param)
	{
		RunType = StateRunType.Running;
		_setNewNextTurn = false;
		if (CheckPerformBeforeChangeTurn())
		{
			return;
		}
		GameCamera.inst.ForceResetShot();
		SelectGridManager.inst.SetMaskRevertState(maskRevert: true);
		RoundManager.inst.SetNextTurn();
		_setNewNextTurn = true;
		MapLightCtrl.inst.LightOffForRole();
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in UnitManager.Inst.DicUnits)
		{
			if (dicUnit.Value.model.unitForcesData == _lastfaction)
			{
				dicUnit.Value.view.SetColor(UnitSpineColorType.Origin);
			}
		}
		_lastfaction = RoundManager.inst.CurCorpsTurn;
		if (RoundManager.inst.IsInLastTurn())
		{
			GameCtrl.inst.ClearAndAddStateToQueue(BattleStateType.RoundEndState, null);
			End();
		}
		else
		{
			BattleUI.inst.SelectUnitUIAnim.HideFinishSelfTurnBtn();
			BattleUI.inst.ShowTurnTipUIAnimation();
		}
		if (!RoundManager.inst.IsPlayerTurn)
		{
			BattleUI.inst.SelectUnitUIAnim.HideNoSelectUnitUI();
		}
	}

	private bool CheckPerformBeforeChangeTurn()
	{
		if (_corpsIndex != RoundManager.inst.CurCorpsTurn.corpsIndex)
		{
			return false;
		}
		_corpsIndex = RoundManager.inst.GetNextFaction().corpsIndex;
		BeforeChangeTurnParam beforeChangeTurnParam = new BeforeChangeTurnParam();
		PerformData performData = (beforeChangeTurnParam.PerformData = new PerformData());
		BattleEventSystem.Inst.DispatchEvent(73, beforeChangeTurnParam);
		if (performData.GetPerformList().Count > 0)
		{
			GameCtrl.inst.ClearStateQueue();
			GameCtrl.inst.AddStateToQueue(BattleStateType.PerformState, performData);
			GameCtrl.inst.AddStateToQueue(BattleStateType.EndCheckState, performData);
			GameCtrl.inst.AddStateToQueue(BattleStateType.ChangeTurnState, null);
			End();
			return true;
		}
		return false;
	}

	public override void End()
	{
		RunType = StateRunType.End;
		if (_setNewNextTurn && RoundManager.inst.CurCorpsTurn.unitCtrlType == UnitCtrlType.Player)
		{
			BattleEventSystem.Inst.DispatchEvent(-1, null);
		}
	}

	public override void OnStateEvent(BattleStateEventType eventType, BattleStateEventParam param)
	{
		if (eventType != BattleStateEventType.TurnUIAnimationEnd)
		{
			return;
		}
		if (UnitForcesManager.Inst.IsPlayerFriend(RoundManager.inst.CurCorpsTurn.forces))
		{
			GameCamera.inst.CancelForbidDrag();
		}
		else
		{
			GameCamera.inst.ForbidDrag();
		}
		CheckNeedShowStory(() =>
		{
			CheckAutoBattleChangeEvtParam eventParamData = BattleDataPool.Inst.GetEventParamData<CheckAutoBattleChangeEvtParam>();
			BattleEventSystem.Inst.DispatchEvent(136, eventParamData);
			BattleUI.inst.SelectUnitUIAnim.OnEnterNewTurn();
			BattleTurnEvtParam battleTurnEvtParam = new BattleTurnEvtParam();
			PerformData performData = new PerformData();
			battleTurnEvtParam.turn = RoundManager.inst.CurCorpsTurn.forces;
			battleTurnEvtParam.corpsIndex = RoundManager.inst.CurCorpsTurn.corpsIndex;
			battleTurnEvtParam.PerformData = performData;
			BattleEventSystem.Inst.DispatchEvent(10, battleTurnEvtParam);
			List<BaseUnitCtrl> allAliveUnitCtrls = UnitManager.Inst.GetAllAliveUnitCtrls(-1, exceptBlock: true);
			for (int i = 0; i < allAliveUnitCtrls.Count; i++)
			{
				if (RoundManager.inst.CurCorpsTurn == allAliveUnitCtrls.get_Item(i).model.unitForcesData)
				{
					allAliveUnitCtrls.get_Item(i).view.ShowNoActionSign();
				}
				else
				{
					allAliveUnitCtrls.get_Item(i).view.HideNoActionSign();
				}
			}
			if (performData.GetPerformList().Count > 0)
			{
				GameCtrl.inst.ClearStateQueue();
				GameCtrl.inst.AddStateToQueue(BattleStateType.PerformState, performData);
				GameCtrl.inst.AddStateToQueue(BattleStateType.EndCheckState, performData);
			}
			GameCtrl.inst.AddStateToQueue(BattleStateType.SelectUnitState, null);
			BattleTimeScale.inst.Play();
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
}
