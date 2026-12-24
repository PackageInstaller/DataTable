namespace VGame.YIUI.Common
{
	public abstract class Item_PreStrategy_2Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_PreStrategy_2";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_PreStrategy_2.prefab";

		public PressBtn u_ComBg_TacticPressBtn { get; private set; }

		public TextMeshProUGUI u_ComTxt_DecoTextMeshProUGUI { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public YIUIPrefabSlot u_ComGameObjectYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_CoreLogic_2YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_CoreLogic_3YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_CoreLogic_4YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_CoreLogic_5YIUIPrefabSlot { get; private set; }

		public RectTransform u_ComItem_OmitRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ObtainedTextMeshProUGUI { get; private set; }

		public RectTransform u_ComTips_PreStrategy_InfoRectTransform { get; private set; }

		public RectTransform u_ComNode_TipsRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTipTitleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComDescRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTipsDescTextMeshProUGUI { get; private set; }

		public RectTransform u_ComEtcRectTransform { get; private set; }

		public StrategyTipsColumn u_ComTipsColumnStrategyTipsColumn { get; private set; }

		public ScrollRect u_ComTipsScrollScrollRect { get; private set; }

		public Button u_ComTipsDismissButton { get; private set; }

		public Item_CoreLogic_Small u_UIItem_CoreLogic_Small_1 { get; private set; }

		public Item_CoreLogic_Small u_UIItem_CoreLogic_Small_2 { get; private set; }

		public Item_CoreLogic_Small u_UIItem_CoreLogic_Small_3 { get; private set; }

		public Item_CoreLogic_Small u_UIItem_CoreLogic_Small_4 { get; private set; }

		public Item_CoreLogic_Small u_UIItem_CoreLogic_Small_5 { get; private set; }

		public List<Item_CoreLogic_Small> Item_CoreLogic_SmallList { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_PreStrategy_2Base)(this)).u_ComBg_TacticPressBtn = (PressBtn)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<PressBtn>((string)("u_ComBg_TacticPressBtn")));
			((Item_PreStrategy_2Base)(this)).u_ComTxt_DecoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DecoTextMeshProUGUI")));
			((Item_PreStrategy_2Base)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_PreStrategy_2Base)(this)).u_ComGameObjectYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComGameObjectYIUIPrefabSlot")));
			((Item_PreStrategy_2Base)(this)).u_ComSlot_CoreLogic_2YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_CoreLogic_2YIUIPrefabSlot")));
			((Item_PreStrategy_2Base)(this)).u_ComSlot_CoreLogic_3YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_CoreLogic_3YIUIPrefabSlot")));
			((Item_PreStrategy_2Base)(this)).u_ComSlot_CoreLogic_4YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_CoreLogic_4YIUIPrefabSlot")));
			((Item_PreStrategy_2Base)(this)).u_ComSlot_CoreLogic_5YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_CoreLogic_5YIUIPrefabSlot")));
			((Item_PreStrategy_2Base)(this)).u_ComItem_OmitRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_OmitRectTransform")));
			((Item_PreStrategy_2Base)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Item_PreStrategy_2Base)(this)).u_ComTxt_ObtainedTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ObtainedTextMeshProUGUI")));
			((Item_PreStrategy_2Base)(this)).u_ComTips_PreStrategy_InfoRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTips_PreStrategy_InfoRectTransform")));
			((Item_PreStrategy_2Base)(this)).u_ComNode_TipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_TipsRectTransform")));
			((Item_PreStrategy_2Base)(this)).u_ComTipTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTipTitleTextMeshProUGUI")));
			((Item_PreStrategy_2Base)(this)).u_ComDescRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComDescRectTransform")));
			((Item_PreStrategy_2Base)(this)).u_ComTipsDescTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTipsDescTextMeshProUGUI")));
			((Item_PreStrategy_2Base)(this)).u_ComEtcRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEtcRectTransform")));
			((Item_PreStrategy_2Base)(this)).u_ComTipsColumnStrategyTipsColumn = (StrategyTipsColumn)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<StrategyTipsColumn>((string)("u_ComTipsColumnStrategyTipsColumn")));
			((Item_PreStrategy_2Base)(this)).u_ComTipsScrollScrollRect = (ScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ScrollRect>((string)("u_ComTipsScrollScrollRect")));
			((Item_PreStrategy_2Base)(this)).u_ComTipsDismissButton = (Button)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Button>((string)("u_ComTipsDismissButton")));
			((Item_PreStrategy_2Base)(this)).u_UIItem_CoreLogic_Small_1 = (Item_CoreLogic_Small)(YIUIFactory.InstantiateResetToFullScreen<Item_CoreLogic_Small>((RectTransform)(((Item_PreStrategy_2Base)(this)).u_ComGameObjectYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_CoreLogic_Small_1"), (UIBase)(((Item_PreStrategy_2Base)(this)).u_UIItem_CoreLogic_Small_1));
			((Item_PreStrategy_2Base)(this)).u_ComGameObjectYIUIPrefabSlot.rumTimeChildUIBase = ((Item_PreStrategy_2Base)(this)).u_UIItem_CoreLogic_Small_1;
			((Item_PreStrategy_2Base)(this)).u_UIItem_CoreLogic_Small_2 = (Item_CoreLogic_Small)(YIUIFactory.InstantiateResetToFullScreen<Item_CoreLogic_Small>((RectTransform)(((Item_PreStrategy_2Base)(this)).u_ComSlot_CoreLogic_2YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_CoreLogic_Small_2"), (UIBase)(((Item_PreStrategy_2Base)(this)).u_UIItem_CoreLogic_Small_2));
			((Item_PreStrategy_2Base)(this)).u_ComSlot_CoreLogic_2YIUIPrefabSlot.rumTimeChildUIBase = ((Item_PreStrategy_2Base)(this)).u_UIItem_CoreLogic_Small_2;
			((Item_PreStrategy_2Base)(this)).u_UIItem_CoreLogic_Small_3 = (Item_CoreLogic_Small)(YIUIFactory.InstantiateResetToFullScreen<Item_CoreLogic_Small>((RectTransform)(((Item_PreStrategy_2Base)(this)).u_ComSlot_CoreLogic_3YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_CoreLogic_Small_3"), (UIBase)(((Item_PreStrategy_2Base)(this)).u_UIItem_CoreLogic_Small_3));
			((Item_PreStrategy_2Base)(this)).u_ComSlot_CoreLogic_3YIUIPrefabSlot.rumTimeChildUIBase = ((Item_PreStrategy_2Base)(this)).u_UIItem_CoreLogic_Small_3;
			((Item_PreStrategy_2Base)(this)).u_UIItem_CoreLogic_Small_4 = (Item_CoreLogic_Small)(YIUIFactory.InstantiateResetToFullScreen<Item_CoreLogic_Small>((RectTransform)(((Item_PreStrategy_2Base)(this)).u_ComSlot_CoreLogic_4YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_CoreLogic_Small_4"), (UIBase)(((Item_PreStrategy_2Base)(this)).u_UIItem_CoreLogic_Small_4));
			((Item_PreStrategy_2Base)(this)).u_ComSlot_CoreLogic_4YIUIPrefabSlot.rumTimeChildUIBase = ((Item_PreStrategy_2Base)(this)).u_UIItem_CoreLogic_Small_4;
			((Item_PreStrategy_2Base)(this)).u_UIItem_CoreLogic_Small_5 = (Item_CoreLogic_Small)(YIUIFactory.InstantiateResetToFullScreen<Item_CoreLogic_Small>((RectTransform)(((Item_PreStrategy_2Base)(this)).u_ComSlot_CoreLogic_5YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_CoreLogic_Small_5"), (UIBase)(((Item_PreStrategy_2Base)(this)).u_UIItem_CoreLogic_Small_5));
			((Item_PreStrategy_2Base)(this)).u_ComSlot_CoreLogic_5YIUIPrefabSlot.rumTimeChildUIBase = ((Item_PreStrategy_2Base)(this)).u_UIItem_CoreLogic_Small_5;
			((Item_PreStrategy_2Base)(this)).Item_CoreLogic_SmallList = (List<Item_CoreLogic_Small>)(new List<Item_CoreLogic_Small>(5)
			{
				((Item_PreStrategy_2Base)(this)).u_UIItem_CoreLogic_Small_1,
				((Item_PreStrategy_2Base)(this)).u_UIItem_CoreLogic_Small_2,
				((Item_PreStrategy_2Base)(this)).u_UIItem_CoreLogic_Small_3,
				((Item_PreStrategy_2Base)(this)).u_UIItem_CoreLogic_Small_4,
				((Item_PreStrategy_2Base)(this)).u_UIItem_CoreLogic_Small_5
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
