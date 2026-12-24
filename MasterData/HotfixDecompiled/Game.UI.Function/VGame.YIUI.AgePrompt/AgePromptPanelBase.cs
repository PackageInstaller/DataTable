namespace VGame.YIUI.AgePrompt
{
	public abstract class AgePromptPanelBase : BasePanel
	{
		public const string PkgName = "AgePrompt";

		public const string ResName = "AgePromptPanel";

		public const string ResLoadPath = "VGameUI/AgePrompt/Prefabs/AgePromptPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(1);

		protected override float CachePanelTime => -649406715;

		public TextMeshProUGUI u_ComText_InfoTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_TitleTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventClose { get; private set; }

		protected UIEventHandleP0 u_EventCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((AgePromptPanelBase)(this)).u_ComText_InfoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_InfoTextMeshProUGUI")));
			((AgePromptPanelBase)(this)).u_ComText_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_TitleTextMeshProUGUI")));
			((AgePromptPanelBase)(this)).u_EventClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose")));
			((AgePromptPanelBase)(this)).u_EventCloseHandle = (UIEventHandleP0)(((UIEventP0)(((AgePromptPanelBase)(this)).u_EventClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((AgePromptPanelBase)(this)).u_EventClose)).Remove((UIEventHandleP0)(((AgePromptPanelBase)(this)).u_EventCloseHandle));
		}

		protected virtual void OnEventCloseAction()
		{
		}
	}
}
