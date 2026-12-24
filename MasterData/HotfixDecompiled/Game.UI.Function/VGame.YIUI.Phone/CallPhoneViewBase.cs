namespace VGame.YIUI.Phone
{
	public abstract class CallPhoneViewBase : BaseView
	{
		public const string PkgName = "Phone";

		public const string ResName = "CallPhoneView";

		public const string ResLoadPath = "VGameUI/Phone/Prefabs/CallPhoneView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EViewWindowType ViewWindowType => (EViewWindowType)ExprUtility.Multiply((-1691519837), (0));

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public TextMeshProUGUI u_ComText_FriendNameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_FriendProfileTextMeshProUGUI { get; private set; }

		public Animator u_ComUI_CallPhoneViewAnimator { get; private set; }

		public UIStateBinder u_ComTouxiangtypeswitching { get; private set; }

		public UIButton u_ComBtn_CloseUIButton { get; private set; }

		public UIButton u_ComBtn_HangUpUIButton { get; private set; }

		public UIButton u_ComBtn_MessageUIButton { get; private set; }

		public UIButton u_ComBtn_VoiceMailUIButton { get; private set; }

		public UIButton u_ComBtn_KeyUIButton { get; private set; }

		public UIButton u_ComBtn_AnswerUIButton { get; private set; }

		public Item_CharaHead_2 u_UIItem_CharaHead_2 { get; private set; }

		public UIEventP0 u_EventAnswerCallPhone { get; private set; }

		protected UIEventHandleP0 u_EventAnswerCallPhoneHandle { get; private set; }

		public UIEventP0 u_EventHangUpCallPhone { get; private set; }

		protected UIEventHandleP0 u_EventHangUpCallPhoneHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((CallPhoneViewBase)(this)).u_ComText_FriendNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_FriendNameTextMeshProUGUI")));
			((CallPhoneViewBase)(this)).u_ComText_FriendProfileTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_FriendProfileTextMeshProUGUI")));
			((CallPhoneViewBase)(this)).u_ComUI_CallPhoneViewAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComUI_CallPhoneViewAnimator")));
			((CallPhoneViewBase)(this)).u_ComTouxiangtypeswitching = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTouxiangtypeswitching")));
			((CallPhoneViewBase)(this)).u_ComBtn_CloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CloseUIButton")));
			((CallPhoneViewBase)(this)).u_ComBtn_HangUpUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_HangUpUIButton")));
			((CallPhoneViewBase)(this)).u_ComBtn_MessageUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_MessageUIButton")));
			((CallPhoneViewBase)(this)).u_ComBtn_VoiceMailUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_VoiceMailUIButton")));
			((CallPhoneViewBase)(this)).u_ComBtn_KeyUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_KeyUIButton")));
			((CallPhoneViewBase)(this)).u_ComBtn_AnswerUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_AnswerUIButton")));
			((CallPhoneViewBase)(this)).u_EventAnswerCallPhone = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventAnswerCallPhone")));
			((CallPhoneViewBase)(this)).u_EventAnswerCallPhoneHandle = (UIEventHandleP0)(((UIEventP0)(((CallPhoneViewBase)(this)).u_EventAnswerCallPhone)).Add((UIEventDelegate)(new UIEventDelegate(OnEventAnswerCallPhoneAction))));
			((CallPhoneViewBase)(this)).u_EventHangUpCallPhone = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventHangUpCallPhone")));
			((CallPhoneViewBase)(this)).u_EventHangUpCallPhoneHandle = (UIEventHandleP0)(((UIEventP0)(((CallPhoneViewBase)(this)).u_EventHangUpCallPhone)).Add((UIEventDelegate)(new UIEventDelegate(OnEventHangUpCallPhoneAction))));
			((CallPhoneViewBase)(this)).u_UIItem_CharaHead_2 = (Item_CharaHead_2)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CharaHead_2>((string)("Item_CharaHead_2")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CallPhoneViewBase)(this)).u_EventAnswerCallPhone)).Remove((UIEventHandleP0)(((CallPhoneViewBase)(this)).u_EventAnswerCallPhoneHandle));
			((UIEventP0)(((CallPhoneViewBase)(this)).u_EventHangUpCallPhone)).Remove((UIEventHandleP0)(((CallPhoneViewBase)(this)).u_EventHangUpCallPhoneHandle));
		}

		protected virtual void OnEventAnswerCallPhoneAction()
		{
		}

		protected virtual void OnEventHangUpCallPhoneAction()
		{
		}
	}
}
