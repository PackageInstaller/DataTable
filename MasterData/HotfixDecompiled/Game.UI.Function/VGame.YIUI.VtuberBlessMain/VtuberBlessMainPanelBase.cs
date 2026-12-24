namespace VGame.YIUI.VtuberBlessMain
{
	public abstract class VtuberBlessMainPanelBase : BasePanel
	{
		public enum EViewChange
		{
			SelectedBlessing,
			DailyBlessing,
			MyBlessing
		}

		public enum EIsSelect
		{
			Yes,
			No
		}

		public const string PkgName = "VtuberBlessMain";

		public const string ResName = "VtuberBlessMainPanel";

		public const string ResLoadPath = "VGameUI/VtuberBlessMain/Prefabs/VtuberBlessMainPanel.prefab";

		public static string Item_Festival_BlessingFlow = "VGameUI/VtuberBlessMain/Prefabs/DependentRes/Item_Festival_BlessingFlow.prefab";

		public static string Item_Festival_ClickLikeBtn = "VGameUI/VtuberBlessMain/Prefabs/DependentRes/Item_Festival_ClickLikeBtn.prefab";

		public static string Item_Festival_DailyBlessing = "VGameUI/VtuberBlessMain/Prefabs/DependentRes/Item_Festival_DailyBlessing.prefab";

		public static string Item_Festival_Mission = "VGameUI/VtuberBlessMain/Prefabs/DependentRes/Item_Festival_Mission.prefab";

		public static string Item_Festival_PopupContent = "VGameUI/VtuberBlessMain/Prefabs/DependentRes/Item_Festival_PopupContent.prefab";

		public static string Item_Festival_Resource = "VGameUI/VtuberBlessMain/Prefabs/DependentRes/Item_Festival_Resource.prefab";

		public static string Item_Festival_RoleList_Cell = "VGameUI/VtuberBlessMain/Prefabs/DependentRes/Item_Festival_RoleList_Cell.prefab";

		public static string Item_Festival_SelectedBlessing = "VGameUI/VtuberBlessMain/Prefabs/DependentRes/Item_Festival_SelectedBlessing.prefab";

		public static string Popup_Festival_SwitchList = "VGameUI/VtuberBlessMain/Prefabs/DependentRes/Popup_Festival_SwitchList.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public UIAnimationAdapter u_ComVtuberBlessMainPanelUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComViewChange { get; private set; }

		public RectTransform u_ComBtn_HelpRectTransform { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect u_ComScroll_RoleListLoopHorizontalScrollRect { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_BtnTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ToWhoTextMeshProUGUI { get; private set; }

		public VGameToggleGroup u_ComTabsGroupVGameToggleGroup { get; private set; }

		public UIStateBinder u_ComTab_1UIStateBinder { get; private set; }

		public TextMeshProUGUI u_ComTxt_Tab_NormalTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Tab_SelectedTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Tab_NormalTextMeshProUGUI_1 { get; private set; }

		public TextMeshProUGUI u_ComTxt_Tab_SelectedTextMeshProUGUI_1 { get; private set; }

		public TextMeshProUGUI u_ComTxt_Tab_NormalTextMeshProUGUI_2 { get; private set; }

		public TextMeshProUGUI u_ComTxt_Tab_SelectedTextMeshProUGUI_2 { get; private set; }

		public VGameRedDotBindSingle u_ComRedDotVGameRedDotBindSingle { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointUIAnimationAdapter { get; private set; }

		public Item_Festival_Resource u_UIItem_Festival_Resource { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public UIEventP0 u_EventClickHelpBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickHelpBtnHandle { get; private set; }

		public UIEventP0 u_EventClickTaskBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickTaskBtnHandle { get; private set; }

		public UIEventP0 u_EventClickChangeBatchBlessBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickChangeBatchBlessBtnHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_Festival_BlessingFlow);
			lstRes.Add(Item_Festival_ClickLikeBtn);
			lstRes.Add(Item_Festival_DailyBlessing);
			lstRes.Add(Item_Festival_Mission);
			lstRes.Add(Item_Festival_PopupContent);
			lstRes.Add(Item_Festival_Resource);
			lstRes.Add(Item_Festival_RoleList_Cell);
			lstRes.Add(Item_Festival_SelectedBlessing);
			lstRes.Add(Popup_Festival_SwitchList);
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((VtuberBlessMainPanelBase)(this)).u_ComVtuberBlessMainPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComVtuberBlessMainPanelUIAnimationAdapter")));
			((VtuberBlessMainPanelBase)(this)).u_ComViewChange = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComViewChange")));
			((VtuberBlessMainPanelBase)(this)).u_ComBtn_HelpRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_HelpRectTransform")));
			((VtuberBlessMainPanelBase)(this)).u_ComScroll_RoleListLoopHorizontalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect>((string)("u_ComScroll_RoleListLoopHorizontalScrollRect")));
			((VtuberBlessMainPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((VtuberBlessMainPanelBase)(this)).u_ComTxt_BtnTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_BtnTextMeshProUGUI")));
			((VtuberBlessMainPanelBase)(this)).u_ComTxt_ToWhoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ToWhoTextMeshProUGUI")));
			((VtuberBlessMainPanelBase)(this)).u_ComTabsGroupVGameToggleGroup = (VGameToggleGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameToggleGroup>((string)("u_ComTabsGroupVGameToggleGroup")));
			((VtuberBlessMainPanelBase)(this)).u_ComTab_1UIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTab_1UIStateBinder")));
			((VtuberBlessMainPanelBase)(this)).u_ComTxt_Tab_NormalTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Tab_NormalTextMeshProUGUI")));
			((VtuberBlessMainPanelBase)(this)).u_ComTxt_Tab_SelectedTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Tab_SelectedTextMeshProUGUI")));
			((VtuberBlessMainPanelBase)(this)).u_ComTxt_Tab_NormalTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Tab_NormalTextMeshProUGUI_1")));
			((VtuberBlessMainPanelBase)(this)).u_ComTxt_Tab_SelectedTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Tab_SelectedTextMeshProUGUI_1")));
			((VtuberBlessMainPanelBase)(this)).u_ComTxt_Tab_NormalTextMeshProUGUI_2 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Tab_NormalTextMeshProUGUI_2")));
			((VtuberBlessMainPanelBase)(this)).u_ComTxt_Tab_SelectedTextMeshProUGUI_2 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Tab_SelectedTextMeshProUGUI_2")));
			((VtuberBlessMainPanelBase)(this)).u_ComRedDotVGameRedDotBindSingle = (VGameRedDotBindSingle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameRedDotBindSingle>((string)("u_ComRedDotVGameRedDotBindSingle")));
			((VtuberBlessMainPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[ExprUtility.Multiply((-1691519837), (0))] = ((VtuberBlessMainPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((VtuberBlessMainPanelBase)(this)).u_EventClickHelpBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickHelpBtn")));
			((VtuberBlessMainPanelBase)(this)).u_EventClickHelpBtnHandle = (UIEventHandleP0)(((UIEventP0)(((VtuberBlessMainPanelBase)(this)).u_EventClickHelpBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickHelpBtnAction))));
			((VtuberBlessMainPanelBase)(this)).u_EventClickTaskBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickTaskBtn")));
			((VtuberBlessMainPanelBase)(this)).u_EventClickTaskBtnHandle = (UIEventHandleP0)(((UIEventP0)(((VtuberBlessMainPanelBase)(this)).u_EventClickTaskBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickTaskBtnAction))));
			((VtuberBlessMainPanelBase)(this)).u_EventClickChangeBatchBlessBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickChangeBatchBlessBtn")));
			((VtuberBlessMainPanelBase)(this)).u_EventClickChangeBatchBlessBtnHandle = (UIEventHandleP0)(((UIEventP0)(((VtuberBlessMainPanelBase)(this)).u_EventClickChangeBatchBlessBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickChangeBatchBlessBtnAction))));
			((VtuberBlessMainPanelBase)(this)).u_UIItem_Festival_Resource = (Item_Festival_Resource)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Festival_Resource>((string)("Item_Festival_Resource")));
			((VtuberBlessMainPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((VtuberBlessMainPanelBase)(this)).u_EventClickHelpBtn)).Remove((UIEventHandleP0)(((VtuberBlessMainPanelBase)(this)).u_EventClickHelpBtnHandle));
			((UIEventP0)(((VtuberBlessMainPanelBase)(this)).u_EventClickTaskBtn)).Remove((UIEventHandleP0)(((VtuberBlessMainPanelBase)(this)).u_EventClickTaskBtnHandle));
			((UIEventP0)(((VtuberBlessMainPanelBase)(this)).u_EventClickChangeBatchBlessBtn)).Remove((UIEventHandleP0)(((VtuberBlessMainPanelBase)(this)).u_EventClickChangeBatchBlessBtnHandle));
		}

		protected virtual void OnEventClickHelpBtnAction()
		{
		}

		protected virtual void OnEventClickTaskBtnAction()
		{
		}

		protected virtual void OnEventClickChangeBatchBlessBtnAction()
		{
		}

		public virtual void ApplyStateViewChange(EViewChange stateEnum)
		{
			((UIStateBinder)(((VtuberBlessMainPanelBase)(this)).u_ComViewChange)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsSelect(EIsSelect stateEnum)
		{
			((UIStateBinder)(((VtuberBlessMainPanelBase)(this)).u_ComTab_1UIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
