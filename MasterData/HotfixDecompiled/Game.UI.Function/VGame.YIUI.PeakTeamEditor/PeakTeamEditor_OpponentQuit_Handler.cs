namespace VGame.YIUI.PeakTeamEditor
{
	[Event(SceneType.Client)]
	public class PeakTeamEditor_OpponentQuit_Handler : AEvent<PVPRoomOpponentQuitEvent>
	{
		private const string OpponentQuitTip = "对手已退出房间";

		protected override void Run(Scene scene, PVPRoomOpponentQuitEvent args)
		{
			PeakTeamEditorPanel peakTeamEditorPanel = default;
						goto __obf_state_446_default;
			__obf_state_446_2:
				((PeakTeamEditorPanel)(peakTeamEditorPanel)).RefreshAll();
				goto IL_0049;
			__obf_state_446_default:
				peakTeamEditorPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<PeakTeamEditorPanel>();
				if (peakTeamEditorPanel != null)
				{
					goto __obf_state_446_2;
				}
				goto IL_0049;
			__obf_state_446_1:
				{
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((ExprUtility.Xor((-18873609), (-341781533))));
					UIHelper.ShowTips((string)("对手已退出房间"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
			IL_0049:
				goto __obf_state_446_1;


		}
	}
}
