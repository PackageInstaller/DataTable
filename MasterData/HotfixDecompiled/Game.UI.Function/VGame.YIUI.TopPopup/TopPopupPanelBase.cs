namespace VGame.YIUI.TopPopup
{
	public abstract class TopPopupPanelBase : BasePanel
	{
		public const string PkgName = "TopPopup";

		public const string ResName = "TopPopupPanel";

		public const string ResLoadPath = "VGameUI/TopPopup/Prefabs/TopPopupPanel.prefab";

		public static string Btn_Common_PopupPath = "VGameUI/Common/Prefabs/Item/Btn_Common_Popup.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)(0);

		public override EPanelOption PanelOption => (EPanelOption)(12);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 10000;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComTopPopupPanelUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public YIUIPrefabSlot u_ComSlot_CancelYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_ConfirmYIUIPrefabSlot { get; private set; }

		public Btn_Common_Popup u_UIBtn_Common_Popup_1 { get; private set; }

		public Btn_Common_Popup u_UIBtn_Common_Popup_2 { get; private set; }

		public List<Btn_Common_Popup> Btn_Common_PopupList { get; private set; }

		public UIEventP0 u_EventClose { get; private set; }

		protected UIEventHandleP0 u_EventCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Btn_Common_PopupPath);
		}

		protected sealed override void UIBind()
		{
			((TopPopupPanelBase)(this)).u_ComTopPopupPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComTopPopupPanelUIAnimationAdapter")));
			((TopPopupPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((TopPopupPanelBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((TopPopupPanelBase)(this)).u_ComSlot_CancelYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_CancelYIUIPrefabSlot")));
			((TopPopupPanelBase)(this)).u_ComSlot_ConfirmYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_ConfirmYIUIPrefabSlot")));
			((TopPopupPanelBase)(this)).u_EventClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose")));
			((TopPopupPanelBase)(this)).u_EventCloseHandle = (UIEventHandleP0)(((UIEventP0)(((TopPopupPanelBase)(this)).u_EventClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseAction))));
			((TopPopupPanelBase)(this)).u_UIBtn_Common_Popup_1 = (Btn_Common_Popup)(YIUIFactory.InstantiateResetToFullScreen<Btn_Common_Popup>((RectTransform)(((TopPopupPanelBase)(this)).u_ComSlot_CancelYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Common_Popup_1"), (UIBase)(((TopPopupPanelBase)(this)).u_UIBtn_Common_Popup_1));
			((TopPopupPanelBase)(this)).u_ComSlot_CancelYIUIPrefabSlot.rumTimeChildUIBase = ((TopPopupPanelBase)(this)).u_UIBtn_Common_Popup_1;
			((UIBase)(((TopPopupPanelBase)(this)).u_UIBtn_Common_Popup_1)).SetState((StateBindTreeNode)(((TopPopupPanelBase)(this)).u_ComSlot_CancelYIUIPrefabSlot.StateBindTreeNode));
			((TopPopupPanelBase)(this)).u_UIBtn_Common_Popup_2 = (Btn_Common_Popup)(YIUIFactory.InstantiateResetToFullScreen<Btn_Common_Popup>((RectTransform)(((TopPopupPanelBase)(this)).u_ComSlot_ConfirmYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Common_Popup_2"), (UIBase)(((TopPopupPanelBase)(this)).u_UIBtn_Common_Popup_2));
			((TopPopupPanelBase)(this)).u_ComSlot_ConfirmYIUIPrefabSlot.rumTimeChildUIBase = ((TopPopupPanelBase)(this)).u_UIBtn_Common_Popup_2;
			((UIBase)(((TopPopupPanelBase)(this)).u_UIBtn_Common_Popup_2)).SetState((StateBindTreeNode)(((TopPopupPanelBase)(this)).u_ComSlot_ConfirmYIUIPrefabSlot.StateBindTreeNode));
			((TopPopupPanelBase)(this)).Btn_Common_PopupList = (List<Btn_Common_Popup>)(new List<Btn_Common_Popup>(2)
			{
				((TopPopupPanelBase)(this)).u_UIBtn_Common_Popup_1,
				((TopPopupPanelBase)(this)).u_UIBtn_Common_Popup_2
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((TopPopupPanelBase)(this)).u_EventClose)).Remove((UIEventHandleP0)(((TopPopupPanelBase)(this)).u_EventCloseHandle));
		}

		protected virtual void OnEventCloseAction()
		{
		}
	}
}
