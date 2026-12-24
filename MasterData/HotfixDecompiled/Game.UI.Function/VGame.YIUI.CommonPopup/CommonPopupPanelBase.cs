namespace VGame.YIUI.CommonPopup
{
	public abstract class CommonPopupPanelBase : BasePanel
	{
		public enum EPopupHeight
		{
			SmallPopup,
			MiddlePopup,
			BigPopup
		}

		public const string PkgName = "CommonPopup";

		public const string ResName = "CommonPopupPanel";

		public const string ResLoadPath = "VGameUI/CommonPopup/Prefabs/CommonPopupPanel.prefab";

		public static string ItemGroup = "VGameUI/CommonPopup/Prefabs/DependentRes/ItemGroup.prefab";

		public static string Item_CheckBoxPath = "VGameUI/Common/Prefabs/Item/Item_CheckBox.prefab";

		public static string Btn_Common_PopupPath = "VGameUI/Common/Prefabs/Item/Btn_Common_Popup.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)(0);

		public UIAnimationAdapter u_ComCommonPopupPanelUIAnimationAdapter { get; private set; }

		public UnityEngine.Animation u_ComCommonPopupPanelAnimation { get; private set; }

		public Image u_ComImageBlurImage { get; private set; }

		public UIStateBinder u_ComPopupHeight { get; private set; }

		public RectTransform u_ComBtn_CloseRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComOtherContentRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentSmallTipsTextMeshProUGUI { get; private set; }

		public YIUIPrefabSlot u_ComCheckBoxContentYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_CancelYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_ConfirmYIUIPrefabSlot { get; private set; }

		public Item_CheckBox u_UIItem_CheckBox { get; private set; }

		public Btn_Common_Popup u_UIBtn_Common_Popup_1 { get; private set; }

		public Btn_Common_Popup u_UIBtn_Common_Popup_2 { get; private set; }

		public List<Btn_Common_Popup> Btn_Common_PopupList { get; private set; }

		public UIEventP0 u_EventCancel { get; private set; }

		protected UIEventHandleP0 u_EventCancelHandle { get; private set; }

		public UIEventP0 u_EventConfirm { get; private set; }

		protected UIEventHandleP0 u_EventConfirmHandle { get; private set; }

		public UIEventP0 u_EventClose { get; private set; }

		protected UIEventHandleP0 u_EventCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(ItemGroup);
			lstRes.Add(Item_CheckBoxPath);
			lstRes.Add(Btn_Common_PopupPath);
		}

		protected sealed override void UIBind()
		{
			((CommonPopupPanelBase)(this)).u_ComCommonPopupPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCommonPopupPanelUIAnimationAdapter")));
			((CommonPopupPanelBase)(this)).u_ComCommonPopupPanelAnimation = (UnityEngine.Animation)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.Animation>((string)("u_ComCommonPopupPanelAnimation")));
			((CommonPopupPanelBase)(this)).u_ComImageBlurImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImageBlurImage")));
			((CommonPopupPanelBase)(this)).u_ComPopupHeight = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComPopupHeight")));
			((CommonPopupPanelBase)(this)).u_ComBtn_CloseRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_CloseRectTransform")));
			((CommonPopupPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((CommonPopupPanelBase)(this)).u_ComOtherContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComOtherContentRectTransform")));
			((CommonPopupPanelBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((CommonPopupPanelBase)(this)).u_ComTxt_ContentSmallTipsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentSmallTipsTextMeshProUGUI")));
			((CommonPopupPanelBase)(this)).u_ComCheckBoxContentYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComCheckBoxContentYIUIPrefabSlot")));
			((CommonPopupPanelBase)(this)).u_ComSlot_CancelYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_CancelYIUIPrefabSlot")));
			((CommonPopupPanelBase)(this)).u_ComSlot_ConfirmYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_ConfirmYIUIPrefabSlot")));
			((CommonPopupPanelBase)(this)).u_EventCancel = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventCancel")));
			((CommonPopupPanelBase)(this)).u_EventCancelHandle = (UIEventHandleP0)(((UIEventP0)(((CommonPopupPanelBase)(this)).u_EventCancel)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCancelAction))));
			((CommonPopupPanelBase)(this)).u_EventConfirm = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventConfirm")));
			((CommonPopupPanelBase)(this)).u_EventConfirmHandle = (UIEventHandleP0)(((UIEventP0)(((CommonPopupPanelBase)(this)).u_EventConfirm)).Add((UIEventDelegate)(new UIEventDelegate(OnEventConfirmAction))));
			((CommonPopupPanelBase)(this)).u_EventClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose")));
			((CommonPopupPanelBase)(this)).u_EventCloseHandle = (UIEventHandleP0)(((UIEventP0)(((CommonPopupPanelBase)(this)).u_EventClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseAction))));
			((CommonPopupPanelBase)(this)).u_UIItem_CheckBox = (Item_CheckBox)(YIUIFactory.InstantiateResetToFullScreen<Item_CheckBox>((RectTransform)(((CommonPopupPanelBase)(this)).u_ComCheckBoxContentYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_CheckBox"), (UIBase)(((CommonPopupPanelBase)(this)).u_UIItem_CheckBox));
			((CommonPopupPanelBase)(this)).u_ComCheckBoxContentYIUIPrefabSlot.rumTimeChildUIBase = ((CommonPopupPanelBase)(this)).u_UIItem_CheckBox;
			((UIBase)(((CommonPopupPanelBase)(this)).u_UIItem_CheckBox)).SetState((StateBindTreeNode)(((CommonPopupPanelBase)(this)).u_ComCheckBoxContentYIUIPrefabSlot.StateBindTreeNode));
			((CommonPopupPanelBase)(this)).u_UIBtn_Common_Popup_1 = (Btn_Common_Popup)(YIUIFactory.InstantiateResetToFullScreen<Btn_Common_Popup>((RectTransform)(((CommonPopupPanelBase)(this)).u_ComSlot_CancelYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Common_Popup_1"), (UIBase)(((CommonPopupPanelBase)(this)).u_UIBtn_Common_Popup_1));
			((CommonPopupPanelBase)(this)).u_ComSlot_CancelYIUIPrefabSlot.rumTimeChildUIBase = ((CommonPopupPanelBase)(this)).u_UIBtn_Common_Popup_1;
			((UIBase)(((CommonPopupPanelBase)(this)).u_UIBtn_Common_Popup_1)).SetState((StateBindTreeNode)(((CommonPopupPanelBase)(this)).u_ComSlot_CancelYIUIPrefabSlot.StateBindTreeNode));
			((CommonPopupPanelBase)(this)).u_UIBtn_Common_Popup_2 = (Btn_Common_Popup)(YIUIFactory.InstantiateResetToFullScreen<Btn_Common_Popup>((RectTransform)(((CommonPopupPanelBase)(this)).u_ComSlot_ConfirmYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Common_Popup_2"), (UIBase)(((CommonPopupPanelBase)(this)).u_UIBtn_Common_Popup_2));
			((CommonPopupPanelBase)(this)).u_ComSlot_ConfirmYIUIPrefabSlot.rumTimeChildUIBase = ((CommonPopupPanelBase)(this)).u_UIBtn_Common_Popup_2;
			((UIBase)(((CommonPopupPanelBase)(this)).u_UIBtn_Common_Popup_2)).SetState((StateBindTreeNode)(((CommonPopupPanelBase)(this)).u_ComSlot_ConfirmYIUIPrefabSlot.StateBindTreeNode));
			((CommonPopupPanelBase)(this)).Btn_Common_PopupList = (List<Btn_Common_Popup>)(new List<Btn_Common_Popup>(2)
			{
				((CommonPopupPanelBase)(this)).u_UIBtn_Common_Popup_1,
				((CommonPopupPanelBase)(this)).u_UIBtn_Common_Popup_2
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CommonPopupPanelBase)(this)).u_EventCancel)).Remove((UIEventHandleP0)(((CommonPopupPanelBase)(this)).u_EventCancelHandle));
			((UIEventP0)(((CommonPopupPanelBase)(this)).u_EventConfirm)).Remove((UIEventHandleP0)(((CommonPopupPanelBase)(this)).u_EventConfirmHandle));
			((UIEventP0)(((CommonPopupPanelBase)(this)).u_EventClose)).Remove((UIEventHandleP0)(((CommonPopupPanelBase)(this)).u_EventCloseHandle));
		}

		protected virtual void OnEventCancelAction()
		{
		}

		protected virtual void OnEventConfirmAction()
		{
		}

		protected virtual void OnEventCloseAction()
		{
		}

		public virtual void ApplyStatePopupHeight(EPopupHeight stateEnum)
		{
			((UIStateBinder)(((CommonPopupPanelBase)(this)).u_ComPopupHeight)).ApplyState(((int)stateEnum));
		}
	}
}
