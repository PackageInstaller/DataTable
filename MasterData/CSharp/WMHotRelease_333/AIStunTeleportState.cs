public class AIStunTeleportState : AIBaseState
{
	private BaseUnitCtrl _currentShowInfoUnit;

	public override void InitState(BaseAI ai, BaseUnitCtrl unit, AIState state)
	{
		base.InitState(ai, unit, state);
	}

	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		BattleUI.inst.SelectUnitUIAnim.ShowSelectUnitUI(_unit);
	}

	public override void End()
	{
		RunType = StateRunType.End;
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
		case AIStateEventType.ClickSkillBtn:
		case AIStateEventType.ClickAppendSkillBtn:
		case AIStateEventType.ClickSpecialSkillBtn:
			break;
		case AIStateEventType.ClickIdleBtn:
			OnClickIdleBtn();
			break;
		case AIStateEventType.SelectUnit:
		{
			SelectUnitEventParam selectUnitEventParam = param as SelectUnitEventParam;
			OnSelectUnit(selectUnitEventParam.SelectUnit, selectUnitEventParam.ClickGrid);
			break;
		}
		case AIStateEventType.VirtualMoveEnd:
		case AIStateEventType.CancelReadyIssue:
		case AIStateEventType.CancelReadyAttack:
		case AIStateEventType.ConfirmIssue:
		case AIStateEventType.ConfirmAttack:
		case AIStateEventType.ConfirmRepair:
			break;
		}
	}

	private void OnClickIdleBtn()
	{
		AIEventParam.SetAIToActedAndOptinEnd(_unit);
	}

	private void OnClickNormalGrid()
	{
		BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
		GameCtrl.inst.SetBattleStateEvent(BattleStateEventType.CurrentUnitDeselect, null);
	}

	private void OnSelectUnit(BaseUnitCtrl temp, GridVector clickPos)
	{
		if (temp.model.dynamicId == _unit.model.dynamicId)
		{
			PlayVoice();
			return;
		}
		_unit.RevertPosAndFaceToOrigin();
		OneUnitEventParam oneUnitEventParam = new OneUnitEventParam();
		oneUnitEventParam.Unit = temp;
		OneUnitEventParam param = oneUnitEventParam;
		GameCtrl.inst.SetBattleStateEvent(BattleStateEventType.ChangeSelectUnit, param);
	}

	private void PlayVoice()
	{
		PlayVoiceUtil.PlayVoiceOnSelectUnitInBattle(_unit.model.cardId, _unit.model.skinId);
	}
}
