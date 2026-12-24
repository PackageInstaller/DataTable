namespace VGame.YIUI.PVPMainEntrance
{
	public abstract class PVPMainEntrancePanelBase : BasePanel
	{
		public enum EModeStates
		{
			Default,
			InvitationMode,
			PeakMode,
			BalanceMode
		}

		public enum EInvitationStates
		{
			Normal,
			Lock
		}

		public enum EPeakStates
		{
			Normal,
			Lock
		}

		public enum EBalanceStates
		{
			Normal,
			Lock
		}

		public enum EBalanceTimes
		{
			Free,
			Cost,
			Continue
		}

		public enum EBox
		{
			Rank1,
			Rank2,
			Rank3,
			Rank4,
			Rank5
		}

		public const string PkgName = "PVPMainEntrance";

		public const string ResName = "PVPMainEntrancePanel";

		public const string ResLoadPath = "VGameUI/PVPMainEntrance/Prefabs/PVPMainEntrancePanel.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public UIStateBinder u_ComModeStates_1 { get; private set; }

		public UIStateBinder u_ComInvitationStates { get; private set; }

		public UIStateBinder u_ComPeakStates { get; private set; }

		public UIStateBinder u_ComBalanceStates { get; private set; }

		public UIStateBinder u_ComBalanceTimes { get; private set; }

		public UIAnimationAdapter u_ComPVPMainEntrancePanelUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComBox { get; private set; }

		public RectTransform u_ComBGLayerRectTransform { get; private set; }

		public Image u_ComBg_MainImage { get; private set; }

		public Image u_ComBg_Main_VX1Image { get; private set; }

		public Image u_ComBg_Main_VX2Image { get; private set; }

		public Image u_ComBg_Main_VX3Image { get; private set; }

		public CanvasGroup u_ComImg_VX_GlowCanvasGroup { get; private set; }

		public Image u_ComImg_Deco_3Image { get; private set; }

		public TextMeshProUGUI u_ComTxt_SubTitle_3TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI_1 { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointNewUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_SubTitle_3TextMeshProUGUI_1 { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI_2 { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI_3 { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointNewUIAnimationAdapter_1 { get; private set; }

		public TextMeshProUGUI u_ComTxt_SubTitle_3TextMeshProUGUI_2 { get; private set; }

		public TextMeshProUGUI u_ComTxt_EntryTitle { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointNewUIAnimationAdapter_2 { get; private set; }

		public CanvasGroup u_ComPanel_TitleCanvasGroup { get; private set; }

		public RectTransform u_ComBtn_TipsRectTransform { get; private set; }

		public UIButton u_ComOnClickUIButton { get; private set; }

		public UIDataValueInt u_DataCostTicketCount { get; private set; }

		public UIDataValueInt u_DataRemainFreeCount { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public Item_Currency u_UIItem_Currency { get; private set; }

		public UIEventP0 u_EventJoinRoom { get; private set; }

		protected UIEventHandleP0 u_EventJoinRoomHandle { get; private set; }

		public UIEventP0 u_EventCreateRoom { get; private set; }

		protected UIEventHandleP0 u_EventCreateRoomHandle { get; private set; }

		public UIEventP0 u_EventInviteMode { get; private set; }

		protected UIEventHandleP0 u_EventInviteModeHandle { get; private set; }

		public UIEventP0 u_EventPeakMode { get; private set; }

		protected UIEventHandleP0 u_EventPeakModeHandle { get; private set; }

		public UIEventP0 u_EventSpaceTimeCupMode { get; private set; }

		protected UIEventHandleP0 u_EventSpaceTimeCupModeHandle { get; private set; }

		public UIEventP0 u_EventStartSpaceTimeCup { get; private set; }

		protected UIEventHandleP0 u_EventStartSpaceTimeCupHandle { get; private set; }

		public UIEventP0 u_EventClickCheckBattleRecord { get; private set; }

		protected UIEventHandleP0 u_EventClickCheckBattleRecordHandle { get; private set; }

		public UIEventP0 u_EventClickStartPeak { get; private set; }

		protected UIEventHandleP0 u_EventClickStartPeakHandle { get; private set; }

		public UIEventP0 u_EventClickTips { get; private set; }

		protected UIEventHandleP0 u_EventClickTipsHandle { get; private set; }

		public UIEventP0 u_EventClickItemTips { get; private set; }

		protected UIEventHandleP0 u_EventClickItemTipsHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((PVPMainEntrancePanelBase)(this)).u_ComModeStates_1 = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComModeStates_1")));
			((PVPMainEntrancePanelBase)(this)).u_ComInvitationStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComInvitationStates")));
			((PVPMainEntrancePanelBase)(this)).u_ComPeakStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComPeakStates")));
			((PVPMainEntrancePanelBase)(this)).u_ComBalanceStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBalanceStates")));
			((PVPMainEntrancePanelBase)(this)).u_ComBalanceTimes = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBalanceTimes")));
			((PVPMainEntrancePanelBase)(this)).u_ComPVPMainEntrancePanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComPVPMainEntrancePanelUIAnimationAdapter")));
			((PVPMainEntrancePanelBase)(this)).u_ComBox = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBox")));
			((PVPMainEntrancePanelBase)(this)).u_ComBGLayerRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBGLayerRectTransform")));
			((PVPMainEntrancePanelBase)(this)).u_ComBg_MainImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_MainImage")));
			((PVPMainEntrancePanelBase)(this)).u_ComBg_Main_VX1Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_Main_VX1Image")));
			((PVPMainEntrancePanelBase)(this)).u_ComBg_Main_VX2Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_Main_VX2Image")));
			((PVPMainEntrancePanelBase)(this)).u_ComBg_Main_VX3Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_Main_VX3Image")));
			((PVPMainEntrancePanelBase)(this)).u_ComImg_VX_GlowCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComImg_VX_GlowCanvasGroup")));
			((PVPMainEntrancePanelBase)(this)).u_ComImg_Deco_3Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Deco_3Image")));
			((PVPMainEntrancePanelBase)(this)).u_ComTxt_SubTitle_3TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SubTitle_3TextMeshProUGUI")));
			((PVPMainEntrancePanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((PVPMainEntrancePanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI_1")));
			((PVPMainEntrancePanelBase)(this)).u_ComItem_RedPointNewUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointNewUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((PVPMainEntrancePanelBase)(this)).u_ComItem_RedPointNewUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((PVPMainEntrancePanelBase)(this)).u_ComTxt_SubTitle_3TextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SubTitle_3TextMeshProUGUI_1")));
			((PVPMainEntrancePanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI_2 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI_2")));
			((PVPMainEntrancePanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI_3 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI_3")));
			((PVPMainEntrancePanelBase)(this)).u_ComItem_RedPointNewUIAnimationAdapter_1 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointNewUIAnimationAdapter_1")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[1];
			array2[0] = ((PVPMainEntrancePanelBase)(this)).u_ComItem_RedPointNewUIAnimationAdapter_1;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
			((PVPMainEntrancePanelBase)(this)).u_ComTxt_SubTitle_3TextMeshProUGUI_2 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SubTitle_3TextMeshProUGUI_2")));
			((PVPMainEntrancePanelBase)(this)).u_ComTxt_EntryTitle = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_EntryTitle")));
			((PVPMainEntrancePanelBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((PVPMainEntrancePanelBase)(this)).u_ComItem_RedPointNewUIAnimationAdapter_2 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointNewUIAnimationAdapter_2")));
			UIAnimationAdapter[] array3 = new UIAnimationAdapter[1];
			array3[ExprUtility.Multiply((-1691519837), (0))] = ((PVPMainEntrancePanelBase)(this)).u_ComItem_RedPointNewUIAnimationAdapter_2;
			((UIBase)(this)).AddExtraAnimAdapter((array3));
			((PVPMainEntrancePanelBase)(this)).u_ComPanel_TitleCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComPanel_TitleCanvasGroup")));
			((PVPMainEntrancePanelBase)(this)).u_ComBtn_TipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_TipsRectTransform")));
			((PVPMainEntrancePanelBase)(this)).u_ComOnClickUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComOnClickUIButton")));
			((PVPMainEntrancePanelBase)(this)).u_DataCostTicketCount = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataCostTicketCount")));
			((PVPMainEntrancePanelBase)(this)).u_DataRemainFreeCount = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataRemainFreeCount")));
			((PVPMainEntrancePanelBase)(this)).u_EventJoinRoom = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventJoinRoom")));
			((PVPMainEntrancePanelBase)(this)).u_EventJoinRoomHandle = (UIEventHandleP0)(((UIEventP0)(((PVPMainEntrancePanelBase)(this)).u_EventJoinRoom)).Add((UIEventDelegate)(new UIEventDelegate(OnEventJoinRoomAction))));
			((PVPMainEntrancePanelBase)(this)).u_EventCreateRoom = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventCreateRoom")));
			((PVPMainEntrancePanelBase)(this)).u_EventCreateRoomHandle = (UIEventHandleP0)(((UIEventP0)(((PVPMainEntrancePanelBase)(this)).u_EventCreateRoom)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCreateRoomAction))));
			((PVPMainEntrancePanelBase)(this)).u_EventInviteMode = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventInviteMode")));
			((PVPMainEntrancePanelBase)(this)).u_EventInviteModeHandle = (UIEventHandleP0)(((UIEventP0)(((PVPMainEntrancePanelBase)(this)).u_EventInviteMode)).Add((UIEventDelegate)(new UIEventDelegate(OnEventInviteModeAction))));
			((PVPMainEntrancePanelBase)(this)).u_EventPeakMode = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventPeakMode")));
			((PVPMainEntrancePanelBase)(this)).u_EventPeakModeHandle = (UIEventHandleP0)(((UIEventP0)(((PVPMainEntrancePanelBase)(this)).u_EventPeakMode)).Add((UIEventDelegate)(new UIEventDelegate(OnEventPeakModeAction))));
			((PVPMainEntrancePanelBase)(this)).u_EventSpaceTimeCupMode = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSpaceTimeCupMode")));
			((PVPMainEntrancePanelBase)(this)).u_EventSpaceTimeCupModeHandle = (UIEventHandleP0)(((UIEventP0)(((PVPMainEntrancePanelBase)(this)).u_EventSpaceTimeCupMode)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSpaceTimeCupModeAction))));
			((PVPMainEntrancePanelBase)(this)).u_EventStartSpaceTimeCup = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventStartSpaceTimeCup")));
			((PVPMainEntrancePanelBase)(this)).u_EventStartSpaceTimeCupHandle = (UIEventHandleP0)(((UIEventP0)(((PVPMainEntrancePanelBase)(this)).u_EventStartSpaceTimeCup)).Add((UIEventDelegate)(new UIEventDelegate(OnEventStartSpaceTimeCupAction))));
			((PVPMainEntrancePanelBase)(this)).u_EventClickCheckBattleRecord = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickCheckBattleRecord")));
			((PVPMainEntrancePanelBase)(this)).u_EventClickCheckBattleRecordHandle = (UIEventHandleP0)(((UIEventP0)(((PVPMainEntrancePanelBase)(this)).u_EventClickCheckBattleRecord)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickCheckBattleRecordAction))));
			((PVPMainEntrancePanelBase)(this)).u_EventClickStartPeak = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickStartPeak")));
			((PVPMainEntrancePanelBase)(this)).u_EventClickStartPeakHandle = (UIEventHandleP0)(((UIEventP0)(((PVPMainEntrancePanelBase)(this)).u_EventClickStartPeak)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickStartPeakAction))));
			((PVPMainEntrancePanelBase)(this)).u_EventClickTips = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickTips")));
			((PVPMainEntrancePanelBase)(this)).u_EventClickTipsHandle = (UIEventHandleP0)(((UIEventP0)(((PVPMainEntrancePanelBase)(this)).u_EventClickTips)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickTipsAction))));
			((PVPMainEntrancePanelBase)(this)).u_EventClickItemTips = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickItemTips")));
			((PVPMainEntrancePanelBase)(this)).u_EventClickItemTipsHandle = (UIEventHandleP0)(((UIEventP0)(((PVPMainEntrancePanelBase)(this)).u_EventClickItemTips)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickItemTipsAction))));
			((PVPMainEntrancePanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
			((PVPMainEntrancePanelBase)(this)).u_UIItem_Currency = (Item_Currency)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Currency>((string)("Item_Currency")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((PVPMainEntrancePanelBase)(this)).u_EventJoinRoom)).Remove((UIEventHandleP0)(((PVPMainEntrancePanelBase)(this)).u_EventJoinRoomHandle));
			((UIEventP0)(((PVPMainEntrancePanelBase)(this)).u_EventCreateRoom)).Remove((UIEventHandleP0)(((PVPMainEntrancePanelBase)(this)).u_EventCreateRoomHandle));
			((UIEventP0)(((PVPMainEntrancePanelBase)(this)).u_EventInviteMode)).Remove((UIEventHandleP0)(((PVPMainEntrancePanelBase)(this)).u_EventInviteModeHandle));
			((UIEventP0)(((PVPMainEntrancePanelBase)(this)).u_EventPeakMode)).Remove((UIEventHandleP0)(((PVPMainEntrancePanelBase)(this)).u_EventPeakModeHandle));
			((UIEventP0)(((PVPMainEntrancePanelBase)(this)).u_EventSpaceTimeCupMode)).Remove((UIEventHandleP0)(((PVPMainEntrancePanelBase)(this)).u_EventSpaceTimeCupModeHandle));
			((UIEventP0)(((PVPMainEntrancePanelBase)(this)).u_EventStartSpaceTimeCup)).Remove((UIEventHandleP0)(((PVPMainEntrancePanelBase)(this)).u_EventStartSpaceTimeCupHandle));
			((UIEventP0)(((PVPMainEntrancePanelBase)(this)).u_EventClickCheckBattleRecord)).Remove((UIEventHandleP0)(((PVPMainEntrancePanelBase)(this)).u_EventClickCheckBattleRecordHandle));
			((UIEventP0)(((PVPMainEntrancePanelBase)(this)).u_EventClickStartPeak)).Remove((UIEventHandleP0)(((PVPMainEntrancePanelBase)(this)).u_EventClickStartPeakHandle));
			((UIEventP0)(((PVPMainEntrancePanelBase)(this)).u_EventClickTips)).Remove((UIEventHandleP0)(((PVPMainEntrancePanelBase)(this)).u_EventClickTipsHandle));
			((UIEventP0)(((PVPMainEntrancePanelBase)(this)).u_EventClickItemTips)).Remove((UIEventHandleP0)(((PVPMainEntrancePanelBase)(this)).u_EventClickItemTipsHandle));
		}

		protected virtual void OnEventJoinRoomAction()
		{
		}

		protected virtual void OnEventCreateRoomAction()
		{
		}

		protected virtual void OnEventInviteModeAction()
		{
		}

		protected virtual void OnEventPeakModeAction()
		{
		}

		protected virtual void OnEventSpaceTimeCupModeAction()
		{
		}

		protected virtual void OnEventStartSpaceTimeCupAction()
		{
		}

		protected virtual void OnEventClickCheckBattleRecordAction()
		{
		}

		protected virtual void OnEventClickStartPeakAction()
		{
		}

		protected virtual void OnEventClickTipsAction()
		{
		}

		protected virtual void OnEventClickItemTipsAction()
		{
		}

		public virtual void ApplyStateModeStates(EModeStates stateEnum)
		{
			((UIStateBinder)(((PVPMainEntrancePanelBase)(this)).u_ComModeStates_1)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateInvitationStates(EInvitationStates stateEnum)
		{
			((UIStateBinder)(((PVPMainEntrancePanelBase)(this)).u_ComInvitationStates)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStatePeakStates(EPeakStates stateEnum)
		{
			((UIStateBinder)(((PVPMainEntrancePanelBase)(this)).u_ComPeakStates)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateBalanceStates(EBalanceStates stateEnum)
		{
			((UIStateBinder)(((PVPMainEntrancePanelBase)(this)).u_ComBalanceStates)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateBalanceTimes(EBalanceTimes stateEnum)
		{
			((UIStateBinder)(((PVPMainEntrancePanelBase)(this)).u_ComBalanceTimes)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateBox(EBox stateEnum)
		{
			((UIStateBinder)(((PVPMainEntrancePanelBase)(this)).u_ComBox)).ApplyState(((int)stateEnum));
		}
	}
}
