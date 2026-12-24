namespace VGame.YIUI.ActivityCenter
{
	public abstract class Item_SevenLogin_3Base : BaseComponent
	{
		public enum ESelect
		{
			Select,
			UnSelect
		}

		public enum ECompleted
		{
			Completed,
			UnCompleted
		}

		public enum EStar
		{
			Star,
			UnStar
		}

		public enum EColor
		{
			Rarity_1,
			Rarity_2,
			Rarity_3,
			Rarity_4,
			Rarity_5
		}

		public const string PkgName = "ActivityCenter";

		public const string ResName = "Item_SevenLogin_3";

		public const string ResLoadPath = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_SevenLogin_3.prefab";

		public UIAnimationAdapter u_ComItem_SevenLogin_3UIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComSelect { get; private set; }

		public UIStateBinder u_ComCompleted { get; private set; }

		public UIStateBinder u_ComStar { get; private set; }

		public UIStateBinder u_ComColor { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public Image u_ComImg_ItemImage { get; private set; }

		public RectTransform u_ComQuantityRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_QuantityTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SevenLogin_3Base)(this)).u_ComItem_SevenLogin_3UIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_SevenLogin_3UIAnimationAdapter")));
			((Item_SevenLogin_3Base)(this)).u_ComSelect = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSelect")));
			((Item_SevenLogin_3Base)(this)).u_ComCompleted = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCompleted")));
			((Item_SevenLogin_3Base)(this)).u_ComStar = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComStar")));
			((Item_SevenLogin_3Base)(this)).u_ComColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComColor")));
			((Item_SevenLogin_3Base)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_SevenLogin_3Base)(this)).u_ComImg_ItemImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_ItemImage")));
			((Item_SevenLogin_3Base)(this)).u_ComQuantityRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComQuantityRectTransform")));
			((Item_SevenLogin_3Base)(this)).u_ComTxt_QuantityTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_QuantityTextMeshProUGUI")));
			((Item_SevenLogin_3Base)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Item_SevenLogin_3Base)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_SevenLogin_3Base)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_SevenLogin_3Base)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Item_SevenLogin_3Base)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}

		public virtual void ApplyStateSelect(ESelect stateEnum)
		{
			((UIStateBinder)(((Item_SevenLogin_3Base)(this)).u_ComSelect)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateCompleted(ECompleted stateEnum)
		{
			((UIStateBinder)(((Item_SevenLogin_3Base)(this)).u_ComCompleted)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateStar(EStar stateEnum)
		{
			((UIStateBinder)(((Item_SevenLogin_3Base)(this)).u_ComStar)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateColor(EColor stateEnum)
		{
			((UIStateBinder)(((Item_SevenLogin_3Base)(this)).u_ComColor)).ApplyState(((int)stateEnum));
		}
	}
}
