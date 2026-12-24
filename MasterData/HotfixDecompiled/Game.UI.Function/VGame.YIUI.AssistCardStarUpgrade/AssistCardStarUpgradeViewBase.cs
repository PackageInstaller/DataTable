namespace VGame.YIUI.AssistCardStarUpgrade
{
	public abstract class AssistCardStarUpgradeViewBase : BaseView
	{
		public enum EMaterial
		{
			Two,
			One
		}

		public const string PkgName = "AssistCardStarUpgrade";

		public const string ResName = "AssistCardStarUpgradeView";

		public const string ResLoadPath = "VGameUI/AssistCardStarUpgrade/Prefabs/AssistCardStarUpgradeView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public UIStateBinder u_ComMaterial { get; private set; }

		public RectTransform u_ComPnl_KeySkillsRectTransform { get; private set; }

		public RectTransform u_ComPnl_EnergyRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_EnergyTextMeshProUGUI_1 { get; private set; }

		public TextMeshProUGUI u_ComTxt_EnergyTextMeshProUGUI { get; private set; }

		public Panel_ExpBar u_UIPanel_ExpBar { get; private set; }

		public Item_LayoutStar u_UIItem_LayoutStar { get; private set; }

		public Item_LayoutStar u_UIItem_LayoutStar_1 { get; private set; }

		public Item_CommonItem_1_Big u_UIItem_CommonItem_1_Big { get; private set; }

		public Item_CommonItem_1_Big u_UIItem_CommonItem_1_Big_1 { get; private set; }

		public Item_CardEffect u_UIItem_CardEffect { get; private set; }

		public PowerProgress20 u_UIPowerProgress20 { get; private set; }

		public PowerProgress40 u_UIPowerProgress40 { get; private set; }

		public List<Item_LayoutStar> Item_LayoutStarList { get; private set; }

		public List<Item_CommonItem_1_Big> Item_CommonItem_1_BigList { get; private set; }

		protected sealed override void UIBind()
		{
			((AssistCardStarUpgradeViewBase)(this)).u_ComMaterial = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComMaterial")));
			((AssistCardStarUpgradeViewBase)(this)).u_ComPnl_KeySkillsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_KeySkillsRectTransform")));
			((AssistCardStarUpgradeViewBase)(this)).u_ComPnl_EnergyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_EnergyRectTransform")));
			((AssistCardStarUpgradeViewBase)(this)).u_ComTxt_EnergyTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_EnergyTextMeshProUGUI_1")));
			((AssistCardStarUpgradeViewBase)(this)).u_ComTxt_EnergyTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_EnergyTextMeshProUGUI")));
			((AssistCardStarUpgradeViewBase)(this)).u_UIPanel_ExpBar = (Panel_ExpBar)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_ExpBar>((string)("Panel_ExpBar")));
			((AssistCardStarUpgradeViewBase)(this)).u_UIItem_LayoutStar = (Item_LayoutStar)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_LayoutStar>((string)("Item_LayoutStar")));
			((AssistCardStarUpgradeViewBase)(this)).u_UIItem_LayoutStar_1 = (Item_LayoutStar)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_LayoutStar>((string)("Item_LayoutStar_1")));
			((AssistCardStarUpgradeViewBase)(this)).u_UIItem_CommonItem_1_Big = (Item_CommonItem_1_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CommonItem_1_Big>((string)("Item_CommonItem_1_Big")));
			((AssistCardStarUpgradeViewBase)(this)).u_UIItem_CommonItem_1_Big_1 = (Item_CommonItem_1_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CommonItem_1_Big>((string)("Item_CommonItem_1_Big_1")));
			((AssistCardStarUpgradeViewBase)(this)).u_UIItem_CardEffect = (Item_CardEffect)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CardEffect>((string)("Item_CardEffect")));
			((AssistCardStarUpgradeViewBase)(this)).u_UIPowerProgress20 = (PowerProgress20)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<PowerProgress20>((string)("PowerProgress20")));
			((AssistCardStarUpgradeViewBase)(this)).u_UIPowerProgress40 = (PowerProgress40)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<PowerProgress40>((string)("PowerProgress40")));
			((AssistCardStarUpgradeViewBase)(this)).Item_LayoutStarList = (List<Item_LayoutStar>)(new List<Item_LayoutStar>(2)
			{
				((AssistCardStarUpgradeViewBase)(this)).u_UIItem_LayoutStar,
				((AssistCardStarUpgradeViewBase)(this)).u_UIItem_LayoutStar_1
			});
			((AssistCardStarUpgradeViewBase)(this)).Item_CommonItem_1_BigList = (List<Item_CommonItem_1_Big>)(new List<Item_CommonItem_1_Big>(2)
			{
				((AssistCardStarUpgradeViewBase)(this)).u_UIItem_CommonItem_1_Big,
				((AssistCardStarUpgradeViewBase)(this)).u_UIItem_CommonItem_1_Big_1
			});
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateMaterial(EMaterial stateEnum)
		{
			((UIStateBinder)(((AssistCardStarUpgradeViewBase)(this)).u_ComMaterial)).ApplyState(((int)stateEnum));
		}
	}
}
