public class Gun88mmExtraActionTeleportState : Gun88mmTeleportState
{
	public override void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		switch (eventType)
		{
		case AIStateEventType.ClickNormalGrid:
		case AIStateEventType.ClickBlank:
			break;
		case AIStateEventType.SelectUnit:
		{
			SelectUnitEventParam selectUnitEventParam = param as SelectUnitEventParam;
			OnSelectUnit(selectUnitEventParam.SelectUnit, selectUnitEventParam.ClickGrid);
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
			if (!UnitForcesManager.Inst.IsEnemy(temp.model.unitForce, _unit.model.unitForce) || !temp.CanBeAttackedRightNow(clickPos))
			{
				return;
			}
			if (_currentAI.GetSPGMode() == SelfPropelledArtilleryMode.Move)
			{
				AlertManager.ShowMini(WMClientLanguage.GetString("Key766"));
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
			BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
			AIStateParam setAIStateParam = AIEventParam.GetSetAIStateParam(AIState.AIExtraActionReadyAttackState, temp);
			setAIStateParam.ReturnState = _currentState;
			setAIStateParam.clickPos = clickPos;
			_ai.SetNextState(setAIStateParam);
		}
	}
}
