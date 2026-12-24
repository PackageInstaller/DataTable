namespace VGame.YIUI.ReflectionCardBagSelect
{
	public abstract class ReflectionCardBagSelectPanelBase : BasePanel
	{
		public const string PkgName = "ReflectionCardBagSelect";

		public const string ResName = "ReflectionCardBagSelectPanel";

		public const string ResLoadPath = "VGameUI/ReflectionCardBagSelect/Prefabs/ReflectionCardBagSelectPanel.prefab";

		public static string Item_PageItem = "VGameUI/ReflectionCardBagSelect/Prefabs/DependentRes/Item_PageItem.prefab";

		public static string Item_SelectCard = "VGameUI/ReflectionCardBagSelect/Prefabs/DependentRes/Item_SelectCard.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public static string Item_CountdownTimePath = "VGameUI/Common/Prefabs/Item_CountdownTime.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)64;

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)ExprUtility.Multiply((-1691519837), (0));

		public UIAnimationAdapter u_ComReflectionCardBagSelectPanelUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComRubbingBgUIAnimationAdapter { get; private set; }

		public CScrollViewOneCenter u_ComScrollView_CardsCScrollViewOneCenter { get; private set; }

		public RectTransform u_ComContentRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public UIButton u_ComBtn_CardHelpUIButton { get; private set; }

		public RectTransform u_ComNode_RecordRatingRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_RaringNumTextMeshProUGUI { get; private set; }

		public UIButton u_ComBtn_RecordHelpUIButton { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_PageYIUIMatchUIElementSlot { get; private set; }

		public RectTransform u_ComPanel_BottomBarRectTransform { get; private set; }

		public RectTransform u_ComCommissionTipsRectTransform { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public Item_Currency u_UIItem_Currency { get; private set; }

		public Item_Currency u_UIItem_Currency_1 { get; private set; }

		public Btn_Common_Big u_UIBtn_Common_Big { get; private set; }

		public List<Item_Currency> Item_CurrencyList { get; private set; }

		public UIEventP0 u_EventBtnCardHelp { get; private set; }

		protected UIEventHandleP0 u_EventBtnCardHelpHandle { get; private set; }

		public UIEventP0 u_EventBtnRecordHelp { get; private set; }

		protected UIEventHandleP0 u_EventBtnRecordHelpHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_PageItem);
			lstRes.Add(Item_SelectCard);
			lstRes.Add(Btn_MenuPath);
			lstRes.Add(Item_CountdownTimePath);
		}

		protected sealed override void UIBind()
		{
			((ReflectionCardBagSelectPanelBase)(this)).u_ComReflectionCardBagSelectPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComReflectionCardBagSelectPanelUIAnimationAdapter")));
			((ReflectionCardBagSelectPanelBase)(this)).u_ComRubbingBgUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComRubbingBgUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((ReflectionCardBagSelectPanelBase)(this)).u_ComRubbingBgUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((ReflectionCardBagSelectPanelBase)(this)).u_ComScrollView_CardsCScrollViewOneCenter = (CScrollViewOneCenter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CScrollViewOneCenter>((string)("u_ComScrollView_CardsCScrollViewOneCenter")));
			((ReflectionCardBagSelectPanelBase)(this)).u_ComContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContentRectTransform")));
			((ReflectionCardBagSelectPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((ReflectionCardBagSelectPanelBase)(this)).u_ComBtn_CardHelpUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CardHelpUIButton")));
			((ReflectionCardBagSelectPanelBase)(this)).u_ComNode_RecordRatingRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_RecordRatingRectTransform")));
			((ReflectionCardBagSelectPanelBase)(this)).u_ComTxt_RaringNumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RaringNumTextMeshProUGUI")));
			((ReflectionCardBagSelectPanelBase)(this)).u_ComBtn_RecordHelpUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_RecordHelpUIButton")));
			((ReflectionCardBagSelectPanelBase)(this)).u_ComSlot_PageYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_PageYIUIMatchUIElementSlot")));
			((ReflectionCardBagSelectPanelBase)(this)).u_ComPanel_BottomBarRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_BottomBarRectTransform")));
			((ReflectionCardBagSelectPanelBase)(this)).u_ComCommissionTipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCommissionTipsRectTransform")));
			((ReflectionCardBagSelectPanelBase)(this)).u_EventBtnCardHelp = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtnCardHelp")));
			((ReflectionCardBagSelectPanelBase)(this)).u_EventBtnCardHelpHandle = (UIEventHandleP0)(((UIEventP0)(((ReflectionCardBagSelectPanelBase)(this)).u_EventBtnCardHelp)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtnCardHelpAction))));
			((ReflectionCardBagSelectPanelBase)(this)).u_EventBtnRecordHelp = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtnRecordHelp")));
			((ReflectionCardBagSelectPanelBase)(this)).u_EventBtnRecordHelpHandle = (UIEventHandleP0)(((UIEventP0)(((ReflectionCardBagSelectPanelBase)(this)).u_EventBtnRecordHelp)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtnRecordHelpAction))));
			((ReflectionCardBagSelectPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
			((ReflectionCardBagSelectPanelBase)(this)).u_UIItem_Currency = (Item_Currency)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Currency>((string)("Item_Currency")));
			((ReflectionCardBagSelectPanelBase)(this)).u_UIItem_Currency_1 = (Item_Currency)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Currency>((string)("Item_Currency_1")));
			((ReflectionCardBagSelectPanelBase)(this)).u_UIBtn_Common_Big = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("Btn_Common_Big")));
			((ReflectionCardBagSelectPanelBase)(this)).Item_CurrencyList = (List<Item_Currency>)(new List<Item_Currency>(2)
			{
				((ReflectionCardBagSelectPanelBase)(this)).u_UIItem_Currency,
				((ReflectionCardBagSelectPanelBase)(this)).u_UIItem_Currency_1
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((ReflectionCardBagSelectPanelBase)(this)).u_EventBtnCardHelp)).Remove((UIEventHandleP0)(((ReflectionCardBagSelectPanelBase)(this)).u_EventBtnCardHelpHandle));
			((UIEventP0)(((ReflectionCardBagSelectPanelBase)(this)).u_EventBtnRecordHelp)).Remove((UIEventHandleP0)(((ReflectionCardBagSelectPanelBase)(this)).u_EventBtnRecordHelpHandle));
		}

		protected virtual void OnEventBtnCardHelpAction()
		{
		}

		protected virtual void OnEventBtnRecordHelpAction()
		{
		}
	}
}
