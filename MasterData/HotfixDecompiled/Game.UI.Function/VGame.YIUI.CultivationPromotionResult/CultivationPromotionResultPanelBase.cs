namespace VGame.YIUI.CultivationPromotionResult
{
	public abstract class CultivationPromotionResultPanelBase : BasePanel
	{
		public enum ESuccessOrFailed
		{
			Success,
			Failed
		}

		public const string PkgName = "CultivationPromotionResult";

		public const string ResName = "CultivationPromotionResultPanel";

		public const string ResLoadPath = "VGameUI/CultivationPromotionResult/Prefabs/CultivationPromotionResultPanel.prefab";

		public static string Item_ScoreMatchRecord = "VGameUI/CultivationPromotionResult/Prefabs/DependentRes/Item_ScoreMatchRecord.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)ExprUtility.Multiply((-1691519837), (0));

		public UIStateBinder u_ComSuccessOrFailed { get; private set; }

		public UIAnimationAdapter u_ComCultivationPromotionResultPanelUIAnimationAdapter { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_WinningPointsTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TipsTextMeshProUGUI { get; private set; }

		public YIUIMatchUIElementSlot u_ComItemListYIUIMatchUIElementSlot { get; private set; }

		public UIButton u_ComClickUIButton { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_ScoreMatchRecord);
		}

		protected sealed override void UIBind()
		{
			((CultivationPromotionResultPanelBase)(this)).u_ComSuccessOrFailed = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSuccessOrFailed")));
			((CultivationPromotionResultPanelBase)(this)).u_ComCultivationPromotionResultPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCultivationPromotionResultPanelUIAnimationAdapter")));
			((CultivationPromotionResultPanelBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((CultivationPromotionResultPanelBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((CultivationPromotionResultPanelBase)(this)).u_ComTxt_WinningPointsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_WinningPointsTextMeshProUGUI")));
			((CultivationPromotionResultPanelBase)(this)).u_ComTxt_TipsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TipsTextMeshProUGUI")));
			((CultivationPromotionResultPanelBase)(this)).u_ComItemListYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComItemListYIUIMatchUIElementSlot")));
			((CultivationPromotionResultPanelBase)(this)).u_ComClickUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickUIButton")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateSuccessOrFailed(ESuccessOrFailed stateEnum)
		{
			((UIStateBinder)(((CultivationPromotionResultPanelBase)(this)).u_ComSuccessOrFailed)).ApplyState(((int)stateEnum));
		}
	}
}
