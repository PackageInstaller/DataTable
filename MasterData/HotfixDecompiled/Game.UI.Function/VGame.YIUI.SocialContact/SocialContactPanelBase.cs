namespace VGame.YIUI.SocialContact
{
	public abstract class SocialContactPanelBase : BasePanel
	{
		public const string PkgName = "SocialContact";

		public const string ResName = "SocialContactPanel";

		public const string ResLoadPath = "VGameUI/SocialContact/Prefabs/SocialContactPanel.prefab";

		public static string FriendListItem = "VGameUI/SocialContact/Prefabs/DependentRes/Item/FriendListItem.prefab";

		public static string InputField = "VGameUI/SocialContact/Prefabs/DependentRes/Item/InputField.prefab";

		public static string Item_ChatBubble = "VGameUI/SocialContact/Prefabs/DependentRes/Item/Item_ChatBubble.prefab";

		public static string Item_FriendsBubble = "VGameUI/SocialContact/Prefabs/DependentRes/Item/Item_FriendsBubble.prefab";

		public static string Item_PopEnterName = "VGameUI/SocialContact/Prefabs/DependentRes/Item/Item_PopEnterName.prefab";

		public static string Item_PopFriendRequest = "VGameUI/SocialContact/Prefabs/DependentRes/Item/Item_PopFriendRequest.prefab";

		public static string Item_SelfBubble = "VGameUI/SocialContact/Prefabs/DependentRes/Item/Item_SelfBubble.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)(1);

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public TextMeshProUGUI u_ComSumTextMeshProUGUI { get; private set; }

		public UIButton u_ComSetYIUIButton { get; private set; }

		public Button u_ComBtn_AddFriend { get; private set; }

		public Button u_ComBtn_ClaimButton { get; private set; }

		public RectTransform u_ComEmptyPlayerRectTransform { get; private set; }

		public TMP_InputField u_ComU_chatInput { get; private set; }

		public RectTransform u_ComChatEmptyRectTransform { get; private set; }

		public RectTransform u_ComChatRectTransform { get; private set; }

		public TextMeshProUGUI u_ComU_chatPlayerName { get; private set; }

		public UIButton u_ComU_chatSendBtn { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComU_listFriend { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComU_listChat { get; private set; }

		public RectTransform u_ComPlayerGroupRectTransform { get; private set; }

		public RectTransform u_ComLoopScrollChatlRectTransform { get; private set; }

		public RectTransform u_ComRedDotRectTransform { get; private set; }

		public UIStateBinder u_ComFriendSetBtn { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public UIEventP0 u_EventU_FriendRequestBtnClick { get; private set; }

		protected UIEventHandleP0 u_EventU_FriendRequestBtnClickHandle { get; private set; }

		public UIEventP0 u_EventU_FriendSetClick { get; private set; }

		protected UIEventHandleP0 u_EventU_FriendSetClickHandle { get; private set; }

		public UIEventP0 u_EventU_AddFriendBtnClick { get; private set; }

		protected UIEventHandleP0 u_EventU_AddFriendBtnClickHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(FriendListItem);
			lstRes.Add(InputField);
			lstRes.Add(Item_ChatBubble);
			lstRes.Add(Item_FriendsBubble);
			lstRes.Add(Item_PopEnterName);
			lstRes.Add(Item_PopFriendRequest);
			lstRes.Add(Item_SelfBubble);
		}

		protected sealed override void UIBind()
		{
			((SocialContactPanelBase)(this)).u_ComSumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComSumTextMeshProUGUI")));
			((SocialContactPanelBase)(this)).u_ComSetYIUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComSetYIUIButton")));
			((SocialContactPanelBase)(this)).u_ComBtn_AddFriend = (Button)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Button>((string)("u_ComBtn_AddFriend")));
			((SocialContactPanelBase)(this)).u_ComBtn_ClaimButton = (Button)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Button>((string)("u_ComBtn_ClaimButton")));
			((SocialContactPanelBase)(this)).u_ComEmptyPlayerRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEmptyPlayerRectTransform")));
			((SocialContactPanelBase)(this)).u_ComU_chatInput = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComU_chatInput")));
			((SocialContactPanelBase)(this)).u_ComChatEmptyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComChatEmptyRectTransform")));
			((SocialContactPanelBase)(this)).u_ComChatRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComChatRectTransform")));
			((SocialContactPanelBase)(this)).u_ComU_chatPlayerName = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComU_chatPlayerName")));
			((SocialContactPanelBase)(this)).u_ComU_chatSendBtn = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComU_chatSendBtn")));
			((SocialContactPanelBase)(this)).u_ComU_listFriend = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComU_listFriend")));
			((SocialContactPanelBase)(this)).u_ComU_listChat = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComU_listChat")));
			((SocialContactPanelBase)(this)).u_ComPlayerGroupRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPlayerGroupRectTransform")));
			((SocialContactPanelBase)(this)).u_ComLoopScrollChatlRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLoopScrollChatlRectTransform")));
			((SocialContactPanelBase)(this)).u_ComRedDotRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRedDotRectTransform")));
			((SocialContactPanelBase)(this)).u_ComFriendSetBtn = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComFriendSetBtn")));
			((SocialContactPanelBase)(this)).u_EventU_FriendRequestBtnClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventU_FriendRequestBtnClick")));
			((SocialContactPanelBase)(this)).u_EventU_FriendRequestBtnClickHandle = (UIEventHandleP0)(((UIEventP0)(((SocialContactPanelBase)(this)).u_EventU_FriendRequestBtnClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventU_FriendRequestBtnClickAction))));
			((SocialContactPanelBase)(this)).u_EventU_FriendSetClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventU_FriendSetClick")));
			((SocialContactPanelBase)(this)).u_EventU_FriendSetClickHandle = (UIEventHandleP0)(((UIEventP0)(((SocialContactPanelBase)(this)).u_EventU_FriendSetClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventU_FriendSetClickAction))));
			((SocialContactPanelBase)(this)).u_EventU_AddFriendBtnClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventU_AddFriendBtnClick")));
			((SocialContactPanelBase)(this)).u_EventU_AddFriendBtnClickHandle = (UIEventHandleP0)(((UIEventP0)(((SocialContactPanelBase)(this)).u_EventU_AddFriendBtnClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventU_AddFriendBtnClickAction))));
			((SocialContactPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((SocialContactPanelBase)(this)).u_EventU_FriendRequestBtnClick)).Remove((UIEventHandleP0)(((SocialContactPanelBase)(this)).u_EventU_FriendRequestBtnClickHandle));
			((UIEventP0)(((SocialContactPanelBase)(this)).u_EventU_FriendSetClick)).Remove((UIEventHandleP0)(((SocialContactPanelBase)(this)).u_EventU_FriendSetClickHandle));
			((UIEventP0)(((SocialContactPanelBase)(this)).u_EventU_AddFriendBtnClick)).Remove((UIEventHandleP0)(((SocialContactPanelBase)(this)).u_EventU_AddFriendBtnClickHandle));
		}

		protected virtual void OnEventU_FriendRequestBtnClickAction()
		{
		}

		protected virtual void OnEventU_FriendSetClickAction()
		{
		}

		protected virtual void OnEventU_AddFriendBtnClickAction()
		{
		}
	}
}
