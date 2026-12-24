namespace VGame.YIUI.Splash_CDD
{
	public abstract class Splash_CDDPanelBase : BasePanel
	{
		public const string PkgName = "Splash_CDD";

		public const string ResName = "Splash_CDDPanel";

		public const string ResLoadPath = "VGameUI/Splash_CDD/Prefabs/Splash_CDDPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		protected override float CachePanelTime => -649406715;

		public RectTransform u_ComSplash_CDDRectTransform { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((Splash_CDDPanelBase)(this)).u_ComSplash_CDDRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSplash_CDDRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
