namespace VGame.YIUI.Achievement
{
	public abstract class AchievementPanelBase : BasePanel
	{
		public const string PkgName = "Achievement";

		public const string ResName = "AchievementPanel";

		public const string ResLoadPath = "VGameUI/Achievement/Prefabs/AchievementPanel.prefab";

		public static string AchievementItem = "VGameUI/Achievement/Prefabs/DependentRes/Item/AchievementItem.prefab";

		public static string AchievementItem02 = "VGameUI/Achievement/Prefabs/DependentRes/Item/AchievementItem02.prefab";

		public static string Item_AchieveProgress = "VGameUI/Achievement/Prefabs/DependentRes/Item/Item_AchieveProgress.prefab";

		public static string Item_GoodsNew = "VGameUI/Achievement/Prefabs/DependentRes/Item/Item_GoodsNew.prefab";

		public static string SliderItem = "VGameUI/Achievement/Prefabs/DependentRes/Item/SliderItem.prefab";

		public static string TopBarItem = "VGameUI/Achievement/Prefabs/DependentRes/Item/TopBarItem.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public UIAnimationAdapter u_ComAchievementPanelUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComCommonCopyProcessBgUIAnimationAdapter { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public Item_Tab u_UITabItem { get; private set; }

		public Item_Tab u_UITabItem_1 { get; private set; }

		public Item_Tab u_UITabItem_2 { get; private set; }

		public Item_Tab u_UITabItem_3 { get; private set; }

		public Item_Tab u_UITabItem_5 { get; private set; }

		public Item_Resource u_UIItem_Resource { get; private set; }

		public Item_Resource u_UIItem_Resource_1 { get; private set; }

		public List<Item_Tab> Item_TabList { get; private set; }

		public List<Item_Resource> Item_ResourceList { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(AchievementItem);
			lstRes.Add(AchievementItem02);
			lstRes.Add(Item_AchieveProgress);
			lstRes.Add(Item_GoodsNew);
			lstRes.Add(SliderItem);
			lstRes.Add(TopBarItem);
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((AchievementPanelBase)(this)).u_ComAchievementPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComAchievementPanelUIAnimationAdapter")));
			((AchievementPanelBase)(this)).u_ComCommonCopyProcessBgUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCommonCopyProcessBgUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[ExprUtility.Multiply((-1691519837), (0))] = ((AchievementPanelBase)(this)).u_ComCommonCopyProcessBgUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((AchievementPanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
			((AchievementPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
			((AchievementPanelBase)(this)).u_UITabItem = (Item_Tab)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Tab>((string)("TabItem")));
			((AchievementPanelBase)(this)).u_UITabItem_1 = (Item_Tab)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Tab>((string)("TabItem_1")));
			((AchievementPanelBase)(this)).u_UITabItem_2 = (Item_Tab)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Tab>((string)("TabItem_2")));
			((AchievementPanelBase)(this)).u_UITabItem_3 = (Item_Tab)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Tab>((string)("TabItem_3")));
			((AchievementPanelBase)(this)).u_UITabItem_5 = (Item_Tab)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Tab>((string)("TabItem_5")));
			((AchievementPanelBase)(this)).u_UIItem_Resource = (Item_Resource)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Resource>((string)("Item_Resource")));
			((AchievementPanelBase)(this)).u_UIItem_Resource_1 = (Item_Resource)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Resource>((string)("Item_Resource_1")));
			((AchievementPanelBase)(this)).Item_TabList = (List<Item_Tab>)(new List<Item_Tab>(5)
			{
				((AchievementPanelBase)(this)).u_UITabItem,
				((AchievementPanelBase)(this)).u_UITabItem_1,
				((AchievementPanelBase)(this)).u_UITabItem_2,
				((AchievementPanelBase)(this)).u_UITabItem_3,
				((AchievementPanelBase)(this)).u_UITabItem_5
			});
			((AchievementPanelBase)(this)).Item_ResourceList = (List<Item_Resource>)(new List<Item_Resource>(2)
			{
				((AchievementPanelBase)(this)).u_UIItem_Resource,
				((AchievementPanelBase)(this)).u_UIItem_Resource_1
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
