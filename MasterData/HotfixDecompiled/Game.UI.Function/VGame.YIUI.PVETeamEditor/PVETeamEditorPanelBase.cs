namespace VGame.YIUI.PVETeamEditor
{
	public abstract class PVETeamEditorPanelBase : BasePanel
	{
		public enum ERating
		{
			Grey,
			Green,
			Blue,
			Purple,
			Yellow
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

		public enum EMask
		{
			Is,
			No
		}

		public const string PkgName = "PVETeamEditor";

		public const string ResName = "PVETeamEditorPanel";

		public const string ResLoadPath = "VGameUI/PVETeamEditor/Prefabs/PVETeamEditorPanel.prefab";

		public static string Item_StrategySetPath = "VGameUI/BattleTeamEditor/Prefabs/DependentRes/Item/Item_StrategySet.prefab";

		public static string Tips_StrategyDetailsPath = "VGameUI/BattleTeamEditor/Prefabs/Tips_StrategyDetails.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)36;

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public RectTransform u_ComPnl_LeftRectTransform { get; private set; }

		public UIStateBinder u_ComItem_Battle_RatingUIStateBinder { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter_2 { get; private set; }

		public TextMeshProUGUI u_ComTxt_TeamNameTextMeshProUGUI { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public UIStateBinder u_ComItem_Battle_RatingUIStateBinder_1 { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter_1 { get; private set; }

		public TextMeshProUGUI u_ComTxt_TeamNameTextMeshProUGUI_1 { get; private set; }

		public Image u_ComImg_IconImage_1 { get; private set; }

		public RectTransform u_ComMidMaskRectTransform { get; private set; }

		public UIButton u_ComBtn_TacticalAdjustmentUIButton { get; private set; }

		public UIStateBinder u_ComBtn_TacticalAdjustmentUIStateBinder { get; private set; }

		public TextMeshProUGUI u_ComTxt_CompleteTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_CountdownTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TimeTextMeshProUGUI { get; private set; }

		public RectTransform u_ComPVE_NoParticipatingTeamsRectTransform { get; private set; }

		public UIStateBinder u_ComMask { get; private set; }

		public RectTransform u_ComTeamStatesRectTransform { get; private set; }

		public CommonTeamEditor u_UICommonTeamEditor { get; private set; }

		public Btn_Battle_Back u_UIBtn_Battle_Back { get; private set; }

		public Item_Battle_Rating u_UIItem_Battle_Rating_1 { get; private set; }

		public Item_Battle_Rating u_UIItem_Battle_Rating_2 { get; private set; }

		public Item_TeamState_Tips u_UIItem_TeamState_Tips_1 { get; private set; }

		public Item_TeamState_Tips u_UIItem_TeamState_Tips_2 { get; private set; }

		public List<Item_Battle_Rating> Item_Battle_RatingList { get; private set; }

		public List<Item_TeamState_Tips> Item_TeamState_TipsList { get; private set; }

		public UIEventP0 u_EventClickCheckTeam { get; private set; }

		protected UIEventHandleP0 u_EventClickCheckTeamHandle { get; private set; }

		public UIEventP0 u_EventClickChallenge { get; private set; }

		protected UIEventHandleP0 u_EventClickChallengeHandle { get; private set; }

		public UIEventP0 u_EventEnemyDetail { get; private set; }

		protected UIEventHandleP0 u_EventEnemyDetailHandle { get; private set; }

		public UIEventP0 u_EventStrategyDetails { get; private set; }

		protected UIEventHandleP0 u_EventStrategyDetailsHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_StrategySetPath);
			lstRes.Add(Tips_StrategyDetailsPath);
		}

		protected sealed override void UIBind()
		{
			((PVETeamEditorPanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((PVETeamEditorPanelBase)(this)).u_ComPnl_LeftRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_LeftRectTransform")));
			((PVETeamEditorPanelBase)(this)).u_ComItem_Battle_RatingUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_Battle_RatingUIStateBinder")));
			((PVETeamEditorPanelBase)(this)).u_ComUIAnimationAdapter_2 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter_2")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[ExprUtility.Multiply((-1691519837), (0))] = ((PVETeamEditorPanelBase)(this)).u_ComUIAnimationAdapter_2;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((PVETeamEditorPanelBase)(this)).u_ComTxt_TeamNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TeamNameTextMeshProUGUI")));
			((PVETeamEditorPanelBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((PVETeamEditorPanelBase)(this)).u_ComItem_Battle_RatingUIStateBinder_1 = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_Battle_RatingUIStateBinder_1")));
			((PVETeamEditorPanelBase)(this)).u_ComUIAnimationAdapter_1 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter_1")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[1];
			array2[0] = ((PVETeamEditorPanelBase)(this)).u_ComUIAnimationAdapter_1;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
			((PVETeamEditorPanelBase)(this)).u_ComTxt_TeamNameTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TeamNameTextMeshProUGUI_1")));
			((PVETeamEditorPanelBase)(this)).u_ComImg_IconImage_1 = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage_1")));
			((PVETeamEditorPanelBase)(this)).u_ComMidMaskRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMidMaskRectTransform")));
			((PVETeamEditorPanelBase)(this)).u_ComBtn_TacticalAdjustmentUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_TacticalAdjustmentUIButton")));
			((PVETeamEditorPanelBase)(this)).u_ComBtn_TacticalAdjustmentUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBtn_TacticalAdjustmentUIStateBinder")));
			((PVETeamEditorPanelBase)(this)).u_ComTxt_CompleteTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CompleteTextMeshProUGUI")));
			((PVETeamEditorPanelBase)(this)).u_ComTxt_CountdownTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CountdownTextMeshProUGUI")));
			((PVETeamEditorPanelBase)(this)).u_ComTxt_TimeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TimeTextMeshProUGUI")));
			((PVETeamEditorPanelBase)(this)).u_ComPVE_NoParticipatingTeamsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPVE_NoParticipatingTeamsRectTransform")));
			((PVETeamEditorPanelBase)(this)).u_ComMask = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComMask")));
			((PVETeamEditorPanelBase)(this)).u_ComTeamStatesRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTeamStatesRectTransform")));
			((PVETeamEditorPanelBase)(this)).u_EventClickCheckTeam = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickCheckTeam")));
			((PVETeamEditorPanelBase)(this)).u_EventClickCheckTeamHandle = (UIEventHandleP0)(((UIEventP0)(((PVETeamEditorPanelBase)(this)).u_EventClickCheckTeam)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickCheckTeamAction))));
			((PVETeamEditorPanelBase)(this)).u_EventClickChallenge = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickChallenge")));
			((PVETeamEditorPanelBase)(this)).u_EventClickChallengeHandle = (UIEventHandleP0)(((UIEventP0)(((PVETeamEditorPanelBase)(this)).u_EventClickChallenge)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickChallengeAction))));
			((PVETeamEditorPanelBase)(this)).u_EventEnemyDetail = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventEnemyDetail")));
			((PVETeamEditorPanelBase)(this)).u_EventEnemyDetailHandle = (UIEventHandleP0)(((UIEventP0)(((PVETeamEditorPanelBase)(this)).u_EventEnemyDetail)).Add((UIEventDelegate)(new UIEventDelegate(OnEventEnemyDetailAction))));
			((PVETeamEditorPanelBase)(this)).u_EventStrategyDetails = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventStrategyDetails")));
			((PVETeamEditorPanelBase)(this)).u_EventStrategyDetailsHandle = (UIEventHandleP0)(((UIEventP0)(((PVETeamEditorPanelBase)(this)).u_EventStrategyDetails)).Add((UIEventDelegate)(new UIEventDelegate(OnEventStrategyDetailsAction))));
			((PVETeamEditorPanelBase)(this)).u_UICommonTeamEditor = (CommonTeamEditor)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CommonTeamEditor>((string)("CommonTeamEditor")));
			((PVETeamEditorPanelBase)(this)).u_UIBtn_Battle_Back = (Btn_Battle_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Battle_Back>((string)("Btn_Battle_Back")));
			((PVETeamEditorPanelBase)(this)).u_UIItem_Battle_Rating_1 = (Item_Battle_Rating)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Battle_Rating>((string)("u_UIItem_Battle_Rating_1")));
			((PVETeamEditorPanelBase)(this)).u_UIItem_Battle_Rating_2 = (Item_Battle_Rating)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Battle_Rating>((string)("u_UIItem_Battle_Rating_2")));
			((PVETeamEditorPanelBase)(this)).u_UIItem_TeamState_Tips_1 = (Item_TeamState_Tips)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_TeamState_Tips>((string)("u_UIItem_TeamState_Tips_1")));
			((PVETeamEditorPanelBase)(this)).u_UIItem_TeamState_Tips_2 = (Item_TeamState_Tips)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_TeamState_Tips>((string)("u_UIItem_TeamState_Tips_2")));
			((PVETeamEditorPanelBase)(this)).Item_Battle_RatingList = (List<Item_Battle_Rating>)(new List<Item_Battle_Rating>(2)
			{
				((PVETeamEditorPanelBase)(this)).u_UIItem_Battle_Rating_1,
				((PVETeamEditorPanelBase)(this)).u_UIItem_Battle_Rating_2
			});
			((PVETeamEditorPanelBase)(this)).Item_TeamState_TipsList = (List<Item_TeamState_Tips>)(new List<Item_TeamState_Tips>(2)
			{
				((PVETeamEditorPanelBase)(this)).u_UIItem_TeamState_Tips_1,
				((PVETeamEditorPanelBase)(this)).u_UIItem_TeamState_Tips_2
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((PVETeamEditorPanelBase)(this)).u_EventClickCheckTeam)).Remove((UIEventHandleP0)(((PVETeamEditorPanelBase)(this)).u_EventClickCheckTeamHandle));
			((UIEventP0)(((PVETeamEditorPanelBase)(this)).u_EventClickChallenge)).Remove((UIEventHandleP0)(((PVETeamEditorPanelBase)(this)).u_EventClickChallengeHandle));
			((UIEventP0)(((PVETeamEditorPanelBase)(this)).u_EventEnemyDetail)).Remove((UIEventHandleP0)(((PVETeamEditorPanelBase)(this)).u_EventEnemyDetailHandle));
			((UIEventP0)(((PVETeamEditorPanelBase)(this)).u_EventStrategyDetails)).Remove((UIEventHandleP0)(((PVETeamEditorPanelBase)(this)).u_EventStrategyDetailsHandle));
		}

		protected virtual void OnEventClickCheckTeamAction()
		{
		}

		protected virtual void OnEventClickChallengeAction()
		{
		}

		protected virtual void OnEventEnemyDetailAction()
		{
		}

		protected virtual void OnEventStrategyDetailsAction()
		{
		}

		public virtual void ApplyStateRating(ERating stateEnum)
		{
			((UIStateBinder)(((PVETeamEditorPanelBase)(this)).u_ComItem_Battle_RatingUIStateBinder_1)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateAdjustProgress(EAdjustProgress stateEnum)
		{
			((UIStateBinder)(((PVETeamEditorPanelBase)(this)).u_ComBtn_TacticalAdjustmentUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateMask(EMask stateEnum)
		{
			((UIStateBinder)(((PVETeamEditorPanelBase)(this)).u_ComMask)).ApplyState(((int)stateEnum));
		}
	}
}
