namespace VGame.YIUI.NightBattleExitLoading
{
	public abstract class NightBattleExitLoadingPanelBase : BasePanel
	{
		public const string PkgName = "NightBattleExitLoading";

		public const string ResName = "NightBattleExitLoadingPanel";

		public const string ResLoadPath = "VGameUI/NightBattleExitLoading/Prefabs/NightBattleExitLoadingPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public UIAnimationAdapter u_ComNightBattleExitLoadingPanelUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_ProgressTextMeshProUGUI { get; private set; }

		public UnityEngine.UI.Slider u_ComSliderSlider { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((NightBattleExitLoadingPanelBase)(this)).u_ComNightBattleExitLoadingPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComNightBattleExitLoadingPanelUIAnimationAdapter")));
			((NightBattleExitLoadingPanelBase)(this)).u_ComTxt_ProgressTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ProgressTextMeshProUGUI")));
			((NightBattleExitLoadingPanelBase)(this)).u_ComSliderSlider = (UnityEngine.UI.Slider)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.Slider>((string)("u_ComSliderSlider")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
