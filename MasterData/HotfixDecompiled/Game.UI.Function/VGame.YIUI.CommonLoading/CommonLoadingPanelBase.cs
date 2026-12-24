namespace VGame.YIUI.CommonLoading
{
	public abstract class CommonLoadingPanelBase : BasePanel
	{
		public const string PkgName = "CommonLoading";

		public const string ResName = "CommonLoadingPanel";

		public const string ResLoadPath = "VGameUI/CommonLoading/Prefabs/CommonLoadingPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)(0);

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComCommonLoadingAnimationUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_RoleIDTextMeshProUGUI { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((CommonLoadingPanelBase)(this)).u_ComCommonLoadingAnimationUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCommonLoadingAnimationUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[0] = ((CommonLoadingPanelBase)(this)).u_ComCommonLoadingAnimationUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((CommonLoadingPanelBase)(this)).u_ComTxt_RoleIDTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RoleIDTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
