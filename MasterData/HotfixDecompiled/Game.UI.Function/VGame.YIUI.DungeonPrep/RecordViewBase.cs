namespace VGame.YIUI.DungeonPrep
{
	public abstract class RecordViewBase : BaseView
	{
		public const string PkgName = "DungeonPrep";

		public const string ResName = "RecordView";

		public const string ResLoadPath = "VGameUI/DungeonPrep/Prefabs/RecordView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)ExprUtility.Xor((-2097817526), (-2097817525));

		public override EUICategory Category => (EUICategory)(0);

		public UIAnimationAdapter u_ComRecordViewUIAnimationAdapter { get; private set; }

		public RectTransform u_ComCountDownTipsRectTransform { get; private set; }

		public RectTransform u_ComEmptyRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_EmptyTextMeshProUGUI { get; private set; }

		public RectTransform u_ComNormalRectTransform { get; private set; }

		public UIButton u_ComBtn_HelpUIButton { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_RecordListYIUIMatchUIElementSlot { get; private set; }

		public Tips_Commission_CountDown u_UITips_Commission_CountDown { get; private set; }

		public Group_RecordText u_UIGroup_RecordText { get; private set; }

		public UIEventP0 u_EventBtnHelp { get; private set; }

		protected UIEventHandleP0 u_EventBtnHelpHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((RecordViewBase)(this)).u_ComRecordViewUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComRecordViewUIAnimationAdapter")));
			((RecordViewBase)(this)).u_ComCountDownTipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCountDownTipsRectTransform")));
			((RecordViewBase)(this)).u_ComEmptyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEmptyRectTransform")));
			((RecordViewBase)(this)).u_ComTxt_EmptyTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_EmptyTextMeshProUGUI")));
			((RecordViewBase)(this)).u_ComNormalRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNormalRectTransform")));
			((RecordViewBase)(this)).u_ComBtn_HelpUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_HelpUIButton")));
			((RecordViewBase)(this)).u_ComSlot_RecordListYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_RecordListYIUIMatchUIElementSlot")));
			((RecordViewBase)(this)).u_EventBtnHelp = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtnHelp")));
			((RecordViewBase)(this)).u_EventBtnHelpHandle = (UIEventHandleP0)(((UIEventP0)(((RecordViewBase)(this)).u_EventBtnHelp)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtnHelpAction))));
			((RecordViewBase)(this)).u_UITips_Commission_CountDown = (Tips_Commission_CountDown)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Tips_Commission_CountDown>((string)("Tips_Commission_CountDown")));
			((RecordViewBase)(this)).u_UIGroup_RecordText = (Group_RecordText)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Group_RecordText>((string)("Group_RecordText")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((RecordViewBase)(this)).u_EventBtnHelp)).Remove((UIEventHandleP0)(((RecordViewBase)(this)).u_EventBtnHelpHandle));
		}

		protected virtual void OnEventBtnHelpAction()
		{
		}
	}
}
