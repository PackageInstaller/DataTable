namespace VGame.YIUI.VtuberBlessMain
{
	public abstract class MyBlessingsViewBase : BaseView
	{
		public const string PkgName = "VtuberBlessMain";

		public const string ResName = "MyBlessingsView";

		public const string ResLoadPath = "VGameUI/VtuberBlessMain/Prefabs/MyBlessingsView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public UIAnimationAdapter u_ComMyBlessingsViewUIAnimationAdapter { get; private set; }

		public DanmakuPanel u_ComDanmakuPanelDanmakuPanel { get; private set; }

		public RectTransform u_ComEmptyRectTransform { get; private set; }

		public RectTransform u_ComHeadRectTransform { get; private set; }

		public Image u_ComImg_RoleImage { get; private set; }

		public RectTransform u_ComNoHeadRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TipsTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ToWhoTextMeshProUGUI { get; private set; }

		public TMP_InputField u_ComInputFieldTMP_InputField { get; private set; }

		public TextMeshProUGUI u_ComWordCountTxtTextMeshProUGUI { get; private set; }

		public Image u_ComBtn_SendImage { get; private set; }

		public UIButton u_ComBtn_SendUIButton { get; private set; }

		public Image u_ComImg_IconShadowImage { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public RectTransform u_ComNode_SwitchPopupRectTransform { get; private set; }

		public Item_Festival_Resource u_UIItem_Festival_Resource { get; private set; }

		public Item_Festival_BlessingFlow u_UIItem_Festival_BlessingFlow { get; private set; }

		public Item_Festival_BlessingFlow u_UIItem_Festival_BlessingFlow_1 { get; private set; }

		public Item_Festival_BlessingFlow u_UIItem_Festival_BlessingFlow_2 { get; private set; }

		public Item_EmptyState u_UIItem_EmptyState { get; private set; }

		public Popup_Festival_SwitchList u_UIPopup_Festival_SwitchList { get; private set; }

		public List<Item_Festival_BlessingFlow> Item_Festival_BlessingFlowList { get; private set; }

		public UIEventP0 u_EventClickSwitchRoleBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickSwitchRoleBtnHandle { get; private set; }

		public UIEventP0 u_EventClickSendBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickSendBtnHandle { get; private set; }

		public UIEventP0 u_EventClickSelectRoleBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickSelectRoleBtnHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((MyBlessingsViewBase)(this)).u_ComMyBlessingsViewUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComMyBlessingsViewUIAnimationAdapter")));
			((MyBlessingsViewBase)(this)).u_ComDanmakuPanelDanmakuPanel = (DanmakuPanel)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<DanmakuPanel>((string)("u_ComDanmakuPanelDanmakuPanel")));
			((MyBlessingsViewBase)(this)).u_ComEmptyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEmptyRectTransform")));
			((MyBlessingsViewBase)(this)).u_ComHeadRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComHeadRectTransform")));
			((MyBlessingsViewBase)(this)).u_ComImg_RoleImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_RoleImage")));
			((MyBlessingsViewBase)(this)).u_ComNoHeadRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNoHeadRectTransform")));
			((MyBlessingsViewBase)(this)).u_ComTxt_TipsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TipsTextMeshProUGUI")));
			((MyBlessingsViewBase)(this)).u_ComTxt_ToWhoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ToWhoTextMeshProUGUI")));
			((MyBlessingsViewBase)(this)).u_ComInputFieldTMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInputFieldTMP_InputField")));
			((MyBlessingsViewBase)(this)).u_ComWordCountTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComWordCountTxtTextMeshProUGUI")));
			((MyBlessingsViewBase)(this)).u_ComBtn_SendImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBtn_SendImage")));
			((MyBlessingsViewBase)(this)).u_ComBtn_SendUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_SendUIButton")));
			((MyBlessingsViewBase)(this)).u_ComImg_IconShadowImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconShadowImage")));
			((MyBlessingsViewBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((MyBlessingsViewBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((MyBlessingsViewBase)(this)).u_ComNode_SwitchPopupRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_SwitchPopupRectTransform")));
			((MyBlessingsViewBase)(this)).u_EventClickSwitchRoleBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickSwitchRoleBtn")));
			((MyBlessingsViewBase)(this)).u_EventClickSwitchRoleBtnHandle = (UIEventHandleP0)(((UIEventP0)(((MyBlessingsViewBase)(this)).u_EventClickSwitchRoleBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickSwitchRoleBtnAction))));
			((MyBlessingsViewBase)(this)).u_EventClickSendBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickSendBtn")));
			((MyBlessingsViewBase)(this)).u_EventClickSendBtnHandle = (UIEventHandleP0)(((UIEventP0)(((MyBlessingsViewBase)(this)).u_EventClickSendBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickSendBtnAction))));
			((MyBlessingsViewBase)(this)).u_EventClickSelectRoleBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickSelectRoleBtn")));
			((MyBlessingsViewBase)(this)).u_EventClickSelectRoleBtnHandle = (UIEventHandleP0)(((UIEventP0)(((MyBlessingsViewBase)(this)).u_EventClickSelectRoleBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickSelectRoleBtnAction))));
			((MyBlessingsViewBase)(this)).u_UIItem_Festival_Resource = (Item_Festival_Resource)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Festival_Resource>((string)("Item_Festival_Resource")));
			((MyBlessingsViewBase)(this)).u_UIItem_Festival_BlessingFlow = (Item_Festival_BlessingFlow)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Festival_BlessingFlow>((string)("Item_Festival_BlessingFlow")));
			((MyBlessingsViewBase)(this)).u_UIItem_Festival_BlessingFlow_1 = (Item_Festival_BlessingFlow)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Festival_BlessingFlow>((string)("Item_Festival_BlessingFlow_1")));
			((MyBlessingsViewBase)(this)).u_UIItem_Festival_BlessingFlow_2 = (Item_Festival_BlessingFlow)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Festival_BlessingFlow>((string)("Item_Festival_BlessingFlow_2")));
			((MyBlessingsViewBase)(this)).u_UIItem_EmptyState = (Item_EmptyState)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_EmptyState>((string)("Item_EmptyState")));
			((MyBlessingsViewBase)(this)).u_UIPopup_Festival_SwitchList = (Popup_Festival_SwitchList)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Popup_Festival_SwitchList>((string)("Popup_Festival_SwitchList")));
			((MyBlessingsViewBase)(this)).Item_Festival_BlessingFlowList = (List<Item_Festival_BlessingFlow>)(new List<Item_Festival_BlessingFlow>(3)
			{
				((MyBlessingsViewBase)(this)).u_UIItem_Festival_BlessingFlow,
				((MyBlessingsViewBase)(this)).u_UIItem_Festival_BlessingFlow_1,
				((MyBlessingsViewBase)(this)).u_UIItem_Festival_BlessingFlow_2
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((MyBlessingsViewBase)(this)).u_EventClickSwitchRoleBtn)).Remove((UIEventHandleP0)(((MyBlessingsViewBase)(this)).u_EventClickSwitchRoleBtnHandle));
			((UIEventP0)(((MyBlessingsViewBase)(this)).u_EventClickSendBtn)).Remove((UIEventHandleP0)(((MyBlessingsViewBase)(this)).u_EventClickSendBtnHandle));
			((UIEventP0)(((MyBlessingsViewBase)(this)).u_EventClickSelectRoleBtn)).Remove((UIEventHandleP0)(((MyBlessingsViewBase)(this)).u_EventClickSelectRoleBtnHandle));
		}

		protected virtual void OnEventClickSwitchRoleBtnAction()
		{
		}

		protected virtual void OnEventClickSendBtnAction()
		{
		}

		protected virtual void OnEventClickSelectRoleBtnAction()
		{
		}
	}
}
