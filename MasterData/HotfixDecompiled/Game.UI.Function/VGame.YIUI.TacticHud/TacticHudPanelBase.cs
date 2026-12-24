namespace VGame.YIUI.TacticHud
{
	public abstract class TacticHudPanelBase : BasePanel
	{
		public const string PkgName = "TacticHud";

		public const string ResName = "TacticHudPanel";

		public const string ResLoadPath = "VGameUI/TacticHud/Prefabs/TacticHudPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(1);

		public override EPanelLayer Layer => (EPanelLayer)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => ExprUtility.Multiply((-1698596379), (-1555418321));

		public Image u_ComW_ImgCountdownImage { get; private set; }

		public RectTransform u_ComRT_EffectRectTransform { get; private set; }

		public UIButton u_ComW_EditeTeamButton { get; private set; }

		public RectTransform u_ComWaitingCountDownRectTransform { get; private set; }

		public TextMeshProUGUI u_ComWaitingCountDownTextMeshProUGUI { get; private set; }

		public RectTransform u_ComWaitingBGRectTransform { get; private set; }

		public Animator u_ComTacticHudPanelAnimator { get; private set; }

		public Animator u_ComW_EditeTeamAnimator { get; private set; }

		public Animator u_ComRT_RoundEndVPAnimator { get; private set; }

		protected sealed override void UIBind()
		{
			((TacticHudPanelBase)(this)).u_ComW_ImgCountdownImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_ImgCountdownImage")));
			((TacticHudPanelBase)(this)).u_ComRT_EffectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_EffectRectTransform")));
			((TacticHudPanelBase)(this)).u_ComW_EditeTeamButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComW_EditeTeamButton")));
			((TacticHudPanelBase)(this)).u_ComWaitingCountDownRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComWaitingCountDownRectTransform")));
			((TacticHudPanelBase)(this)).u_ComWaitingCountDownTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComWaitingCountDownTextMeshProUGUI")));
			((TacticHudPanelBase)(this)).u_ComWaitingBGRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComWaitingBGRectTransform")));
			((TacticHudPanelBase)(this)).u_ComTacticHudPanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComTacticHudPanelAnimator")));
			((TacticHudPanelBase)(this)).u_ComW_EditeTeamAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComW_EditeTeamAnimator")));
			((TacticHudPanelBase)(this)).u_ComRT_RoundEndVPAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComRT_RoundEndVPAnimator")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
