namespace VGame.YIUI.MiniLoading
{
	public abstract class MiniLoadingPanelBase : BasePanel
	{
		public const string PkgName = "MiniLoading";

		public const string ResName = "MiniLoadingPanel";

		public const string ResLoadPath = "VGameUI/MiniLoading/Prefabs/MiniLoadingPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(1);

		public override EPanelLayer Layer => (EPanelLayer)ExprUtility.Xor((-2097817526), (-2097817525));

		public override EPanelOption PanelOption => (EPanelOption)2;

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => ExprUtility.Add((-201418147), (201418157));

		public CanvasGroup u_ComMiniLoadingPanelCanvasGroup { get; private set; }

		public UIDataValueBool u_DataShowMask { get; private set; }

		public UIDataValueString u_DataContent { get; private set; }

		public UIDataValueBool u_DataShowLoad { get; private set; }

		protected sealed override void UIBind()
		{
			((MiniLoadingPanelBase)(this)).u_ComMiniLoadingPanelCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComMiniLoadingPanelCanvasGroup")));
			((MiniLoadingPanelBase)(this)).u_DataShowMask = (UIDataValueBool)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueBool>((string)("u_DataShowMask")));
			((MiniLoadingPanelBase)(this)).u_DataContent = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataContent")));
			((MiniLoadingPanelBase)(this)).u_DataShowLoad = (UIDataValueBool)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueBool>((string)("u_DataShowLoad")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
