namespace VGame.YIUI.PhoneImagePreview
{
	public abstract class PhoneImagePreviewPanelBase : BasePanel
	{
		public const string PkgName = "PhoneImagePreview";

		public const string ResName = "PhoneImagePreviewPanel";

		public const string ResLoadPath = "VGameUI/PhoneImagePreview/Prefabs/PhoneImagePreviewPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		protected override float CachePanelTime => -649406715;

		public UIButton u_ComImagePreviewBGButton { get; private set; }

		public Image u_ComImagePreviewImage { get; private set; }

		protected sealed override void UIBind()
		{
			((PhoneImagePreviewPanelBase)(this)).u_ComImagePreviewBGButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComImagePreviewBGButton")));
			((PhoneImagePreviewPanelBase)(this)).u_ComImagePreviewImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImagePreviewImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
