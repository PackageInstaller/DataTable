namespace VGame.YIUI.BattleMemory
{
	public abstract class BattleMemoryPanelBase : BasePanel
	{
		public const string PkgName = "BattleMemory";

		public const string ResName = "BattleMemoryPanel";

		public const string ResLoadPath = "VGameUI/BattleMemory/Prefabs/BattleMemoryPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)(1);

		public override EPanelOption PanelOption => (EPanelOption)2;

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		public RawImage u_ComRawImageRawImage { get; private set; }

		public CanvasGroup u_ComImageCanvasGroup { get; private set; }

		public CanvasGroup u_ComMaskCanvasGroup { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((BattleMemoryPanelBase)(this)).u_ComRawImageRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComRawImageRawImage")));
			((BattleMemoryPanelBase)(this)).u_ComImageCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComImageCanvasGroup")));
			((BattleMemoryPanelBase)(this)).u_ComMaskCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComMaskCanvasGroup")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
