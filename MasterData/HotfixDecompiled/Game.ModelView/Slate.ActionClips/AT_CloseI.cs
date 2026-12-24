namespace Slate.ActionClips
{
	[Name("UI/关闭UI")]
	public class AT_CloseI : ActorActionClip
	{
		public string panelName = "ScreenMaskPanel";

		protected override void OnEnter()
		{
						goto __obf_state_564_default;
			__obf_state_564_1:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					ET.Scene clientScene = YIUIComponent.ClientScene;
					Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
					{
						PanelName = panelName
					};
					TraceRt.ViewEnter((78076075));
					((ET.EventSystem)(eventSystem)).Publish((ET.Scene)(clientScene), (evt_CloseUIPanel));
					TraceRt.ViewExit();
					return;
				}
			__obf_state_564_default:
				((Slate.ActionClip)(this)).OnEnter();
				if (ET.Singleton<ET.EventSystem>.Instance != null && YIUIComponent.ClientScene != null)
				{
					goto __obf_state_564_2;
				}
				return;
			__obf_state_564_2:
				if (!string.IsNullOrWhiteSpace(panelName))
				{
					goto __obf_state_564_1;
				}
				return;


		}
	}
}
