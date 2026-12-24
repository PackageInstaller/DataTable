namespace VGame.YIUI.BoardEditorPanel
{
	public abstract class Item_TacticBase : BaseComponent
	{
		public enum EFlip
		{
			Blue,
			Red
		}

		public enum EIIntelligence
		{
			Nomal,
			Empty,
			Unavailable
		}

		public const string PkgName = "BoardEditorPanel";

		public const string ResName = "Item_Tactic";

		public const string ResLoadPath = "VGameUI/BoardEditorPanel/Prefabs/Item_Tactic.prefab";

		public UIStateBinder u_ComFlip { get; private set; }

		public UIStateBinder u_ComIIntelligence { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ObtainedTextMeshProUGUI { get; private set; }

		public RectTransform u_ComItem_OmitRectTransform { get; private set; }

		public RectTransform u_ComRightRectTransform { get; private set; }

		public RectTransform u_ComImg_MaskRectTransform { get; private set; }

		public RectTransform u_ComTips_PreStrategy_InfoRectTransform { get; private set; }

		public RectTransform u_ComNode_TipsRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTipTitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTipsDescTextMeshProUGUI { get; private set; }

		public StrategyTipsColumn u_ComTipsColumnStrategyTipsColumn { get; private set; }

		public ScrollRect u_ComTipsScrollScrollRect { get; private set; }

		public Button u_ComTipsDismissButton { get; private set; }

		public Item_RefCardIcon_3 u_UIIcon { get; private set; }

		public Item_CoreLogic u_UIItem_CoreLogic1 { get; private set; }

		public Item_CoreLogic u_UIItem_CoreLogic2 { get; private set; }

		public Item_CoreLogic u_UIItem_CoreLogic3 { get; private set; }

		public Item_CoreLogic u_UIItem_CoreLogic4 { get; private set; }

		public Item_CoreLogic u_UIItem_CoreLogic5 { get; private set; }

		public Item_CoreLogic_Small u_UIItem_CoreLogic_Small { get; private set; }

		public Item_CoreLogic_Small u_UIItem_CoreLogic_Small_1 { get; private set; }

		public Item_CoreLogic_Small u_UIItem_CoreLogic_Small_2 { get; private set; }

		public Item_CoreLogic_Small u_UIItem_CoreLogic_Small_3 { get; private set; }

		public Item_CoreLogic_Small u_UIItem_CoreLogic_Small_4 { get; private set; }

		public Item_FeatureDesc u_UIItem_FeatureDesc { get; private set; }

		public List<Item_CoreLogic> Item_CoreLogicList { get; private set; }

		public List<Item_CoreLogic_Small> Item_CoreLogic_SmallList { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_TacticBase)(this)).u_ComFlip = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComFlip")));
			((Item_TacticBase)(this)).u_ComIIntelligence = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIIntelligence")));
			((Item_TacticBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Item_TacticBase)(this)).u_ComTxt_ObtainedTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ObtainedTextMeshProUGUI")));
			((Item_TacticBase)(this)).u_ComItem_OmitRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_OmitRectTransform")));
			((Item_TacticBase)(this)).u_ComRightRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRightRectTransform")));
			((Item_TacticBase)(this)).u_ComImg_MaskRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_MaskRectTransform")));
			((Item_TacticBase)(this)).u_ComTips_PreStrategy_InfoRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTips_PreStrategy_InfoRectTransform")));
			((Item_TacticBase)(this)).u_ComNode_TipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_TipsRectTransform")));
			((Item_TacticBase)(this)).u_ComTipTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTipTitleTextMeshProUGUI")));
			((Item_TacticBase)(this)).u_ComTipsDescTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTipsDescTextMeshProUGUI")));
			((Item_TacticBase)(this)).u_ComTipsColumnStrategyTipsColumn = (StrategyTipsColumn)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<StrategyTipsColumn>((string)("u_ComTipsColumnStrategyTipsColumn")));
			((Item_TacticBase)(this)).u_ComTipsScrollScrollRect = (ScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ScrollRect>((string)("u_ComTipsScrollScrollRect")));
			((Item_TacticBase)(this)).u_ComTipsDismissButton = (Button)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Button>((string)("u_ComTipsDismissButton")));
			((Item_TacticBase)(this)).u_UIIcon = (Item_RefCardIcon_3)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_RefCardIcon_3>((string)("Icon")));
			((Item_TacticBase)(this)).u_UIItem_CoreLogic1 = (Item_CoreLogic)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CoreLogic>((string)("Item_CoreLogic1")));
			((Item_TacticBase)(this)).u_UIItem_CoreLogic2 = (Item_CoreLogic)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CoreLogic>((string)("Item_CoreLogic2")));
			((Item_TacticBase)(this)).u_UIItem_CoreLogic3 = (Item_CoreLogic)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CoreLogic>((string)("Item_CoreLogic3")));
			((Item_TacticBase)(this)).u_UIItem_CoreLogic4 = (Item_CoreLogic)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CoreLogic>((string)("Item_CoreLogic4")));
			((Item_TacticBase)(this)).u_UIItem_CoreLogic5 = (Item_CoreLogic)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CoreLogic>((string)("Item_CoreLogic5")));
			((Item_TacticBase)(this)).u_UIItem_CoreLogic_Small = (Item_CoreLogic_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CoreLogic_Small>((string)("Item_CoreLogic_Small")));
			((Item_TacticBase)(this)).u_UIItem_CoreLogic_Small_1 = (Item_CoreLogic_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CoreLogic_Small>((string)("Item_CoreLogic_Small_1")));
			((Item_TacticBase)(this)).u_UIItem_CoreLogic_Small_2 = (Item_CoreLogic_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CoreLogic_Small>((string)("Item_CoreLogic_Small_2")));
			((Item_TacticBase)(this)).u_UIItem_CoreLogic_Small_3 = (Item_CoreLogic_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CoreLogic_Small>((string)("Item_CoreLogic_Small_3")));
			((Item_TacticBase)(this)).u_UIItem_CoreLogic_Small_4 = (Item_CoreLogic_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CoreLogic_Small>((string)("Item_CoreLogic_Small_4")));
			((Item_TacticBase)(this)).u_UIItem_FeatureDesc = (Item_FeatureDesc)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_FeatureDesc>((string)("Item_FeatureDesc")));
			((Item_TacticBase)(this)).Item_CoreLogicList = (List<Item_CoreLogic>)(new List<Item_CoreLogic>(5)
			{
				((Item_TacticBase)(this)).u_UIItem_CoreLogic1,
				((Item_TacticBase)(this)).u_UIItem_CoreLogic2,
				((Item_TacticBase)(this)).u_UIItem_CoreLogic3,
				((Item_TacticBase)(this)).u_UIItem_CoreLogic4,
				((Item_TacticBase)(this)).u_UIItem_CoreLogic5
			});
			((Item_TacticBase)(this)).Item_CoreLogic_SmallList = (List<Item_CoreLogic_Small>)(new List<Item_CoreLogic_Small>(5)
			{
				((Item_TacticBase)(this)).u_UIItem_CoreLogic_Small,
				((Item_TacticBase)(this)).u_UIItem_CoreLogic_Small_1,
				((Item_TacticBase)(this)).u_UIItem_CoreLogic_Small_2,
				((Item_TacticBase)(this)).u_UIItem_CoreLogic_Small_3,
				((Item_TacticBase)(this)).u_UIItem_CoreLogic_Small_4
			});
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateFlip(EFlip stateEnum)
		{
			((UIStateBinder)(((Item_TacticBase)(this)).u_ComFlip)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIIntelligence(EIIntelligence stateEnum)
		{
			((UIStateBinder)(((Item_TacticBase)(this)).u_ComIIntelligence)).ApplyState(((int)stateEnum));
		}
	}
}
