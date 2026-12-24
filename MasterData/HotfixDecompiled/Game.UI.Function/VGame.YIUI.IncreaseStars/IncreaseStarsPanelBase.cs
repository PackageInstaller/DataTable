namespace VGame.YIUI.IncreaseStars
{
	public abstract class IncreaseStarsPanelBase : BasePanel
	{
		public const string PkgName = "IncreaseStars";

		public const string ResName = "IncreaseStarsPanel";

		public const string ResLoadPath = "VGameUI/IncreaseStars/Prefabs/IncreaseStarsPanel.prefab";

		public static string StarItem = "VGameUI/IncreaseStars/Prefabs/DependentRes/StarItem.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)(1);

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public UIAnimationAdapter u_ComIncreaseStarsPanelUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComCommonBgDeco_UpgradeUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComIncreaseStarsUIAnimationAdapter { get; private set; }

		public UIButton u_ComPnl_BgUIButton { get; private set; }

		public UIButton u_ComPoint_1UIButton { get; private set; }

		public UIButton u_ComPoint_2UIButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_Marterial_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Stars_TitleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComMedalRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_Medal_TitleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComGrowthRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_Growth_TitleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComStyleRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_Style_TitleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComStatusRectTransform { get; private set; }

		public Item_CommonItem_1_Big u_UIItem_CommonItem_1_Big { get; private set; }

		public StarItem u_UIStarItem_B_1_1 { get; private set; }

		public StarItem u_UIStarItem_B_1_2 { get; private set; }

		public Item_IncreaseMedal u_UIItem_IncreaseMedal { get; private set; }

		public Item_Attribute u_UIItem_Attribute_1 { get; private set; }

		public Item_StyleCardSmall_1 u_UIItem_StyleCardSmall_1 { get; private set; }

		public CultivationStatusBrief u_UICultivationStatusBrief { get; private set; }

		public Btn_Common_Big u_UIBtn_Increase_New { get; private set; }

		public Btn_Common_Big u_UIBtn_Cancel_New { get; private set; }

		public List<StarItem> StarItemList { get; private set; }

		public List<Btn_Common_Big> Btn_Common_BigList { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(StarItem);
		}

		protected sealed override void UIBind()
		{
			((IncreaseStarsPanelBase)(this)).u_ComIncreaseStarsPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComIncreaseStarsPanelUIAnimationAdapter")));
			((IncreaseStarsPanelBase)(this)).u_ComCommonBgDeco_UpgradeUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCommonBgDeco_UpgradeUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((IncreaseStarsPanelBase)(this)).u_ComCommonBgDeco_UpgradeUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((IncreaseStarsPanelBase)(this)).u_ComIncreaseStarsUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComIncreaseStarsUIAnimationAdapter")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[1];
			array2[0] = ((IncreaseStarsPanelBase)(this)).u_ComIncreaseStarsUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
			((IncreaseStarsPanelBase)(this)).u_ComPnl_BgUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComPnl_BgUIButton")));
			((IncreaseStarsPanelBase)(this)).u_ComPoint_1UIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComPoint_1UIButton")));
			((IncreaseStarsPanelBase)(this)).u_ComPoint_2UIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComPoint_2UIButton")));
			((IncreaseStarsPanelBase)(this)).u_ComTxt_Marterial_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Marterial_TitleTextMeshProUGUI")));
			((IncreaseStarsPanelBase)(this)).u_ComTxt_Stars_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Stars_TitleTextMeshProUGUI")));
			((IncreaseStarsPanelBase)(this)).u_ComMedalRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMedalRectTransform")));
			((IncreaseStarsPanelBase)(this)).u_ComTxt_Medal_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Medal_TitleTextMeshProUGUI")));
			((IncreaseStarsPanelBase)(this)).u_ComGrowthRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComGrowthRectTransform")));
			((IncreaseStarsPanelBase)(this)).u_ComTxt_Growth_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Growth_TitleTextMeshProUGUI")));
			((IncreaseStarsPanelBase)(this)).u_ComStyleRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComStyleRectTransform")));
			((IncreaseStarsPanelBase)(this)).u_ComTxt_Style_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Style_TitleTextMeshProUGUI")));
			((IncreaseStarsPanelBase)(this)).u_ComStatusRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComStatusRectTransform")));
			((IncreaseStarsPanelBase)(this)).u_UIItem_CommonItem_1_Big = (Item_CommonItem_1_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CommonItem_1_Big>((string)("Item_CommonItem_1_Big")));
			((IncreaseStarsPanelBase)(this)).u_UIStarItem_B_1_1 = (StarItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<StarItem>((string)("u_UIStarItem_B_1_1")));
			((IncreaseStarsPanelBase)(this)).u_UIStarItem_B_1_2 = (StarItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<StarItem>((string)("u_UIStarItem_B_1_2")));
			((IncreaseStarsPanelBase)(this)).u_UIItem_IncreaseMedal = (Item_IncreaseMedal)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_IncreaseMedal>((string)("Item_IncreaseMedal")));
			((IncreaseStarsPanelBase)(this)).u_UIItem_Attribute_1 = (Item_Attribute)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Attribute>((string)("Item_Attribute_1")));
			((IncreaseStarsPanelBase)(this)).u_UIItem_StyleCardSmall_1 = (Item_StyleCardSmall_1)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_StyleCardSmall_1>((string)("Item_StyleCardSmall_1")));
			((IncreaseStarsPanelBase)(this)).u_UICultivationStatusBrief = (CultivationStatusBrief)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationStatusBrief>((string)("CultivationStatusBrief")));
			((IncreaseStarsPanelBase)(this)).u_UIBtn_Increase_New = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("Btn_Increase_New")));
			((IncreaseStarsPanelBase)(this)).u_UIBtn_Cancel_New = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("Btn_Cancel_New")));
			((IncreaseStarsPanelBase)(this)).StarItemList = (List<StarItem>)(new List<StarItem>(2)
			{
				((IncreaseStarsPanelBase)(this)).u_UIStarItem_B_1_1,
				((IncreaseStarsPanelBase)(this)).u_UIStarItem_B_1_2
			});
			((IncreaseStarsPanelBase)(this)).Btn_Common_BigList = (List<Btn_Common_Big>)(new List<Btn_Common_Big>(2)
			{
				((IncreaseStarsPanelBase)(this)).u_UIBtn_Increase_New,
				((IncreaseStarsPanelBase)(this)).u_UIBtn_Cancel_New
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
