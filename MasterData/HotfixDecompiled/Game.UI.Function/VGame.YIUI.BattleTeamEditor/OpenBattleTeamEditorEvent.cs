namespace VGame.YIUI.BattleTeamEditor
{
	[Event(SceneType.Client)]
	public class OpenBattleTeamEditorEvent : AEvent<Evt_OpenBattleTeamEditor>
	{
		protected override void Run(Scene scene, Evt_OpenBattleTeamEditor evt)
		{
			YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
						goto __obf_state_983_default;
			__obf_state_983_1:
				((ETTask)(RedDotHelper.ClearRedDot((List<ERedDot>)(new List<ERedDot> { (ERedDot)ExprUtility.Multiply((-1705688535), (-2088206810)) })))).Coroutine();
				return;
			__obf_state_983_default:
				yIUI_BattleTeamEditorComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_BattleTeamEditorComponent>();
				if (evt.bInStory)
				{
					if (yIUI_BattleTeamEditorComponent != null)
					{
						goto __obf_state_983_2;
					}
					goto IL_00a9;
				}
				if (yIUI_BattleTeamEditorComponent != null)
				{
					goto __obf_state_983_0;
				}
				return;
			__obf_state_983_2:
				((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).OpenCultivationTeamEditorPanel();
				goto IL_00a9;
			__obf_state_983_0:
				{
					((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).OpenPanel();
					return;
				}
			IL_00a9:
				goto __obf_state_983_1;


		}
	}
}
