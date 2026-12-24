namespace VGame.YIUI.Common
{
	public abstract class Item_PreStrategyBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_PreStrategy";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_PreStrategy.prefab";

		public RectTransform u_ComNode_TipsRectTransform { get; private set; }

		public RectTransform u_ComTips_PreStrategy_InfoRectTransform { get; private set; }

		public RectTransform u_ComEtcRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTipsDescTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTipTitleTextMeshProUGUI { get; private set; }

		public PressBtn u_ComBg_TacticPressBtn { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_DecoTextMeshProUGUI { get; private set; }

		public YIUIPrefabSlot u_ComGameObjectYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_CoreLogic_2YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_CoreLogic_3YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_CoreLogic_4YIUIPrefabSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_ObtainedTextMeshProUGUI { get; private set; }

		public RectTransform u_ComItem_OmitRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public Item_CoreLogic u_UISlot_CoreLogic_1 { get; private set; }

		public Item_CoreLogic u_UISlot_CoreLogic_2 { get; private set; }

		public Item_CoreLogic u_UISlot_CoreLogic_3 { get; private set; }

		public Item_CoreLogic u_UISlot_CoreLogic_4 { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_PreStrategyBase)(this)).u_ComNode_TipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_TipsRectTransform")));
			((Item_PreStrategyBase)(this)).u_ComTips_PreStrategy_InfoRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTips_PreStrategy_InfoRectTransform")));
			((Item_PreStrategyBase)(this)).u_ComEtcRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEtcRectTransform")));
			((Item_PreStrategyBase)(this)).u_ComTipsDescTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTipsDescTextMeshProUGUI")));
			((Item_PreStrategyBase)(this)).u_ComTipTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTipTitleTextMeshProUGUI")));
			((Item_PreStrategyBase)(this)).u_ComBg_TacticPressBtn = (PressBtn)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<PressBtn>((string)("u_ComBg_TacticPressBtn")));
			((Item_PreStrategyBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_PreStrategyBase)(this)).u_ComTxt_DecoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DecoTextMeshProUGUI")));
			((Item_PreStrategyBase)(this)).u_ComGameObjectYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComGameObjectYIUIPrefabSlot")));
			((Item_PreStrategyBase)(this)).u_ComSlot_CoreLogic_2YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_CoreLogic_2YIUIPrefabSlot")));
			((Item_PreStrategyBase)(this)).u_ComSlot_CoreLogic_3YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_CoreLogic_3YIUIPrefabSlot")));
			((Item_PreStrategyBase)(this)).u_ComSlot_CoreLogic_4YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_CoreLogic_4YIUIPrefabSlot")));
			((Item_PreStrategyBase)(this)).u_ComTxt_ObtainedTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ObtainedTextMeshProUGUI")));
			((Item_PreStrategyBase)(this)).u_ComItem_OmitRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_OmitRectTransform")));
			((Item_PreStrategyBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Item_PreStrategyBase)(this)).u_UISlot_CoreLogic_1 = (Item_CoreLogic)(YIUIFactory.InstantiateResetToFullScreen<Item_CoreLogic>((RectTransform)(((Item_PreStrategyBase)(this)).u_ComGameObjectYIUIPrefabSlot.rectTransform)));
			((Item_PreStrategyBase)(this)).u_ComGameObjectYIUIPrefabSlot.rumTimeChildUIBase = ((Item_PreStrategyBase)(this)).u_UISlot_CoreLogic_1;
			((Item_PreStrategyBase)(this)).u_UISlot_CoreLogic_2 = (Item_CoreLogic)(YIUIFactory.InstantiateResetToFullScreen<Item_CoreLogic>((RectTransform)(((Item_PreStrategyBase)(this)).u_ComSlot_CoreLogic_2YIUIPrefabSlot.rectTransform)));
			((Item_PreStrategyBase)(this)).u_ComSlot_CoreLogic_2YIUIPrefabSlot.rumTimeChildUIBase = ((Item_PreStrategyBase)(this)).u_UISlot_CoreLogic_2;
			((Item_PreStrategyBase)(this)).u_UISlot_CoreLogic_3 = (Item_CoreLogic)(YIUIFactory.InstantiateResetToFullScreen<Item_CoreLogic>((RectTransform)(((Item_PreStrategyBase)(this)).u_ComSlot_CoreLogic_3YIUIPrefabSlot.rectTransform)));
			((Item_PreStrategyBase)(this)).u_ComSlot_CoreLogic_3YIUIPrefabSlot.rumTimeChildUIBase = ((Item_PreStrategyBase)(this)).u_UISlot_CoreLogic_3;
			((Item_PreStrategyBase)(this)).u_UISlot_CoreLogic_4 = (Item_CoreLogic)(YIUIFactory.InstantiateResetToFullScreen<Item_CoreLogic>((RectTransform)(((Item_PreStrategyBase)(this)).u_ComSlot_CoreLogic_4YIUIPrefabSlot.rectTransform)));
			((Item_PreStrategyBase)(this)).u_ComSlot_CoreLogic_4YIUIPrefabSlot.rumTimeChildUIBase = ((Item_PreStrategyBase)(this)).u_UISlot_CoreLogic_4;
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
