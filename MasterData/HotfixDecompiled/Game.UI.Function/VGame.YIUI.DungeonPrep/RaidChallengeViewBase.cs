namespace VGame.YIUI.DungeonPrep
{
	public abstract class RaidChallengeViewBase : BaseView
	{
		public const string PkgName = "DungeonPrep";

		public const string ResName = "RaidChallengeView";

		public const string ResLoadPath = "VGameUI/DungeonPrep/Prefabs/RaidChallengeView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)(1);

		public override EUICategory Category => (EUICategory)(0);

		public UIAnimationAdapter u_ComRaidChallengeViewUIAnimationAdapter { get; private set; }

		public RectTransform u_ComLineRectTransform { get; private set; }

		public RectTransform u_ComPanel_RightTopRectTransform { get; private set; }

		public SnapLoopHorizontalScrollRect u_ComRaidListSnapLoopHorizontalScrollRect { get; private set; }

		public RectTransform u_ComCountDownTipsRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_RatingTextMeshProUGUI { get; private set; }

		public Item_CommonSwitch u_UIItem_CommonSwitch { get; private set; }

		public Tips_Commission_CountDown u_UITips_Commission_CountDown { get; private set; }

		protected sealed override void UIBind()
		{
			((RaidChallengeViewBase)(this)).u_ComRaidChallengeViewUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComRaidChallengeViewUIAnimationAdapter")));
			((RaidChallengeViewBase)(this)).u_ComLineRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLineRectTransform")));
			((RaidChallengeViewBase)(this)).u_ComPanel_RightTopRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_RightTopRectTransform")));
			((RaidChallengeViewBase)(this)).u_ComRaidListSnapLoopHorizontalScrollRect = (SnapLoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<SnapLoopHorizontalScrollRect>((string)("u_ComRaidListSnapLoopHorizontalScrollRect")));
			((RaidChallengeViewBase)(this)).u_ComCountDownTipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCountDownTipsRectTransform")));
			((RaidChallengeViewBase)(this)).u_ComTxt_RatingTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RatingTextMeshProUGUI")));
			((RaidChallengeViewBase)(this)).u_UIItem_CommonSwitch = (Item_CommonSwitch)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CommonSwitch>((string)("Item_CommonSwitch")));
			((RaidChallengeViewBase)(this)).u_UITips_Commission_CountDown = (Tips_Commission_CountDown)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Tips_Commission_CountDown>((string)("Tips_Commission_CountDown")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
