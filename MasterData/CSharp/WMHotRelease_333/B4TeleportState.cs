public class B4TeleportState : AITeleportState
{
	private B4AI _currentAI;

	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		BeginProcess();
		_currentAI = _ai as B4AI;
		BattleUI.inst.SelectUnitUIAnim.ShowSelectUnitUI(_unit);
		ISPGMode currentAI = _currentAI;
		if (currentAI.GetSPGMode() == SelfPropelledArtilleryMode.Move)
		{
			BattleUI.inst.SelectUnitUIAnim.ShowSelectUnitUI(_unit);
		}
		else
		{
			ShowSelectUIOrAutoSelectTarget();
		}
		_movePerformData = ReadyCharacterMoveComponent.PrepareMove(_unit, _unit.model.pos, setActed: false);
	}

	public override void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		if (eventType == AIStateEventType.ClickSkillBtn)
		{
			if (_currentAI.GetSPGMode() == SelfPropelledArtilleryMode.Move)
			{
				AlertManager.ShowMini(WMClientLanguage.GetString("Key766"));
			}
			else
			{
				base.OnStateEvent(eventType, param);
			}
		}
		else
		{
			base.OnStateEvent(eventType, param);
		}
	}

	protected override void BeginProcess()
	{
	}
}
