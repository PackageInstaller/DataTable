namespace VGame.YIUI.Common
{
	public abstract class Item_CommonRoundBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_CommonRound";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_CommonRound.prefab";

		public Image u_ComImg_IconImage { get; private set; }

		public TextMeshProUGUI u_ComR1ContentTextMeshProUGUI { get; private set; }

		public RectTransform u_ComR1TipsRectTransform { get; private set; }

		public RectTransform u_ComR1collapsRectTransform { get; private set; }

		public TextMeshProUGUI u_ComR1TipsTxtTextMeshProUGUI { get; private set; }

		public RectTransform u_ComBtn_DetailRectTransform { get; private set; }

		public Animator u_ComItem_CommonRoundAnimator { get; private set; }

		public UIButton u_ComItem_Round1UIButton { get; private set; }

		public UIButton u_ComBtn_DetailUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_RoundTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_RoundTextMeshProUGUI_1 { get; private set; }

		public UIEventP0 u_EventShow_Tips { get; private set; }

		protected UIEventHandleP0 u_EventShow_TipsHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CommonRoundBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_CommonRoundBase)(this)).u_ComR1ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComR1ContentTextMeshProUGUI")));
			((Item_CommonRoundBase)(this)).u_ComR1TipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComR1TipsRectTransform")));
			((Item_CommonRoundBase)(this)).u_ComR1collapsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComR1collapsRectTransform")));
			((Item_CommonRoundBase)(this)).u_ComR1TipsTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComR1TipsTxtTextMeshProUGUI")));
			((Item_CommonRoundBase)(this)).u_ComBtn_DetailRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_DetailRectTransform")));
			((Item_CommonRoundBase)(this)).u_ComItem_CommonRoundAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_CommonRoundAnimator")));
			((Item_CommonRoundBase)(this)).u_ComItem_Round1UIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComItem_Round1UIButton")));
			((Item_CommonRoundBase)(this)).u_ComBtn_DetailUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_DetailUIButton")));
			((Item_CommonRoundBase)(this)).u_ComTxt_RoundTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RoundTextMeshProUGUI")));
			((Item_CommonRoundBase)(this)).u_ComTxt_RoundTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RoundTextMeshProUGUI_1")));
			((Item_CommonRoundBase)(this)).u_EventShow_Tips = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventShow_Tips")));
			((Item_CommonRoundBase)(this)).u_EventShow_TipsHandle = (UIEventHandleP0)(((UIEventP0)(((Item_CommonRoundBase)(this)).u_EventShow_Tips)).Add((UIEventDelegate)(new UIEventDelegate(OnEventShow_TipsAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_CommonRoundBase)(this)).u_EventShow_Tips)).Remove((UIEventHandleP0)(((Item_CommonRoundBase)(this)).u_EventShow_TipsHandle));
		}

		protected virtual void OnEventShow_TipsAction()
		{
		}
	}
}
