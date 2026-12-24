namespace VGame.YIUI.BattleAgainstEnding
{
	public abstract class Item_Settle_BarBase : BaseComponent
	{
		public const string PkgName = "BattleAgainstEnding";

		public const string ResName = "Item_Settle_Bar";

		public const string ResLoadPath = "VGameUI/BattleAgainstEnding/Prefabs/DependentRes/Item_Settle_Bar.prefab";

		public YIUIPrefabSlot u_ComSlot_Item_IndicatorYIUIPrefabSlot { get; private set; }

		public Animator u_ComItem_Settle_BarAnimator { get; private set; }

		public UIDataValueFloat u_DataMineBarValue { get; private set; }

		public UIDataValueFloat u_DataEnemyBarValue { get; private set; }

		public Item_Indicator u_UISlot_Item_Indicator { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Settle_BarBase)(this)).u_ComSlot_Item_IndicatorYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Item_IndicatorYIUIPrefabSlot")));
			((Item_Settle_BarBase)(this)).u_ComItem_Settle_BarAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_Settle_BarAnimator")));
			((Item_Settle_BarBase)(this)).u_DataMineBarValue = (UIDataValueFloat)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueFloat>((string)("u_DataMineBarValue")));
			((Item_Settle_BarBase)(this)).u_DataEnemyBarValue = (UIDataValueFloat)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueFloat>((string)("u_DataEnemyBarValue")));
			((Item_Settle_BarBase)(this)).u_UISlot_Item_Indicator = (Item_Indicator)(YIUIFactory.InstantiateResetToFullScreen<Item_Indicator>((RectTransform)(((Item_Settle_BarBase)(this)).u_ComSlot_Item_IndicatorYIUIPrefabSlot.rectTransform)));
			((Item_Settle_BarBase)(this)).u_ComSlot_Item_IndicatorYIUIPrefabSlot.rumTimeChildUIBase = ((Item_Settle_BarBase)(this)).u_UISlot_Item_Indicator;
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
