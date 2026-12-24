namespace VGame.YIUI.Phone
{
	public abstract class ChatViewBase : BaseView
	{
		public const string PkgName = "Phone";

		public const string ResName = "ChatView";

		public const string ResLoadPath = "VGameUI/Phone/Prefabs/ChatView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public TMP_InputField u_ComInputGroupTextTMP_InputField { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRectMulti u_ComScrollRectLoopVerticalScrollRectMulti { get; private set; }

		public TextMeshProUGUI u_ComText_FriendNameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_FriendProfileTextMeshProUGUI { get; private set; }

		public RectTransform u_ComInputGroupOptionsRectTransform { get; private set; }

		public RectTransform u_ComScrollItemCacheRectTransform { get; private set; }

		public LayoutElement u_ComContentLayoutElement { get; private set; }

		public RectTransform u_ComChatMsgGroupRectTransform { get; private set; }

		public UIButton u_ComBtn_addUIButton { get; private set; }

		public UIButton u_ComBtn_emojiUIButton { get; private set; }

		public UIButton u_ComButton_CloseUIButton { get; private set; }

		public RectTransform u_ComImageRedPointRectTransform { get; private set; }

		public ChatOptionGroup u_UIChatOptionGroup { get; private set; }

		public PhoneLinkPreview u_UIPhoneLinkPreview { get; private set; }

		public UIEventP0 u_EventClickSend { get; private set; }

		protected UIEventHandleP0 u_EventClickSendHandle { get; private set; }

		public UIEventP0 u_EventBack { get; private set; }

		protected UIEventHandleP0 u_EventBackHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((ChatViewBase)(this)).u_ComInputGroupTextTMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInputGroupTextTMP_InputField")));
			((ChatViewBase)(this)).u_ComScrollRectLoopVerticalScrollRectMulti = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRectMulti)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRectMulti>((string)("u_ComScrollRectLoopVerticalScrollRectMulti")));
			((ChatViewBase)(this)).u_ComText_FriendNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_FriendNameTextMeshProUGUI")));
			((ChatViewBase)(this)).u_ComText_FriendProfileTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_FriendProfileTextMeshProUGUI")));
			((ChatViewBase)(this)).u_ComInputGroupOptionsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComInputGroupOptionsRectTransform")));
			((ChatViewBase)(this)).u_ComScrollItemCacheRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComScrollItemCacheRectTransform")));
			((ChatViewBase)(this)).u_ComContentLayoutElement = (LayoutElement)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<LayoutElement>((string)("u_ComContentLayoutElement")));
			((ChatViewBase)(this)).u_ComChatMsgGroupRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComChatMsgGroupRectTransform")));
			((ChatViewBase)(this)).u_ComBtn_addUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_addUIButton")));
			((ChatViewBase)(this)).u_ComBtn_emojiUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_emojiUIButton")));
			((ChatViewBase)(this)).u_ComButton_CloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton_CloseUIButton")));
			((ChatViewBase)(this)).u_ComImageRedPointRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImageRedPointRectTransform")));
			((ChatViewBase)(this)).u_EventClickSend = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickSend")));
			((ChatViewBase)(this)).u_EventClickSendHandle = (UIEventHandleP0)(((UIEventP0)(((ChatViewBase)(this)).u_EventClickSend)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickSendAction))));
			((ChatViewBase)(this)).u_EventBack = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBack")));
			((ChatViewBase)(this)).u_EventBackHandle = (UIEventHandleP0)(((UIEventP0)(((ChatViewBase)(this)).u_EventBack)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBackAction))));
			((ChatViewBase)(this)).u_UIChatOptionGroup = (ChatOptionGroup)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<ChatOptionGroup>((string)("ChatOptionGroup")));
			((ChatViewBase)(this)).u_UIPhoneLinkPreview = (PhoneLinkPreview)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<PhoneLinkPreview>((string)("PhoneLinkPreview")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((ChatViewBase)(this)).u_EventClickSend)).Remove((UIEventHandleP0)(((ChatViewBase)(this)).u_EventClickSendHandle));
			((UIEventP0)(((ChatViewBase)(this)).u_EventBack)).Remove((UIEventHandleP0)(((ChatViewBase)(this)).u_EventBackHandle));
		}

		protected virtual void OnEventClickSendAction()
		{
		}

		protected virtual void OnEventBackAction()
		{
		}
	}
}
