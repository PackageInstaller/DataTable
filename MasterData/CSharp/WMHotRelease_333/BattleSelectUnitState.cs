using System.Collections.Generic;
using UnityEngine;

public class BattleSelectUnitState : BattleBaseState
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
			return;
		}
		UnitForcesData curCorpsTurn = RoundManager.inst.CurCorpsTurn;
		if (!curCorpsTurn.CanOperate)
		{
			AutoSelectOneEnemyActiveUnit(curCorpsTurn.forces);
			return;
		}
		GameCtrl.inst.ClearAndAddStateToQueue(BattleStateType.PlayerOperateState, null);
		End();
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
		if (eventParamData.isTrigger)
		{
			GameCtrl.inst.ClearAndAddStateToQueue(BattleStateType.PlayerOperateState, null);
			End();
			return;
		}
		BattleTimeScale.inst.Play();
		WMTimer.Delay(0.1f, () =>
		{
			BaseUnitCtrl next;
			if (MapGridLayout.inst.gridData.useCertainEnemyOrder)
			{
				next = UnitManager.Inst.GetNextAliveActiveUnitWithOrder(RoundManager.inst.CurCorpsTurn);
			}
			else
			{
				next = UnitManager.Inst.GetNextAliveActiveUnit(RoundManager.inst.CurCorpsTurn, GameCamera.inst.GetCurFocusPos());
			}
			BaseBattleScene.inst.SkillShow.ShowEnd();
			GameCamera.inst.RevertLookAtAndZoomIn(() =>
			{
				if (next != null)
				{
					next.OnReady();
					next.view.SetAISelectSign(isSelect: true);
					Vector3 pos = MapGridLayout.inst.ToWorldPos(next.model.pos);
					GameCamera.inst.LookAtSmooth(pos, () =>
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
					BaseUnitCtrl nextAttackableDecoration = AutoSelectOneAttackableDecoration(force);
					if (nextAttackableDecoration == null)
					{
						BattleEventParam.BattleRoundParam.currentRound = RoundManager.inst.CurRound;
						BaseBattleScene.inst.BattleStory.TriggerRoundEndEvent(70, BattleEventParam.BattleRoundParam, () =>
						{
							GameCtrl.inst.ClearAndAddStateToQueue(BattleStateType.ChangeTurnState, null);
							End();
						});
					}
					else
					{
						GameCamera.inst.LookAtSmooth(nextAttackableDecoration.transform.position, () =>
						{
							WMTimer.Delay(0.1f, () =>
							{
								nextAttackableDecoration.UnitAI.SetNextState(AIEventParam.GetSetAIStateParam(AIState.AISearchState));
							}, useRealTime: false, BaseBattleScene.inst);
						});
					}
				}
			});
		}, useRealTime: false, BaseBattleScene.inst);
	}

	private BaseUnitCtrl AutoSelectOneAttackableDecoration(UnitForces force)
	{
		List<BaseUnitCtrl> activeAttackableDecorations = UnitManager.Inst.GetActiveAttackableDecorations(force);
		if (activeAttackableDecorations.Count == 0)
		{
			return null;
		}
		GridVector gridVector = activeAttackableDecorations.get_Item(0).model.pos;
		BaseUnitCtrl result = activeAttackableDecorations.get_Item(0);
		for (int i = 1; i < activeAttackableDecorations.Count; i++)
		{
			GridVector pos = activeAttackableDecorations.get_Item(i).model.pos;
			if (gridVector.x > pos.x)
			{
				gridVector = pos;
				result = activeAttackableDecorations.get_Item(i);
			}
			else if (gridVector.x == pos.x && gridVector.y > pos.y)
			{
				gridVector = pos;
				result = activeAttackableDecorations.get_Item(i);
			}
		}
		return result;
	}
}
