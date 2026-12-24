namespace VGame.YIUI.MatchCommissionPreview
{
	public abstract class MatchCommissionPreviewPanelBase : BasePanel
	{
		public const string PkgName = "MatchCommissionPreview";

		public const string ResName = "MatchCommissionPreviewPanel";

		public const string ResLoadPath = "VGameUI/MatchCommissionPreview/Prefabs/MatchCommissionPreviewPanel.prefab";

		public static string Btn_Common_MidPath = "VGameUI/Common/Prefabs/Item/Btn_Common_Mid.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComMatchCommissionPreviewPanelUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComMatchNameTextTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComMatchDifficultyTextTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTimeConsumingTextTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI_1 { get; private set; }

		public TextMeshProUGUI u_ComMatchRecordPointsTextTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI_2 { get; private set; }

		public TextMeshProUGUI u_ComAssistCardExpIncreaseTextTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI_3 { get; private set; }

		public TextMeshProUGUI u_ComTxt_TipsTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TipsTextMeshProUGUI_1 { get; private set; }

		public Popup_CommonContent_1 u_UIPopup_CommonContent_1 { get; private set; }

		public Item_Consume u_UIItem_Consume { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Btn_Common_MidPath);
		}

		protected sealed override void UIBind()
		{
			((MatchCommissionPreviewPanelBase)(this)).u_ComMatchCommissionPreviewPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComMatchCommissionPreviewPanelUIAnimationAdapter")));
			((MatchCommissionPreviewPanelBase)(this)).u_ComMatchNameTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComMatchNameTextTextMeshProUGUI")));
			((MatchCommissionPreviewPanelBase)(this)).u_ComMatchDifficultyTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComMatchDifficultyTextTextMeshProUGUI")));
			((MatchCommissionPreviewPanelBase)(this)).u_ComTimeConsumingTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTimeConsumingTextTextMeshProUGUI")));
			((MatchCommissionPreviewPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((MatchCommissionPreviewPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI_1")));
			((MatchCommissionPreviewPanelBase)(this)).u_ComMatchRecordPointsTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComMatchRecordPointsTextTextMeshProUGUI")));
			((MatchCommissionPreviewPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI_2 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI_2")));
			((MatchCommissionPreviewPanelBase)(this)).u_ComAssistCardExpIncreaseTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComAssistCardExpIncreaseTextTextMeshProUGUI")));
			((MatchCommissionPreviewPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI_3 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI_3")));
			((MatchCommissionPreviewPanelBase)(this)).u_ComTxt_TipsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TipsTextMeshProUGUI")));
			((MatchCommissionPreviewPanelBase)(this)).u_ComTxt_TipsTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TipsTextMeshProUGUI_1")));
			((MatchCommissionPreviewPanelBase)(this)).u_UIPopup_CommonContent_1 = (Popup_CommonContent_1)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Popup_CommonContent_1>((string)("Popup_CommonContent_1")));
			((MatchCommissionPreviewPanelBase)(this)).u_UIItem_Consume = (Item_Consume)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Consume>((string)("Item_Consume")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
