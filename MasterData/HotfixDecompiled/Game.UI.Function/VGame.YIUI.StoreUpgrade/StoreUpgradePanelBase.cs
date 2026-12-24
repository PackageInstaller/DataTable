namespace VGame.YIUI.StoreUpgrade
{
	public abstract class StoreUpgradePanelBase : BasePanel
	{
		public enum EUpgrade
		{
			Empty,
			Upgrading,
			MaxLevel
		}

		public enum ETabState
		{
			CoreBox,
			Bag
		}

		public const string PkgName = "StoreUpgrade";

		public const string ResName = "StoreUpgradePanel";

		public const string ResLoadPath = "VGameUI/StoreUpgrade/Prefabs/StoreUpgradePanel.prefab";

		public static string Item_ShopCoreCard = "VGameUI/StoreUpgrade/Prefabs/DependentRes/Item_ShopCoreCard.prefab";

		public static string Btn_Battle_BackPath = "VGameUI/Common/Prefabs/Battle/Btn_Battle_Back.prefab";

		public static string Tips_BattleFeaturePath = "VGameUI/Common/Prefabs/Battle/Tips_BattleFeature.prefab";

		public static string Tog_BattleTabPath = "VGameUI/Common/Prefabs/Battle/Tog_BattleTab.prefab";

		public static string Btn_Battle_CommonBigPath = "VGameUI/Common/Prefabs/Battle/Btn_Battle_CommonBig.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public UIStateBinder u_ComUpgrade { get; private set; }

		public UIStateBinder u_ComTabState { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public YIUIPrefabSlot u_ComSlot_BackYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_ShopCoreYIUIPrefabSlot_1 { get; private set; }

		public YIUIPrefabSlot u_ComSlot_TipsYIUIPrefabSlot_1 { get; private set; }

		public YIUIPrefabSlot u_ComSlot_ShopCoreYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_TipsYIUIPrefabSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_Num_1TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Num_2TextMeshProUGUI { get; private set; }

		public RectTransform u_ComInsufficientLevelRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_Num_1TextMeshProUGUI_1 { get; private set; }

		public TextMeshProUGUI u_ComTxt_Num_2TextMeshProUGUI_1 { get; private set; }

		public RectTransform u_ComEmpty_BuyRectTransform { get; private set; }

		public RectTransform u_ComBackUpRootRectTransform { get; private set; }

		public RectTransform u_ComBgRectTransform { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalGroupLoopVerticalScrollRect { get; private set; }

		public YIUIPrefabSlot u_ComSlot_TapYIUIPrefabSlot { get; private set; }

		public UIButton u_ComBtn_DetailUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_UpgradeTextMeshProUGUI { get; private set; }

		public YIUIPrefabSlot u_ComSlot_UpgradeYIUIPrefabSlot { get; private set; }

		public UIDataValueInt u_DataShopLevel { get; private set; }

		public UIDataValueInt u_DataCardMaxLevel { get; private set; }

		public BoardViewItem u_UIBoardViewItem { get; private set; }

		public Btn_Battle_Back u_UIBtn_Battle_Back { get; private set; }

		public Item_ShopCoreCard u_UIItem_ShopCoreCard_1 { get; private set; }

		public Item_ShopCoreCard u_UIItem_ShopCoreCard_2 { get; private set; }

		public List<Item_ShopCoreCard> Item_ShopCoreCardList { get; private set; }

		public Tips_BattleFeature u_UITips_BattleFeature_1 { get; private set; }

		public Tips_BattleFeature u_UITips_BattleFeature_2 { get; private set; }

		public List<Tips_BattleFeature> Tips_BattleFeatureList { get; private set; }

		public Tog_BattleTab u_UITog_BattleTab { get; private set; }

		public Btn_Battle_CommonBig u_UIBtn_Battle_CommonBig { get; private set; }

		public UIEventP0 u_EventTips { get; private set; }

		protected UIEventHandleP0 u_EventTipsHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_ShopCoreCard);
			lstRes.Add(Btn_Battle_BackPath);
			lstRes.Add(Tips_BattleFeaturePath);
			lstRes.Add(Tog_BattleTabPath);
			lstRes.Add(Btn_Battle_CommonBigPath);
		}

		protected sealed override void UIBind()
		{
			((StoreUpgradePanelBase)(this)).u_ComUpgrade = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComUpgrade")));
			((StoreUpgradePanelBase)(this)).u_ComTabState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTabState")));
			((StoreUpgradePanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((StoreUpgradePanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_BackYIUIPrefabSlot")));
			((StoreUpgradePanelBase)(this)).u_ComSlot_ShopCoreYIUIPrefabSlot_1 = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_ShopCoreYIUIPrefabSlot_1")));
			((StoreUpgradePanelBase)(this)).u_ComSlot_TipsYIUIPrefabSlot_1 = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_TipsYIUIPrefabSlot_1")));
			((StoreUpgradePanelBase)(this)).u_ComSlot_ShopCoreYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_ShopCoreYIUIPrefabSlot")));
			((StoreUpgradePanelBase)(this)).u_ComSlot_TipsYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_TipsYIUIPrefabSlot")));
			((StoreUpgradePanelBase)(this)).u_ComTxt_Num_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Num_1TextMeshProUGUI")));
			((StoreUpgradePanelBase)(this)).u_ComTxt_Num_2TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Num_2TextMeshProUGUI")));
			((StoreUpgradePanelBase)(this)).u_ComInsufficientLevelRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComInsufficientLevelRectTransform")));
			((StoreUpgradePanelBase)(this)).u_ComTxt_Num_1TextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Num_1TextMeshProUGUI_1")));
			((StoreUpgradePanelBase)(this)).u_ComTxt_Num_2TextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Num_2TextMeshProUGUI_1")));
			((StoreUpgradePanelBase)(this)).u_ComEmpty_BuyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEmpty_BuyRectTransform")));
			((StoreUpgradePanelBase)(this)).u_ComBackUpRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBackUpRootRectTransform")));
			((StoreUpgradePanelBase)(this)).u_ComBgRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBgRectTransform")));
			((StoreUpgradePanelBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalGroupLoopVerticalScrollRect")));
			((StoreUpgradePanelBase)(this)).u_ComSlot_TapYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_TapYIUIPrefabSlot")));
			((StoreUpgradePanelBase)(this)).u_ComBtn_DetailUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_DetailUIButton")));
			((StoreUpgradePanelBase)(this)).u_ComTxt_UpgradeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_UpgradeTextMeshProUGUI")));
			((StoreUpgradePanelBase)(this)).u_ComSlot_UpgradeYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_UpgradeYIUIPrefabSlot")));
			((StoreUpgradePanelBase)(this)).u_DataShopLevel = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataShopLevel")));
			((StoreUpgradePanelBase)(this)).u_DataCardMaxLevel = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataCardMaxLevel")));
			((StoreUpgradePanelBase)(this)).u_EventTips = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventTips")));
			((StoreUpgradePanelBase)(this)).u_EventTipsHandle = (UIEventHandleP0)(((UIEventP0)(((StoreUpgradePanelBase)(this)).u_EventTips)).Add((UIEventDelegate)(new UIEventDelegate(OnEventTipsAction))));
			((StoreUpgradePanelBase)(this)).u_UIBoardViewItem = (BoardViewItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<BoardViewItem>((string)("BoardViewItem")));
			((StoreUpgradePanelBase)(this)).u_UIBtn_Battle_Back = (Btn_Battle_Back)(YIUIFactory.InstantiateResetToFullScreen<Btn_Battle_Back>((RectTransform)(((StoreUpgradePanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Battle_Back"), (UIBase)(((StoreUpgradePanelBase)(this)).u_UIBtn_Battle_Back));
			((StoreUpgradePanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot.rumTimeChildUIBase = ((StoreUpgradePanelBase)(this)).u_UIBtn_Battle_Back;
			((UIBase)(((StoreUpgradePanelBase)(this)).u_UIBtn_Battle_Back)).SetState((StateBindTreeNode)(((StoreUpgradePanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot.StateBindTreeNode));
			((StoreUpgradePanelBase)(this)).u_UIItem_ShopCoreCard_1 = (Item_ShopCoreCard)(YIUIFactory.InstantiateResetToFullScreen<Item_ShopCoreCard>((RectTransform)(((StoreUpgradePanelBase)(this)).u_ComSlot_ShopCoreYIUIPrefabSlot_1.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_ShopCoreCard_1"), (UIBase)(((StoreUpgradePanelBase)(this)).u_UIItem_ShopCoreCard_1));
			((StoreUpgradePanelBase)(this)).u_ComSlot_ShopCoreYIUIPrefabSlot_1.rumTimeChildUIBase = ((StoreUpgradePanelBase)(this)).u_UIItem_ShopCoreCard_1;
			((UIBase)(((StoreUpgradePanelBase)(this)).u_UIItem_ShopCoreCard_1)).SetState((StateBindTreeNode)(((StoreUpgradePanelBase)(this)).u_ComSlot_ShopCoreYIUIPrefabSlot_1.StateBindTreeNode));
			((StoreUpgradePanelBase)(this)).u_UIItem_ShopCoreCard_2 = (Item_ShopCoreCard)(YIUIFactory.InstantiateResetToFullScreen<Item_ShopCoreCard>((RectTransform)(((StoreUpgradePanelBase)(this)).u_ComSlot_ShopCoreYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_ShopCoreCard_2"), (UIBase)(((StoreUpgradePanelBase)(this)).u_UIItem_ShopCoreCard_2));
			((StoreUpgradePanelBase)(this)).u_ComSlot_ShopCoreYIUIPrefabSlot.rumTimeChildUIBase = ((StoreUpgradePanelBase)(this)).u_UIItem_ShopCoreCard_2;
			((UIBase)(((StoreUpgradePanelBase)(this)).u_UIItem_ShopCoreCard_2)).SetState((StateBindTreeNode)(((StoreUpgradePanelBase)(this)).u_ComSlot_ShopCoreYIUIPrefabSlot.StateBindTreeNode));
			((StoreUpgradePanelBase)(this)).u_UITips_BattleFeature_1 = (Tips_BattleFeature)(YIUIFactory.InstantiateResetToFullScreen<Tips_BattleFeature>((RectTransform)(((StoreUpgradePanelBase)(this)).u_ComSlot_TipsYIUIPrefabSlot_1.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UITips_BattleFeature_1"), (UIBase)(((StoreUpgradePanelBase)(this)).u_UITips_BattleFeature_1));
			((StoreUpgradePanelBase)(this)).u_ComSlot_TipsYIUIPrefabSlot_1.rumTimeChildUIBase = ((StoreUpgradePanelBase)(this)).u_UITips_BattleFeature_1;
			((UIBase)(((StoreUpgradePanelBase)(this)).u_UITips_BattleFeature_1)).SetState((StateBindTreeNode)(((StoreUpgradePanelBase)(this)).u_ComSlot_TipsYIUIPrefabSlot_1.StateBindTreeNode));
			((StoreUpgradePanelBase)(this)).u_UITips_BattleFeature_2 = (Tips_BattleFeature)(YIUIFactory.InstantiateResetToFullScreen<Tips_BattleFeature>((RectTransform)(((StoreUpgradePanelBase)(this)).u_ComSlot_TipsYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UITips_BattleFeature_2"), (UIBase)(((StoreUpgradePanelBase)(this)).u_UITips_BattleFeature_2));
			((StoreUpgradePanelBase)(this)).u_ComSlot_TipsYIUIPrefabSlot.rumTimeChildUIBase = ((StoreUpgradePanelBase)(this)).u_UITips_BattleFeature_2;
			((UIBase)(((StoreUpgradePanelBase)(this)).u_UITips_BattleFeature_2)).SetState((StateBindTreeNode)(((StoreUpgradePanelBase)(this)).u_ComSlot_TipsYIUIPrefabSlot.StateBindTreeNode));
			((StoreUpgradePanelBase)(this)).u_UITog_BattleTab = (Tog_BattleTab)(YIUIFactory.InstantiateResetToFullScreen<Tog_BattleTab>((RectTransform)(((StoreUpgradePanelBase)(this)).u_ComSlot_TapYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UITog_BattleTab"), (UIBase)(((StoreUpgradePanelBase)(this)).u_UITog_BattleTab));
			((StoreUpgradePanelBase)(this)).u_ComSlot_TapYIUIPrefabSlot.rumTimeChildUIBase = ((StoreUpgradePanelBase)(this)).u_UITog_BattleTab;
			((UIBase)(((StoreUpgradePanelBase)(this)).u_UITog_BattleTab)).SetState((StateBindTreeNode)(((StoreUpgradePanelBase)(this)).u_ComSlot_TapYIUIPrefabSlot.StateBindTreeNode));
			((StoreUpgradePanelBase)(this)).u_UIBtn_Battle_CommonBig = (Btn_Battle_CommonBig)(YIUIFactory.InstantiateResetToFullScreen<Btn_Battle_CommonBig>((RectTransform)(((StoreUpgradePanelBase)(this)).u_ComSlot_UpgradeYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Battle_CommonBig"), (UIBase)(((StoreUpgradePanelBase)(this)).u_UIBtn_Battle_CommonBig));
			((StoreUpgradePanelBase)(this)).u_ComSlot_UpgradeYIUIPrefabSlot.rumTimeChildUIBase = ((StoreUpgradePanelBase)(this)).u_UIBtn_Battle_CommonBig;
			((UIBase)(((StoreUpgradePanelBase)(this)).u_UIBtn_Battle_CommonBig)).SetState((StateBindTreeNode)(((StoreUpgradePanelBase)(this)).u_ComSlot_UpgradeYIUIPrefabSlot.StateBindTreeNode));
			((StoreUpgradePanelBase)(this)).Item_ShopCoreCardList = (List<Item_ShopCoreCard>)(new List<Item_ShopCoreCard>(2)
			{
				((StoreUpgradePanelBase)(this)).u_UIItem_ShopCoreCard_1,
				((StoreUpgradePanelBase)(this)).u_UIItem_ShopCoreCard_2
			});
			((StoreUpgradePanelBase)(this)).Tips_BattleFeatureList = (List<Tips_BattleFeature>)(new List<Tips_BattleFeature>(2)
			{
				((StoreUpgradePanelBase)(this)).u_UITips_BattleFeature_1,
				((StoreUpgradePanelBase)(this)).u_UITips_BattleFeature_2
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((StoreUpgradePanelBase)(this)).u_EventTips)).Remove((UIEventHandleP0)(((StoreUpgradePanelBase)(this)).u_EventTipsHandle));
		}

		protected virtual void OnEventTipsAction()
		{
		}

		public virtual void ApplyStateUpgrade(EUpgrade stateEnum)
		{
			((UIStateBinder)(((StoreUpgradePanelBase)(this)).u_ComUpgrade)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateTabState(ETabState stateEnum)
		{
			((UIStateBinder)(((StoreUpgradePanelBase)(this)).u_ComTabState)).ApplyState(((int)stateEnum));
		}
	}
}
