namespace VGame.YIUI.PeakTeamEditor
{
	[Event(SceneType.Client)]
	public class PVPShowLadderEntryPanel_Handler : AEvent<PVPShowLadderEntryPanelEvent>
	{
		protected override void Run(Scene scene, PVPShowLadderEntryPanelEvent evt)
		{
			int num = 3;
			PeakTeamEditorPanel peakTeamEditorPanel = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((PeakTeamEditorPanel)(peakTeamEditorPanel)).RefreshAll();
					goto IL_0055;
				default:
					peakTeamEditorPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<PeakTeamEditorPanel>();
					num = ((peakTeamEditorPanel == null) ? 2 : 1);
					break;
				case 2:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PeakTeamEditorPanel, PeakType>((PeakType)(1), (EWindowOpenOption)(0)))).Coroutine();
					goto IL_0055;
				case 0:
					{
						DisplayUtility.PauseMainInterfaceCutscene();
						return;
					}
					IL_0055:
					num = 0;
					break;
				}
			}
		}
	}
}
