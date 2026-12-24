namespace VGame.YIUI.DungeonPrep
{
	public abstract class TeamViewBase : BaseView
	{
		public const string PkgName = "DungeonPrep";

		public const string ResName = "TeamView";

		public const string ResLoadPath = "VGameUI/DungeonPrep/Prefabs/TeamView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)(1);

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public UIAnimationAdapter u_ComTeamViewUIAnimationAdapter_1 { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_RoleListYIUIMatchUIElementSlot { get; private set; }

		public RectTransform u_ComCountDownTipsRectTransform { get; private set; }

		public Image u_ComImg_LogoImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_SpecialityYIUIMatchUIElementSlot { get; private set; }

		public RectTransform u_ComBtn_HelpRectTransform { get; private set; }

		public RectTransform u_ComDetailsInfoRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComBonusRectTransform { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI_1 { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public RectTransform u_ComRewardRectTransform { get; private set; }

		public RectTransform u_ComContentRectTransform { get; private set; }

		public Tips_Commission_CountDown u_UITips_Commission_CountDown { get; private set; }

		public UIEventP0 u_EventBtnHelp { get; private set; }

		protected UIEventHandleP0 u_EventBtnHelpHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((TeamViewBase)(this)).u_ComTeamViewUIAnimationAdapter_1 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComTeamViewUIAnimationAdapter_1")));
			((TeamViewBase)(this)).u_ComSlot_RoleListYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_RoleListYIUIMatchUIElementSlot")));
			((TeamViewBase)(this)).u_ComCountDownTipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCountDownTipsRectTransform")));
			((TeamViewBase)(this)).u_ComImg_LogoImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_LogoImage")));
			((TeamViewBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((TeamViewBase)(this)).u_ComSlot_SpecialityYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_SpecialityYIUIMatchUIElementSlot")));
			((TeamViewBase)(this)).u_ComBtn_HelpRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_HelpRectTransform")));
			((TeamViewBase)(this)).u_ComDetailsInfoRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComDetailsInfoRectTransform")));
			((TeamViewBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((TeamViewBase)(this)).u_ComBonusRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBonusRectTransform")));
			((TeamViewBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((TeamViewBase)(this)).u_ComTxt_NameTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI_1")));
			((TeamViewBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((TeamViewBase)(this)).u_ComRewardRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRewardRectTransform")));
			((TeamViewBase)(this)).u_ComContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContentRectTransform")));
			((TeamViewBase)(this)).u_EventBtnHelp = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtnHelp")));
			((TeamViewBase)(this)).u_EventBtnHelpHandle = (UIEventHandleP0)(((UIEventP0)(((TeamViewBase)(this)).u_EventBtnHelp)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtnHelpAction))));
			((TeamViewBase)(this)).u_UITips_Commission_CountDown = (Tips_Commission_CountDown)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Tips_Commission_CountDown>((string)("Tips_Commission_CountDown")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((TeamViewBase)(this)).u_EventBtnHelp)).Remove((UIEventHandleP0)(((TeamViewBase)(this)).u_EventBtnHelpHandle));
		}

		protected virtual void OnEventBtnHelpAction()
		{
		}
	}
}
