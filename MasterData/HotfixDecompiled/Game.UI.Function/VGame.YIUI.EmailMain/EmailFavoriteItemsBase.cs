namespace VGame.YIUI.EmailMain
{
	public abstract class EmailFavoriteItemsBase : BaseComponent
	{
		public const string PkgName = "EmailMain";

		public const string ResName = "EmailFavoriteItems";

		public const string ResLoadPath = "VGameUI/EmailMain/Prefabs/EmailFavoriteItems.prefab";

		public TextMeshProUGUI u_ComTxt_SelectTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_1TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TimeTextMeshProUGUI { get; private set; }

		public RectTransform u_ComIcon_TimeRectTransform { get; private set; }

		public RectTransform u_ComIcon_RedRectTransform { get; private set; }

		public RectTransform u_ComIcon_UnreadRectTransform { get; private set; }

		public RectTransform u_ComIcon_EmptyRectTransform { get; private set; }

		public UIButton u_ComEmail_NodeUIButton { get; private set; }

		public UIStateBinder u_ComSelectstateswitching { get; private set; }

		public UIStateBinder u_ComIcontypeswitching { get; private set; }

		public IconCollect_1 u_UIIconCollect_1 { get; private set; }

		public UIEventP0 u_EventSelect { get; private set; }

		protected UIEventHandleP0 u_EventSelectHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((EmailFavoriteItemsBase)(this)).u_ComTxt_SelectTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SelectTextMeshProUGUI")));
			((EmailFavoriteItemsBase)(this)).u_ComTxt_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_1TextMeshProUGUI")));
			((EmailFavoriteItemsBase)(this)).u_ComTxt_TimeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TimeTextMeshProUGUI")));
			((EmailFavoriteItemsBase)(this)).u_ComIcon_TimeRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIcon_TimeRectTransform")));
			((EmailFavoriteItemsBase)(this)).u_ComIcon_RedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIcon_RedRectTransform")));
			((EmailFavoriteItemsBase)(this)).u_ComIcon_UnreadRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIcon_UnreadRectTransform")));
			((EmailFavoriteItemsBase)(this)).u_ComIcon_EmptyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIcon_EmptyRectTransform")));
			((EmailFavoriteItemsBase)(this)).u_ComEmail_NodeUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComEmail_NodeUIButton")));
			((EmailFavoriteItemsBase)(this)).u_ComSelectstateswitching = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSelectstateswitching")));
			((EmailFavoriteItemsBase)(this)).u_ComIcontypeswitching = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIcontypeswitching")));
			((EmailFavoriteItemsBase)(this)).u_EventSelect = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSelect")));
			((EmailFavoriteItemsBase)(this)).u_EventSelectHandle = (UIEventHandleP0)(((UIEventP0)(((EmailFavoriteItemsBase)(this)).u_EventSelect)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSelectAction))));
			((EmailFavoriteItemsBase)(this)).u_UIIconCollect_1 = (IconCollect_1)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<IconCollect_1>((string)("IconCollect_1")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((EmailFavoriteItemsBase)(this)).u_EventSelect)).Remove((UIEventHandleP0)(((EmailFavoriteItemsBase)(this)).u_EventSelectHandle));
		}

		protected virtual void OnEventSelectAction()
		{
		}
	}
}
