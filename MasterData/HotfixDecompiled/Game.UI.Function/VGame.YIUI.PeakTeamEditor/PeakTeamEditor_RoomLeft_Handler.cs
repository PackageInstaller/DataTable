namespace VGame.YIUI.PeakTeamEditor
{
	[Event(SceneType.Client)]
	public class PeakTeamEditor_RoomLeft_Handler : AEvent<PVPRoomLeftEvent>
	{
		protected override void Run(Scene scene, PVPRoomLeftEvent args)
		{
			int num = 1;
			YIUI_PeakTeamEditorComponent yIUI_PeakTeamEditorComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((YIUI_PeakTeamEditorComponent)(yIUI_PeakTeamEditorComponent)).ClearSelectedTeam();
					goto case 0;
				case 0:
					num = 2;
					continue;
				case 2:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<PeakTeamEditorPanel>((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).Coroutine();
					return;
				}
				YIUI_PeakTeamEditorComponent yIUI_PeakTeamEditorComponent2 = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PeakTeamEditorComponent>();
				if (yIUI_PeakTeamEditorComponent2 == null)
				{
					yIUI_PeakTeamEditorComponent = yIUI_PeakTeamEditorComponent2;
					num = 0;
				}
				else
				{
					yIUI_PeakTeamEditorComponent = yIUI_PeakTeamEditorComponent2;
					num = 3;
				}
			}
		}
	}
}
