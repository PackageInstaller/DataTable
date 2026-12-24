namespace VGame.YIUI.Phone
{
	public abstract class CallDuringPhoneViewBase : BaseView
	{
		public const string PkgName = "Phone";

		public const string ResName = "CallDuringPhoneView";

		public const string ResLoadPath = "VGameUI/Phone/Prefabs/CallDuringPhoneView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public TextMeshProUGUI u_ComText_DuringContentTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_DuringTimeTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_FriendNameTextMeshProUGUI { get; private set; }

		public Animator u_ComUI_CallDuringPhoneViewAnimator { get; private set; }

		public UIButton u_ComBtn_HangUpUIButton { get; private set; }

		public UIButton u_ComButton_CloseUIButton { get; private set; }

		public UIButton u_ComBtn_ContentUIButton { get; private set; }

		public UIButton u_ComBtn_HornUIButton { get; private set; }

		public UIButton u_ComBtn_MikeUIButton { get; private set; }

		public UIButton u_ComBtn_KeyUIButton { get; private set; }

		public Item_CharaHead_2 u_UIItem_CharaHead_2 { get; private set; }

		public Node_PhoneInfo u_UINode_PhoneInfo { get; private set; }

		public UIEventP0 u_EventCloseDuring { get; private set; }

		protected UIEventHandleP0 u_EventCloseDuringHandle { get; private set; }

		public UIEventP0 u_EventNextDuring { get; private set; }

		protected UIEventHandleP0 u_EventNextDuringHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((CallDuringPhoneViewBase)(this)).u_ComText_DuringContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_DuringContentTextMeshProUGUI")));
			((CallDuringPhoneViewBase)(this)).u_ComText_DuringTimeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_DuringTimeTextMeshProUGUI")));
			((CallDuringPhoneViewBase)(this)).u_ComText_FriendNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_FriendNameTextMeshProUGUI")));
			((CallDuringPhoneViewBase)(this)).u_ComUI_CallDuringPhoneViewAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComUI_CallDuringPhoneViewAnimator")));
			((CallDuringPhoneViewBase)(this)).u_ComBtn_HangUpUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_HangUpUIButton")));
			((CallDuringPhoneViewBase)(this)).u_ComButton_CloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton_CloseUIButton")));
			((CallDuringPhoneViewBase)(this)).u_ComBtn_ContentUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_ContentUIButton")));
			((CallDuringPhoneViewBase)(this)).u_ComBtn_HornUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_HornUIButton")));
			((CallDuringPhoneViewBase)(this)).u_ComBtn_MikeUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_MikeUIButton")));
			((CallDuringPhoneViewBase)(this)).u_ComBtn_KeyUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_KeyUIButton")));
			((CallDuringPhoneViewBase)(this)).u_EventCloseDuring = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventCloseDuring")));
			((CallDuringPhoneViewBase)(this)).u_EventCloseDuringHandle = (UIEventHandleP0)(((UIEventP0)(((CallDuringPhoneViewBase)(this)).u_EventCloseDuring)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseDuringAction))));
			((CallDuringPhoneViewBase)(this)).u_EventNextDuring = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventNextDuring")));
			((CallDuringPhoneViewBase)(this)).u_EventNextDuringHandle = (UIEventHandleP0)(((UIEventP0)(((CallDuringPhoneViewBase)(this)).u_EventNextDuring)).Add((UIEventDelegate)(new UIEventDelegate(OnEventNextDuringAction))));
			((CallDuringPhoneViewBase)(this)).u_UIItem_CharaHead_2 = (Item_CharaHead_2)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CharaHead_2>((string)("Item_CharaHead_2")));
			((CallDuringPhoneViewBase)(this)).u_UINode_PhoneInfo = (Node_PhoneInfo)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Node_PhoneInfo>((string)("Node_PhoneInfo")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CallDuringPhoneViewBase)(this)).u_EventCloseDuring)).Remove((UIEventHandleP0)(((CallDuringPhoneViewBase)(this)).u_EventCloseDuringHandle));
			((UIEventP0)(((CallDuringPhoneViewBase)(this)).u_EventNextDuring)).Remove((UIEventHandleP0)(((CallDuringPhoneViewBase)(this)).u_EventNextDuringHandle));
		}

		protected virtual void OnEventCloseDuringAction()
		{
		}

		protected virtual void OnEventNextDuringAction()
		{
		}
	}
}
