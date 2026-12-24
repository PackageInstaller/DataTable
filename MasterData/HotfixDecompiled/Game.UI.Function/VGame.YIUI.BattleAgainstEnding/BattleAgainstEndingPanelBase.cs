namespace VGame.YIUI.BattleAgainstEnding
{
	public abstract class BattleAgainstEndingPanelBase : BasePanel
	{
		public const string PkgName = "BattleAgainstEnding";

		public const string ResName = "BattleAgainstEndingPanel";

		public const string ResLoadPath = "VGameUI/BattleAgainstEnding/Prefabs/BattleAgainstEndingPanel.prefab";

		public static string Item_Settle_Bar = "VGameUI/BattleAgainstEnding/Prefabs/DependentRes/Item_Settle_Bar.prefab";

		public static string Item_Settle_Card = "VGameUI/BattleAgainstEnding/Prefabs/DependentRes/Item_Settle_Card.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public YIUIPrefabSlot u_ComSlot_Item_Settle_Card_1YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Item_Settle_Card_2YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Item_Settle_BarYIUIPrefabSlot { get; private set; }

		public Animator u_ComBattleAgainstEndingPanelAnimator { get; private set; }

		public Item_Settle_Card u_UISlot_Item_Settle_Card_1 { get; private set; }

		public Item_Settle_Card u_UISlot_Item_Settle_Card_2 { get; private set; }

		public Item_Settle_Bar u_UISlot_Item_Settle_Bar { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_Settle_Bar);
			lstRes.Add(Item_Settle_Card);
		}

		protected sealed override void UIBind()
		{
			((BattleAgainstEndingPanelBase)(this)).u_ComSlot_Item_Settle_Card_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Item_Settle_Card_1YIUIPrefabSlot")));
			((BattleAgainstEndingPanelBase)(this)).u_ComSlot_Item_Settle_Card_2YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Item_Settle_Card_2YIUIPrefabSlot")));
			((BattleAgainstEndingPanelBase)(this)).u_ComSlot_Item_Settle_BarYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Item_Settle_BarYIUIPrefabSlot")));
			((BattleAgainstEndingPanelBase)(this)).u_ComBattleAgainstEndingPanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBattleAgainstEndingPanelAnimator")));
			((BattleAgainstEndingPanelBase)(this)).u_UISlot_Item_Settle_Card_1 = (Item_Settle_Card)(YIUIFactory.InstantiateResetToFullScreen<Item_Settle_Card>((RectTransform)(((BattleAgainstEndingPanelBase)(this)).u_ComSlot_Item_Settle_Card_1YIUIPrefabSlot.rectTransform)));
			((BattleAgainstEndingPanelBase)(this)).u_ComSlot_Item_Settle_Card_1YIUIPrefabSlot.rumTimeChildUIBase = ((BattleAgainstEndingPanelBase)(this)).u_UISlot_Item_Settle_Card_1;
			((UIBase)(((BattleAgainstEndingPanelBase)(this)).u_UISlot_Item_Settle_Card_1)).SetState((StateBindTreeNode)(((BattleAgainstEndingPanelBase)(this)).u_ComSlot_Item_Settle_Card_1YIUIPrefabSlot.StateBindTreeNode));
			((BattleAgainstEndingPanelBase)(this)).u_UISlot_Item_Settle_Card_2 = (Item_Settle_Card)(YIUIFactory.InstantiateResetToFullScreen<Item_Settle_Card>((RectTransform)(((BattleAgainstEndingPanelBase)(this)).u_ComSlot_Item_Settle_Card_2YIUIPrefabSlot.rectTransform)));
			((BattleAgainstEndingPanelBase)(this)).u_ComSlot_Item_Settle_Card_2YIUIPrefabSlot.rumTimeChildUIBase = ((BattleAgainstEndingPanelBase)(this)).u_UISlot_Item_Settle_Card_2;
			((UIBase)(((BattleAgainstEndingPanelBase)(this)).u_UISlot_Item_Settle_Card_2)).SetState((StateBindTreeNode)(((BattleAgainstEndingPanelBase)(this)).u_ComSlot_Item_Settle_Card_2YIUIPrefabSlot.StateBindTreeNode));
			((BattleAgainstEndingPanelBase)(this)).u_UISlot_Item_Settle_Bar = (Item_Settle_Bar)(YIUIFactory.InstantiateResetToFullScreen<Item_Settle_Bar>((RectTransform)(((BattleAgainstEndingPanelBase)(this)).u_ComSlot_Item_Settle_BarYIUIPrefabSlot.rectTransform)));
			((BattleAgainstEndingPanelBase)(this)).u_ComSlot_Item_Settle_BarYIUIPrefabSlot.rumTimeChildUIBase = ((BattleAgainstEndingPanelBase)(this)).u_UISlot_Item_Settle_Bar;
			((UIBase)(((BattleAgainstEndingPanelBase)(this)).u_UISlot_Item_Settle_Bar)).SetState((StateBindTreeNode)(((BattleAgainstEndingPanelBase)(this)).u_ComSlot_Item_Settle_BarYIUIPrefabSlot.StateBindTreeNode));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
