namespace VGame.YIUI.BattleTeamEditor
{
	[Event(SceneType.Client)]
	public class BattleTeamEditStartedEvent : AEvent<Evt_BattleTeamEditStarted>
	{
		protected unsafe override void Run(Scene scene, Evt_BattleTeamEditStarted evt)
		{
			int num = 5;
			BattleStateComponent battleStateComponent = default;
			Scene scene3 = default;
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent2 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 8:
					if (!((BattleStateComponent)(battleStateComponent)).IsRecordMode)
					{
						num = 4;
						break;
					}
					return;
				case 7:
					obj2 = ((Entity)(scene3)).GetComponent<BattleStateComponent>();
					goto IL_0109;
				default:
				{
					Scene scene2 = ((Scene)(scene)).CurrentScene();
					if (scene2 == null)
					{
						scene3 = scene2;
						num = 2;
					}
					else
					{
						scene3 = scene2;
						num = 7;
					}
					break;
				}
				case 4:
				{
					SID sID = ((BattleStateComponent)(battleStateComponent)).MyTeamSid;
					if (((SID*)((nint)(&sID)))->RoleIndex == evt.PlayerId)
					{
						num = 1;
						break;
					}
					return;
				}
				case 6:
					((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent2)).OpenPanel();
					return;
				case 1:
				{
					YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_BattleTeamEditorComponent>();
					if (yIUI_BattleTeamEditorComponent == null)
					{
						yIUI_BattleTeamEditorComponent2 = yIUI_BattleTeamEditorComponent;
						num = 0;
					}
					else
					{
						yIUI_BattleTeamEditorComponent2 = yIUI_BattleTeamEditorComponent;
						num = 6;
					}
					break;
				}
				case 2:
					obj2 = null;
					goto IL_0109;
				case 0:
					return;
				case 3:
					{
						battleStateComponent = (BattleStateComponent)obj;
						if (battleStateComponent != null)
						{
							num = 8;
							break;
						}
						return;
					}
					IL_0109:
					obj = obj2;
					num = 3;
					break;
				}
			}
		}
	}
}
