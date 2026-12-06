using System.Collections.Generic;

public abstract class BaseBattleModeCtrl : ITrigger, IUndo
{
	private List<UnitForcesData> _unitForcesDatas;

	public RetreatCtrl retreatCtrl;

	protected CheckForceArmyAllDead _checkForceArmyAllDead;

	public List<BattleStateType> StateList = new List<BattleStateType>();

	protected void Init()
	{
		UndoCtrl.inst.Add(this);
		_checkForceArmyAllDead = new CheckForceArmyAllDead();
		retreatCtrl = new RetreatCtrl();
		retreatCtrl.SearchNPCTargetPoint();
		BattleEventSystem.Inst.AddEventListener(30, OnMapDisplayFinish, this);
		_unitForcesDatas = MapGridLayout.inst.gridData.unitForcesDatas;
		InitBattleState();
	}

	protected virtual void InitBattleState()
	{
		StateList.Add(BattleStateType.StoryState);
		StateList.Add(BattleStateType.InitUnitEnterState);
		if (!MapCtrl.inst.mapData.isLockUnits || BaseBattleScene.inst.FromVideo)
		{
			StateList.Add(BattleStateType.FormationState);
		}
	}

	protected void BattleFinish(bool isCharacterWin)
	{
		BattleCompleteEventParam battleCompleteEventParam = GameCtrl.inst.GetBattleCompleteEventParam(isCharacterWin);
		GameCtrl.inst.SetBattleFinish(battleCompleteEventParam);
	}

	protected bool BattleEndCheckByBattleEdit(BattleEndCheckParam data)
	{
		for (int i = 0; i < _unitForcesDatas.Count; i++)
		{
			UnitForcesData unitForcesData = _unitForcesDatas.get_Item(i);
			if ((unitForcesData.allDeadFail || unitForcesData.allDeadWin) && _checkForceArmyAllDead.CheckArmyAllDead(unitForcesData.corpsIndex))
			{
				data.IsEnd = true;
				data.IsVictory = !unitForcesData.allDeadFail;
				return true;
			}
		}
		return false;
	}

	protected void BattleFinish(float delay)
	{
		GameCtrl.inst.ClearStateQueue();
		GameCamera.inst.ForbidDrag();
		JudgeStarAndFinish(delay);
	}

	private void JudgeStarAndFinish(float delay)
	{
		int starCount = GetStarCount();
		BattleCompleteEventParam battleCompleteEventParam = GameCtrl.inst.GetBattleCompleteEventParam(starCount > 0, delay, starCount);
		GameCtrl.inst.SetBattleFinish(battleCompleteEventParam);
	}

	public virtual void OnDestroy()
	{
		if (retreatCtrl != null)
		{
			retreatCtrl.Destroy();
		}
		BattleEventSystem.Inst.RemoveEventListener(30, OnMapDisplayFinish, this);
	}

	public virtual void PreExcuteTrigger(int index, TriggerParam param)
	{
	}

	public virtual void RevertTrigger(int index, TriggerParam param)
	{
	}

	public virtual void ExcuteTrigger(int index, TriggerParam param)
	{
	}

	public virtual void OnBack(BattleResult result, string forwardCmd, string param = null)
	{
		if (forwardCmd == "0")
		{
			WMSceneManager.inst.ReturnScene(param);
		}
		else
		{
			WMSceneManager.inst.ReplaceScene(forwardCmd);
		}
	}

	protected virtual void OnRoundEnd(int id, IParam param)
	{
		if (RoundManager.inst.CurRound == RoundManager.inst.MaxRound)
		{
			BattleFinish(BaseBattleScene.inst.mapData.roundEndVictor);
		}
	}

	protected virtual void OnMapDisplayFinish(int id, IParam param)
	{
		if (BaseBattleScene.inst.FromVideo)
		{
			BattleGoalUICtrl.Show(MapCtrl.inst.mapData.desc, () =>
			{
				AfterGoalUIFinished();
			});
			return;
		}
		BaseBattleScene.inst.BattleStory.TriggerEvents(() =>
		{
			BattleGoalUICtrl.Show(MapCtrl.inst.mapData.desc, () =>
			{
				AfterGoalUIFinished();
			});
		});
	}

	protected virtual void AfterGoalUIFinished()
	{
		if (MapCtrl.inst.mapData.isLockUnits && !BaseBattleScene.inst.FromVideo)
		{
			BattleUI.inst.OnClickStartBattle();
		}
	}

	protected virtual int GetStarCount()
	{
		return 3;
	}

	public virtual void Undo(PerformData performData)
	{
	}

	public virtual void Record()
	{
	}
}
