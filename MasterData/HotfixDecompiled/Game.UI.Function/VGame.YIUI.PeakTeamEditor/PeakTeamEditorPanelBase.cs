namespace VGame.YIUI.PeakTeamEditor
{
	public abstract class PeakTeamEditorPanelBase : BasePanel
	{
		public enum ETeamTipsStates
		{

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

		public const string PkgName = "PeakTeamEditor";

		public const string ResName = "PeakTeamEditorPanel";

		public const string ResLoadPath = "VGameUI/PeakTeamEditor/Prefabs/PeakTeamEditorPanel.prefab";

		public static string Item_FanBadge = "VGameUI/PeakTeamEditor/Prefabs/DependentRes/Item_FanBadge.prefab";

		public static string Item_StrategySetPath = "VGameUI/BattleTeamEditor/Prefabs/DependentRes/Item/Item_StrategySet.prefab";

		public static string Tips_StrategyDetailsPath = "VGameUI/BattleTeamEditor/Prefabs/Tips_StrategyDetails.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public UIAnimationAdapter u_ComPeakTeamEditorPanelUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComTeamTipsStates { get; private set; }

		public UIButton u_ComBtn_HelpUIButton { get; private set; }

		public UIButton u_ComBtn_ShareUIButton { get; private set; }

		public RectTransform u_ComRef_W_TeamLeftIDRectTransform { get; private set; }

		public Image u_ComLeft_IconImage { get; private set; }

		public TextMeshProUGUI u_ComLeft_NameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComLeft_LvTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComLeft_IDTextMeshProUGUI { get; private set; }

		public RectTransform u_ComPreparingRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxtTextMeshProUGUI { get; private set; }

		public RectTransform u_ComCountDownRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TimeTextMeshProUGUI { get; private set; }

		public RectTransform u_ComRef_W_TeamRightIDRectTransform { get; private set; }

		public Image u_ComRight_IconImage { get; private set; }

		public TextMeshProUGUI u_ComRight_NameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComRight_LVTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComRight_IDTextMeshProUGUI { get; private set; }

		public RectTransform u_ComMidMaskRectTransform { get; private set; }

		public UIButton u_ComBtn_TacticalAdjustmentUIButton { get; private set; }

		public UIStateBinder u_ComBtn_TacticalAdjustmentUIStateBinder { get; private set; }

		public TextMeshProUGUI u_ComPlete { get; private set; }

		public TextMeshProUGUI u_ComU_CountdownText { get; private set; }

		public TextMeshProUGUI u_ComU_TimeText { get; private set; }

		public RectTransform u_ComTeamStatesRectTransform { get; private set; }

		public CommonTeamEditor u_UICommonTeamEditor { get; private set; }

		public Btn_Battle_Back u_UIBtn_Battle_Back { get; private set; }

		public Item_FanBadge u_UIItem_FanBadge_1 { get; private set; }

		public Item_FanBadge u_UIItem_FanBadge_2 { get; private set; }

		public Item_TeamState_Tips u_UIItem_TeamState_Tips_1 { get; private set; }

		public Item_TeamState_Tips u_UIItem_TeamState_Tips_2 { get; private set; }

		public List<Item_FanBadge> Item_FanBadgeList { get; private set; }

		public List<Item_TeamState_Tips> Item_TeamState_TipsList { get; private set; }

		public UIEventP0 u_EventStartGame { get; private set; }

		protected UIEventHandleP0 u_EventStartGameHandle { get; private set; }

		public UIEventP0 u_EventHelp { get; private set; }

		protected UIEventHandleP0 u_EventHelpHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_FanBadge);
			lstRes.Add(Item_StrategySetPath);
			lstRes.Add(Tips_StrategyDetailsPath);
		}

		protected sealed override void UIBind()
		{
			((PeakTeamEditorPanelBase)(this)).u_ComPeakTeamEditorPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComPeakTeamEditorPanelUIAnimationAdapter")));
			((PeakTeamEditorPanelBase)(this)).u_ComTeamTipsStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTeamTipsStates")));
			((PeakTeamEditorPanelBase)(this)).u_ComBtn_HelpUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_HelpUIButton")));
			((PeakTeamEditorPanelBase)(this)).u_ComBtn_ShareUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_ShareUIButton")));
			((PeakTeamEditorPanelBase)(this)).u_ComRef_W_TeamLeftIDRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRef_W_TeamLeftIDRectTransform")));
			((PeakTeamEditorPanelBase)(this)).u_ComLeft_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComLeft_IconImage")));
			((PeakTeamEditorPanelBase)(this)).u_ComLeft_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComLeft_NameTextMeshProUGUI")));
			((PeakTeamEditorPanelBase)(this)).u_ComLeft_LvTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComLeft_LvTextMeshProUGUI")));
			((PeakTeamEditorPanelBase)(this)).u_ComLeft_IDTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComLeft_IDTextMeshProUGUI")));
			((PeakTeamEditorPanelBase)(this)).u_ComPreparingRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPreparingRectTransform")));
			((PeakTeamEditorPanelBase)(this)).u_ComTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtTextMeshProUGUI")));
			((PeakTeamEditorPanelBase)(this)).u_ComCountDownRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCountDownRectTransform")));
			((PeakTeamEditorPanelBase)(this)).u_ComTxt_TimeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TimeTextMeshProUGUI")));
			((PeakTeamEditorPanelBase)(this)).u_ComRef_W_TeamRightIDRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRef_W_TeamRightIDRectTransform")));
			((PeakTeamEditorPanelBase)(this)).u_ComRight_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComRight_IconImage")));
			((PeakTeamEditorPanelBase)(this)).u_ComRight_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComRight_NameTextMeshProUGUI")));
			((PeakTeamEditorPanelBase)(this)).u_ComRight_LVTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComRight_LVTextMeshProUGUI")));
			((PeakTeamEditorPanelBase)(this)).u_ComRight_IDTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComRight_IDTextMeshProUGUI")));
			((PeakTeamEditorPanelBase)(this)).u_ComMidMaskRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMidMaskRectTransform")));
			((PeakTeamEditorPanelBase)(this)).u_ComBtn_TacticalAdjustmentUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_TacticalAdjustmentUIButton")));
			((PeakTeamEditorPanelBase)(this)).u_ComBtn_TacticalAdjustmentUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBtn_TacticalAdjustmentUIStateBinder")));
			((PeakTeamEditorPanelBase)(this)).u_ComPlete = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComPlete")));
			((PeakTeamEditorPanelBase)(this)).u_ComU_CountdownText = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComU_CountdownText")));
			((PeakTeamEditorPanelBase)(this)).u_ComU_TimeText = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComU_TimeText")));
			((PeakTeamEditorPanelBase)(this)).u_ComTeamStatesRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTeamStatesRectTransform")));
			((PeakTeamEditorPanelBase)(this)).u_EventStartGame = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventStartGame")));
			((PeakTeamEditorPanelBase)(this)).u_EventStartGameHandle = (UIEventHandleP0)(((UIEventP0)(((PeakTeamEditorPanelBase)(this)).u_EventStartGame)).Add((UIEventDelegate)(new UIEventDelegate(OnEventStartGameAction))));
			((PeakTeamEditorPanelBase)(this)).u_EventHelp = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventHelp")));
			((PeakTeamEditorPanelBase)(this)).u_EventHelpHandle = (UIEventHandleP0)(((UIEventP0)(((PeakTeamEditorPanelBase)(this)).u_EventHelp)).Add((UIEventDelegate)(new UIEventDelegate(OnEventHelpAction))));
			((PeakTeamEditorPanelBase)(this)).u_UICommonTeamEditor = (CommonTeamEditor)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CommonTeamEditor>((string)("CommonTeamEditor")));
			((PeakTeamEditorPanelBase)(this)).u_UIBtn_Battle_Back = (Btn_Battle_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Battle_Back>((string)("Btn_Battle_Back")));
			((PeakTeamEditorPanelBase)(this)).u_UIItem_FanBadge_1 = (Item_FanBadge)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_FanBadge>((string)("u_UIItem_FanBadge_1")));
			((PeakTeamEditorPanelBase)(this)).u_UIItem_FanBadge_2 = (Item_FanBadge)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_FanBadge>((string)("u_UIItem_FanBadge_2")));
			((PeakTeamEditorPanelBase)(this)).u_UIItem_TeamState_Tips_1 = (Item_TeamState_Tips)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_TeamState_Tips>((string)("u_UIItem_TeamState_Tips_1")));
			((PeakTeamEditorPanelBase)(this)).u_UIItem_TeamState_Tips_2 = (Item_TeamState_Tips)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_TeamState_Tips>((string)("u_UIItem_TeamState_Tips_2")));
			((PeakTeamEditorPanelBase)(this)).Item_FanBadgeList = (List<Item_FanBadge>)(new List<Item_FanBadge>(2)
			{
				((PeakTeamEditorPanelBase)(this)).u_UIItem_FanBadge_1,
				((PeakTeamEditorPanelBase)(this)).u_UIItem_FanBadge_2
			});
			((PeakTeamEditorPanelBase)(this)).Item_TeamState_TipsList = (List<Item_TeamState_Tips>)(new List<Item_TeamState_Tips>(2)
			{
				((PeakTeamEditorPanelBase)(this)).u_UIItem_TeamState_Tips_1,
				((PeakTeamEditorPanelBase)(this)).u_UIItem_TeamState_Tips_2
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((PeakTeamEditorPanelBase)(this)).u_EventStartGame)).Remove((UIEventHandleP0)(((PeakTeamEditorPanelBase)(this)).u_EventStartGameHandle));
			((UIEventP0)(((PeakTeamEditorPanelBase)(this)).u_EventHelp)).Remove((UIEventHandleP0)(((PeakTeamEditorPanelBase)(this)).u_EventHelpHandle));
		}

		protected virtual void OnEventStartGameAction()
		{
		}

		protected virtual void OnEventHelpAction()
		{
		}

		public virtual void ApplyStateTeamTipsStates(ETeamTipsStates stateEnum)
		{
			((UIStateBinder)(((PeakTeamEditorPanelBase)(this)).u_ComTeamTipsStates)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateAdjustProgress(EAdjustProgress stateEnum)
		{
			((UIStateBinder)(((PeakTeamEditorPanelBase)(this)).u_ComBtn_TacticalAdjustmentUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
