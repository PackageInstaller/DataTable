namespace VGame.YIUI.Splash_Warning
{
	public abstract class Splash_WarningPanelBase : BasePanel
	{
		public const string PkgName = "Splash_Warning";

		public const string ResName = "Splash_WarningPanel";

		public const string ResLoadPath = "VGameUI/Splash_Warning/Prefabs/Splash_WarningPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public RectTransform u_ComSplash_WarningRectTransform { get; private set; }

		public RectTransform u_ComYIUIText_NoRaycastRectTransform { get; private set; }

		public TextMeshProUGUI u_ComYIUITextTMPTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComYIUITextTMP_1TextMeshProUGUI { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((Splash_WarningPanelBase)(this)).u_ComSplash_WarningRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSplash_WarningRectTransform")));
			((Splash_WarningPanelBase)(this)).u_ComYIUIText_NoRaycastRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComYIUIText_NoRaycastRectTransform")));
			((Splash_WarningPanelBase)(this)).u_ComYIUITextTMPTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComYIUITextTMPTextMeshProUGUI")));
			((Splash_WarningPanelBase)(this)).u_ComYIUITextTMP_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComYIUITextTMP_1TextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
