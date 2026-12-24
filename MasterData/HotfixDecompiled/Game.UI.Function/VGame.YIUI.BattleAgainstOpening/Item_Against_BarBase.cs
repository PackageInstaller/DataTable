namespace VGame.YIUI.BattleAgainstOpening
{
	public abstract class Item_Against_BarBase : BaseComponent
	{
		public const string PkgName = "BattleAgainstOpening";

		public const string ResName = "Item_Against_Bar";

		public const string ResLoadPath = "VGameUI/BattleAgainstOpening/Prefabs/DependentRes/Item_Against_Bar.prefab";

		public YIUIPrefabSlot u_ComSlot_Item_IndicatorYIUIPrefabSlot { get; private set; }

		public Animator u_ComItem_Against_BarAnimator { get; private set; }

		public UIDataValueFloat u_DataMineBarValue { get; private set; }

		public UIDataValueFloat u_DataEnemyBarValue { get; private set; }

		public UIDataValueInt u_DataMineScore { get; private set; }

		public UIDataValueInt u_DataEnemyScore { get; private set; }

		public Item_Indicator u_UISlot_Item_Indicator { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Against_BarBase)(this)).u_ComSlot_Item_IndicatorYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Item_IndicatorYIUIPrefabSlot")));
			((Item_Against_BarBase)(this)).u_ComItem_Against_BarAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_Against_BarAnimator")));
			((Item_Against_BarBase)(this)).u_DataMineBarValue = (UIDataValueFloat)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueFloat>((string)("u_DataMineBarValue")));
			((Item_Against_BarBase)(this)).u_DataEnemyBarValue = (UIDataValueFloat)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueFloat>((string)("u_DataEnemyBarValue")));
			((Item_Against_BarBase)(this)).u_DataMineScore = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataMineScore")));
			((Item_Against_BarBase)(this)).u_DataEnemyScore = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataEnemyScore")));
			((Item_Against_BarBase)(this)).u_UISlot_Item_Indicator = (Item_Indicator)(YIUIFactory.InstantiateResetToFullScreen<Item_Indicator>((RectTransform)(((Item_Against_BarBase)(this)).u_ComSlot_Item_IndicatorYIUIPrefabSlot.rectTransform)));
			((Item_Against_BarBase)(this)).u_ComSlot_Item_IndicatorYIUIPrefabSlot.rumTimeChildUIBase = ((Item_Against_BarBase)(this)).u_UISlot_Item_Indicator;
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
