namespace Slate.ActionClips
{
	[Name("UI/显示UI")]
	public class AT_ShowUI : ActorActionClip
	{
		public string panelName = "ScreenMaskPanel";

		protected override void OnEnter()
		{
						goto __obf_state_565_default;
			__obf_state_565_1:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					ET.Scene clientScene = YIUIComponent.ClientScene;
					Evt_ShowUIPanel evt_ShowUIPanel = new Evt_ShowUIPanel
					{
						PanelName = panelName
					};
					TraceRt.ViewEnter((345436528));
					((ET.EventSystem)(eventSystem)).Publish((ET.Scene)(clientScene), (evt_ShowUIPanel));
					TraceRt.ViewExit();
					return;
				}
			__obf_state_565_default:
				((Slate.ActionClip)(this)).OnEnter();
				if (ET.Singleton<ET.EventSystem>.Instance != null && YIUIComponent.ClientScene != null)
				{
					goto __obf_state_565_2;
				}
				return;
			__obf_state_565_2:
				if (!string.IsNullOrWhiteSpace(panelName))
				{
					goto __obf_state_565_1;
				}
				return;


		}
	}
}
