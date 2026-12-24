namespace VGame.YIUI.DialogueAuto
{
	public abstract class DialogueAutoPanelBase : BasePanel
	{
		public const string PkgName = "DialogueAuto";

		public const string ResName = "DialogueAutoPanel";

		public const string ResLoadPath = "VGameUI/DialogueAuto/Prefabs/DialogueAutoPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(1);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		protected override float CachePanelTime => -649406715;

		public TextMeshProUGUI u_ComMessageTextMeshProUGUI { get; private set; }

		public UIButton u_ComButtonUIButton { get; private set; }

		public UIEventP0 u_EventBtnSkip { get; private set; }

		protected UIEventHandleP0 u_EventBtnSkipHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((DialogueAutoPanelBase)(this)).u_ComMessageTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComMessageTextMeshProUGUI")));
			((DialogueAutoPanelBase)(this)).u_ComButtonUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButtonUIButton")));
			((DialogueAutoPanelBase)(this)).u_EventBtnSkip = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtnSkip")));
			((DialogueAutoPanelBase)(this)).u_EventBtnSkipHandle = (UIEventHandleP0)(((UIEventP0)(((DialogueAutoPanelBase)(this)).u_EventBtnSkip)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtnSkipAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((DialogueAutoPanelBase)(this)).u_EventBtnSkip)).Remove((UIEventHandleP0)(((DialogueAutoPanelBase)(this)).u_EventBtnSkipHandle));
		}

		protected virtual void OnEventBtnSkipAction()
		{
		}
	}
}
