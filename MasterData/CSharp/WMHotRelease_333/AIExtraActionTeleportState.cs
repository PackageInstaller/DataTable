using System.Collections.Generic;

public class AIExtraActionTeleportState : AITeleportState
{
	public override void InitState(BaseAI ai, BaseUnitCtrl unit, AIState state)
	{
		base.InitState(ai, unit, state);
	}

	public override void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		switch (eventType)
		{
		case AIStateEventType.ClickNormalGrid:
		case AIStateEventType.ClickBlank:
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
			_unit.view.PlaySkillReadyAction((param as SelectSkillParam).skillInfo);
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
			dictionary2.set_Item("SkillInfo", (object)(param as SelectSkillParam).skillInfo);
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
		default:
			base.OnStateEvent(eventType, param);
			break;
		}
	}

	protected override void OnSelectUnit(BaseUnitCtrl temp, GridVector clickPos)
	{
		if (temp.model.dynamicId == _unit.model.dynamicId)
		{
			PlayVoice();
		}
		else
		{
			if (!UnitForcesManager.Inst.IsEnemy(temp.model.unitForce, _unit.model.unitForce))
			{
				return;
			}
			if (temp.CanBeAttackedRightNow(clickPos))
			{
				if (_movePerformData != null)
				{
					_movePerformData.Cancel();
				}
				if (_movePerformData != null)
				{
					_movePerformData.Clear();
				}
				BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
				AIStateParam setAIStateParam = AIEventParam.GetSetAIStateParam(AIState.AIExtraActionReadyAttackState, temp);
				setAIStateParam.ReturnState = _currentState;
				setAIStateParam.clickPos = clickPos;
				_ai.SetNextState(setAIStateParam);
			}
			else if (temp.CanBeAttacked(clickPos))
			{
				if (_movePerformData != null)
				{
					_movePerformData.Cancel();
				}
				if (_movePerformData != null)
				{
					_movePerformData.Clear();
				}
				BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
				AIStateParam setAIStateParam2 = AIEventParam.GetSetAIStateParam(AIState.AIVirtualMoveState, temp, AIState.AIExtraActionReadyAttackState, temp);
				setAIStateParam2.ReturnState = _currentState;
				setAIStateParam2.isGridVector = false;
				setAIStateParam2.clickPos = clickPos;
				_ai.SetNextState(setAIStateParam2);
			}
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
			_unit.view.SkillTimelineEnd();
			AIStateParam setAIStateParam = AIEventParam.GetSetAIStateParam(AIState.AIVirtualMoveState, pos, _currentState);
			setAIStateParam.ReturnState = _currentState;
			setAIStateParam.isGridVector = true;
			setAIStateParam.clickPos = pos;
			_ai.SetNextState(setAIStateParam);
		}
	}
}
