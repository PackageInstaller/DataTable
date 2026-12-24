namespace VGame.YIUI.NightBattleEnterLoading
{
	public abstract class NightBattleEnterLoadingPanelBase : BasePanel
	{
		public const string PkgName = "NightBattleEnterLoading";

		public const string ResName = "NightBattleEnterLoadingPanel";

		public const string ResLoadPath = "VGameUI/NightBattleEnterLoading/Prefabs/NightBattleEnterLoadingPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		public UIAnimationAdapter u_ComNightBattleEnterLoadingPanelUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_ProgressTextMeshProUGUI { get; private set; }

		public UnityEngine.UI.Slider u_ComSliderSlider { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((NightBattleEnterLoadingPanelBase)(this)).u_ComNightBattleEnterLoadingPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComNightBattleEnterLoadingPanelUIAnimationAdapter")));
			((NightBattleEnterLoadingPanelBase)(this)).u_ComTxt_ProgressTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ProgressTextMeshProUGUI")));
			((NightBattleEnterLoadingPanelBase)(this)).u_ComSliderSlider = (UnityEngine.UI.Slider)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.Slider>((string)("u_ComSliderSlider")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
