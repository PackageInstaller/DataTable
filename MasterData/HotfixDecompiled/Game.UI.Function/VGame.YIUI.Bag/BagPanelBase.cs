namespace VGame.YIUI.Bag
{
	public abstract class BagPanelBase : BasePanel
	{
		public const string PkgName = "Bag";

		public const string ResName = "BagPanel";

		public const string ResLoadPath = "VGameUI/Bag/Prefabs/BagPanel.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)ExprUtility.Multiply((-1691519837), (0));

		public VGameToggleGroup u_ComPanel_BtnGroupVGameToggleGroup { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointUIAnimationAdapter { get; private set; }

		public RectTransform u_ComItemEmptyRectTransform { get; private set; }

		public RectTransform u_ComTitleRectTransform { get; private set; }

		public TextMeshProUGUI u_ComBagnum { get; private set; }

		public RectTransform u_ComDetails_itemRectTransform { get; private set; }

		public TextMeshProUGUI u_ComMingzi { get; private set; }

		public Image u_ComIconImage { get; private set; }

		public TextMeshProUGUI u_ComNum { get; private set; }

		public RectTransform u_ComUse_BtnRectTransform { get; private set; }

		public TextMeshProUGUI u_ComItemdesc { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public Panel_Filter u_UIPanel_Filter { get; private set; }

		public Btn_Big u_UIUse_Btn { get; private set; }

		public Btn_Common_Big u_UIBtn_Common_Big { get; private set; }

		public UIEventP0 u_EventSortButton { get; private set; }

		protected UIEventHandleP0 u_EventSortButtonHandle { get; private set; }

		public UIEventP0 u_EventUse_Btn { get; private set; }

		protected UIEventHandleP0 u_EventUse_BtnHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((BagPanelBase)(this)).u_ComPanel_BtnGroupVGameToggleGroup = (VGameToggleGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameToggleGroup>((string)("u_ComPanel_BtnGroupVGameToggleGroup")));
			((BagPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((BagPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((BagPanelBase)(this)).u_ComItemEmptyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItemEmptyRectTransform")));
			((BagPanelBase)(this)).u_ComTitleRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTitleRectTransform")));
			((BagPanelBase)(this)).u_ComBagnum = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComBagnum")));
			((BagPanelBase)(this)).u_ComDetails_itemRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComDetails_itemRectTransform")));
			((BagPanelBase)(this)).u_ComMingzi = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComMingzi")));
			((BagPanelBase)(this)).u_ComIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIconImage")));
			((BagPanelBase)(this)).u_ComNum = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComNum")));
			((BagPanelBase)(this)).u_ComUse_BtnRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComUse_BtnRectTransform")));
			((BagPanelBase)(this)).u_ComItemdesc = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComItemdesc")));
			((BagPanelBase)(this)).u_EventSortButton = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSortButton")));
			((BagPanelBase)(this)).u_EventSortButtonHandle = (UIEventHandleP0)(((UIEventP0)(((BagPanelBase)(this)).u_EventSortButton)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSortButtonAction))));
			((BagPanelBase)(this)).u_EventUse_Btn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventUse_Btn")));
			((BagPanelBase)(this)).u_EventUse_BtnHandle = (UIEventHandleP0)(((UIEventP0)(((BagPanelBase)(this)).u_EventUse_Btn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventUse_BtnAction))));
			((BagPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
			((BagPanelBase)(this)).u_UIPanel_Filter = (Panel_Filter)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Filter>((string)("Panel_Filter")));
			((BagPanelBase)(this)).u_UIUse_Btn = (Btn_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Big>((string)("Use_Btn")));
			((BagPanelBase)(this)).u_UIBtn_Common_Big = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("Btn_Common_Big")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((BagPanelBase)(this)).u_EventSortButton)).Remove((UIEventHandleP0)(((BagPanelBase)(this)).u_EventSortButtonHandle));
			((UIEventP0)(((BagPanelBase)(this)).u_EventUse_Btn)).Remove((UIEventHandleP0)(((BagPanelBase)(this)).u_EventUse_BtnHandle));
		}

		protected virtual void OnEventSortButtonAction()
		{
		}

		protected virtual void OnEventUse_BtnAction()
		{
		}
	}
}
