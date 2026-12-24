namespace VGame.YIUI.PVEMatchLoading
{
	public abstract class PVEMatchLoadingPanelBase : BasePanel
	{
		public enum EComplete
		{
			Incomplete,
			Completed
		}

		public const string PkgName = "PVEMatchLoading";

		public const string ResName = "PVEMatchLoadingPanel";

		public const string ResLoadPath = "VGameUI/PVEMatchLoading/Prefabs/PVEMatchLoadingPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)ExprUtility.Xor((-2097817526), (-2097817525));

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComPVEMatchLoadingPanelUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComComplete { get; private set; }

		public TextMeshProUGUI u_ComMineName { get; private set; }

		public Image u_ComMineIcon { get; private set; }

		public YIUIMatchUIElementSlot u_ComLayout_MineBadgeYIUIMatchUIElementSlot { get; private set; }

		public TextMeshProUGUI u_ComEnemyName { get; private set; }

		public Image u_ComEnemyIcon { get; private set; }

		public YIUIMatchUIElementSlot u_ComLayout_EnemyBadgeYIUIMatchUIElementSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_PercentTextMeshProUGUI { get; private set; }

		public UnityEngine.UI.Slider u_ComPrg_PercentageSlider { get; private set; }

		public Item_Battle_Rating u_UIItem_Battle_Rating_1 { get; private set; }

		public Item_Battle_Rating u_UIItem_Battle_Rating_2 { get; private set; }

		public List<Item_Battle_Rating> Item_Battle_RatingList { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((PVEMatchLoadingPanelBase)(this)).u_ComPVEMatchLoadingPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComPVEMatchLoadingPanelUIAnimationAdapter")));
			((PVEMatchLoadingPanelBase)(this)).u_ComComplete = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComComplete")));
			((PVEMatchLoadingPanelBase)(this)).u_ComMineName = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComMineName")));
			((PVEMatchLoadingPanelBase)(this)).u_ComMineIcon = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComMineIcon")));
			((PVEMatchLoadingPanelBase)(this)).u_ComLayout_MineBadgeYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComLayout_MineBadgeYIUIMatchUIElementSlot")));
			((PVEMatchLoadingPanelBase)(this)).u_ComEnemyName = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComEnemyName")));
			((PVEMatchLoadingPanelBase)(this)).u_ComEnemyIcon = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComEnemyIcon")));
			((PVEMatchLoadingPanelBase)(this)).u_ComLayout_EnemyBadgeYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComLayout_EnemyBadgeYIUIMatchUIElementSlot")));
			((PVEMatchLoadingPanelBase)(this)).u_ComTxt_PercentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_PercentTextMeshProUGUI")));
			((PVEMatchLoadingPanelBase)(this)).u_ComPrg_PercentageSlider = (UnityEngine.UI.Slider)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.Slider>((string)("u_ComPrg_PercentageSlider")));
			((PVEMatchLoadingPanelBase)(this)).u_UIItem_Battle_Rating_1 = (Item_Battle_Rating)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Battle_Rating>((string)("u_UIItem_Battle_Rating_1")));
			((PVEMatchLoadingPanelBase)(this)).u_UIItem_Battle_Rating_2 = (Item_Battle_Rating)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Battle_Rating>((string)("u_UIItem_Battle_Rating_2")));
			((PVEMatchLoadingPanelBase)(this)).Item_Battle_RatingList = (List<Item_Battle_Rating>)(new List<Item_Battle_Rating>(2)
			{
				((PVEMatchLoadingPanelBase)(this)).u_UIItem_Battle_Rating_1,
				((PVEMatchLoadingPanelBase)(this)).u_UIItem_Battle_Rating_2
			});
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateComplete(EComplete stateEnum)
		{
			((UIStateBinder)(((PVEMatchLoadingPanelBase)(this)).u_ComComplete)).ApplyState(((int)stateEnum));
		}
	}
}
