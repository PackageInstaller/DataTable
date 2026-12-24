namespace VGame.YIUI.ReflectionCardInherit
{
	public abstract class ReflectionCardInheritPanelBase : BasePanel
	{
		public enum EShowDiscard
		{
			ShowDiscard,
			HideDiscard
		}

		public enum ESwitchPageBtnColor
		{
			LeftGray,
			RightGray,
			Normal
		}

		public enum EBtnStates
		{
			Normal,
			Click
		}

		public const string PkgName = "ReflectionCardInherit";

		public const string ResName = "ReflectionCardInheritPanel";

		public const string ResLoadPath = "VGameUI/ReflectionCardInherit/Prefabs/ReflectionCardInheritPanel.prefab";

		public static string Btn_TrashCan = "VGameUI/ReflectionCardInherit/Prefabs/DependentRes/Btn_TrashCan.prefab";

		public static string Item_Expcard_InheritDiscard = "VGameUI/ReflectionCardInherit/Prefabs/DependentRes/Item_Expcard_InheritDiscard.prefab";

		public static string Item_InheritRating = "VGameUI/ReflectionCardInherit/Prefabs/DependentRes/Item_InheritRating.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(68);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)ExprUtility.Multiply((-1691519837), (0));

		public CanvasGroup u_ComReflectionCardInheritPanelCanvasGroup { get; private set; }

		public UIStateBinder u_ComShowDiscard { get; private set; }

		public UIAnimationAdapter u_ComReflectionCardInheritPanelUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComRubbingBgUIAnimationAdapter { get; private set; }

		public RectTransform u_ComCloseTrashRectTransform { get; private set; }

		public UIButton u_ComBtn_HelpUIButton { get; private set; }

		public UIStateBinder u_ComSwitchPageBtnColor { get; private set; }

		public UIButton u_ComBtn_LeftUIButton { get; private set; }

		public UIButton u_ComBtn_RightUIButton { get; private set; }

		public CScrollViewOneCenter u_ComBagScrollViewCScrollViewOneCenter { get; private set; }

		public UIStateBinder u_ComBtnStates { get; private set; }

		public UIButton u_ComBtn_TrashCanYIUIButton { get; private set; }

		public Animator u_ComBtn_TrashCanAnimator { get; private set; }

		public TextMeshProUGUI u_ComTrash_Txt_NumTextMeshProUGUI { get; private set; }

		public UIAnimationAdapter u_ComNode_DiscardInfoUIAnimationAdapter { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect u_ComSv_DiscardLoopHorizontalScrollRect { get; private set; }

		public TextMeshProUGUI u_ComCultivationTitleTextTextMeshProUGUI { get; private set; }

		public RectTransform u_ComEmptyRectTransform { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalGroup { get; private set; }

		public GridLayoutGroup u_ComContentGridLayoutGroup { get; private set; }

		public RectTransform u_ComRightEdgeDetectRectTransform { get; private set; }

		public CEdgeDetect u_ComRightEdgeDetectCEdgeDetect { get; private set; }

		public TextMeshProUGUI u_ComInheritedCntTextTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComMemoryScoreLimitDesTextMeshProUGUI { get; private set; }

		public RectTransform u_ComDragItemParentRectTransform { get; private set; }

		public UIButton u_ComCloseDetailsUIButton { get; private set; }

		public UIDataValueString u_DataRateText { get; private set; }

		public UIDataValueString u_DataTxt_Num { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public Item_CultivationScore u_UIItem_CultivationScore { get; private set; }

		public Item_InheritRating u_UIItem_InheritRating { get; private set; }

		public Item_InheritRating u_UIItem_InheritRating_1 { get; private set; }

		public Item_InheritRating u_UIItem_InheritRating_2 { get; private set; }

		public Item_InheritRating u_UIItem_InheritRating_3 { get; private set; }

		public Item_EmptyState u_UIItem_EmptyState { get; private set; }

		public Btn_Common_Mid u_UIBtn_GiveUp { get; private set; }

		public Btn_Common_Mid u_UIBtn_Refresh { get; private set; }

		public Btn_Common_Big u_UIBtn_Confirm { get; private set; }

		public Item_ExpCard_Record u_UIItem_ExpCard_Record { get; private set; }

		public Tips_Feature u_UITips_Feature { get; private set; }

		public List<Item_InheritRating> Item_InheritRatingList { get; private set; }

		public List<Btn_Common_Mid> Btn_Common_MidList { get; private set; }

		public UIEventP0 u_EventClickGiveupBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickGiveupBtnHandle { get; private set; }

		public UIEventP0 u_EventClickDesBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickDesBtnHandle { get; private set; }

		public UIEventP0 u_EventClickResetBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickResetBtnHandle { get; private set; }

		public UIEventP0 u_EventClickBtn_Right { get; private set; }

		protected UIEventHandleP0 u_EventClickBtn_RightHandle { get; private set; }

		public UIEventP0 u_EventClickBtn_Left { get; private set; }

		protected UIEventHandleP0 u_EventClickBtn_LeftHandle { get; private set; }

		public UIEventP0 u_EventCloseTips { get; private set; }

		protected UIEventHandleP0 u_EventCloseTipsHandle { get; private set; }

		public UIEventP0 u_EventCloseTrash { get; private set; }

		protected UIEventHandleP0 u_EventCloseTrashHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Btn_TrashCan);
			lstRes.Add(Item_Expcard_InheritDiscard);
			lstRes.Add(Item_InheritRating);
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((ReflectionCardInheritPanelBase)(this)).u_ComReflectionCardInheritPanelCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComReflectionCardInheritPanelCanvasGroup")));
			((ReflectionCardInheritPanelBase)(this)).u_ComShowDiscard = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComShowDiscard")));
			((ReflectionCardInheritPanelBase)(this)).u_ComReflectionCardInheritPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComReflectionCardInheritPanelUIAnimationAdapter")));
			((ReflectionCardInheritPanelBase)(this)).u_ComRubbingBgUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComRubbingBgUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((ReflectionCardInheritPanelBase)(this)).u_ComRubbingBgUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((ReflectionCardInheritPanelBase)(this)).u_ComCloseTrashRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCloseTrashRectTransform")));
			((ReflectionCardInheritPanelBase)(this)).u_ComBtn_HelpUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_HelpUIButton")));
			((ReflectionCardInheritPanelBase)(this)).u_ComSwitchPageBtnColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSwitchPageBtnColor")));
			((ReflectionCardInheritPanelBase)(this)).u_ComBtn_LeftUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_LeftUIButton")));
			((ReflectionCardInheritPanelBase)(this)).u_ComBtn_RightUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_RightUIButton")));
			((ReflectionCardInheritPanelBase)(this)).u_ComBagScrollViewCScrollViewOneCenter = (CScrollViewOneCenter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CScrollViewOneCenter>((string)("u_ComBagScrollViewCScrollViewOneCenter")));
			((ReflectionCardInheritPanelBase)(this)).u_ComBtnStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBtnStates")));
			((ReflectionCardInheritPanelBase)(this)).u_ComBtn_TrashCanYIUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_TrashCanYIUIButton")));
			((ReflectionCardInheritPanelBase)(this)).u_ComBtn_TrashCanAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBtn_TrashCanAnimator")));
			((ReflectionCardInheritPanelBase)(this)).u_ComTrash_Txt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTrash_Txt_NumTextMeshProUGUI")));
			((ReflectionCardInheritPanelBase)(this)).u_ComNode_DiscardInfoUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComNode_DiscardInfoUIAnimationAdapter")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[1];
			array2[0] = ((ReflectionCardInheritPanelBase)(this)).u_ComNode_DiscardInfoUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
			((ReflectionCardInheritPanelBase)(this)).u_ComSv_DiscardLoopHorizontalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect>((string)("u_ComSv_DiscardLoopHorizontalScrollRect")));
			((ReflectionCardInheritPanelBase)(this)).u_ComCultivationTitleTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComCultivationTitleTextTextMeshProUGUI")));
			((ReflectionCardInheritPanelBase)(this)).u_ComEmptyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEmptyRectTransform")));
			((ReflectionCardInheritPanelBase)(this)).u_ComLoopScrollVerticalGroup = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalGroup")));
			((ReflectionCardInheritPanelBase)(this)).u_ComContentGridLayoutGroup = (GridLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<GridLayoutGroup>((string)("u_ComContentGridLayoutGroup")));
			((ReflectionCardInheritPanelBase)(this)).u_ComRightEdgeDetectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRightEdgeDetectRectTransform")));
			((ReflectionCardInheritPanelBase)(this)).u_ComRightEdgeDetectCEdgeDetect = (CEdgeDetect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CEdgeDetect>((string)("u_ComRightEdgeDetectCEdgeDetect")));
			((ReflectionCardInheritPanelBase)(this)).u_ComInheritedCntTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComInheritedCntTextTextMeshProUGUI")));
			((ReflectionCardInheritPanelBase)(this)).u_ComMemoryScoreLimitDesTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComMemoryScoreLimitDesTextMeshProUGUI")));
			((ReflectionCardInheritPanelBase)(this)).u_ComDragItemParentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComDragItemParentRectTransform")));
			((ReflectionCardInheritPanelBase)(this)).u_ComCloseDetailsUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComCloseDetailsUIButton")));
			((ReflectionCardInheritPanelBase)(this)).u_DataRateText = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataRateText")));
			((ReflectionCardInheritPanelBase)(this)).u_DataTxt_Num = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataTxt_Num")));
			((ReflectionCardInheritPanelBase)(this)).u_EventClickGiveupBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickGiveupBtn")));
			((ReflectionCardInheritPanelBase)(this)).u_EventClickGiveupBtnHandle = (UIEventHandleP0)(((UIEventP0)(((ReflectionCardInheritPanelBase)(this)).u_EventClickGiveupBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickGiveupBtnAction))));
			((ReflectionCardInheritPanelBase)(this)).u_EventClickDesBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickDesBtn")));
			((ReflectionCardInheritPanelBase)(this)).u_EventClickDesBtnHandle = (UIEventHandleP0)(((UIEventP0)(((ReflectionCardInheritPanelBase)(this)).u_EventClickDesBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickDesBtnAction))));
			((ReflectionCardInheritPanelBase)(this)).u_EventClickResetBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickResetBtn")));
			((ReflectionCardInheritPanelBase)(this)).u_EventClickResetBtnHandle = (UIEventHandleP0)(((UIEventP0)(((ReflectionCardInheritPanelBase)(this)).u_EventClickResetBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickResetBtnAction))));
			((ReflectionCardInheritPanelBase)(this)).u_EventClickBtn_Right = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickBtn_Right")));
			((ReflectionCardInheritPanelBase)(this)).u_EventClickBtn_RightHandle = (UIEventHandleP0)(((UIEventP0)(((ReflectionCardInheritPanelBase)(this)).u_EventClickBtn_Right)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickBtn_RightAction))));
			((ReflectionCardInheritPanelBase)(this)).u_EventClickBtn_Left = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickBtn_Left")));
			((ReflectionCardInheritPanelBase)(this)).u_EventClickBtn_LeftHandle = (UIEventHandleP0)(((UIEventP0)(((ReflectionCardInheritPanelBase)(this)).u_EventClickBtn_Left)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickBtn_LeftAction))));
			((ReflectionCardInheritPanelBase)(this)).u_EventCloseTips = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventCloseTips")));
			((ReflectionCardInheritPanelBase)(this)).u_EventCloseTipsHandle = (UIEventHandleP0)(((UIEventP0)(((ReflectionCardInheritPanelBase)(this)).u_EventCloseTips)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseTipsAction))));
			((ReflectionCardInheritPanelBase)(this)).u_EventCloseTrash = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventCloseTrash")));
			((ReflectionCardInheritPanelBase)(this)).u_EventCloseTrashHandle = (UIEventHandleP0)(((UIEventP0)(((ReflectionCardInheritPanelBase)(this)).u_EventCloseTrash)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseTrashAction))));
			((ReflectionCardInheritPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
			((ReflectionCardInheritPanelBase)(this)).u_UIItem_CultivationScore = (Item_CultivationScore)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CultivationScore>((string)("Item_CultivationScore")));
			((ReflectionCardInheritPanelBase)(this)).u_UIItem_InheritRating = (Item_InheritRating)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_InheritRating>((string)("Item_InheritRating")));
			((ReflectionCardInheritPanelBase)(this)).u_UIItem_InheritRating_1 = (Item_InheritRating)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_InheritRating>((string)("Item_InheritRating_1")));
			((ReflectionCardInheritPanelBase)(this)).u_UIItem_InheritRating_2 = (Item_InheritRating)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_InheritRating>((string)("Item_InheritRating_2")));
			((ReflectionCardInheritPanelBase)(this)).u_UIItem_InheritRating_3 = (Item_InheritRating)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_InheritRating>((string)("Item_InheritRating_3")));
			((ReflectionCardInheritPanelBase)(this)).u_UIItem_EmptyState = (Item_EmptyState)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_EmptyState>((string)("Item_EmptyState")));
			((ReflectionCardInheritPanelBase)(this)).u_UIBtn_GiveUp = (Btn_Common_Mid)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Mid>((string)("Btn_GiveUp")));
			((ReflectionCardInheritPanelBase)(this)).u_UIBtn_Refresh = (Btn_Common_Mid)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Mid>((string)("Btn_Refresh")));
			((ReflectionCardInheritPanelBase)(this)).u_UIBtn_Confirm = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("Btn_Confirm")));
			((ReflectionCardInheritPanelBase)(this)).u_UIItem_ExpCard_Record = (Item_ExpCard_Record)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_ExpCard_Record>((string)("Item_ExpCard_Record")));
			((ReflectionCardInheritPanelBase)(this)).u_UITips_Feature = (Tips_Feature)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Tips_Feature>((string)("Tips_Feature")));
			((ReflectionCardInheritPanelBase)(this)).Item_InheritRatingList = (List<Item_InheritRating>)(new List<Item_InheritRating>(4)
			{
				((ReflectionCardInheritPanelBase)(this)).u_UIItem_InheritRating,
				((ReflectionCardInheritPanelBase)(this)).u_UIItem_InheritRating_1,
				((ReflectionCardInheritPanelBase)(this)).u_UIItem_InheritRating_2,
				((ReflectionCardInheritPanelBase)(this)).u_UIItem_InheritRating_3
			});
			((ReflectionCardInheritPanelBase)(this)).Btn_Common_MidList = (List<Btn_Common_Mid>)(new List<Btn_Common_Mid>(2)
			{
				((ReflectionCardInheritPanelBase)(this)).u_UIBtn_GiveUp,
				((ReflectionCardInheritPanelBase)(this)).u_UIBtn_Refresh
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((ReflectionCardInheritPanelBase)(this)).u_EventClickGiveupBtn)).Remove((UIEventHandleP0)(((ReflectionCardInheritPanelBase)(this)).u_EventClickGiveupBtnHandle));
			((UIEventP0)(((ReflectionCardInheritPanelBase)(this)).u_EventClickDesBtn)).Remove((UIEventHandleP0)(((ReflectionCardInheritPanelBase)(this)).u_EventClickDesBtnHandle));
			((UIEventP0)(((ReflectionCardInheritPanelBase)(this)).u_EventClickResetBtn)).Remove((UIEventHandleP0)(((ReflectionCardInheritPanelBase)(this)).u_EventClickResetBtnHandle));
			((UIEventP0)(((ReflectionCardInheritPanelBase)(this)).u_EventClickBtn_Right)).Remove((UIEventHandleP0)(((ReflectionCardInheritPanelBase)(this)).u_EventClickBtn_RightHandle));
			((UIEventP0)(((ReflectionCardInheritPanelBase)(this)).u_EventClickBtn_Left)).Remove((UIEventHandleP0)(((ReflectionCardInheritPanelBase)(this)).u_EventClickBtn_LeftHandle));
			((UIEventP0)(((ReflectionCardInheritPanelBase)(this)).u_EventCloseTips)).Remove((UIEventHandleP0)(((ReflectionCardInheritPanelBase)(this)).u_EventCloseTipsHandle));
			((UIEventP0)(((ReflectionCardInheritPanelBase)(this)).u_EventCloseTrash)).Remove((UIEventHandleP0)(((ReflectionCardInheritPanelBase)(this)).u_EventCloseTrashHandle));
		}

		protected virtual void OnEventClickGiveupBtnAction()
		{
		}

		protected virtual void OnEventClickDesBtnAction()
		{
		}

		protected virtual void OnEventClickResetBtnAction()
		{
		}

		protected virtual void OnEventClickBtn_RightAction()
		{
		}

		protected virtual void OnEventClickBtn_LeftAction()
		{
		}

		protected virtual void OnEventCloseTipsAction()
		{
		}

		protected virtual void OnEventCloseTrashAction()
		{
		}

		public virtual void ApplyStateShowDiscard(EShowDiscard stateEnum)
		{
			((UIStateBinder)(((ReflectionCardInheritPanelBase)(this)).u_ComShowDiscard)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateSwitchPageBtnColor(ESwitchPageBtnColor stateEnum)
		{
			((UIStateBinder)(((ReflectionCardInheritPanelBase)(this)).u_ComSwitchPageBtnColor)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateBtnStates(EBtnStates stateEnum)
		{
			((UIStateBinder)(((ReflectionCardInheritPanelBase)(this)).u_ComBtnStates)).ApplyState(((int)stateEnum));
		}
	}
}
