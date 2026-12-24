namespace VGame.YIUI.BattleAgainstOpening
{
	public abstract class BattleAgainstOpeningPanelBase : BasePanel
	{
		public const string PkgName = "BattleAgainstOpening";

		public const string ResName = "BattleAgainstOpeningPanel";

		public const string ResLoadPath = "VGameUI/BattleAgainstOpening/Prefabs/BattleAgainstOpeningPanel.prefab";

		public static string Item_Against_Bar = "VGameUI/BattleAgainstOpening/Prefabs/DependentRes/Item_Against_Bar.prefab";

		public static string Item_Against_Buff = "VGameUI/BattleAgainstOpening/Prefabs/DependentRes/Item_Against_Buff.prefab";

		public static string Item_Against_Card = "VGameUI/BattleAgainstOpening/Prefabs/DependentRes/Item_Against_Card.prefab";

		public static string Item_BrustPoint_Tips = "VGameUI/BattleAgainstOpening/Prefabs/DependentRes/Item_BrustPoint_Tips.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public Animator u_ComBattleAgainstOpeningPanelAnimator { get; private set; }

		public RectTransform u_ComPanel_Deco_BlueRectTransform { get; private set; }

		public RectTransform u_ComPanel_Deco_RedRectTransform { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Item_Against_BarYIUIPrefabSlot { get; private set; }

		public RectTransform u_ComLoopScroll_BlueRectTransform { get; private set; }

		public RectTransform u_ComMineFeatureRectTransform { get; private set; }

		public ContentSizeFitter u_ComMineFeatureContentSizeFitter { get; private set; }

		public HorizontalLayoutGroup u_ComMineFeatureHorizontalLayoutGroup { get; private set; }

		public RectTransform u_ComLoopScroll_RedRectTransform { get; private set; }

		public RectTransform u_ComEnemyFeatureRectTransform { get; private set; }

		public ContentSizeFitter u_ComEnemyFeatureContentSizeFitter { get; private set; }

		public HorizontalLayoutGroup u_ComEnemyFeatureHorizontalLayoutGroup { get; private set; }

		public Item_Against_Card u_UIMineCard { get; private set; }

		public Item_Against_Card u_UIEnemyCard { get; private set; }

		public Item_BrustPoint_Tips u_UIItem_BrustPoint_Tips { get; private set; }

		public List<Item_Against_Card> Item_Against_CardList { get; private set; }

		public Item_Against_Bar u_UIItem_Against_Bar { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_Against_Bar);
			lstRes.Add(Item_Against_Buff);
			lstRes.Add(Item_Against_Card);
			lstRes.Add(Item_BrustPoint_Tips);
		}

		protected sealed override void UIBind()
		{
			((BattleAgainstOpeningPanelBase)(this)).u_ComBattleAgainstOpeningPanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBattleAgainstOpeningPanelAnimator")));
			((BattleAgainstOpeningPanelBase)(this)).u_ComPanel_Deco_BlueRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_Deco_BlueRectTransform")));
			((BattleAgainstOpeningPanelBase)(this)).u_ComPanel_Deco_RedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_Deco_RedRectTransform")));
			((BattleAgainstOpeningPanelBase)(this)).u_ComSlot_Item_Against_BarYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Item_Against_BarYIUIPrefabSlot")));
			((BattleAgainstOpeningPanelBase)(this)).u_ComLoopScroll_BlueRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLoopScroll_BlueRectTransform")));
			((BattleAgainstOpeningPanelBase)(this)).u_ComMineFeatureRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMineFeatureRectTransform")));
			((BattleAgainstOpeningPanelBase)(this)).u_ComMineFeatureContentSizeFitter = (ContentSizeFitter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ContentSizeFitter>((string)("u_ComMineFeatureContentSizeFitter")));
			((BattleAgainstOpeningPanelBase)(this)).u_ComMineFeatureHorizontalLayoutGroup = (HorizontalLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<HorizontalLayoutGroup>((string)("u_ComMineFeatureHorizontalLayoutGroup")));
			((BattleAgainstOpeningPanelBase)(this)).u_ComLoopScroll_RedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLoopScroll_RedRectTransform")));
			((BattleAgainstOpeningPanelBase)(this)).u_ComEnemyFeatureRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEnemyFeatureRectTransform")));
			((BattleAgainstOpeningPanelBase)(this)).u_ComEnemyFeatureContentSizeFitter = (ContentSizeFitter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ContentSizeFitter>((string)("u_ComEnemyFeatureContentSizeFitter")));
			((BattleAgainstOpeningPanelBase)(this)).u_ComEnemyFeatureHorizontalLayoutGroup = (HorizontalLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<HorizontalLayoutGroup>((string)("u_ComEnemyFeatureHorizontalLayoutGroup")));
			((BattleAgainstOpeningPanelBase)(this)).u_UIMineCard = (Item_Against_Card)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Against_Card>((string)("MineCard")));
			((BattleAgainstOpeningPanelBase)(this)).u_UIEnemyCard = (Item_Against_Card)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Against_Card>((string)("EnemyCard")));
			((BattleAgainstOpeningPanelBase)(this)).u_UIItem_BrustPoint_Tips = (Item_BrustPoint_Tips)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_BrustPoint_Tips>((string)("Item_BrustPoint_Tips")));
			((BattleAgainstOpeningPanelBase)(this)).Item_Against_CardList = (List<Item_Against_Card>)(new List<Item_Against_Card>(2)
			{
				((BattleAgainstOpeningPanelBase)(this)).u_UIMineCard,
				((BattleAgainstOpeningPanelBase)(this)).u_UIEnemyCard
			});
			((BattleAgainstOpeningPanelBase)(this)).u_UIItem_Against_Bar = (Item_Against_Bar)(YIUIFactory.InstantiateResetToFullScreen<Item_Against_Bar>((RectTransform)(((BattleAgainstOpeningPanelBase)(this)).u_ComSlot_Item_Against_BarYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_Against_Bar"), (UIBase)(((BattleAgainstOpeningPanelBase)(this)).u_UIItem_Against_Bar));
			((BattleAgainstOpeningPanelBase)(this)).u_ComSlot_Item_Against_BarYIUIPrefabSlot.rumTimeChildUIBase = ((BattleAgainstOpeningPanelBase)(this)).u_UIItem_Against_Bar;
			((UIBase)(((BattleAgainstOpeningPanelBase)(this)).u_UIItem_Against_Bar)).SetState((StateBindTreeNode)(((BattleAgainstOpeningPanelBase)(this)).u_ComSlot_Item_Against_BarYIUIPrefabSlot.StateBindTreeNode));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
