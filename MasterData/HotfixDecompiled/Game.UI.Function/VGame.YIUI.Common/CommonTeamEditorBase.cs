namespace VGame.YIUI.Common
{
	public abstract class CommonTeamEditorBase : BaseComponent
	{
		public enum ETitleUIStateBinder
		{
			NotObtained,
			Obtained
		}

		public enum EAdjustProgress
		{
			Complete,
			Countdown,
			Challenge,
			PvpBegin,
			PvpMatching,
			PvpSuccess,
			CancelPreparation
		}

		public const string PkgName = "Common";

		public const string ResName = "CommonTeamEditor";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/CommonTeamEditor.prefab";

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public RectTransform u_ComBGLayerRectTransform { get; private set; }

		public DragItemGroup u_ComRT_TeamDragItemGroup { get; private set; }

		public DragItemSlot u_ComLeft_Slot_1DragItemSlot { get; private set; }

		public DragItemSlot u_ComLeft_Slot_2DragItemSlot { get; private set; }

		public DragItemSlot u_ComLeft_Slot_3DragItemSlot { get; private set; }

		public RectTransform u_ComLeftDetailWidgetRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxtTextMeshProUGUI { get; private set; }

		public RectTransform u_ComW_TeamRightRectTransform { get; private set; }

		public RectTransform u_ComRightDetailWidgetRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxtTextMeshProUGUI_1 { get; private set; }

		public RectTransform u_ComW_NotObtainedRectTransform { get; private set; }

		public RectTransform u_ComBtn_StrategyDetailsRectTransform { get; private set; }

		public UIStateBinder u_ComTitleUIStateBinder { get; private set; }

		public Image u_ComImg_Explosive_IconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_ExplosivePointTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ExplosivePoint_1TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Explosive_DetailTextMeshProUGUI { get; private set; }

		public UIButton u_ComBtn_ExpandUIButton { get; private set; }

		public YIUIPrefabSlot u_ComPnl_Explosive_SelfYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComPnl_Explosive_OtherYIUIPrefabSlot { get; private set; }

		public UIStateBinder u_ComBtn_TacticalAdjustmentUIStateBinder { get; private set; }

		public Animator u_ComBtn_TacticalAdjustmentAnimator { get; private set; }

		public TextMeshProUGUI u_ComTxt_CompleteTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_CountdownTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TimeTextMeshProUGUI { get; private set; }

		public UIButton u_ComBtn_TacticalAdjustment_1UIButton { get; private set; }

		public Animator u_ComBtn_TacticalAdjustment_1Animator { get; private set; }

		public RectTransform u_ComList_ExplosivePoint_ExpandRectTransform { get; private set; }

		public UIAnimationAdapter u_ComList_ExplosivePoint_ExpandUIAnimationAdapter { get; private set; }

		public UIClickOutsideMask u_ComList_ExplosivePoint_ExpandUIClickOutsideMask { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		public TextMeshProUGUI u_ComTxt_Round_NumTextMeshProUGUI { get; private set; }

		public RectTransform u_ComNode_TipRectTransform { get; private set; }

		public UIButton u_ComBtn_HelpUIButton { get; private set; }

		public YIUIPrefabSlot u_ComPnl_PvpYIUIPrefabSlot { get; private set; }

		public RectTransform u_ComStrategyDetailsTipsRectTransform { get; private set; }

		public YIUIPrefabSlot u_ComSlot_MyStrategyYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_EnemyStrategyYIUIPrefabSlot { get; private set; }

		public RectTransform u_ComMyStrategyWidgetRectTransform { get; private set; }

		public RectTransform u_ComEnemyStrategyWidgetRectTransform { get; private set; }

		public Item_Role_Big u_UIItem_Role_Big_1 { get; private set; }

		public Item_Role_Small u_UIItem_Role_Small_2 { get; private set; }

		public Item_Role_Small u_UIItem_Role_Small_1 { get; private set; }

		public Item_Role_Small_1 u_UIItem_Role_Small_1_1 { get; private set; }

		public Item_Role_Big u_UIItem_Role_Big_2 { get; private set; }

		public Item_Role_Small u_UIItem_Role_Small_4 { get; private set; }

		public Item_Role_Small u_UIItem_Role_Small_3 { get; private set; }

		public Item_StarLevel u_UIItem_StarLevel_1 { get; private set; }

		public Item_StarLevel u_UIItem_StarLevel_2 { get; private set; }

		public List<Item_Role_Big> Item_Role_BigList { get; private set; }

		public List<Item_Role_Small> Item_Role_SmallList { get; private set; }

		public List<Item_StarLevel> Item_StarLevelList { get; private set; }

		public Item_StrategySet u_UIItem_StrategySet_1 { get; private set; }

		public Item_StrategySet u_UIItem_StrategySet_2 { get; private set; }

		public List<Item_StrategySet> Item_StrategySetList { get; private set; }

		public Tips_StrategyDetails u_UITips_StrategyDetails_1 { get; private set; }

		public Tips_StrategyDetails u_UITips_StrategyDetails_2 { get; private set; }

		public List<Tips_StrategyDetails> Tips_StrategyDetailsList { get; private set; }

		public UIEventP0 u_EventBtn_TacticalAdjustment { get; private set; }

		protected UIEventHandleP0 u_EventBtn_TacticalAdjustmentHandle { get; private set; }

		public UIEventP0 u_EventBtn_Help { get; private set; }

		protected UIEventHandleP0 u_EventBtn_HelpHandle { get; private set; }

		public UIEventP0 u_EventBtn_MyTeamDetail { get; private set; }

		protected UIEventHandleP0 u_EventBtn_MyTeamDetailHandle { get; private set; }

		public UIEventP0 u_EventBtn_EnemyTeamDetail { get; private set; }

		protected UIEventHandleP0 u_EventBtn_EnemyTeamDetailHandle { get; private set; }

		public UIEventP0 u_EventBtn_StrategyDetails { get; private set; }

		protected UIEventHandleP0 u_EventBtn_StrategyDetailsHandle { get; private set; }

		public UIEventP0 u_EventBtn_Expand { get; private set; }

		protected UIEventHandleP0 u_EventBtn_ExpandHandle { get; private set; }

		public UIEventP0 u_EventBtn_PutAway { get; private set; }

		protected UIEventHandleP0 u_EventBtn_PutAwayHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((CommonTeamEditorBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((CommonTeamEditorBase)(this)).u_ComBGLayerRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBGLayerRectTransform")));
			((CommonTeamEditorBase)(this)).u_ComRT_TeamDragItemGroup = (DragItemGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<DragItemGroup>((string)("u_ComRT_TeamDragItemGroup")));
			((CommonTeamEditorBase)(this)).u_ComLeft_Slot_1DragItemSlot = (DragItemSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<DragItemSlot>((string)("u_ComLeft_Slot_1DragItemSlot")));
			((CommonTeamEditorBase)(this)).u_ComLeft_Slot_2DragItemSlot = (DragItemSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<DragItemSlot>((string)("u_ComLeft_Slot_2DragItemSlot")));
			((CommonTeamEditorBase)(this)).u_ComLeft_Slot_3DragItemSlot = (DragItemSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<DragItemSlot>((string)("u_ComLeft_Slot_3DragItemSlot")));
			((CommonTeamEditorBase)(this)).u_ComLeftDetailWidgetRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLeftDetailWidgetRectTransform")));
			((CommonTeamEditorBase)(this)).u_ComTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtTextMeshProUGUI")));
			((CommonTeamEditorBase)(this)).u_ComW_TeamRightRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComW_TeamRightRectTransform")));
			((CommonTeamEditorBase)(this)).u_ComRightDetailWidgetRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRightDetailWidgetRectTransform")));
			((CommonTeamEditorBase)(this)).u_ComTxtTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtTextMeshProUGUI_1")));
			((CommonTeamEditorBase)(this)).u_ComW_NotObtainedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComW_NotObtainedRectTransform")));
			((CommonTeamEditorBase)(this)).u_ComBtn_StrategyDetailsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_StrategyDetailsRectTransform")));
			((CommonTeamEditorBase)(this)).u_ComTitleUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTitleUIStateBinder")));
			((CommonTeamEditorBase)(this)).u_ComImg_Explosive_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Explosive_IconImage")));
			((CommonTeamEditorBase)(this)).u_ComTxt_ExplosivePointTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ExplosivePointTextMeshProUGUI")));
			((CommonTeamEditorBase)(this)).u_ComTxt_ExplosivePoint_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ExplosivePoint_1TextMeshProUGUI")));
			((CommonTeamEditorBase)(this)).u_ComTxt_Explosive_DetailTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Explosive_DetailTextMeshProUGUI")));
			((CommonTeamEditorBase)(this)).u_ComBtn_ExpandUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_ExpandUIButton")));
			((CommonTeamEditorBase)(this)).u_ComPnl_Explosive_SelfYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComPnl_Explosive_SelfYIUIPrefabSlot")));
			((CommonTeamEditorBase)(this)).u_ComPnl_Explosive_OtherYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComPnl_Explosive_OtherYIUIPrefabSlot")));
			((CommonTeamEditorBase)(this)).u_ComBtn_TacticalAdjustmentUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBtn_TacticalAdjustmentUIStateBinder")));
			((CommonTeamEditorBase)(this)).u_ComBtn_TacticalAdjustmentAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBtn_TacticalAdjustmentAnimator")));
			((CommonTeamEditorBase)(this)).u_ComTxt_CompleteTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CompleteTextMeshProUGUI")));
			((CommonTeamEditorBase)(this)).u_ComTxt_CountdownTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CountdownTextMeshProUGUI")));
			((CommonTeamEditorBase)(this)).u_ComTxt_TimeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TimeTextMeshProUGUI")));
			((CommonTeamEditorBase)(this)).u_ComBtn_TacticalAdjustment_1UIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_TacticalAdjustment_1UIButton")));
			((CommonTeamEditorBase)(this)).u_ComBtn_TacticalAdjustment_1Animator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBtn_TacticalAdjustment_1Animator")));
			((CommonTeamEditorBase)(this)).u_ComList_ExplosivePoint_ExpandRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComList_ExplosivePoint_ExpandRectTransform")));
			((CommonTeamEditorBase)(this)).u_ComList_ExplosivePoint_ExpandUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComList_ExplosivePoint_ExpandUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[ExprUtility.Multiply((-1691519837), (0))] = ((CommonTeamEditorBase)(this)).u_ComList_ExplosivePoint_ExpandUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((CommonTeamEditorBase)(this)).u_ComList_ExplosivePoint_ExpandUIClickOutsideMask = (UIClickOutsideMask)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIClickOutsideMask>((string)("u_ComList_ExplosivePoint_ExpandUIClickOutsideMask")));
			((CommonTeamEditorBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
			((CommonTeamEditorBase)(this)).u_ComTxt_Round_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Round_NumTextMeshProUGUI")));
			((CommonTeamEditorBase)(this)).u_ComNode_TipRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_TipRectTransform")));
			((CommonTeamEditorBase)(this)).u_ComBtn_HelpUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_HelpUIButton")));
			((CommonTeamEditorBase)(this)).u_ComPnl_PvpYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComPnl_PvpYIUIPrefabSlot")));
			((CommonTeamEditorBase)(this)).u_ComStrategyDetailsTipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComStrategyDetailsTipsRectTransform")));
			((CommonTeamEditorBase)(this)).u_ComSlot_MyStrategyYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_MyStrategyYIUIPrefabSlot")));
			((CommonTeamEditorBase)(this)).u_ComSlot_EnemyStrategyYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_EnemyStrategyYIUIPrefabSlot")));
			((CommonTeamEditorBase)(this)).u_ComMyStrategyWidgetRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMyStrategyWidgetRectTransform")));
			((CommonTeamEditorBase)(this)).u_ComEnemyStrategyWidgetRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEnemyStrategyWidgetRectTransform")));
			((CommonTeamEditorBase)(this)).u_EventBtn_TacticalAdjustment = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtn_TacticalAdjustment")));
			((CommonTeamEditorBase)(this)).u_EventBtn_TacticalAdjustmentHandle = (UIEventHandleP0)(((UIEventP0)(((CommonTeamEditorBase)(this)).u_EventBtn_TacticalAdjustment)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtn_TacticalAdjustmentAction))));
			((CommonTeamEditorBase)(this)).u_EventBtn_Help = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtn_Help")));
			((CommonTeamEditorBase)(this)).u_EventBtn_HelpHandle = (UIEventHandleP0)(((UIEventP0)(((CommonTeamEditorBase)(this)).u_EventBtn_Help)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtn_HelpAction))));
			((CommonTeamEditorBase)(this)).u_EventBtn_MyTeamDetail = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtn_MyTeamDetail")));
			((CommonTeamEditorBase)(this)).u_EventBtn_MyTeamDetailHandle = (UIEventHandleP0)(((UIEventP0)(((CommonTeamEditorBase)(this)).u_EventBtn_MyTeamDetail)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtn_MyTeamDetailAction))));
			((CommonTeamEditorBase)(this)).u_EventBtn_EnemyTeamDetail = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtn_EnemyTeamDetail")));
			((CommonTeamEditorBase)(this)).u_EventBtn_EnemyTeamDetailHandle = (UIEventHandleP0)(((UIEventP0)(((CommonTeamEditorBase)(this)).u_EventBtn_EnemyTeamDetail)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtn_EnemyTeamDetailAction))));
			((CommonTeamEditorBase)(this)).u_EventBtn_StrategyDetails = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtn_StrategyDetails")));
			((CommonTeamEditorBase)(this)).u_EventBtn_StrategyDetailsHandle = (UIEventHandleP0)(((UIEventP0)(((CommonTeamEditorBase)(this)).u_EventBtn_StrategyDetails)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtn_StrategyDetailsAction))));
			((CommonTeamEditorBase)(this)).u_EventBtn_Expand = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtn_Expand")));
			((CommonTeamEditorBase)(this)).u_EventBtn_ExpandHandle = (UIEventHandleP0)(((UIEventP0)(((CommonTeamEditorBase)(this)).u_EventBtn_Expand)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtn_ExpandAction))));
			((CommonTeamEditorBase)(this)).u_EventBtn_PutAway = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtn_PutAway")));
			((CommonTeamEditorBase)(this)).u_EventBtn_PutAwayHandle = (UIEventHandleP0)(((UIEventP0)(((CommonTeamEditorBase)(this)).u_EventBtn_PutAway)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtn_PutAwayAction))));
			((CommonTeamEditorBase)(this)).u_UIItem_Role_Big_1 = (Item_Role_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Role_Big>((string)("u_UIItem_Role_Big_1")));
			((CommonTeamEditorBase)(this)).u_UIItem_Role_Small_2 = (Item_Role_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Role_Small>((string)("u_UIItem_Role_Small_2")));
			((CommonTeamEditorBase)(this)).u_UIItem_Role_Small_1 = (Item_Role_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Role_Small>((string)("u_UIItem_Role_Small_1")));
			((CommonTeamEditorBase)(this)).u_UIItem_Role_Small_1_1 = (Item_Role_Small_1)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Role_Small_1>((string)("u_UIItem_Role_Small_1_1")));
			((CommonTeamEditorBase)(this)).u_UIItem_Role_Big_2 = (Item_Role_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Role_Big>((string)("u_UIItem_Role_Big_2")));
			((CommonTeamEditorBase)(this)).u_UIItem_Role_Small_4 = (Item_Role_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Role_Small>((string)("u_UIItem_Role_Small_4")));
			((CommonTeamEditorBase)(this)).u_UIItem_Role_Small_3 = (Item_Role_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Role_Small>((string)("u_UIItem_Role_Small_3")));
			((CommonTeamEditorBase)(this)).u_UIItem_StarLevel_1 = (Item_StarLevel)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_StarLevel>((string)("u_UIItem_StarLevel_1")));
			((CommonTeamEditorBase)(this)).u_UIItem_StarLevel_2 = (Item_StarLevel)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_StarLevel>((string)("u_UIItem_StarLevel_2")));
			((CommonTeamEditorBase)(this)).Item_Role_BigList = (List<Item_Role_Big>)(new List<Item_Role_Big>(2)
			{
				((CommonTeamEditorBase)(this)).u_UIItem_Role_Big_1,
				((CommonTeamEditorBase)(this)).u_UIItem_Role_Big_2
			});
			((CommonTeamEditorBase)(this)).Item_Role_SmallList = (List<Item_Role_Small>)(new List<Item_Role_Small>(ExprUtility.Add((2018297415), (-2018297411)))
			{
				((CommonTeamEditorBase)(this)).u_UIItem_Role_Small_2,
				((CommonTeamEditorBase)(this)).u_UIItem_Role_Small_1,
				((CommonTeamEditorBase)(this)).u_UIItem_Role_Small_4,
				((CommonTeamEditorBase)(this)).u_UIItem_Role_Small_3
			});
			((CommonTeamEditorBase)(this)).Item_StarLevelList = (List<Item_StarLevel>)(new List<Item_StarLevel>(2)
			{
				((CommonTeamEditorBase)(this)).u_UIItem_StarLevel_1,
				((CommonTeamEditorBase)(this)).u_UIItem_StarLevel_2
			});
			((CommonTeamEditorBase)(this)).u_UIItem_StrategySet_1 = (Item_StrategySet)(YIUIFactory.InstantiateResetToFullScreen<Item_StrategySet>((RectTransform)(((CommonTeamEditorBase)(this)).u_ComPnl_Explosive_SelfYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_StrategySet_1"), (UIBase)(((CommonTeamEditorBase)(this)).u_UIItem_StrategySet_1));
			((CommonTeamEditorBase)(this)).u_ComPnl_Explosive_SelfYIUIPrefabSlot.rumTimeChildUIBase = ((CommonTeamEditorBase)(this)).u_UIItem_StrategySet_1;
			((CommonTeamEditorBase)(this)).u_UIItem_StrategySet_2 = (Item_StrategySet)(YIUIFactory.InstantiateResetToFullScreen<Item_StrategySet>((RectTransform)(((CommonTeamEditorBase)(this)).u_ComPnl_Explosive_OtherYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_StrategySet_2"), (UIBase)(((CommonTeamEditorBase)(this)).u_UIItem_StrategySet_2));
			((CommonTeamEditorBase)(this)).u_ComPnl_Explosive_OtherYIUIPrefabSlot.rumTimeChildUIBase = ((CommonTeamEditorBase)(this)).u_UIItem_StrategySet_2;
			((CommonTeamEditorBase)(this)).u_UITips_StrategyDetails_1 = (Tips_StrategyDetails)(YIUIFactory.InstantiateResetToFullScreen<Tips_StrategyDetails>((RectTransform)(((CommonTeamEditorBase)(this)).u_ComSlot_MyStrategyYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UITips_StrategyDetails_1"), (UIBase)(((CommonTeamEditorBase)(this)).u_UITips_StrategyDetails_1));
			((CommonTeamEditorBase)(this)).u_ComSlot_MyStrategyYIUIPrefabSlot.rumTimeChildUIBase = ((CommonTeamEditorBase)(this)).u_UITips_StrategyDetails_1;
			((CommonTeamEditorBase)(this)).u_UITips_StrategyDetails_2 = (Tips_StrategyDetails)(YIUIFactory.InstantiateResetToFullScreen<Tips_StrategyDetails>((RectTransform)(((CommonTeamEditorBase)(this)).u_ComSlot_EnemyStrategyYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UITips_StrategyDetails_2"), (UIBase)(((CommonTeamEditorBase)(this)).u_UITips_StrategyDetails_2));
			((CommonTeamEditorBase)(this)).u_ComSlot_EnemyStrategyYIUIPrefabSlot.rumTimeChildUIBase = ((CommonTeamEditorBase)(this)).u_UITips_StrategyDetails_2;
			((CommonTeamEditorBase)(this)).Item_StrategySetList = (List<Item_StrategySet>)(new List<Item_StrategySet>(2)
			{
				((CommonTeamEditorBase)(this)).u_UIItem_StrategySet_1,
				((CommonTeamEditorBase)(this)).u_UIItem_StrategySet_2
			});
			((CommonTeamEditorBase)(this)).Tips_StrategyDetailsList = (List<Tips_StrategyDetails>)(new List<Tips_StrategyDetails>(2)
			{
				((CommonTeamEditorBase)(this)).u_UITips_StrategyDetails_1,
				((CommonTeamEditorBase)(this)).u_UITips_StrategyDetails_2
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CommonTeamEditorBase)(this)).u_EventBtn_TacticalAdjustment)).Remove((UIEventHandleP0)(((CommonTeamEditorBase)(this)).u_EventBtn_TacticalAdjustmentHandle));
			((UIEventP0)(((CommonTeamEditorBase)(this)).u_EventBtn_Help)).Remove((UIEventHandleP0)(((CommonTeamEditorBase)(this)).u_EventBtn_HelpHandle));
			((UIEventP0)(((CommonTeamEditorBase)(this)).u_EventBtn_MyTeamDetail)).Remove((UIEventHandleP0)(((CommonTeamEditorBase)(this)).u_EventBtn_MyTeamDetailHandle));
			((UIEventP0)(((CommonTeamEditorBase)(this)).u_EventBtn_EnemyTeamDetail)).Remove((UIEventHandleP0)(((CommonTeamEditorBase)(this)).u_EventBtn_EnemyTeamDetailHandle));
			((UIEventP0)(((CommonTeamEditorBase)(this)).u_EventBtn_StrategyDetails)).Remove((UIEventHandleP0)(((CommonTeamEditorBase)(this)).u_EventBtn_StrategyDetailsHandle));
			((UIEventP0)(((CommonTeamEditorBase)(this)).u_EventBtn_Expand)).Remove((UIEventHandleP0)(((CommonTeamEditorBase)(this)).u_EventBtn_ExpandHandle));
			((UIEventP0)(((CommonTeamEditorBase)(this)).u_EventBtn_PutAway)).Remove((UIEventHandleP0)(((CommonTeamEditorBase)(this)).u_EventBtn_PutAwayHandle));
		}

		protected virtual void OnEventBtn_TacticalAdjustmentAction()
		{
		}

		protected virtual void OnEventBtn_HelpAction()
		{
		}

		protected virtual void OnEventBtn_MyTeamDetailAction()
		{
		}

		protected virtual void OnEventBtn_EnemyTeamDetailAction()
		{
		}

		protected virtual void OnEventBtn_StrategyDetailsAction()
		{
		}

		protected virtual void OnEventBtn_ExpandAction()
		{
		}

		protected virtual void OnEventBtn_PutAwayAction()
		{
		}

		public virtual void ApplyStateTitleUIStateBinder(ETitleUIStateBinder stateEnum)
		{
			((UIStateBinder)(((CommonTeamEditorBase)(this)).u_ComTitleUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateAdjustProgress(EAdjustProgress stateEnum)
		{
			((UIStateBinder)(((CommonTeamEditorBase)(this)).u_ComBtn_TacticalAdjustmentUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
