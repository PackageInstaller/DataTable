namespace VGame.YIUI.ActivityCenter
{
	public abstract class Item_SevenLogin_1Base : BaseComponent
	{
		public enum EItemRarity
		{
			rarity_1,
			rarity_2,
			rarity_3,
			rarity_4,
			rarity_5
		}

		public enum ERewardState
		{
			Normal,
			Get,
			Got
		}

		public const string PkgName = "ActivityCenter";

		public const string ResName = "Item_SevenLogin_1";

		public const string ResLoadPath = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_SevenLogin_1.prefab";

		public UIStateBinder u_ComItemRarity { get; private set; }

		public UIStateBinder u_ComRewardState { get; private set; }

		public UIAnimationAdapter u_ComItem_SevenLogin_1UIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public Image u_ComImg_ItemImage { get; private set; }

		public RectTransform u_ComSelectedRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_LabelTextMeshProUGUI { get; private set; }

		public RectTransform u_ComQuantityRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_QuantityTextMeshProUGUI { get; private set; }

		public RectTransform u_ComGotRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_Num_1TextMeshProUGUI { get; private set; }

		public Image u_ComImg_Item_1Image { get; private set; }

		public RectTransform u_ComQuantity_1RectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_Quantity_1TextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SevenLogin_1Base)(this)).u_ComItemRarity = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItemRarity")));
			((Item_SevenLogin_1Base)(this)).u_ComRewardState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComRewardState")));
			((Item_SevenLogin_1Base)(this)).u_ComItem_SevenLogin_1UIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_SevenLogin_1UIAnimationAdapter")));
			((Item_SevenLogin_1Base)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_SevenLogin_1Base)(this)).u_ComImg_ItemImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_ItemImage")));
			((Item_SevenLogin_1Base)(this)).u_ComSelectedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSelectedRectTransform")));
			((Item_SevenLogin_1Base)(this)).u_ComTxt_LabelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LabelTextMeshProUGUI")));
			((Item_SevenLogin_1Base)(this)).u_ComQuantityRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComQuantityRectTransform")));
			((Item_SevenLogin_1Base)(this)).u_ComTxt_QuantityTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_QuantityTextMeshProUGUI")));
			((Item_SevenLogin_1Base)(this)).u_ComGotRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComGotRectTransform")));
			((Item_SevenLogin_1Base)(this)).u_ComTxt_Num_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Num_1TextMeshProUGUI")));
			((Item_SevenLogin_1Base)(this)).u_ComImg_Item_1Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Item_1Image")));
			((Item_SevenLogin_1Base)(this)).u_ComQuantity_1RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComQuantity_1RectTransform")));
			((Item_SevenLogin_1Base)(this)).u_ComTxt_Quantity_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Quantity_1TextMeshProUGUI")));
			((Item_SevenLogin_1Base)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Item_SevenLogin_1Base)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_SevenLogin_1Base)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_SevenLogin_1Base)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Item_SevenLogin_1Base)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}

		public virtual void ApplyStateItemRarity(EItemRarity stateEnum)
		{
			((UIStateBinder)(((Item_SevenLogin_1Base)(this)).u_ComItemRarity)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateRewardState(ERewardState stateEnum)
		{
			((UIStateBinder)(((Item_SevenLogin_1Base)(this)).u_ComRewardState)).ApplyState(((int)stateEnum));
		}
	}
}
