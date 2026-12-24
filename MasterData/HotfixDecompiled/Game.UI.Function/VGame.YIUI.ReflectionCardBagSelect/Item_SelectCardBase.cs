namespace VGame.YIUI.ReflectionCardBagSelect
{
	public abstract class Item_SelectCardBase : BaseComponent
	{
		public const string PkgName = "ReflectionCardBagSelect";

		public const string ResName = "Item_SelectCard";

		public const string ResLoadPath = "VGameUI/ReflectionCardBagSelect/Prefabs/DependentRes/Item_SelectCard.prefab";

		public UIStateBinder u_ComItem_ReflectionCardBlueBagTagUIStateBinder { get; private set; }

		public UIStateBinder u_ComItem_ReflectionCardBlueBagUIStateBinder { get; private set; }

		public RectTransform u_ComNode_LayoutRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public RectTransform u_ComPoint_1RectTransform { get; private set; }

		public RectTransform u_ComPoint_2RectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI_1 { get; private set; }

		public RectTransform u_ComPoint_3RectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI_2 { get; private set; }

		public RectTransform u_ComPoint_4RectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI_3 { get; private set; }

		public RectTransform u_ComPoint_5RectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI_4 { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI_5 { get; private set; }

		public Animator u_ComNode_NormalLeftAnimator { get; private set; }

		public Animator u_ComItem_ReflectionCardBlueBagAnimator { get; private set; }

		public Item_Excard_6 u_UIItem_AwardCard_5 { get; private set; }

		public Item_Excard_6 u_UIItem_AwardCard_4 { get; private set; }

		public Item_Excard_6 u_UIItem_AwardCard_3 { get; private set; }

		public Item_Excard_6 u_UIItem_AwardCard_2 { get; private set; }

		public Item_Excard_6 u_UIItem_AwardCard_1 { get; private set; }

		public List<Item_Excard_6> Item_Excard_6List { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SelectCardBase)(this)).u_ComItem_ReflectionCardBlueBagTagUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_ReflectionCardBlueBagTagUIStateBinder")));
			((Item_SelectCardBase)(this)).u_ComItem_ReflectionCardBlueBagUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_ReflectionCardBlueBagUIStateBinder")));
			((Item_SelectCardBase)(this)).u_ComNode_LayoutRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_LayoutRectTransform")));
			((Item_SelectCardBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_SelectCardBase)(this)).u_ComPoint_1RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPoint_1RectTransform")));
			((Item_SelectCardBase)(this)).u_ComPoint_2RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPoint_2RectTransform")));
			((Item_SelectCardBase)(this)).u_ComTxt_NumTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI_1")));
			((Item_SelectCardBase)(this)).u_ComPoint_3RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPoint_3RectTransform")));
			((Item_SelectCardBase)(this)).u_ComTxt_NumTextMeshProUGUI_2 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI_2")));
			((Item_SelectCardBase)(this)).u_ComPoint_4RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPoint_4RectTransform")));
			((Item_SelectCardBase)(this)).u_ComTxt_NumTextMeshProUGUI_3 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI_3")));
			((Item_SelectCardBase)(this)).u_ComPoint_5RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPoint_5RectTransform")));
			((Item_SelectCardBase)(this)).u_ComTxt_NumTextMeshProUGUI_4 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI_4")));
			((Item_SelectCardBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_SelectCardBase)(this)).u_ComTxt_NumTextMeshProUGUI_5 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI_5")));
			((Item_SelectCardBase)(this)).u_ComNode_NormalLeftAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComNode_NormalLeftAnimator")));
			((Item_SelectCardBase)(this)).u_ComItem_ReflectionCardBlueBagAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_ReflectionCardBlueBagAnimator")));
			((Item_SelectCardBase)(this)).u_UIItem_AwardCard_5 = (Item_Excard_6)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Excard_6>((string)("Item_AwardCard_5")));
			((Item_SelectCardBase)(this)).u_UIItem_AwardCard_4 = (Item_Excard_6)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Excard_6>((string)("Item_AwardCard_4")));
			((Item_SelectCardBase)(this)).u_UIItem_AwardCard_3 = (Item_Excard_6)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Excard_6>((string)("Item_AwardCard_3")));
			((Item_SelectCardBase)(this)).u_UIItem_AwardCard_2 = (Item_Excard_6)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Excard_6>((string)("Item_AwardCard_2")));
			((Item_SelectCardBase)(this)).u_UIItem_AwardCard_1 = (Item_Excard_6)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Excard_6>((string)("Item_AwardCard_1")));
			((Item_SelectCardBase)(this)).Item_Excard_6List = (List<Item_Excard_6>)(new List<Item_Excard_6>(5)
			{
				((Item_SelectCardBase)(this)).u_UIItem_AwardCard_5,
				((Item_SelectCardBase)(this)).u_UIItem_AwardCard_4,
				((Item_SelectCardBase)(this)).u_UIItem_AwardCard_3,
				((Item_SelectCardBase)(this)).u_UIItem_AwardCard_2,
				((Item_SelectCardBase)(this)).u_UIItem_AwardCard_1
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
