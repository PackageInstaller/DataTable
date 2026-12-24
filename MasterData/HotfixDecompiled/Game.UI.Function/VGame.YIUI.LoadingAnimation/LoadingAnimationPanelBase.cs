namespace VGame.YIUI.LoadingAnimation
{
	public abstract class LoadingAnimationPanelBase : BasePanel
	{
		public const string PkgName = "LoadingAnimation";

		public const string ResName = "LoadingAnimationPanel";

		public const string ResLoadPath = "VGameUI/LoadingAnimation/Prefabs/LoadingAnimationPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)(0);

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComLoadingAnimationPanelUIAnimationAdapter { get; private set; }

		public UnityEngine.UI.Slider u_ComSliderSlider { get; private set; }

		public TextMeshProUGUI u_ComTxt_Team { get; private set; }

		public TextMeshProUGUI u_ComTxt_Zone { get; private set; }

		public TextMeshProUGUI u_ComTxt_Schedule { get; private set; }

		public TextMeshProUGUI u_ComTxt_1TextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((LoadingAnimationPanelBase)(this)).u_ComLoadingAnimationPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComLoadingAnimationPanelUIAnimationAdapter")));
			((LoadingAnimationPanelBase)(this)).u_ComSliderSlider = (UnityEngine.UI.Slider)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.Slider>((string)("u_ComSliderSlider")));
			((LoadingAnimationPanelBase)(this)).u_ComTxt_Team = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Team")));
			((LoadingAnimationPanelBase)(this)).u_ComTxt_Zone = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Zone")));
			((LoadingAnimationPanelBase)(this)).u_ComTxt_Schedule = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Schedule")));
			((LoadingAnimationPanelBase)(this)).u_ComTxt_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_1TextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
