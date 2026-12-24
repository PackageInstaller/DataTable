namespace VGame.YIUI.EmailMain
{
	public abstract class ItemEmailBase : BaseComponent
	{
		public const string PkgName = "EmailMain";

		public const string ResName = "ItemEmail";

		public const string ResLoadPath = "VGameUI/EmailMain/Prefabs/ItemEmail.prefab";

		public TextMeshProUGUI u_ComTitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_1TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TimeTextMeshProUGUI { get; private set; }

		public RectTransform u_ComIcon_TimeRectTransform { get; private set; }

		public RectTransform u_ComIcon_RedRectTransform { get; private set; }

		public RectTransform u_ComIcon_UnreadRectTransform { get; private set; }

		public RectTransform u_ComIcon_EmptyRectTransform { get; private set; }

		public Image u_ComImgBgImage { get; private set; }

		public UIButton u_ComEmail_NodeUIButton { get; private set; }

		public UIStateBinder u_ComBgstateswitching { get; private set; }

		public UIStateBinder u_ComIconstyleswitching { get; private set; }

		public IconCollect u_UIIconCollect { get; private set; }

		public IconCollect_1 u_UIIconCollect_1 { get; private set; }

		public UIEventP0 u_EventSelect { get; private set; }

		protected UIEventHandleP0 u_EventSelectHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((ItemEmailBase)(this)).u_ComTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTitleTextMeshProUGUI")));
			((ItemEmailBase)(this)).u_ComTxt_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_1TextMeshProUGUI")));
			((ItemEmailBase)(this)).u_ComTxt_TimeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TimeTextMeshProUGUI")));
			((ItemEmailBase)(this)).u_ComIcon_TimeRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIcon_TimeRectTransform")));
			((ItemEmailBase)(this)).u_ComIcon_RedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIcon_RedRectTransform")));
			((ItemEmailBase)(this)).u_ComIcon_UnreadRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIcon_UnreadRectTransform")));
			((ItemEmailBase)(this)).u_ComIcon_EmptyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIcon_EmptyRectTransform")));
			((ItemEmailBase)(this)).u_ComImgBgImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImgBgImage")));
			((ItemEmailBase)(this)).u_ComEmail_NodeUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComEmail_NodeUIButton")));
			((ItemEmailBase)(this)).u_ComBgstateswitching = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBgstateswitching")));
			((ItemEmailBase)(this)).u_ComIconstyleswitching = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIconstyleswitching")));
			((ItemEmailBase)(this)).u_EventSelect = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSelect")));
			((ItemEmailBase)(this)).u_EventSelectHandle = (UIEventHandleP0)(((UIEventP0)(((ItemEmailBase)(this)).u_EventSelect)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSelectAction))));
			((ItemEmailBase)(this)).u_UIIconCollect = (IconCollect)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<IconCollect>((string)("IconCollect")));
			((ItemEmailBase)(this)).u_UIIconCollect_1 = (IconCollect_1)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<IconCollect_1>((string)("IconCollect_1")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((ItemEmailBase)(this)).u_EventSelect)).Remove((UIEventHandleP0)(((ItemEmailBase)(this)).u_EventSelectHandle));
		}

		protected virtual void OnEventSelectAction()
		{
		}
	}
}
