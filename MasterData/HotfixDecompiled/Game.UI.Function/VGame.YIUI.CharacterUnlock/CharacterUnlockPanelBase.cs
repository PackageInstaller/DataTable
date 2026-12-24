namespace VGame.YIUI.CharacterUnlock
{
	public abstract class CharacterUnlockPanelBase : BasePanel
	{
		public enum EState
		{
			Selected,
			Unselected
		}

		public const string PkgName = "CharacterUnlock";

		public const string ResName = "CharacterUnlockPanel";

		public const string ResLoadPath = "VGameUI/CharacterUnlock/Prefabs/CharacterUnlockPanel.prefab";

		public static string CharacterUnkownItem = "VGameUI/CharacterUnlock/Prefabs/DependentRes/CharacterUnkownItem.prefab";

		public static string CharacterUnlockItem = "VGameUI/CharacterUnlock/Prefabs/DependentRes/CharacterUnlockItem.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)32;

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)ExprUtility.Multiply((-1691519837), (0));

		public UIAnimationAdapter u_ComCharacterUnlockPanelUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComPnl_BgUIAnimationAdapter { get; private set; }

		public RectTransform u_ComPnl_CharacterUnkownItem_1RectTransform { get; private set; }

		public RectTransform u_ComPnl_CharacterUnkownItem_2RectTransform { get; private set; }

		public RectTransform u_ComPnl_CharacterUnkownItem_3RectTransform { get; private set; }

		public RectTransform u_ComPnl_CharacterUnkownItem_4RectTransform { get; private set; }

		public RectTransform u_ComPnl_CharacterUnkownItem_5RectTransform { get; private set; }

		public RectTransform u_ComPnl_CharacterUnkownItem_6RectTransform { get; private set; }

		public RectTransform u_ComPnl_CharacterUnkownItem_7RectTransform { get; private set; }

		public RectTransform u_ComPnl_CharacterUnkownItem_8RectTransform { get; private set; }

		public RectTransform u_ComRT_TipsRectTransform { get; private set; }

		public TextMeshProUGUI u_ComW_TextTextMeshProUGUI { get; private set; }

		public VGameToggleGroup u_ComToggleGruopVGameToggleGroup { get; private set; }

		public CanvasGroup u_ComToggleGruopCanvasGroup { get; private set; }

		public UIStateBinder u_ComState { get; private set; }

		public TextMeshProUGUI u_ComTxt_Name_1TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Name_2TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_HelpTextMeshProUGUI { get; private set; }

		public RectTransform u_ComImg_HelpRectTransform { get; private set; }

		public CharacterUnkownItem u_UICharacterUnkownItem_1_1 { get; private set; }

		public CharacterUnkownItem u_UICharacterUnkownItem_2_1 { get; private set; }

		public CharacterUnkownItem u_UICharacterUnkownItem_3_1 { get; private set; }

		public CharacterUnkownItem u_UICharacterUnkownItem_4_1 { get; private set; }

		public CharacterUnkownItem u_UICharacterUnkownItem_5_1 { get; private set; }

		public CharacterUnkownItem u_UICharacterUnkownItem_6_1 { get; private set; }

		public CharacterUnkownItem u_UICharacterUnkownItem_7 { get; private set; }

		public CharacterUnkownItem u_UICharacterUnkownItem_8_1 { get; private set; }

		public CharacterUnkownItem u_UICharacterUnkownItem_9 { get; private set; }

		public CharacterUnkownItem u_UICharacterUnkownItem_10_1 { get; private set; }

		public CharacterUnkownItem u_UICharacterUnkownItem_11 { get; private set; }

		public CharacterUnkownItem u_UICharacterUnkownItem_12 { get; private set; }

		public CharacterUnkownItem u_UICharacterUnkownItem_13 { get; private set; }

		public Item_Resource u_UIItem_Resource { get; private set; }

		public Item_Resource u_UIItem_Resource_1 { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public CharacterUnlockItem u_UICharacterUnlockItem { get; private set; }

		public CharacterUnlockItem u_UICharacterUnlockItem_1 { get; private set; }

		public CharacterUnlockItem u_UICharacterUnlockItem_2 { get; private set; }

		public CharacterUnlockItem u_UICharacterUnlockItem_3 { get; private set; }

		public CharacterUnlockItem u_UICharacterUnlockItem_4 { get; private set; }

		public CharacterUnlockItem u_UICharacterUnlockItem_5 { get; private set; }

		public CharacterUnlockItem u_UICharacterUnlockItem_6 { get; private set; }

		public CharacterUnlockItem u_UICharacterUnlockItem_7 { get; private set; }

		public List<CharacterUnkownItem> CharacterUnkownItemList { get; private set; }

		public List<Item_Resource> Item_ResourceList { get; private set; }

		public List<CharacterUnlockItem> CharacterUnlockItemList { get; private set; }

		public UIEventP0 u_EventClickUnKownItem { get; private set; }

		protected UIEventHandleP0 u_EventClickUnKownItemHandle { get; private set; }

		public UIEventP0 u_EventCloseResourceTip { get; private set; }

		protected UIEventHandleP0 u_EventCloseResourceTipHandle { get; private set; }

		public UIEventP0 u_EventClickHelpBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickHelpBtnHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(CharacterUnkownItem);
			lstRes.Add(CharacterUnlockItem);
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((CharacterUnlockPanelBase)(this)).u_ComCharacterUnlockPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCharacterUnlockPanelUIAnimationAdapter")));
			((CharacterUnlockPanelBase)(this)).u_ComPnl_BgUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComPnl_BgUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((CharacterUnlockPanelBase)(this)).u_ComPnl_BgUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((CharacterUnlockPanelBase)(this)).u_ComPnl_CharacterUnkownItem_1RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_CharacterUnkownItem_1RectTransform")));
			((CharacterUnlockPanelBase)(this)).u_ComPnl_CharacterUnkownItem_2RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_CharacterUnkownItem_2RectTransform")));
			((CharacterUnlockPanelBase)(this)).u_ComPnl_CharacterUnkownItem_3RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_CharacterUnkownItem_3RectTransform")));
			((CharacterUnlockPanelBase)(this)).u_ComPnl_CharacterUnkownItem_4RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_CharacterUnkownItem_4RectTransform")));
			((CharacterUnlockPanelBase)(this)).u_ComPnl_CharacterUnkownItem_5RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_CharacterUnkownItem_5RectTransform")));
			((CharacterUnlockPanelBase)(this)).u_ComPnl_CharacterUnkownItem_6RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_CharacterUnkownItem_6RectTransform")));
			((CharacterUnlockPanelBase)(this)).u_ComPnl_CharacterUnkownItem_7RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_CharacterUnkownItem_7RectTransform")));
			((CharacterUnlockPanelBase)(this)).u_ComPnl_CharacterUnkownItem_8RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_CharacterUnkownItem_8RectTransform")));
			((CharacterUnlockPanelBase)(this)).u_ComRT_TipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_TipsRectTransform")));
			((CharacterUnlockPanelBase)(this)).u_ComW_TextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_TextTextMeshProUGUI")));
			((CharacterUnlockPanelBase)(this)).u_ComToggleGruopVGameToggleGroup = (VGameToggleGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameToggleGroup>((string)("u_ComToggleGruopVGameToggleGroup")));
			((CharacterUnlockPanelBase)(this)).u_ComToggleGruopCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComToggleGruopCanvasGroup")));
			((CharacterUnlockPanelBase)(this)).u_ComState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComState")));
			((CharacterUnlockPanelBase)(this)).u_ComTxt_Name_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Name_1TextMeshProUGUI")));
			((CharacterUnlockPanelBase)(this)).u_ComTxt_Name_2TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Name_2TextMeshProUGUI")));
			((CharacterUnlockPanelBase)(this)).u_ComTxt_HelpTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_HelpTextMeshProUGUI")));
			((CharacterUnlockPanelBase)(this)).u_ComImg_HelpRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_HelpRectTransform")));
			((CharacterUnlockPanelBase)(this)).u_EventClickUnKownItem = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickUnKownItem")));
			((CharacterUnlockPanelBase)(this)).u_EventClickUnKownItemHandle = (UIEventHandleP0)(((UIEventP0)(((CharacterUnlockPanelBase)(this)).u_EventClickUnKownItem)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickUnKownItemAction))));
			((CharacterUnlockPanelBase)(this)).u_EventCloseResourceTip = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventCloseResourceTip")));
			((CharacterUnlockPanelBase)(this)).u_EventCloseResourceTipHandle = (UIEventHandleP0)(((UIEventP0)(((CharacterUnlockPanelBase)(this)).u_EventCloseResourceTip)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseResourceTipAction))));
			((CharacterUnlockPanelBase)(this)).u_EventClickHelpBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickHelpBtn")));
			((CharacterUnlockPanelBase)(this)).u_EventClickHelpBtnHandle = (UIEventHandleP0)(((UIEventP0)(((CharacterUnlockPanelBase)(this)).u_EventClickHelpBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickHelpBtnAction))));
			((CharacterUnlockPanelBase)(this)).u_UICharacterUnkownItem_1_1 = (CharacterUnkownItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CharacterUnkownItem>((string)("u_UICharacterUnkownItem_1_1")));
			((CharacterUnlockPanelBase)(this)).u_UICharacterUnkownItem_2_1 = (CharacterUnkownItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CharacterUnkownItem>((string)("u_UICharacterUnkownItem_2_1")));
			((CharacterUnlockPanelBase)(this)).u_UICharacterUnkownItem_3_1 = (CharacterUnkownItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CharacterUnkownItem>((string)("u_UICharacterUnkownItem_3_1")));
			((CharacterUnlockPanelBase)(this)).u_UICharacterUnkownItem_4_1 = (CharacterUnkownItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CharacterUnkownItem>((string)("u_UICharacterUnkownItem_4_1")));
			((CharacterUnlockPanelBase)(this)).u_UICharacterUnkownItem_5_1 = (CharacterUnkownItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CharacterUnkownItem>((string)("u_UICharacterUnkownItem_5_1")));
			((CharacterUnlockPanelBase)(this)).u_UICharacterUnkownItem_6_1 = (CharacterUnkownItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CharacterUnkownItem>((string)("u_UICharacterUnkownItem_6_1")));
			((CharacterUnlockPanelBase)(this)).u_UICharacterUnkownItem_7 = (CharacterUnkownItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CharacterUnkownItem>((string)("u_UICharacterUnkownItem_7")));
			((CharacterUnlockPanelBase)(this)).u_UICharacterUnkownItem_8_1 = (CharacterUnkownItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CharacterUnkownItem>((string)("u_UICharacterUnkownItem_8_1")));
			((CharacterUnlockPanelBase)(this)).u_UICharacterUnkownItem_9 = (CharacterUnkownItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CharacterUnkownItem>((string)("u_UICharacterUnkownItem_9")));
			((CharacterUnlockPanelBase)(this)).u_UICharacterUnkownItem_10_1 = (CharacterUnkownItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CharacterUnkownItem>((string)("u_UICharacterUnkownItem_10_1")));
			((CharacterUnlockPanelBase)(this)).u_UICharacterUnkownItem_11 = (CharacterUnkownItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CharacterUnkownItem>((string)("u_UICharacterUnkownItem_11")));
			((CharacterUnlockPanelBase)(this)).u_UICharacterUnkownItem_12 = (CharacterUnkownItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CharacterUnkownItem>((string)("u_UICharacterUnkownItem_12")));
			((CharacterUnlockPanelBase)(this)).u_UICharacterUnkownItem_13 = (CharacterUnkownItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CharacterUnkownItem>((string)("u_UICharacterUnkownItem_13")));
			((CharacterUnlockPanelBase)(this)).u_UIItem_Resource = (Item_Resource)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Resource>((string)("Item_Resource")));
			((CharacterUnlockPanelBase)(this)).u_UIItem_Resource_1 = (Item_Resource)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Resource>((string)("Item_Resource_1")));
			((CharacterUnlockPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
			((CharacterUnlockPanelBase)(this)).u_UICharacterUnlockItem = (CharacterUnlockItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CharacterUnlockItem>((string)("CharacterUnlockItem")));
			((CharacterUnlockPanelBase)(this)).u_UICharacterUnlockItem_1 = (CharacterUnlockItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CharacterUnlockItem>((string)("CharacterUnlockItem_1")));
			((CharacterUnlockPanelBase)(this)).u_UICharacterUnlockItem_2 = (CharacterUnlockItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CharacterUnlockItem>((string)("CharacterUnlockItem_2")));
			((CharacterUnlockPanelBase)(this)).u_UICharacterUnlockItem_3 = (CharacterUnlockItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CharacterUnlockItem>((string)("CharacterUnlockItem_3")));
			((CharacterUnlockPanelBase)(this)).u_UICharacterUnlockItem_4 = (CharacterUnlockItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CharacterUnlockItem>((string)("CharacterUnlockItem_4")));
			((CharacterUnlockPanelBase)(this)).u_UICharacterUnlockItem_5 = (CharacterUnlockItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CharacterUnlockItem>((string)("CharacterUnlockItem_5")));
			((CharacterUnlockPanelBase)(this)).u_UICharacterUnlockItem_6 = (CharacterUnlockItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CharacterUnlockItem>((string)("CharacterUnlockItem_6")));
			((CharacterUnlockPanelBase)(this)).u_UICharacterUnlockItem_7 = (CharacterUnlockItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CharacterUnlockItem>((string)("CharacterUnlockItem_7")));
			((CharacterUnlockPanelBase)(this)).CharacterUnkownItemList = (List<CharacterUnkownItem>)(new List<CharacterUnkownItem>(13)
			{
				((CharacterUnlockPanelBase)(this)).u_UICharacterUnkownItem_1_1,
				((CharacterUnlockPanelBase)(this)).u_UICharacterUnkownItem_2_1,
				((CharacterUnlockPanelBase)(this)).u_UICharacterUnkownItem_3_1,
				((CharacterUnlockPanelBase)(this)).u_UICharacterUnkownItem_4_1,
				((CharacterUnlockPanelBase)(this)).u_UICharacterUnkownItem_5_1,
				((CharacterUnlockPanelBase)(this)).u_UICharacterUnkownItem_6_1,
				((CharacterUnlockPanelBase)(this)).u_UICharacterUnkownItem_7,
				((CharacterUnlockPanelBase)(this)).u_UICharacterUnkownItem_8_1,
				((CharacterUnlockPanelBase)(this)).u_UICharacterUnkownItem_9,
				((CharacterUnlockPanelBase)(this)).u_UICharacterUnkownItem_10_1,
				((CharacterUnlockPanelBase)(this)).u_UICharacterUnkownItem_11,
				((CharacterUnlockPanelBase)(this)).u_UICharacterUnkownItem_12,
				((CharacterUnlockPanelBase)(this)).u_UICharacterUnkownItem_13
			});
			((CharacterUnlockPanelBase)(this)).Item_ResourceList = (List<Item_Resource>)(new List<Item_Resource>(2)
			{
				((CharacterUnlockPanelBase)(this)).u_UIItem_Resource,
				((CharacterUnlockPanelBase)(this)).u_UIItem_Resource_1
			});
			((CharacterUnlockPanelBase)(this)).CharacterUnlockItemList = (List<CharacterUnlockItem>)(new List<CharacterUnlockItem>(8)
			{
				((CharacterUnlockPanelBase)(this)).u_UICharacterUnlockItem,
				((CharacterUnlockPanelBase)(this)).u_UICharacterUnlockItem_1,
				((CharacterUnlockPanelBase)(this)).u_UICharacterUnlockItem_2,
				((CharacterUnlockPanelBase)(this)).u_UICharacterUnlockItem_3,
				((CharacterUnlockPanelBase)(this)).u_UICharacterUnlockItem_4,
				((CharacterUnlockPanelBase)(this)).u_UICharacterUnlockItem_5,
				((CharacterUnlockPanelBase)(this)).u_UICharacterUnlockItem_6,
				((CharacterUnlockPanelBase)(this)).u_UICharacterUnlockItem_7
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CharacterUnlockPanelBase)(this)).u_EventClickUnKownItem)).Remove((UIEventHandleP0)(((CharacterUnlockPanelBase)(this)).u_EventClickUnKownItemHandle));
			((UIEventP0)(((CharacterUnlockPanelBase)(this)).u_EventCloseResourceTip)).Remove((UIEventHandleP0)(((CharacterUnlockPanelBase)(this)).u_EventCloseResourceTipHandle));
			((UIEventP0)(((CharacterUnlockPanelBase)(this)).u_EventClickHelpBtn)).Remove((UIEventHandleP0)(((CharacterUnlockPanelBase)(this)).u_EventClickHelpBtnHandle));
		}

		protected virtual void OnEventClickUnKownItemAction()
		{
		}

		protected virtual void OnEventCloseResourceTipAction()
		{
		}

		protected virtual void OnEventClickHelpBtnAction()
		{
		}

		public virtual void ApplyStateState(EState stateEnum)
		{
			((UIStateBinder)(((CharacterUnlockPanelBase)(this)).u_ComState)).ApplyState(((int)stateEnum));
		}
	}
}
