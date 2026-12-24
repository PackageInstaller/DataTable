namespace VGame.YIUI.Subtitle
{
	public abstract class SubtitlePanelBase : BasePanel
	{
		public const string PkgName = "Subtitle";

		public const string ResName = "SubtitlePanel";

		public const string ResLoadPath = "VGameUI/Subtitle/Prefabs/SubtitlePanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => ExprUtility.Add((-201418147), (201418157));

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public RectTransform u_ComCenterTopRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_1TextMeshProUGUI { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((SubtitlePanelBase)(this)).u_ComCenterTopRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCenterTopRectTransform")));
			((SubtitlePanelBase)(this)).u_ComTxt_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_1TextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
