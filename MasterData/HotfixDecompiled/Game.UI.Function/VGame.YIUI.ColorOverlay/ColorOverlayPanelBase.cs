namespace VGame.YIUI.ColorOverlay
{
	public abstract class ColorOverlayPanelBase : BasePanel
	{
		public const string PkgName = "ColorOverlay";

		public const string ResName = "ColorOverlayPanel";

		public const string ResLoadPath = "VGameUI/ColorOverlay/Prefabs/ColorOverlayPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)5;

		public override EPanelOption PanelOption => (EPanelOption)2;

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => ExprUtility.Add((-201418147), (201418157));

		public RawImage u_ComU_ComW_OverlayRawImageRawImage { get; private set; }

		public CanvasGroup u_ComRef_u_ComW_OverlayRawImageCanvasGroup { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((ColorOverlayPanelBase)(this)).u_ComU_ComW_OverlayRawImageRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComU_ComW_OverlayRawImageRawImage")));
			((ColorOverlayPanelBase)(this)).u_ComRef_u_ComW_OverlayRawImageCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComRef_u_ComW_OverlayRawImageCanvasGroup")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
