namespace VGame.YIUI.CultivationSettlement
{
	public abstract class CultivationSettlementPanelBase : BasePanel
	{
		public const string PkgName = "CultivationSettlement";

		public const string ResName = "CultivationSettlementPanel";

		public const string ResLoadPath = "VGameUI/CultivationSettlement/Prefabs/CultivationSettlementPanel.prefab";

		public static string CultivationSettlement_Btn = "VGameUI/CultivationSettlement/Prefabs/DependentRes/CultivationSettlement_Btn.prefab";

		public static string CultivationSettlement_CharacterFavorItem = "VGameUI/CultivationSettlement/Prefabs/DependentRes/CultivationSettlement_CharacterFavorItem.prefab";

		public static string CultivationSettlement_FinalSettlementItem = "VGameUI/CultivationSettlement/Prefabs/DependentRes/CultivationSettlement_FinalSettlementItem.prefab";

		public static string CultivationSettlement_TeamDataItem = "VGameUI/CultivationSettlement/Prefabs/DependentRes/CultivationSettlement_TeamDataItem.prefab";

		public static string Item_SettlementCoreBox = "VGameUI/CultivationSettlement/Prefabs/DependentRes/Item_SettlementCoreBox.prefab";

		public static string Item_SettlementDrop = "VGameUI/CultivationSettlement/Prefabs/DependentRes/Item_SettlementDrop.prefab";

		public static string Item_SettlementExpCard = "VGameUI/CultivationSettlement/Prefabs/DependentRes/Item_SettlementExpCard.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public override bool PanelUseNewTransition => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)ExprUtility.Multiply((-1691519837), (0));

		public UIAnimationAdapter u_ComCultivationSettlementPanelUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_titleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComBg_SwitchRectTransform { get; private set; }

		public Image u_ComTransitionImage { get; private set; }

		public UIAnimationAdapter u_ComCultivateSettleBgUIAnimationAdapter { get; private set; }

		public Title_CultivateSettle u_UITitle_CultivateSettle { get; private set; }

		public CultivationSettlement_Btn u_UICultivationSettlement_Btn { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(CultivationSettlement_Btn);
			lstRes.Add(CultivationSettlement_CharacterFavorItem);
			lstRes.Add(CultivationSettlement_FinalSettlementItem);
			lstRes.Add(CultivationSettlement_TeamDataItem);
			lstRes.Add(Item_SettlementCoreBox);
			lstRes.Add(Item_SettlementDrop);
			lstRes.Add(Item_SettlementExpCard);
		}

		protected sealed override void UIBind()
		{
			((CultivationSettlementPanelBase)(this)).u_ComCultivationSettlementPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCultivationSettlementPanelUIAnimationAdapter")));
			((CultivationSettlementPanelBase)(this)).u_ComTxt_titleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_titleTextMeshProUGUI")));
			((CultivationSettlementPanelBase)(this)).u_ComBg_SwitchRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBg_SwitchRectTransform")));
			((CultivationSettlementPanelBase)(this)).u_ComTransitionImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComTransitionImage")));
			((CultivationSettlementPanelBase)(this)).u_ComCultivateSettleBgUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCultivateSettleBgUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((CultivationSettlementPanelBase)(this)).u_ComCultivateSettleBgUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((CultivationSettlementPanelBase)(this)).u_UITitle_CultivateSettle = (Title_CultivateSettle)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Title_CultivateSettle>((string)("Title_CultivateSettle")));
			((CultivationSettlementPanelBase)(this)).u_UICultivationSettlement_Btn = (CultivationSettlement_Btn)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationSettlement_Btn>((string)("CultivationSettlement_Btn")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
