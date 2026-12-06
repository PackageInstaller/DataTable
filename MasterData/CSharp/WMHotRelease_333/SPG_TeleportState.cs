public class SPG_TeleportState : AITeleportState
{
	private SelfPropelledArtilleryAI _currentAI;

	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		BeginProcess();
		_currentAI = _ai as SelfPropelledArtilleryAI;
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
				if (_unit.model.ActiveSkill.Count > 1)
				{
					SkillInfo skillInfo = (param as SelectSkillParam).skillInfo;
					if (skillInfo.skBase.SkillType != SkillType.Attack && skillInfo.skBase.ID == _unit.model.ActiveSkill.get_Item(1).ID)
					{
						base.OnStateEvent(eventType, param);
						return;
					}
				}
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
