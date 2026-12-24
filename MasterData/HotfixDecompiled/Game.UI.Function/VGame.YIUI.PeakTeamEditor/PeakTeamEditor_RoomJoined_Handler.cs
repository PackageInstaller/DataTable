namespace VGame.YIUI.PeakTeamEditor
{
	[Event(SceneType.Client)]
	public class PeakTeamEditor_RoomJoined_Handler : AEvent<PVPRoomJoinedEvent>
	{
		protected override void Run(Scene scene, PVPRoomJoinedEvent args)
		{
			YIUI_PeakTeamEditorComponent yIUI_PeakTeamEditorComponent = default;
						goto __obf_state_444_default;
			__obf_state_444_0:
				yIUI_PeakTeamEditorComponent.SelectDefaultTeamOnPrepare = (byte)(1) != 0;
				goto IL_003d;
			__obf_state_444_default:
				yIUI_PeakTeamEditorComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PeakTeamEditorComponent>();
				if (yIUI_PeakTeamEditorComponent != null)
				{
					goto __obf_state_444_0;
				}
				goto IL_003d;
			__obf_state_444_2:
				{
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<PVPJoinRoomPanel>((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0)))).Coroutine();
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					PVPShowPeakTeamEditorPanelEvent pVPShowPeakTeamEditorPanelEvent = new PVPShowPeakTeamEditorPanelEvent
					{
						Mode = 0
					};
					TraceRt.ViewEnter((297905938));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (pVPShowPeakTeamEditorPanelEvent));
					TraceRt.ViewExit();
					return;
				}
			IL_003d:
				goto __obf_state_444_2;


		}
	}
}
