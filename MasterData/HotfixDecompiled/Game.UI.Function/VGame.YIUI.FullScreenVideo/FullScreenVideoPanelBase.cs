namespace VGame.YIUI.FullScreenVideo
{
	public abstract class FullScreenVideoPanelBase : BasePanel
	{
		public const string PkgName = "FullScreenVideo";

		public const string ResName = "FullScreenVideoPanel";

		public const string ResLoadPath = "VGameUI/FullScreenVideo/Prefabs/FullScreenVideoPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public CriVideoPanel u_ComCriVideoPanelCriVideoPanel { get; private set; }

		public RectTransform u_ComColorBgInRectTransform { get; private set; }

		public RectTransform u_ComColorBgRectTransform { get; private set; }

		public RectTransform u_ComOptionsRectTransform { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((FullScreenVideoPanelBase)(this)).u_ComCriVideoPanelCriVideoPanel = (CriVideoPanel)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CriVideoPanel>((string)("u_ComCriVideoPanelCriVideoPanel")));
			((FullScreenVideoPanelBase)(this)).u_ComColorBgInRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComColorBgInRectTransform")));
			((FullScreenVideoPanelBase)(this)).u_ComColorBgRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComColorBgRectTransform")));
			((FullScreenVideoPanelBase)(this)).u_ComOptionsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComOptionsRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
