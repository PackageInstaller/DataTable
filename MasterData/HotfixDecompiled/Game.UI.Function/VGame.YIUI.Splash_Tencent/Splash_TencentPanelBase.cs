namespace VGame.YIUI.Splash_Tencent
{
	public abstract class Splash_TencentPanelBase : BasePanel
	{
		public const string PkgName = "Splash_Tencent";

		public const string ResName = "Splash_TencentPanel";

		public const string ResLoadPath = "VGameUI/Splash_Tencent/Prefabs/Splash_TencentPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => 0;

		protected override float CachePanelTime => -649406715;

		public RectTransform u_ComSplash_TencentRectTransform { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((Splash_TencentPanelBase)(this)).u_ComSplash_TencentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSplash_TencentRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
