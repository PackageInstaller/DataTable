namespace VGame.YIUI.Common
{
	public abstract class CommonPopupBase : BaseComponent
	{
		public enum EPopupHeight
		{
			SmallPopup,
			MiddlePopup,
			BigPopup
		}

		public const string PkgName = "Common";

		public const string ResName = "CommonPopup";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/CommonPopup.prefab";

		public RectTransform u_ComCommonPopupRectTransform { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UIButton u_ComBtn_BackgroundCloseUIButton { get; private set; }

		public UIStateBinder u_ComPopupHeight { get; private set; }

		public UIButton u_ComBtn_CloseUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComOtherContentRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Content_1TextMeshProUGUI { get; private set; }

		public YIUIPrefabSlot u_ComCheckBoxContentYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComGameObjectYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComGameObject_1YIUIPrefabSlot { get; private set; }

		public Item_Resource u_UIItem_Resource { get; private set; }

		public Item_Resource u_UIItem_Resource_1 { get; private set; }

		public Item_Resource u_UIItem_Resource_2 { get; private set; }

		public List<Item_Resource> Item_ResourceList { get; private set; }

		public Item_CheckBox u_UIItem_CheckBox { get; private set; }

		public Btn_Common_Popup u_UIBtn_Common_Popup_1 { get; private set; }

		public Btn_Common_Popup u_UIBtn_Common_Popup_2 { get; private set; }

		public List<Btn_Common_Popup> Btn_Common_PopupList { get; private set; }

		public UIEventP0 u_EventClose { get; private set; }

		protected UIEventHandleP0 u_EventCloseHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((CommonPopupBase)(this)).u_ComCommonPopupRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCommonPopupRectTransform")));
			((CommonPopupBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((CommonPopupBase)(this)).u_ComBtn_BackgroundCloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_BackgroundCloseUIButton")));
			((CommonPopupBase)(this)).u_ComPopupHeight = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComPopupHeight")));
			((CommonPopupBase)(this)).u_ComBtn_CloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CloseUIButton")));
			((CommonPopupBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((CommonPopupBase)(this)).u_ComOtherContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComOtherContentRectTransform")));
			((CommonPopupBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((CommonPopupBase)(this)).u_ComTxt_Content_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Content_1TextMeshProUGUI")));
			((CommonPopupBase)(this)).u_ComCheckBoxContentYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComCheckBoxContentYIUIPrefabSlot")));
			((CommonPopupBase)(this)).u_ComGameObjectYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComGameObjectYIUIPrefabSlot")));
			((CommonPopupBase)(this)).u_ComGameObject_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComGameObject_1YIUIPrefabSlot")));
			((CommonPopupBase)(this)).u_EventClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose")));
			((CommonPopupBase)(this)).u_EventCloseHandle = (UIEventHandleP0)(((UIEventP0)(((CommonPopupBase)(this)).u_EventClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseAction))));
			((CommonPopupBase)(this)).u_UIItem_Resource = (Item_Resource)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Resource>((string)("Item_Resource")));
			((CommonPopupBase)(this)).u_UIItem_Resource_1 = (Item_Resource)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Resource>((string)("Item_Resource_1")));
			((CommonPopupBase)(this)).u_UIItem_Resource_2 = (Item_Resource)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Resource>((string)("Item_Resource_2")));
			((CommonPopupBase)(this)).Item_ResourceList = (List<Item_Resource>)(new List<Item_Resource>(3)
			{
				((CommonPopupBase)(this)).u_UIItem_Resource,
				((CommonPopupBase)(this)).u_UIItem_Resource_1,
				((CommonPopupBase)(this)).u_UIItem_Resource_2
			});
			((CommonPopupBase)(this)).u_UIItem_CheckBox = (Item_CheckBox)(YIUIFactory.InstantiateResetToFullScreen<Item_CheckBox>((RectTransform)(((CommonPopupBase)(this)).u_ComCheckBoxContentYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_CheckBox"), (UIBase)(((CommonPopupBase)(this)).u_UIItem_CheckBox));
			((CommonPopupBase)(this)).u_ComCheckBoxContentYIUIPrefabSlot.rumTimeChildUIBase = ((CommonPopupBase)(this)).u_UIItem_CheckBox;
			((CommonPopupBase)(this)).u_UIBtn_Common_Popup_1 = (Btn_Common_Popup)(YIUIFactory.InstantiateResetToFullScreen<Btn_Common_Popup>((RectTransform)(((CommonPopupBase)(this)).u_ComGameObjectYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Common_Popup_1"), (UIBase)(((CommonPopupBase)(this)).u_UIBtn_Common_Popup_1));
			((CommonPopupBase)(this)).u_ComGameObjectYIUIPrefabSlot.rumTimeChildUIBase = ((CommonPopupBase)(this)).u_UIBtn_Common_Popup_1;
			((CommonPopupBase)(this)).u_UIBtn_Common_Popup_2 = (Btn_Common_Popup)(YIUIFactory.InstantiateResetToFullScreen<Btn_Common_Popup>((RectTransform)(((CommonPopupBase)(this)).u_ComGameObject_1YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Common_Popup_2"), (UIBase)(((CommonPopupBase)(this)).u_UIBtn_Common_Popup_2));
			((CommonPopupBase)(this)).u_ComGameObject_1YIUIPrefabSlot.rumTimeChildUIBase = ((CommonPopupBase)(this)).u_UIBtn_Common_Popup_2;
			((CommonPopupBase)(this)).Btn_Common_PopupList = (List<Btn_Common_Popup>)(new List<Btn_Common_Popup>(2)
			{
				((CommonPopupBase)(this)).u_UIBtn_Common_Popup_1,
				((CommonPopupBase)(this)).u_UIBtn_Common_Popup_2
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CommonPopupBase)(this)).u_EventClose)).Remove((UIEventHandleP0)(((CommonPopupBase)(this)).u_EventCloseHandle));
		}

		protected virtual void OnEventCloseAction()
		{
		}

		public virtual void ApplyStatePopupHeight(EPopupHeight stateEnum)
		{
			((UIStateBinder)(((CommonPopupBase)(this)).u_ComPopupHeight)).ApplyState(((int)stateEnum));
		}
	}
}
