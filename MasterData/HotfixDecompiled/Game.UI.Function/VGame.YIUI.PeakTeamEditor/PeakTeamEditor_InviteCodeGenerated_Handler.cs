namespace VGame.YIUI.PeakTeamEditor
{
	[Event(SceneType.Client)]
	public class PeakTeamEditor_InviteCodeGenerated_Handler : AEvent<PVPInviteCodeGeneratedEvent>
	{
		private const string CodeRefreshedTip = "邀请码已更新";

		protected override void Run(Scene scene, PVPInviteCodeGeneratedEvent args)
		{
			InviteCodeInterfacePanel inviteCodeInterfacePanel = default;
			PeakTeamEditorPanel peakTeamEditorPanel = default;
						goto __obf_state_445_default;
			__obf_state_445_5:
				if (((UIBase)(inviteCodeInterfacePanel)).ActiveSelf)
				{
					goto __obf_state_445_0;
				}
				goto IL_0070;
			__obf_state_445_4:
				if (args.ShowRefreshedTips)
				{
					goto __obf_state_445_3;
				}
				return;
			__obf_state_445_1:
				inviteCodeInterfacePanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<InviteCodeInterfacePanel>();
				if (inviteCodeInterfacePanel != null)
				{
					goto __obf_state_445_5;
				}
				goto IL_0070;
			__obf_state_445_7:
				if (((UIBase)(peakTeamEditorPanel)).ActiveSelf)
				{
					goto __obf_state_445_2;
				}
				goto IL_0068;
			__obf_state_445_0:
				((InviteCodeInterfacePanel)(inviteCodeInterfacePanel)).SetInviteCode((args.InviteCode));
				goto IL_0070;
			__obf_state_445_default:
				peakTeamEditorPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<PeakTeamEditorPanel>();
				if (peakTeamEditorPanel != null)
				{
					goto __obf_state_445_7;
				}
				goto IL_0068;
			__obf_state_445_3:
				{
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((ExprUtility.Xor((-497907618), (-241369973))));
					UIHelper.ShowTips((string)("邀请码已更新"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
			__obf_state_445_2:
				{
					((PeakTeamEditorPanel)(peakTeamEditorPanel)).RefreshInviteCode();
					goto IL_0068;
				}
			IL_0070:
				goto __obf_state_445_4;
			IL_0068:
				goto __obf_state_445_1;


		}
	}
}
