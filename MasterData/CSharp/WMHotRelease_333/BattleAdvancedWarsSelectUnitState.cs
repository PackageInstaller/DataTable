using UnityEngine;

public class BattleAdvancedWarsSelectUnitState : BattleBaseState
{
	public override void Begin(BattleStateEventParam param)
	{
		RunType = StateRunType.Running;
		UnitSignCtrl.inst.ResetCanBeSkillSelectedUnitCopy();
		GameCamera.inst.StopFollow();
		TauntActionCheckPararm tauntActionCheckPararm = new TauntActionCheckPararm();
		BattleEventSystem.Inst.DispatchEvent(58, tauntActionCheckPararm);
		if (tauntActionCheckPararm.Attacker != null && tauntActionCheckPararm.Target != null)
		{
			AIStateParam setAIStateParam = AIEventParam.GetSetAIStateParam(AIState.AITauntSearchState, tauntActionCheckPararm.Target);
			tauntActionCheckPararm.Attacker.UnitAI.SetNextState(setAIStateParam);
			return;
		}
		ForceActionCheckParam forceActionCheckParam = new ForceActionCheckParam();
		BattleEventSystem.Inst.DispatchEvent(72, forceActionCheckParam);
		if (forceActionCheckParam.Attacker != null)
		{
			AIStateParam setAIStateParam2 = AIEventParam.GetSetAIStateParam(AIState.AIForceActionState, forceActionCheckParam);
			forceActionCheckParam.Attacker.UnitAI.SetNextState(setAIStateParam2);
		}
		else
		{
			UnitForcesData curCorpsTurn = RoundManager.inst.CurCorpsTurn;
			AutoSelectOneEnemyActiveUnit(curCorpsTurn.forces);
		}
	}

	public override void End()
	{
		RunType = StateRunType.End;
	}

	public override void OnStateEvent(BattleStateEventType eventType, BattleStateEventParam param)
	{
		if (eventType == BattleStateEventType.OptionEnd)
		{
			End();
		}
	}

	private void AutoSelectOneEnemyActiveUnit(UnitForces force)
	{
		if (GameCtrl.inst == null || GameCtrl.inst.isBattleFinished)
		{
			End();
			return;
		}
		CheckAutoBattleChangeEvtParam eventParamData = BattleDataPool.Inst.GetEventParamData<CheckAutoBattleChangeEvtParam>();
		BattleEventSystem.Inst.DispatchEvent(136, eventParamData);
		BattleTimeScale.inst.Play();
		WMTimer.Delay(0.1f, () =>
		{
			BaseUnitCtrl next = UnitManager.Inst.GetNextAliveActiveUnitInAdvancedWars(GameCamera.inst.GetCurFocusPos());
			BaseBattleScene.inst.SkillShow.ShowEnd();
			GameCamera.inst.RevertLookAtAndZoomIn(() =>
			{
				if (next != null)
				{
					next.OnReady();
					next.view.SetAISelectSign(isSelect: true);
					GridVector originCameraGridPos = GameCamera.inst.originCameraGridPos;
					originCameraGridPos = ((!UnitForcesManager.Inst.IsEnemy(UnitForcesManager.Inst.playerUnitForces, next.model.unitForce)) ? new GridVector(originCameraGridPos.x - 1, originCameraGridPos.y) : new GridVector(originCameraGridPos.x + 1, originCameraGridPos.y));
					Vector3 pos = MapGridLayout.inst.ToWorldPos(originCameraGridPos);
					GameCamera.inst.AdvancedWarsLookAtSmooth(pos, () =>
					{
						WMTimer.Delay(0.1f, () =>
						{
							GameCamera.inst.SetFollowGO(next.transform);
							next.UnitAI.SetNextState(AIEventParam.GetSetAIStateParam(AIState.AISearchState));
						}, useRealTime: false, BaseBattleScene.inst);
					});
				}
				else
				{
					BattleEventParam.BattleRoundParam.currentRound = RoundManager.inst.CurRound;
					BaseBattleScene.inst.BattleStory.TriggerRoundEndEvent(70, BattleEventParam.BattleRoundParam, () =>
					{
						GameCtrl.inst.ClearAndAddStateToQueue(BattleStateType.RoundEndState, null);
						End();
					});
				}
			});
		}, useRealTime: false, BaseBattleScene.inst);
	}
}
