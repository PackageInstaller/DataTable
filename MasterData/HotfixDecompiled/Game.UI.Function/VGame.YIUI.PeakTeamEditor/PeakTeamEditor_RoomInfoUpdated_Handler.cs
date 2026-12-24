namespace VGame.YIUI.PeakTeamEditor
{
	[Event(SceneType.Client)]
	public class PeakTeamEditor_RoomInfoUpdated_Handler : AEvent<PVPRoomInfoUpdatedEvent>
	{
		protected override void Run(Scene scene, PVPRoomInfoUpdatedEvent args)
		{
			int num = 0;
			PeakTeamEditorPanel peakTeamEditorPanel = default;
			while (true)
			{
				switch (num)
				{
				default:
					peakTeamEditorPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<PeakTeamEditorPanel>();
					if (peakTeamEditorPanel != null)
					{
						break;
					}
					return;
				case 1:
					((PeakTeamEditorPanel)(peakTeamEditorPanel)).RefreshAll();
					return;
				}
				num = 1;
			}
		}
	}
}
