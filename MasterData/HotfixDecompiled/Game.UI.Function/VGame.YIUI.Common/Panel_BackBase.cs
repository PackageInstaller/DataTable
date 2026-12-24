namespace VGame.YIUI.Common
{
	public abstract class Panel_BackBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Panel_Back";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Panel_Back.prefab";

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public RectTransform u_ComBtn_BackRectTransform { get; private set; }

		public RectTransform u_ComBtn_HomeRectTransform { get; private set; }

		public YIUIPrefabSlot u_ComSlot_MenuYIUIPrefabSlot { get; private set; }

		public RectTransform u_ComTitleRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public Btn_Menu u_UIBtn_Menu { get; private set; }

		public UIEventP0 u_EventBack { get; private set; }

		protected UIEventHandleP0 u_EventBackHandle { get; private set; }

		public UIEventP0 u_EventHome { get; private set; }

		protected UIEventHandleP0 u_EventHomeHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Panel_BackBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Panel_BackBase)(this)).u_ComBtn_BackRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_BackRectTransform")));
			((Panel_BackBase)(this)).u_ComBtn_HomeRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_HomeRectTransform")));
			((Panel_BackBase)(this)).u_ComSlot_MenuYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_MenuYIUIPrefabSlot")));
			((Panel_BackBase)(this)).u_ComTitleRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTitleRectTransform")));
			((Panel_BackBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Panel_BackBase)(this)).u_EventBack = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBack")));
			((Panel_BackBase)(this)).u_EventBackHandle = (UIEventHandleP0)(((UIEventP0)(((Panel_BackBase)(this)).u_EventBack)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBackAction))));
			((Panel_BackBase)(this)).u_EventHome = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventHome")));
			((Panel_BackBase)(this)).u_EventHomeHandle = (UIEventHandleP0)(((UIEventP0)(((Panel_BackBase)(this)).u_EventHome)).Add((UIEventDelegate)(new UIEventDelegate(OnEventHomeAction))));
			((Panel_BackBase)(this)).u_UIBtn_Menu = (Btn_Menu)(YIUIFactory.InstantiateResetToFullScreen<Btn_Menu>((RectTransform)(((Panel_BackBase)(this)).u_ComSlot_MenuYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Menu"), (UIBase)(((Panel_BackBase)(this)).u_UIBtn_Menu));
			((Panel_BackBase)(this)).u_ComSlot_MenuYIUIPrefabSlot.rumTimeChildUIBase = ((Panel_BackBase)(this)).u_UIBtn_Menu;
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Panel_BackBase)(this)).u_EventBack)).Remove((UIEventHandleP0)(((Panel_BackBase)(this)).u_EventBackHandle));
			((UIEventP0)(((Panel_BackBase)(this)).u_EventHome)).Remove((UIEventHandleP0)(((Panel_BackBase)(this)).u_EventHomeHandle));
		}

		protected virtual void OnEventBackAction()
		{
		}

		protected virtual void OnEventHomeAction()
		{
		}
	}
}
