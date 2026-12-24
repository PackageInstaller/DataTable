namespace VGame.YIUI.Popup_CoachAssessmentResult
{
	public abstract class Popup_CoachAssessmentResultPanelBase : BasePanel
	{
		public enum EResultsColor
		{
			Qualify,
			Failed
		}

		public const string PkgName = "Popup_CoachAssessmentResult";

		public const string ResName = "Popup_CoachAssessmentResultPanel";

		public const string ResLoadPath = "VGameUI/Popup_CoachAssessmentResult/Prefabs/Popup_CoachAssessmentResultPanel.prefab";

		public static string Btn_Common_MidPath = "VGameUI/Common/Prefabs/Item/Btn_Common_Mid.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public YIUIPrefabSlot u_ComSlot_BlurYIUIPrefabSlot { get; private set; }

		public UIStateBinder u_ComResultsColor { get; private set; }

		public TextMeshProUGUI u_ComTxt_QualifyTitleText { get; private set; }

		public RectTransform u_ComLayoutQualifyRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_QualifyContentText { get; private set; }

		public TextMeshProUGUI u_ComTxt_QualifyNumText { get; private set; }

		public TextMeshProUGUI u_ComTxt_FailedTitleText { get; private set; }

		public TextMeshProUGUI u_ComTxt_FailedContentText { get; private set; }

		public TextMeshProUGUI u_ComTxt_FailedTipsText { get; private set; }

		public YIUIPrefabSlot u_ComSlot_BtnYIUIPrefabSlot { get; private set; }

		public Btn_Common_Mid u_UIBtn_Common_Mid { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Btn_Common_MidPath);
		}

		protected sealed override void UIBind()
		{
			((Popup_CoachAssessmentResultPanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Popup_CoachAssessmentResultPanelBase)(this)).u_ComSlot_BlurYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_BlurYIUIPrefabSlot")));
			((Popup_CoachAssessmentResultPanelBase)(this)).u_ComResultsColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComResultsColor")));
			((Popup_CoachAssessmentResultPanelBase)(this)).u_ComTxt_QualifyTitleText = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_QualifyTitleText")));
			((Popup_CoachAssessmentResultPanelBase)(this)).u_ComLayoutQualifyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLayoutQualifyRectTransform")));
			((Popup_CoachAssessmentResultPanelBase)(this)).u_ComTxt_QualifyContentText = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_QualifyContentText")));
			((Popup_CoachAssessmentResultPanelBase)(this)).u_ComTxt_QualifyNumText = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_QualifyNumText")));
			((Popup_CoachAssessmentResultPanelBase)(this)).u_ComTxt_FailedTitleText = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_FailedTitleText")));
			((Popup_CoachAssessmentResultPanelBase)(this)).u_ComTxt_FailedContentText = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_FailedContentText")));
			((Popup_CoachAssessmentResultPanelBase)(this)).u_ComTxt_FailedTipsText = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_FailedTipsText")));
			((Popup_CoachAssessmentResultPanelBase)(this)).u_ComSlot_BtnYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_BtnYIUIPrefabSlot")));
			((Popup_CoachAssessmentResultPanelBase)(this)).u_UIBtn_Common_Mid = (Btn_Common_Mid)(YIUIFactory.InstantiateResetToFullScreen<Btn_Common_Mid>((RectTransform)(((Popup_CoachAssessmentResultPanelBase)(this)).u_ComSlot_BtnYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Common_Mid"), (UIBase)(((Popup_CoachAssessmentResultPanelBase)(this)).u_UIBtn_Common_Mid));
			((Popup_CoachAssessmentResultPanelBase)(this)).u_ComSlot_BtnYIUIPrefabSlot.rumTimeChildUIBase = ((Popup_CoachAssessmentResultPanelBase)(this)).u_UIBtn_Common_Mid;
			((UIBase)(((Popup_CoachAssessmentResultPanelBase)(this)).u_UIBtn_Common_Mid)).SetState((StateBindTreeNode)(((Popup_CoachAssessmentResultPanelBase)(this)).u_ComSlot_BtnYIUIPrefabSlot.StateBindTreeNode));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateResultsColor(EResultsColor stateEnum)
		{
			((UIStateBinder)(((Popup_CoachAssessmentResultPanelBase)(this)).u_ComResultsColor)).ApplyState(((int)stateEnum));
		}
	}
}
