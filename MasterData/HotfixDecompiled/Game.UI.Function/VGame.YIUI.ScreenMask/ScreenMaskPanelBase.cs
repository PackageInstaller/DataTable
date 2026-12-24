namespace VGame.YIUI.ScreenMask
{
	public abstract class ScreenMaskPanelBase : BasePanel
	{
		public const string PkgName = "ScreenMask";

		public const string ResName = "ScreenMaskPanel";

		public const string ResLoadPath = "VGameUI/ScreenMask/Prefabs/ScreenMaskPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)(1);

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		protected override float CachePanelTime => -649406715;

		public TextMeshProUGUI u_ComW_Text1TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComW_Text2TextMeshProUGUI { get; private set; }

		public RectTransform u_ComRT_UpRectTransform { get; private set; }

		public RectTransform u_ComRT_DownRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((ScreenMaskPanelBase)(this)).u_ComW_Text1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_Text1TextMeshProUGUI")));
			((ScreenMaskPanelBase)(this)).u_ComW_Text2TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_Text2TextMeshProUGUI")));
			((ScreenMaskPanelBase)(this)).u_ComRT_UpRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_UpRectTransform")));
			((ScreenMaskPanelBase)(this)).u_ComRT_DownRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_DownRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
