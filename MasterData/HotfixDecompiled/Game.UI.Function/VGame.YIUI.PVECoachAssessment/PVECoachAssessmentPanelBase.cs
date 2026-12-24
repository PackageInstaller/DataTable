namespace VGame.YIUI.PVECoachAssessment
{
	public abstract class PVECoachAssessmentPanelBase : BasePanel
	{
		public const string PkgName = "PVECoachAssessment";

		public const string ResName = "PVECoachAssessmentPanel";

		public const string ResLoadPath = "VGameUI/PVECoachAssessment/Prefabs/PVECoachAssessmentPanel.prefab";

		public static string Btn_Go = "VGameUI/PVECoachAssessment/Prefabs/DependentRes/Btn_Go.prefab";

		public static string Item_ActivateDemand = "VGameUI/PVECoachAssessment/Prefabs/DependentRes/Item_ActivateDemand.prefab";

		public static string Item_CertificateLevelCard = "VGameUI/PVECoachAssessment/Prefabs/DependentRes/Item_CertificateLevelCard.prefab";

		public static string Item_Head = "VGameUI/PVECoachAssessment/Prefabs/DependentRes/Item_Head.prefab";

		public static string Item_Tag = "VGameUI/PVECoachAssessment/Prefabs/DependentRes/Item_Tag.prefab";

		public static string Item_Team = "VGameUI/PVECoachAssessment/Prefabs/DependentRes/Item_Team.prefab";

		public static string Item_TxtReward = "VGameUI/PVECoachAssessment/Prefabs/DependentRes/Item_TxtReward.prefab";

		public static string Panel_BackPath = "VGameUI/Common/Prefabs/Panel_Back.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)ExprUtility.Multiply((-1691519837), (0));

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public YIUIPrefabSlot u_ComSlot_BackYIUIPrefabSlot { get; private set; }

		public RectTransform u_ComBtn_HelpRectTransform { get; private set; }

		public RectTransform u_ComBtn_BackRectTransform { get; private set; }

		public UIButton u_ComBtn_BackUIButton { get; private set; }

		public UIButton u_ComBtn_SwitchRightUIButton { get; private set; }

		public UIButton u_ComBtn_SwitchLeftUIButton { get; private set; }

		public YIUIPrefabSlot u_ComSlot_BtnGoYIUIPrefabSlot { get; private set; }

		public RectTransform u_ComBtn_HelpRectTransform_1 { get; private set; }

		public TextMeshProUGUI u_ComTxt_CurRankNum { get; private set; }

		public TextMeshProUGUI u_ComTxt_CurPrivilegeVaule { get; private set; }

		public TextMeshProUGUI u_ComTxt_MaxPrivilegeVaule { get; private set; }

		public TextMeshProUGUI u_ComTxt_CurActivatePrivilegeVaule { get; private set; }

		public TextMeshProUGUI u_ComTxt_MaxActivatePrivilegeVaule { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalGroupLoopVerticalScrollRect { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public Item_CertificateLevelCard u_UIItem_CertificateLevelCard { get; private set; }

		public Btn_Go u_UIBtn_Go { get; private set; }

		public UIEventP0 u_EventClickCertificateBtnHelp { get; private set; }

		protected UIEventHandleP0 u_EventClickCertificateBtnHelpHandle { get; private set; }

		public UIEventP0 u_EventClickQuarterlyRankingBtnHelp { get; private set; }

		protected UIEventHandleP0 u_EventClickQuarterlyRankingBtnHelpHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Btn_Go);
			lstRes.Add(Item_ActivateDemand);
			lstRes.Add(Item_CertificateLevelCard);
			lstRes.Add(Item_Head);
			lstRes.Add(Item_Tag);
			lstRes.Add(Item_Team);
			lstRes.Add(Item_TxtReward);
			lstRes.Add(Panel_BackPath);
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((PVECoachAssessmentPanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((PVECoachAssessmentPanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_BackYIUIPrefabSlot")));
			((PVECoachAssessmentPanelBase)(this)).u_ComBtn_HelpRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_HelpRectTransform")));
			((PVECoachAssessmentPanelBase)(this)).u_ComBtn_BackRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_BackRectTransform")));
			((PVECoachAssessmentPanelBase)(this)).u_ComBtn_BackUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_BackUIButton")));
			((PVECoachAssessmentPanelBase)(this)).u_ComBtn_SwitchRightUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_SwitchRightUIButton")));
			((PVECoachAssessmentPanelBase)(this)).u_ComBtn_SwitchLeftUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_SwitchLeftUIButton")));
			((PVECoachAssessmentPanelBase)(this)).u_ComSlot_BtnGoYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_BtnGoYIUIPrefabSlot")));
			((PVECoachAssessmentPanelBase)(this)).u_ComBtn_HelpRectTransform_1 = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_HelpRectTransform_1")));
			((PVECoachAssessmentPanelBase)(this)).u_ComTxt_CurRankNum = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CurRankNum")));
			((PVECoachAssessmentPanelBase)(this)).u_ComTxt_CurPrivilegeVaule = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CurPrivilegeVaule")));
			((PVECoachAssessmentPanelBase)(this)).u_ComTxt_MaxPrivilegeVaule = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_MaxPrivilegeVaule")));
			((PVECoachAssessmentPanelBase)(this)).u_ComTxt_CurActivatePrivilegeVaule = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CurActivatePrivilegeVaule")));
			((PVECoachAssessmentPanelBase)(this)).u_ComTxt_MaxActivatePrivilegeVaule = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_MaxActivatePrivilegeVaule")));
			((PVECoachAssessmentPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalGroupLoopVerticalScrollRect")));
			((PVECoachAssessmentPanelBase)(this)).u_EventClickCertificateBtnHelp = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickCertificateBtnHelp")));
			((PVECoachAssessmentPanelBase)(this)).u_EventClickCertificateBtnHelpHandle = (UIEventHandleP0)(((UIEventP0)(((PVECoachAssessmentPanelBase)(this)).u_EventClickCertificateBtnHelp)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickCertificateBtnHelpAction))));
			((PVECoachAssessmentPanelBase)(this)).u_EventClickQuarterlyRankingBtnHelp = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickQuarterlyRankingBtnHelp")));
			((PVECoachAssessmentPanelBase)(this)).u_EventClickQuarterlyRankingBtnHelpHandle = (UIEventHandleP0)(((UIEventP0)(((PVECoachAssessmentPanelBase)(this)).u_EventClickQuarterlyRankingBtnHelp)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickQuarterlyRankingBtnHelpAction))));
			((PVECoachAssessmentPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
			((PVECoachAssessmentPanelBase)(this)).u_UIItem_CertificateLevelCard = (Item_CertificateLevelCard)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CertificateLevelCard>((string)("Item_CertificateLevelCard")));
			((PVECoachAssessmentPanelBase)(this)).u_UIBtn_Go = (Btn_Go)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Go>((string)("Btn_Go")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((PVECoachAssessmentPanelBase)(this)).u_EventClickCertificateBtnHelp)).Remove((UIEventHandleP0)(((PVECoachAssessmentPanelBase)(this)).u_EventClickCertificateBtnHelpHandle));
			((UIEventP0)(((PVECoachAssessmentPanelBase)(this)).u_EventClickQuarterlyRankingBtnHelp)).Remove((UIEventHandleP0)(((PVECoachAssessmentPanelBase)(this)).u_EventClickQuarterlyRankingBtnHelpHandle));
		}

		protected virtual void OnEventClickCertificateBtnHelpAction()
		{
		}

		protected virtual void OnEventClickQuarterlyRankingBtnHelpAction()
		{
		}
	}
}
