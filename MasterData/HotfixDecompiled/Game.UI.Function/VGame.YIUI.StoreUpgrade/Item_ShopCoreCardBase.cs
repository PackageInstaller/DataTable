namespace VGame.YIUI.StoreUpgrade
{
	public abstract class Item_ShopCoreCardBase : BaseComponent
	{
		public enum ETypeColor
		{
			White,
			Green,
			Blue,
			Purple,
			Yellow
		}

		public const string PkgName = "StoreUpgrade";

		public const string ResName = "Item_ShopCoreCard";

		public const string ResLoadPath = "VGameUI/StoreUpgrade/Prefabs/DependentRes/Item_ShopCoreCard.prefab";

		public UIStateBinder u_ComTypeColor { get; private set; }

		public Image u_ComIconImage { get; private set; }

		public TextMeshProUGUI u_ComText_NameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_PtTextMeshProUGUI { get; private set; }

		public YIUIPrefabSlot u_ComSlot_RefCardIconYIUIPrefabSlot { get; private set; }

		public RectTransform u_ComCarryRectTransform { get; private set; }

		public RectTransform u_ComSelectedRectTransform { get; private set; }

		public Item_RefCardIcon_1 u_UIItem_RefCardIcon_1 { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ShopCoreCardBase)(this)).u_ComTypeColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTypeColor")));
			((Item_ShopCoreCardBase)(this)).u_ComIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIconImage")));
			((Item_ShopCoreCardBase)(this)).u_ComText_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_NameTextMeshProUGUI")));
			((Item_ShopCoreCardBase)(this)).u_ComText_PtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_PtTextMeshProUGUI")));
			((Item_ShopCoreCardBase)(this)).u_ComSlot_RefCardIconYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_RefCardIconYIUIPrefabSlot")));
			((Item_ShopCoreCardBase)(this)).u_ComCarryRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCarryRectTransform")));
			((Item_ShopCoreCardBase)(this)).u_ComSelectedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSelectedRectTransform")));
			((Item_ShopCoreCardBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Item_ShopCoreCardBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_ShopCoreCardBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
			((Item_ShopCoreCardBase)(this)).u_UIItem_RefCardIcon_1 = (Item_RefCardIcon_1)(YIUIFactory.InstantiateResetToFullScreen<Item_RefCardIcon_1>((RectTransform)(((Item_ShopCoreCardBase)(this)).u_ComSlot_RefCardIconYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_RefCardIcon_1"), (UIBase)(((Item_ShopCoreCardBase)(this)).u_UIItem_RefCardIcon_1));
			((Item_ShopCoreCardBase)(this)).u_ComSlot_RefCardIconYIUIPrefabSlot.rumTimeChildUIBase = ((Item_ShopCoreCardBase)(this)).u_UIItem_RefCardIcon_1;
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_ShopCoreCardBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Item_ShopCoreCardBase)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}

		public virtual void ApplyStateTypeColor(ETypeColor stateEnum)
		{
			((UIStateBinder)(((Item_ShopCoreCardBase)(this)).u_ComTypeColor)).ApplyState(((int)stateEnum));
		}
	}
}
