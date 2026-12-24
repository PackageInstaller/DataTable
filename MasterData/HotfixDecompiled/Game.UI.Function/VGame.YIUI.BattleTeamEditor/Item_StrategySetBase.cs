namespace VGame.YIUI.BattleTeamEditor
{
	public abstract class Item_StrategySetBase : BaseComponent
	{
		public enum EIconStyle
		{
			会心,
			闪避,
			破招,
			格挡
		}

		public enum EIntelligence
		{
			NotObtained,
			Obtained,
			Unknown
		}

		public const string PkgName = "BattleTeamEditor";

		public const string ResName = "Item_StrategySet";

		public const string ResLoadPath = "VGameUI/BattleTeamEditor/Prefabs/DependentRes/Item/Item_StrategySet.prefab";

		public RectTransform u_ComItem_StrategySetRectTransform { get; private set; }

		public UIStateBinder u_ComItem_StrategySetUIStateBinder { get; private set; }

		public Animator u_ComItem_StrategySetAnimator { get; private set; }

		public UIStateBinder u_ComIntelligence { get; private set; }

		public TextMeshProUGUI u_ComTxt_CurAttrTextMeshProUGUI { get; private set; }

		public Image u_ComIcon_StrategyImage { get; private set; }

		public RectTransform u_ComImg_Arrow_GreenRectTransform { get; private set; }

		public RectTransform u_ComImg_Arrow_RedRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_Strategy_NameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComNotObtainedRectTransform { get; private set; }

		public RectTransform u_ComStrategy_ListRectTransform { get; private set; }

		public RectTransform u_ComBtn_ContainerRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_BtnDesTextMeshProUGUI { get; private set; }

		public Item_CoreLogic_Small u_UIItem_CoreLogic_Small_1 { get; private set; }

		public Item_CoreLogic_Small u_UIItem_CoreLogic_Small_2 { get; private set; }

		public Item_CoreLogic_Small u_UIItem_CoreLogic_Small_3 { get; private set; }

		public Item_CoreLogic_Small u_UIItem_CoreLogic_Small_4 { get; private set; }

		public Item_CoreLogic_Small u_UIItem_CoreLogic_Small_5 { get; private set; }

		public List<Item_CoreLogic_Small> Item_CoreLogic_SmallList { get; private set; }

		public UIEventP0 u_EventBtn_Container { get; private set; }

		protected UIEventHandleP0 u_EventBtn_ContainerHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_StrategySetBase)(this)).u_ComItem_StrategySetRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_StrategySetRectTransform")));
			((Item_StrategySetBase)(this)).u_ComItem_StrategySetUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_StrategySetUIStateBinder")));
			((Item_StrategySetBase)(this)).u_ComItem_StrategySetAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_StrategySetAnimator")));
			((Item_StrategySetBase)(this)).u_ComIntelligence = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIntelligence")));
			((Item_StrategySetBase)(this)).u_ComTxt_CurAttrTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CurAttrTextMeshProUGUI")));
			((Item_StrategySetBase)(this)).u_ComIcon_StrategyImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIcon_StrategyImage")));
			((Item_StrategySetBase)(this)).u_ComImg_Arrow_GreenRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_Arrow_GreenRectTransform")));
			((Item_StrategySetBase)(this)).u_ComImg_Arrow_RedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_Arrow_RedRectTransform")));
			((Item_StrategySetBase)(this)).u_ComTxt_Strategy_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Strategy_NameTextMeshProUGUI")));
			((Item_StrategySetBase)(this)).u_ComNotObtainedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNotObtainedRectTransform")));
			((Item_StrategySetBase)(this)).u_ComStrategy_ListRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComStrategy_ListRectTransform")));
			((Item_StrategySetBase)(this)).u_ComBtn_ContainerRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_ContainerRectTransform")));
			((Item_StrategySetBase)(this)).u_ComTxt_BtnDesTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_BtnDesTextMeshProUGUI")));
			((Item_StrategySetBase)(this)).u_EventBtn_Container = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtn_Container")));
			((Item_StrategySetBase)(this)).u_EventBtn_ContainerHandle = (UIEventHandleP0)(((UIEventP0)(((Item_StrategySetBase)(this)).u_EventBtn_Container)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtn_ContainerAction))));
			((Item_StrategySetBase)(this)).u_UIItem_CoreLogic_Small_1 = (Item_CoreLogic_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CoreLogic_Small>((string)("Item_CoreLogic_Small_1")));
			((Item_StrategySetBase)(this)).u_UIItem_CoreLogic_Small_2 = (Item_CoreLogic_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CoreLogic_Small>((string)("Item_CoreLogic_Small_2")));
			((Item_StrategySetBase)(this)).u_UIItem_CoreLogic_Small_3 = (Item_CoreLogic_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CoreLogic_Small>((string)("Item_CoreLogic_Small_3")));
			((Item_StrategySetBase)(this)).u_UIItem_CoreLogic_Small_4 = (Item_CoreLogic_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CoreLogic_Small>((string)("Item_CoreLogic_Small_4")));
			((Item_StrategySetBase)(this)).u_UIItem_CoreLogic_Small_5 = (Item_CoreLogic_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CoreLogic_Small>((string)("Item_CoreLogic_Small_5")));
			((Item_StrategySetBase)(this)).Item_CoreLogic_SmallList = (List<Item_CoreLogic_Small>)(new List<Item_CoreLogic_Small>(5)
			{
				((Item_StrategySetBase)(this)).u_UIItem_CoreLogic_Small_1,
				((Item_StrategySetBase)(this)).u_UIItem_CoreLogic_Small_2,
				((Item_StrategySetBase)(this)).u_UIItem_CoreLogic_Small_3,
				((Item_StrategySetBase)(this)).u_UIItem_CoreLogic_Small_4,
				((Item_StrategySetBase)(this)).u_UIItem_CoreLogic_Small_5
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_StrategySetBase)(this)).u_EventBtn_Container)).Remove((UIEventHandleP0)(((Item_StrategySetBase)(this)).u_EventBtn_ContainerHandle));
		}

		protected virtual void OnEventBtn_ContainerAction()
		{
		}

		public virtual void ApplyStateIconStyle(EIconStyle stateEnum)
		{
			((UIStateBinder)(((Item_StrategySetBase)(this)).u_ComItem_StrategySetUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIntelligence(EIntelligence stateEnum)
		{
			((UIStateBinder)(((Item_StrategySetBase)(this)).u_ComIntelligence)).ApplyState(((int)stateEnum));
		}
	}
}
