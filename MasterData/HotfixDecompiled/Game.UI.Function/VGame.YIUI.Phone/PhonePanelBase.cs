namespace VGame.YIUI.Phone
{
	public abstract class PhonePanelBase : BasePanel
	{
		public const string PkgName = "Phone";

		public const string ResName = "PhonePanel";

		public const string ResLoadPath = "VGameUI/Phone/Prefabs/PhonePanel.prefab";

		public static string ChatEmojiItem = "VGameUI/Phone/Prefabs/DependentRes/Item/ChatEmojiItem.prefab";

		public static string ChatEmojiItemSelf = "VGameUI/Phone/Prefabs/DependentRes/Item/ChatEmojiItemSelf.prefab";

		public static string ChatEndItem = "VGameUI/Phone/Prefabs/DependentRes/Item/ChatEndItem.prefab";

		public static string ChatImageItem = "VGameUI/Phone/Prefabs/DependentRes/Item/ChatImageItem.prefab";

		public static string ChatImageItemSelf = "VGameUI/Phone/Prefabs/DependentRes/Item/ChatImageItemSelf.prefab";

		public static string ChatItem = "VGameUI/Phone/Prefabs/DependentRes/Item/ChatItem.prefab";

		public static string ChatItemOtherSide = "VGameUI/Phone/Prefabs/DependentRes/Item/ChatItemOtherSide.prefab";

		public static string ChatLineItem = "VGameUI/Phone/Prefabs/DependentRes/Item/ChatLineItem.prefab";

		public static string ChatLinkItem = "VGameUI/Phone/Prefabs/DependentRes/Item/ChatLinkItem.prefab";

		public static string ChatLinkItemSelf = "VGameUI/Phone/Prefabs/DependentRes/Item/ChatLinkItemSelf.prefab";

		public static string ChatOptionItem = "VGameUI/Phone/Prefabs/DependentRes/Item/ChatOptionItem.prefab";

		public static string ChatSystemItem = "VGameUI/Phone/Prefabs/DependentRes/Item/ChatSystemItem.prefab";

		public static string ChatWithdrawItem = "VGameUI/Phone/Prefabs/DependentRes/Item/ChatWithdrawItem.prefab";

		public static string FriendHeadIconItem = "VGameUI/Phone/Prefabs/DependentRes/Item/FriendHeadIconItem.prefab";

		public static string FriendViewItem = "VGameUI/Phone/Prefabs/DependentRes/Item/FriendViewItem.prefab";

		public static string PhoneBgItem = "VGameUI/Phone/Prefabs/DependentRes/Item/PhoneBgItem.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)36;

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public UIButton u_ComCloseBtnButton { get; private set; }

		public RectTransform u_ComRootTransform { get; private set; }

		public Animator u_ComPhone02_1052Animator { get; private set; }

		public RectTransform u_ComFriendViewParentRectTransform { get; private set; }

		public CallPhoneView u_UICallPhoneView { get; private set; }

		public CallDuringPhoneView u_UICallDuringPhoneView { get; private set; }

		public ScanView u_UIScanView { get; private set; }

		public LinkView u_UILinkView { get; private set; }

		public UIEventP0 u_EventClickClose { get; private set; }

		protected UIEventHandleP0 u_EventClickCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(ChatEmojiItem);
			lstRes.Add(ChatEmojiItemSelf);
			lstRes.Add(ChatEndItem);
			lstRes.Add(ChatImageItem);
			lstRes.Add(ChatImageItemSelf);
			lstRes.Add(ChatItem);
			lstRes.Add(ChatItemOtherSide);
			lstRes.Add(ChatLineItem);
			lstRes.Add(ChatLinkItem);
			lstRes.Add(ChatLinkItemSelf);
			lstRes.Add(ChatOptionItem);
			lstRes.Add(ChatSystemItem);
			lstRes.Add(ChatWithdrawItem);
			lstRes.Add(FriendHeadIconItem);
			lstRes.Add(FriendViewItem);
			lstRes.Add(PhoneBgItem);
		}

		protected sealed override void UIBind()
		{
			((PhonePanelBase)(this)).u_ComCloseBtnButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComCloseBtnButton")));
			((PhonePanelBase)(this)).u_ComRootTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRootTransform")));
			((PhonePanelBase)(this)).u_ComPhone02_1052Animator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPhone02_1052Animator")));
			((PhonePanelBase)(this)).u_ComFriendViewParentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComFriendViewParentRectTransform")));
			((PhonePanelBase)(this)).u_EventClickClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickClose")));
			((PhonePanelBase)(this)).u_EventClickCloseHandle = (UIEventHandleP0)(((UIEventP0)(((PhonePanelBase)(this)).u_EventClickClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickCloseAction))));
			((PhonePanelBase)(this)).u_UICallPhoneView = (CallPhoneView)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CallPhoneView>((string)("CallPhoneView")));
			((PhonePanelBase)(this)).u_UICallDuringPhoneView = (CallDuringPhoneView)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CallDuringPhoneView>((string)("CallDuringPhoneView")));
			((PhonePanelBase)(this)).u_UIScanView = (ScanView)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<ScanView>((string)("ScanView")));
			((PhonePanelBase)(this)).u_UILinkView = (LinkView)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<LinkView>((string)("LinkView")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((PhonePanelBase)(this)).u_EventClickClose)).Remove((UIEventHandleP0)(((PhonePanelBase)(this)).u_EventClickCloseHandle));
		}

		protected virtual void OnEventClickCloseAction()
		{
		}
	}
}
