using System.Collections.Generic;

public class AITeleportState : AIBaseState
{
	protected PerformData _movePerformData;

	protected BaseUnitCtrl _nearestTargetInRange;

	public override void InitState(BaseAI ai, BaseUnitCtrl unit, AIState state)
	{
		base.InitState(ai, unit, state);
	}

	protected virtual void BeginProcess()
	{
	}

	protected void ShowSelectUIOrAutoSelectTarget()
	{
		BattleUI.inst.SelectUnitUIAnim.ShowSelectUnitUI(_unit);
	}

	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		_ai.FindVirtualTargets();
		BeginProcess();
		ShowSelectUIOrAutoSelectTarget();
		_movePerformData = ReadyCharacterMoveComponent.PrepareMove(_unit, _unit.model.pos, setActed: false);
	}

	public override void End()
	{
		_movePerformData = null;
		RunType = StateRunType.End;
	}

	protected void PlayVoice()
	{
		PlayVoiceUtil.PlayVoiceOnSelectUnitInBattle(_unit.model.cardId, _unit.model.skinId);
	}

	public override void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		switch (eventType)
		{
		case AIStateEventType.ClickNormalGrid:
		case AIStateEventType.ClickBlank:
			OnClickNormalGrid();
			break;
		case AIStateEventType.SelectOptionGrid:
			OnClickOptionGrid((param as SelectOptionGridEventParam).SelectGrid);
			break;
		case AIStateEventType.SelectUnit:
		{
			SelectUnitEventParam selectUnitEventParam = param as SelectUnitEventParam;
			OnSelectUnit(selectUnitEventParam.SelectUnit, selectUnitEventParam.ClickGrid);
			break;
		}
		case AIStateEventType.ClickIdleBtn:
			OnClickIdleBtn();
			break;
		case AIStateEventType.ClickSkillBtn:
		{
			if (_movePerformData != null)
			{
				_movePerformData.Cancel();
			}
			if (_movePerformData != null)
			{
				_movePerformData.Clear();
			}
			SkillInfo skillInfo = (param as SelectSkillParam).skillInfo;
			_unit.view.PlaySkillReadyAction(skillInfo);
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
			dictionary2.set_Item("SkillInfo", (object)skillInfo);
			dictionary2.set_Item("IsActive", (object)true);
			AIStateParam setAIStateParam2 = AIEventParam.GetSetAIStateParam(AIState.AIReadyIssueState, dictionary2);
			setAIStateParam2.ReturnState = _currentState;
			_ai.SetNextState(setAIStateParam2);
			break;
		}
		case AIStateEventType.ClickAppendSkillBtn:
		{
			if (_movePerformData != null)
			{
				_movePerformData.Cancel();
			}
			if (_movePerformData != null)
			{
				_movePerformData.Clear();
			}
			_unit.view.PlaySkillReadyAction(_unit.model.CommandSkill);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("SkillInfo", (object)_unit.model.CommandSkill);
			dictionary.set_Item("IsActive", (object)false);
			AIStateParam setAIStateParam = AIEventParam.GetSetAIStateParam(AIState.AIReadyIssueState, dictionary);
			setAIStateParam.ReturnState = _currentState;
			_ai.SetNextState(setAIStateParam);
			break;
		}
		case AIStateEventType.VirtualMoveEnd:
		case AIStateEventType.ClickSpecialSkillBtn:
		case AIStateEventType.CancelReadyIssue:
		case AIStateEventType.CancelReadyAttack:
		case AIStateEventType.ConfirmIssue:
		case AIStateEventType.ConfirmAttack:
		case AIStateEventType.ConfirmRepair:
			break;
		}
	}

	private void OnClickNormalGrid()
	{
		if (_movePerformData != null)
		{
			_movePerformData.Cancel();
		}
		if (_movePerformData != null)
		{
			_movePerformData.Clear();
		}
		_unit.RevertPosAndFaceToOrigin();
		BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
		GameCtrl.inst.SetBattleStateEvent(BattleStateEventType.CurrentUnitDeselect, null);
	}

	protected virtual void OnSelectUnit(BaseUnitCtrl temp, GridVector clickPos)
	{
		if (temp.model.dynamicId == _unit.model.dynamicId)
		{
			PlayVoice();
			return;
		}
		if (_movePerformData != null)
		{
			_movePerformData.Cancel();
		}
		if (_movePerformData != null)
		{
			_movePerformData.Clear();
		}
		if (UnitForcesManager.Inst.IsFriend(temp.model.unitForce, _unit.model.unitForce))
		{
			_unit.RevertPosAndFaceToOrigin();
			OneUnitEventParam oneUnitEventParam = new OneUnitEventParam();
			oneUnitEventParam.Unit = temp;
			OneUnitEventParam param = oneUnitEventParam;
			GameCtrl.inst.SetBattleStateEvent(BattleStateEventType.ChangeSelectUnit, param);
			return;
		}
		BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
		if (temp.CanBeAttackedRightNow(clickPos))
		{
			AIStateParam setAIStateParam = AIEventParam.GetSetAIStateParam(AIState.AIReadyAttackState, temp);
			setAIStateParam.ReturnState = _currentState;
			setAIStateParam.clickPos = clickPos;
			_ai.SetNextState(setAIStateParam);
		}
		else if (temp.CanBeAttacked(clickPos))
		{
			AIStateParam setAIStateParam2 = AIEventParam.GetSetAIStateParam(AIState.AIVirtualMoveState, temp, AIState.AIReadyAttackState, temp);
			setAIStateParam2.ReturnState = _currentState;
			setAIStateParam2.isGridVector = false;
			setAIStateParam2.clickPos = clickPos;
			_ai.SetNextState(setAIStateParam2);
		}
		else
		{
			_unit.RevertPosAndFaceToOrigin();
			OneUnitEventParam oneUnitEventParam = new OneUnitEventParam();
			oneUnitEventParam.Unit = temp;
			OneUnitEventParam param2 = oneUnitEventParam;
			GameCtrl.inst.SetBattleStateEvent(BattleStateEventType.ChangeSelectUnit, param2);
		}
	}

	private void OnClickOptionGrid(BaseSelectGrid selectGridCtrl)
	{
		if (selectGridCtrl.gridType == MapGridType.Walkable || selectGridCtrl.gridType == MapGridType.VirtualMoveOrigin)
		{
			if (_movePerformData != null)
			{
				_movePerformData.Cancel();
			}
			if (_movePerformData != null)
			{
				_movePerformData.Clear();
			}
			GridVector pos = selectGridCtrl.pos;
			AIStateParam setAIStateParam = AIEventParam.GetSetAIStateParam(AIState.AIVirtualMoveState, pos);
			setAIStateParam.isGridVector = true;
			setAIStateParam.ReturnState = _currentState;
			_ai.SetNextState(setAIStateParam);
		}
	}

	private void OnClickIdleBtn()
	{
		BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
		if (_movePerformData != null)
		{
			_movePerformData.Cancel();
		}
		if (_movePerformData != null)
		{
			_movePerformData.Clear();
		}
		_movePerformData = ReadyCharacterMoveComponent.PrepareMove(_unit, _unit.model.pos, setActed: true);
		bool flag = _unit.model.pos != _unit.model.OriginPos;
		_unit.SetPosTeleportEnd();
		if ((_movePerformData == null || _movePerformData.GetPerformList().Count == 0) && !flag)
		{
			AIEventParam.SetIdlePerformProcessParam(_unit);
		}
		else
		{
			AIEventParam.SetPerformProcessParam(_unit, _movePerformData, PerformProcessType.Move);
		}
	}
}
