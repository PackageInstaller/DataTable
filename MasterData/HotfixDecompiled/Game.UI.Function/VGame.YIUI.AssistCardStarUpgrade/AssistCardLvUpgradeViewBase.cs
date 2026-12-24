namespace VGame.YIUI.AssistCardStarUpgrade
{
	public abstract class AssistCardLvUpgradeViewBase : BaseView
	{
		public const string PkgName = "AssistCardStarUpgrade";

		public const string ResName = "AssistCardLvUpgradeView";

		public const string ResLoadPath = "VGameUI/AssistCardStarUpgrade/Prefabs/AssistCardLvUpgradeView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EViewWindowType ViewWindowType => (EViewWindowType)ExprUtility.Multiply((-1691519837), (0));

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public RectTransform u_ComArrowRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_Lv_BeforeTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Lv_AfterTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Lv_Before_MidTextMeshProUGUI { get; private set; }

		public YIUIMatchUIElementSlot u_ComAdditional_ListYIUIMatchUIElementSlot_1 { get; private set; }

		public RectTransform u_ComImg_ShadowRectTransform { get; private set; }

		public Panel_ExpBar u_UIPanel_ExpBar { get; private set; }

		public Item_CommonItem_Big u_UIItem_CommonItem_Big { get; private set; }

		public Item_CommonItem_Big u_UIItem_CommonItem_Big_1 { get; private set; }

		public Item_LevelTenLabel u_UIItem_LevelTenLabel { get; private set; }

		public Item_CardEffect u_UIItem_CardEffect { get; private set; }

		public List<Item_CommonItem_Big> Item_CommonItem_BigList { get; private set; }

		protected sealed override void UIBind()
		{
			((AssistCardLvUpgradeViewBase)(this)).u_ComArrowRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComArrowRectTransform")));
			((AssistCardLvUpgradeViewBase)(this)).u_ComTxt_Lv_BeforeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Lv_BeforeTextMeshProUGUI")));
			((AssistCardLvUpgradeViewBase)(this)).u_ComTxt_Lv_AfterTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Lv_AfterTextMeshProUGUI")));
			((AssistCardLvUpgradeViewBase)(this)).u_ComTxt_Lv_Before_MidTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Lv_Before_MidTextMeshProUGUI")));
			((AssistCardLvUpgradeViewBase)(this)).u_ComAdditional_ListYIUIMatchUIElementSlot_1 = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComAdditional_ListYIUIMatchUIElementSlot_1")));
			((AssistCardLvUpgradeViewBase)(this)).u_ComImg_ShadowRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_ShadowRectTransform")));
			((AssistCardLvUpgradeViewBase)(this)).u_UIPanel_ExpBar = (Panel_ExpBar)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_ExpBar>((string)("Panel_ExpBar")));
			((AssistCardLvUpgradeViewBase)(this)).u_UIItem_CommonItem_Big = (Item_CommonItem_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CommonItem_Big>((string)("Item_CommonItem_Big")));
			((AssistCardLvUpgradeViewBase)(this)).u_UIItem_CommonItem_Big_1 = (Item_CommonItem_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CommonItem_Big>((string)("Item_CommonItem_Big_1")));
			((AssistCardLvUpgradeViewBase)(this)).u_UIItem_LevelTenLabel = (Item_LevelTenLabel)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_LevelTenLabel>((string)("Item_LevelTenLabel")));
			((AssistCardLvUpgradeViewBase)(this)).u_UIItem_CardEffect = (Item_CardEffect)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CardEffect>((string)("Item_CardEffect")));
			((AssistCardLvUpgradeViewBase)(this)).Item_CommonItem_BigList = (List<Item_CommonItem_Big>)(new List<Item_CommonItem_Big>(2)
			{
				((AssistCardLvUpgradeViewBase)(this)).u_UIItem_CommonItem_Big,
				((AssistCardLvUpgradeViewBase)(this)).u_UIItem_CommonItem_Big_1
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
