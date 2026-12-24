namespace VGame.YIUI.BattleStatisticsDefeat
{
	public abstract class BattleStatisticsDefeatPanelBase : BasePanel
	{
		public const string PkgName = "BattleStatisticsDefeat";

		public const string ResName = "BattleStatisticsDefeatPanel";

		public const string ResLoadPath = "VGameUI/BattleStatisticsDefeat/Prefabs/BattleStatisticsDefeatPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(1);

		public RectTransform u_ComBattleStatisticsDefeatItemRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_BaseTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_LeftTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_LeftTitleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComImg_GrayRectTransform { get; private set; }

		public RectTransform u_ComImg_YellowRectTransform { get; private set; }

		public Animator u_ComCommonPopup_1Animator { get; private set; }

		public UIButton u_ComIcon_MarkUIButton { get; private set; }

		public UIButton u_ComBtn_CancelUIButton { get; private set; }

		public UIButton u_ComBtn_ConfirmButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_ConfirmBtnTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_CancelBtnTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_SubTitleTextMeshProUGUI_1 { get; private set; }

		public TextMeshProUGUI u_ComTxt_MainTitleTextMeshProUGUI { get; private set; }

		public Animator u_ComBattleStatisticsDefeatItemAnimator { get; private set; }

		public UIEventP0 u_EventBtn_ConfirmClick { get; private set; }

		protected UIEventHandleP0 u_EventBtn_ConfirmClickHandle { get; private set; }

		public UIEventP0 u_EventBtn_CancelClick { get; private set; }

		protected UIEventHandleP0 u_EventBtn_CancelClickHandle { get; private set; }

		public UIEventP0 u_EventIcon_MarkClick { get; private set; }

		protected UIEventHandleP0 u_EventIcon_MarkClickHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((BattleStatisticsDefeatPanelBase)(this)).u_ComBattleStatisticsDefeatItemRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBattleStatisticsDefeatItemRectTransform")));
			((BattleStatisticsDefeatPanelBase)(this)).u_ComTxt_BaseTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_BaseTextMeshProUGUI")));
			((BattleStatisticsDefeatPanelBase)(this)).u_ComTxt_LeftTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LeftTextMeshProUGUI")));
			((BattleStatisticsDefeatPanelBase)(this)).u_ComTxt_LeftTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LeftTitleTextMeshProUGUI")));
			((BattleStatisticsDefeatPanelBase)(this)).u_ComImg_GrayRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_GrayRectTransform")));
			((BattleStatisticsDefeatPanelBase)(this)).u_ComImg_YellowRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_YellowRectTransform")));
			((BattleStatisticsDefeatPanelBase)(this)).u_ComCommonPopup_1Animator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComCommonPopup_1Animator")));
			((BattleStatisticsDefeatPanelBase)(this)).u_ComIcon_MarkUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComIcon_MarkUIButton")));
			((BattleStatisticsDefeatPanelBase)(this)).u_ComBtn_CancelUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CancelUIButton")));
			((BattleStatisticsDefeatPanelBase)(this)).u_ComBtn_ConfirmButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_ConfirmButton")));
			((BattleStatisticsDefeatPanelBase)(this)).u_ComTxt_ConfirmBtnTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ConfirmBtnTextMeshProUGUI")));
			((BattleStatisticsDefeatPanelBase)(this)).u_ComTxt_CancelBtnTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CancelBtnTextMeshProUGUI")));
			((BattleStatisticsDefeatPanelBase)(this)).u_ComTxt_SubTitleTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SubTitleTextMeshProUGUI_1")));
			((BattleStatisticsDefeatPanelBase)(this)).u_ComTxt_MainTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_MainTitleTextMeshProUGUI")));
			((BattleStatisticsDefeatPanelBase)(this)).u_ComBattleStatisticsDefeatItemAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBattleStatisticsDefeatItemAnimator")));
			((BattleStatisticsDefeatPanelBase)(this)).u_EventBtn_ConfirmClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtn_ConfirmClick")));
			((BattleStatisticsDefeatPanelBase)(this)).u_EventBtn_ConfirmClickHandle = (UIEventHandleP0)(((UIEventP0)(((BattleStatisticsDefeatPanelBase)(this)).u_EventBtn_ConfirmClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtn_ConfirmClickAction))));
			((BattleStatisticsDefeatPanelBase)(this)).u_EventBtn_CancelClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtn_CancelClick")));
			((BattleStatisticsDefeatPanelBase)(this)).u_EventBtn_CancelClickHandle = (UIEventHandleP0)(((UIEventP0)(((BattleStatisticsDefeatPanelBase)(this)).u_EventBtn_CancelClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtn_CancelClickAction))));
			((BattleStatisticsDefeatPanelBase)(this)).u_EventIcon_MarkClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventIcon_MarkClick")));
			((BattleStatisticsDefeatPanelBase)(this)).u_EventIcon_MarkClickHandle = (UIEventHandleP0)(((UIEventP0)(((BattleStatisticsDefeatPanelBase)(this)).u_EventIcon_MarkClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventIcon_MarkClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((BattleStatisticsDefeatPanelBase)(this)).u_EventBtn_ConfirmClick)).Remove((UIEventHandleP0)(((BattleStatisticsDefeatPanelBase)(this)).u_EventBtn_ConfirmClickHandle));
			((UIEventP0)(((BattleStatisticsDefeatPanelBase)(this)).u_EventBtn_CancelClick)).Remove((UIEventHandleP0)(((BattleStatisticsDefeatPanelBase)(this)).u_EventBtn_CancelClickHandle));
			((UIEventP0)(((BattleStatisticsDefeatPanelBase)(this)).u_EventIcon_MarkClick)).Remove((UIEventHandleP0)(((BattleStatisticsDefeatPanelBase)(this)).u_EventIcon_MarkClickHandle));
		}

		protected virtual void OnEventBtn_ConfirmClickAction()
		{
		}

		protected virtual void OnEventBtn_CancelClickAction()
		{
		}

		protected virtual void OnEventIcon_MarkClickAction()
		{
		}
	}
}
