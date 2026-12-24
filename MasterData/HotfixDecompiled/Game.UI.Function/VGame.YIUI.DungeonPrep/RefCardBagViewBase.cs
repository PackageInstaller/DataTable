namespace VGame.YIUI.DungeonPrep
{
	public abstract class RefCardBagViewBase : BaseView
	{
		public const string PkgName = "DungeonPrep";

		public const string ResName = "RefCardBagView";

		public const string ResLoadPath = "VGameUI/DungeonPrep/Prefabs/RefCardBagView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)ExprUtility.Multiply((-1691519837), (0));

		public override EViewStackOption StackOption => (EViewStackOption)ExprUtility.Xor((-2097817526), (-2097817525));

		public override EUICategory Category => (EUICategory)(0);

		public UIAnimationAdapter u_ComRefCardBagViewUIAnimationAdapter { get; private set; }

		public RectTransform u_ComTitleRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public UIButton u_ComBtn_HelpUIButton { get; private set; }

		public RectTransform u_ComImg_MaskRectTransform { get; private set; }

		public RectTransform u_ComCountDownTipsRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		public UIButton u_ComBtn_HelpUIButton_1 { get; private set; }

		public Item_ReflectionCardBlueBagGroup u_UIItem_ReflectionCardBlueBagGroup { get; private set; }

		public Tips_Commission_CountDown u_UITips_Commission_CountDown { get; private set; }

		public UIEventP0 u_EventBtnCardHelp { get; private set; }

		protected UIEventHandleP0 u_EventBtnCardHelpHandle { get; private set; }

		public UIEventP0 u_EventBtnRecordHelp { get; private set; }

		protected UIEventHandleP0 u_EventBtnRecordHelpHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((RefCardBagViewBase)(this)).u_ComRefCardBagViewUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComRefCardBagViewUIAnimationAdapter")));
			((RefCardBagViewBase)(this)).u_ComTitleRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTitleRectTransform")));
			((RefCardBagViewBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((RefCardBagViewBase)(this)).u_ComBtn_HelpUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_HelpUIButton")));
			((RefCardBagViewBase)(this)).u_ComImg_MaskRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_MaskRectTransform")));
			((RefCardBagViewBase)(this)).u_ComCountDownTipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCountDownTipsRectTransform")));
			((RefCardBagViewBase)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
			((RefCardBagViewBase)(this)).u_ComBtn_HelpUIButton_1 = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_HelpUIButton_1")));
			((RefCardBagViewBase)(this)).u_EventBtnCardHelp = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtnCardHelp")));
			((RefCardBagViewBase)(this)).u_EventBtnCardHelpHandle = (UIEventHandleP0)(((UIEventP0)(((RefCardBagViewBase)(this)).u_EventBtnCardHelp)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtnCardHelpAction))));
			((RefCardBagViewBase)(this)).u_EventBtnRecordHelp = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtnRecordHelp")));
			((RefCardBagViewBase)(this)).u_EventBtnRecordHelpHandle = (UIEventHandleP0)(((UIEventP0)(((RefCardBagViewBase)(this)).u_EventBtnRecordHelp)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtnRecordHelpAction))));
			((RefCardBagViewBase)(this)).u_UIItem_ReflectionCardBlueBagGroup = (Item_ReflectionCardBlueBagGroup)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_ReflectionCardBlueBagGroup>((string)("Item_ReflectionCardBlueBagGroup")));
			((RefCardBagViewBase)(this)).u_UITips_Commission_CountDown = (Tips_Commission_CountDown)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Tips_Commission_CountDown>((string)("Tips_Commission_CountDown")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((RefCardBagViewBase)(this)).u_EventBtnCardHelp)).Remove((UIEventHandleP0)(((RefCardBagViewBase)(this)).u_EventBtnCardHelpHandle));
			((UIEventP0)(((RefCardBagViewBase)(this)).u_EventBtnRecordHelp)).Remove((UIEventHandleP0)(((RefCardBagViewBase)(this)).u_EventBtnRecordHelpHandle));
		}

		protected virtual void OnEventBtnCardHelpAction()
		{
		}

		protected virtual void OnEventBtnRecordHelpAction()
		{
		}
	}
}
