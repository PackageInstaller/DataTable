namespace VGame.YIUI.BoardEditorPanel
{
	public abstract class BoardEditorPanelPanelBase : BasePanel
	{
		public enum EBtnState
		{
			Init,
			Gray
		}

		public const string PkgName = "BoardEditorPanel";

		public const string ResName = "BoardEditorPanelPanel";

		public const string ResLoadPath = "VGameUI/BoardEditorPanel/Prefabs/BoardEditorPanelPanel.prefab";

		public static string FeatureListPath = "VGameUI/BoardEditorPanel/Prefabs/FeatureList.prefab";

		public static string StyleViewComponentPath = "VGameUI/Common/Prefabs/StyleViewComponent.prefab";

		public static string Item_StyleCardSmall_2Path = "VGameUI/Common/Prefabs/Item/Item_StyleCardSmall_2.prefab";

		public static string ChessBackUpPath = "VGameUI/BoardEditorPanel/Prefabs/ChessBackUp.prefab";

		public static string CardShopPath = "VGameUI/BoardEditorPanel/Prefabs/CardShop.prefab";

		public static string Btn_Battle_CommonSmallPath = "VGameUI/Common/Prefabs/Battle/Btn_Battle_CommonSmall.prefab";

		public static string Btn_Battle_CommonBigPath = "VGameUI/Common/Prefabs/Battle/Btn_Battle_CommonBig.prefab";

		public static string BoardViewItemPath = "VGameUI/BoardEditorPanel/Prefabs/BoardViewItem.prefab";

		public static string StrategyDetailsTipsPath = "VGameUI/BoardEditorPanel/Prefabs/StrategyDetailsTips.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)(0);

		public override bool PanelUseNewTransition => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public Animator u_ComBoardEditorPanelPanelAnimator { get; private set; }

		public YIUIPrefabSlot u_ComImageBlur_1YIUIPrefabSlot { get; private set; }

		public RectTransform u_ComBg_WhiteRectTransform { get; private set; }

		public YIUIButton u_ComEmptyBtnYIUIButton { get; private set; }

		public UIButton u_ComBtn_BackYIUIButton { get; private set; }

		public UIButton u_ComBtn_ShopUIButton { get; private set; }

		public RectTransform u_ComRed_PointRectTransform { get; private set; }

		public UIButton u_ComBtn_TacticButton { get; private set; }

		public UIButton u_ComBtn_ChrIdxButton { get; private set; }

		public UIStateBinder u_ComBtnState { get; private set; }

		public YIUIPrefabSlot u_ComSlot_FeatureListYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComGameObjectYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_ChessBackUpYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_BoardViewYIUIPrefabSlot { get; private set; }

		public UIButton u_ComClose_StyleViewButton { get; private set; }

		public UIButton u_ComTipsRootButton { get; private set; }

		public RectTransform u_ComImg_StyleMaskRectTransform { get; private set; }

		public Image u_ComImg_StyleMaskImage { get; private set; }

		public RectTransform u_ComTips_StrategyDetailsRectTransform { get; private set; }

		public YIUIPrefabSlot u_ComSlotYIUIPrefabSlot { get; private set; }

		public RectTransform u_ComTips_IdxDetailsRectTransform { get; private set; }

		public RectTransform u_ComMemberSlotRectTransform { get; private set; }

		public RectTransform u_ComIdxRootRectTransform { get; private set; }

		public YIUIPrefabSlot u_ComGameObjectYIUIPrefabSlot_1 { get; private set; }

		public UIButton u_ComGuideCover0UIButton { get; private set; }

		public FeatureList u_UIFeatureList { get; private set; }

		public StyleViewComponent u_UIStyleViewComponent { get; private set; }

		public ChessBackUp u_UIChessBackUp { get; private set; }

		public CardShop u_UICardShop { get; private set; }

		public BoardViewItem u_UIBoardViewItem { get; private set; }

		public StrategyDetailsTips u_UIStrategyDetailsTips { get; private set; }

		public Btn_Battle_CommonBig u_UIBtn_Battle_CommonBig { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(FeatureListPath);
			lstRes.Add(StyleViewComponentPath);
			lstRes.Add(Item_StyleCardSmall_2Path);
			lstRes.Add(ChessBackUpPath);
			lstRes.Add(CardShopPath);
			lstRes.Add(Btn_Battle_CommonSmallPath);
			lstRes.Add(Btn_Battle_CommonBigPath);
			lstRes.Add(BoardViewItemPath);
			lstRes.Add(StrategyDetailsTipsPath);
		}

		protected sealed override void UIBind()
		{
			((BoardEditorPanelPanelBase)(this)).u_ComBoardEditorPanelPanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBoardEditorPanelPanelAnimator")));
			((BoardEditorPanelPanelBase)(this)).u_ComImageBlur_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComImageBlur_1YIUIPrefabSlot")));
			((BoardEditorPanelPanelBase)(this)).u_ComBg_WhiteRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBg_WhiteRectTransform")));
			((BoardEditorPanelPanelBase)(this)).u_ComEmptyBtnYIUIButton = (YIUIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIButton>((string)("u_ComEmptyBtnYIUIButton")));
			((BoardEditorPanelPanelBase)(this)).u_ComBtn_BackYIUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_BackYIUIButton")));
			((BoardEditorPanelPanelBase)(this)).u_ComBtn_ShopUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_ShopUIButton")));
			((BoardEditorPanelPanelBase)(this)).u_ComRed_PointRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRed_PointRectTransform")));
			((BoardEditorPanelPanelBase)(this)).u_ComBtn_TacticButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_TacticButton")));
			((BoardEditorPanelPanelBase)(this)).u_ComBtn_ChrIdxButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_ChrIdxButton")));
			((BoardEditorPanelPanelBase)(this)).u_ComBtnState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBtnState")));
			((BoardEditorPanelPanelBase)(this)).u_ComSlot_FeatureListYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_FeatureListYIUIPrefabSlot")));
			((BoardEditorPanelPanelBase)(this)).u_ComGameObjectYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComGameObjectYIUIPrefabSlot")));
			((BoardEditorPanelPanelBase)(this)).u_ComSlot_ChessBackUpYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_ChessBackUpYIUIPrefabSlot")));
			((BoardEditorPanelPanelBase)(this)).u_ComSlot_YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_YIUIPrefabSlot")));
			((BoardEditorPanelPanelBase)(this)).u_ComSlot_BoardViewYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_BoardViewYIUIPrefabSlot")));
			((BoardEditorPanelPanelBase)(this)).u_ComClose_StyleViewButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClose_StyleViewButton")));
			((BoardEditorPanelPanelBase)(this)).u_ComTipsRootButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComTipsRootButton")));
			((BoardEditorPanelPanelBase)(this)).u_ComImg_StyleMaskRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_StyleMaskRectTransform")));
			((BoardEditorPanelPanelBase)(this)).u_ComImg_StyleMaskImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_StyleMaskImage")));
			((BoardEditorPanelPanelBase)(this)).u_ComTips_StrategyDetailsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTips_StrategyDetailsRectTransform")));
			((BoardEditorPanelPanelBase)(this)).u_ComSlotYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlotYIUIPrefabSlot")));
			((BoardEditorPanelPanelBase)(this)).u_ComTips_IdxDetailsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTips_IdxDetailsRectTransform")));
			((BoardEditorPanelPanelBase)(this)).u_ComMemberSlotRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMemberSlotRectTransform")));
			((BoardEditorPanelPanelBase)(this)).u_ComIdxRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIdxRootRectTransform")));
			((BoardEditorPanelPanelBase)(this)).u_ComGameObjectYIUIPrefabSlot_1 = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComGameObjectYIUIPrefabSlot_1")));
			((BoardEditorPanelPanelBase)(this)).u_ComGuideCover0UIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComGuideCover0UIButton")));
			((BoardEditorPanelPanelBase)(this)).u_UIFeatureList = (FeatureList)(YIUIFactory.InstantiateResetToFullScreen<FeatureList>((RectTransform)(((BoardEditorPanelPanelBase)(this)).u_ComSlot_FeatureListYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIFeatureList"), (UIBase)(((BoardEditorPanelPanelBase)(this)).u_UIFeatureList));
			((BoardEditorPanelPanelBase)(this)).u_ComSlot_FeatureListYIUIPrefabSlot.rumTimeChildUIBase = ((BoardEditorPanelPanelBase)(this)).u_UIFeatureList;
			((UIBase)(((BoardEditorPanelPanelBase)(this)).u_UIFeatureList)).SetState((StateBindTreeNode)(((BoardEditorPanelPanelBase)(this)).u_ComSlot_FeatureListYIUIPrefabSlot.StateBindTreeNode));
			((BoardEditorPanelPanelBase)(this)).u_UIStyleViewComponent = (StyleViewComponent)(YIUIFactory.InstantiateResetToFullScreen<StyleViewComponent>((RectTransform)(((BoardEditorPanelPanelBase)(this)).u_ComGameObjectYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIStyleViewComponent"), (UIBase)(((BoardEditorPanelPanelBase)(this)).u_UIStyleViewComponent));
			((BoardEditorPanelPanelBase)(this)).u_ComGameObjectYIUIPrefabSlot.rumTimeChildUIBase = ((BoardEditorPanelPanelBase)(this)).u_UIStyleViewComponent;
			((UIBase)(((BoardEditorPanelPanelBase)(this)).u_UIStyleViewComponent)).SetState((StateBindTreeNode)(((BoardEditorPanelPanelBase)(this)).u_ComGameObjectYIUIPrefabSlot.StateBindTreeNode));
			((BoardEditorPanelPanelBase)(this)).u_UIChessBackUp = (ChessBackUp)(YIUIFactory.InstantiateResetToFullScreen<ChessBackUp>((RectTransform)(((BoardEditorPanelPanelBase)(this)).u_ComSlot_ChessBackUpYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIChessBackUp"), (UIBase)(((BoardEditorPanelPanelBase)(this)).u_UIChessBackUp));
			((BoardEditorPanelPanelBase)(this)).u_ComSlot_ChessBackUpYIUIPrefabSlot.rumTimeChildUIBase = ((BoardEditorPanelPanelBase)(this)).u_UIChessBackUp;
			((UIBase)(((BoardEditorPanelPanelBase)(this)).u_UIChessBackUp)).SetState((StateBindTreeNode)(((BoardEditorPanelPanelBase)(this)).u_ComSlot_ChessBackUpYIUIPrefabSlot.StateBindTreeNode));
			((BoardEditorPanelPanelBase)(this)).u_UICardShop = (CardShop)(YIUIFactory.InstantiateResetToFullScreen<CardShop>((RectTransform)(((BoardEditorPanelPanelBase)(this)).u_ComSlot_YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UICardShop"), (UIBase)(((BoardEditorPanelPanelBase)(this)).u_UICardShop));
			((BoardEditorPanelPanelBase)(this)).u_ComSlot_YIUIPrefabSlot.rumTimeChildUIBase = ((BoardEditorPanelPanelBase)(this)).u_UICardShop;
			((UIBase)(((BoardEditorPanelPanelBase)(this)).u_UICardShop)).SetState((StateBindTreeNode)(((BoardEditorPanelPanelBase)(this)).u_ComSlot_YIUIPrefabSlot.StateBindTreeNode));
			((BoardEditorPanelPanelBase)(this)).u_UIBoardViewItem = (BoardViewItem)(YIUIFactory.InstantiateResetToFullScreen<BoardViewItem>((RectTransform)(((BoardEditorPanelPanelBase)(this)).u_ComSlot_BoardViewYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBoardViewItem"), (UIBase)(((BoardEditorPanelPanelBase)(this)).u_UIBoardViewItem));
			((BoardEditorPanelPanelBase)(this)).u_ComSlot_BoardViewYIUIPrefabSlot.rumTimeChildUIBase = ((BoardEditorPanelPanelBase)(this)).u_UIBoardViewItem;
			((UIBase)(((BoardEditorPanelPanelBase)(this)).u_UIBoardViewItem)).SetState((StateBindTreeNode)(((BoardEditorPanelPanelBase)(this)).u_ComSlot_BoardViewYIUIPrefabSlot.StateBindTreeNode));
			((BoardEditorPanelPanelBase)(this)).u_UIStrategyDetailsTips = (StrategyDetailsTips)(YIUIFactory.InstantiateResetToFullScreen<StrategyDetailsTips>((RectTransform)(((BoardEditorPanelPanelBase)(this)).u_ComSlotYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIStrategyDetailsTips"), (UIBase)(((BoardEditorPanelPanelBase)(this)).u_UIStrategyDetailsTips));
			((BoardEditorPanelPanelBase)(this)).u_ComSlotYIUIPrefabSlot.rumTimeChildUIBase = ((BoardEditorPanelPanelBase)(this)).u_UIStrategyDetailsTips;
			((UIBase)(((BoardEditorPanelPanelBase)(this)).u_UIStrategyDetailsTips)).SetState((StateBindTreeNode)(((BoardEditorPanelPanelBase)(this)).u_ComSlotYIUIPrefabSlot.StateBindTreeNode));
			((BoardEditorPanelPanelBase)(this)).u_UIBtn_Battle_CommonBig = (Btn_Battle_CommonBig)(YIUIFactory.InstantiateResetToFullScreen<Btn_Battle_CommonBig>((RectTransform)(((BoardEditorPanelPanelBase)(this)).u_ComGameObjectYIUIPrefabSlot_1.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Battle_CommonBig"), (UIBase)(((BoardEditorPanelPanelBase)(this)).u_UIBtn_Battle_CommonBig));
			((BoardEditorPanelPanelBase)(this)).u_ComGameObjectYIUIPrefabSlot_1.rumTimeChildUIBase = ((BoardEditorPanelPanelBase)(this)).u_UIBtn_Battle_CommonBig;
			((UIBase)(((BoardEditorPanelPanelBase)(this)).u_UIBtn_Battle_CommonBig)).SetState((StateBindTreeNode)(((BoardEditorPanelPanelBase)(this)).u_ComGameObjectYIUIPrefabSlot_1.StateBindTreeNode));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateBtnState(EBtnState stateEnum)
		{
			((UIStateBinder)(((BoardEditorPanelPanelBase)(this)).u_ComBtnState)).ApplyState(((int)stateEnum));
		}
	}
}
