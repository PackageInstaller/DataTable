namespace VGame.YIUI.CAnimDebug
{
	public abstract class CAnimDebugPanelBase : BasePanel
	{
		public const string PkgName = "CAnimDebug";

		public const string ResName = "CAnimDebugPanel";

		public const string ResLoadPath = "VGameUI/CAnimDebug/Prefabs/CAnimDebugPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		protected override float CachePanelTime => -649406715;

		public TextMeshProUGUI u_ComDebugInfoTextMeshProUGUI { get; private set; }

		public UIButton u_ComButtonButton { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((CAnimDebugPanelBase)(this)).u_ComDebugInfoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComDebugInfoTextMeshProUGUI")));
			((CAnimDebugPanelBase)(this)).u_ComButtonButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButtonButton")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
