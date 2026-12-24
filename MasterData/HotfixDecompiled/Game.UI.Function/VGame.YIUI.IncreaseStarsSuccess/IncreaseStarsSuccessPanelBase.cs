namespace VGame.YIUI.IncreaseStarsSuccess
{
	public abstract class IncreaseStarsSuccessPanelBase : BasePanel
	{
		public const string PkgName = "IncreaseStarsSuccess";

		public const string ResName = "IncreaseStarsSuccessPanel";

		public const string ResLoadPath = "VGameUI/IncreaseStarsSuccess/Prefabs/IncreaseStarsSuccessPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)ExprUtility.Xor((-2097817526), (-2097817525));

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)ExprUtility.Multiply((-1691519837), (0));

		public UIAnimationAdapter u_ComIncreaseStarsSuccessPanelUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComCommonBgDeco_UpgradeUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComUI_RootIncreaseStarsUIAnimationAdapter { get; private set; }

		public UIButton u_ComPoint_1UIButton { get; private set; }

		public UIButton u_ComPoint_2UIButton { get; private set; }

		public UIButton u_ComCloseBtnUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComMedalRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_Medal_TitleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComGrowthRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_Growth_TitleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComStyleRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_Style_TitleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComStatusRectTransform { get; private set; }

		public StarItem u_UIStarItem_B_1 { get; private set; }

		public StarItem u_UIStarItem_B_2 { get; private set; }

		public StarItem u_UIStarItem_B_3 { get; private set; }

		public StarItem u_UIStarItem_B_4 { get; private set; }

		public StarItem u_UIStarItem_B_5 { get; private set; }

		public Item_IncreaseMedal u_UIItem_IncreaseMedal { get; private set; }

		public Item_IncreaseMedal u_UIItem_IncreaseMedal_1 { get; private set; }

		public Item_IncreaseMedal u_UIItem_IncreaseMedal_2 { get; private set; }

		public Item_IncreaseMedal u_UIItem_IncreaseMedal_3 { get; private set; }

		public Item_Attribute u_UIItem_Attribute_1 { get; private set; }

		public Item_Attribute u_UIItem_Attribute_2 { get; private set; }

		public Item_Attribute u_UIItem_Attribute_3 { get; private set; }

		public Item_StyleCardSmall_1 u_UIItem_StyleCardSmall_1 { get; private set; }

		public CultivationStatusBrief u_UICultivationStatusBrief { get; private set; }

		public CultivationStatusBrief u_UICultivationStatusBrief_1 { get; private set; }

		public List<StarItem> StarItemList { get; private set; }

		public List<Item_IncreaseMedal> Item_IncreaseMedalList { get; private set; }

		public List<Item_Attribute> Item_AttributeList { get; private set; }

		public List<CultivationStatusBrief> CultivationStatusBriefList { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((IncreaseStarsSuccessPanelBase)(this)).u_ComIncreaseStarsSuccessPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComIncreaseStarsSuccessPanelUIAnimationAdapter")));
			((IncreaseStarsSuccessPanelBase)(this)).u_ComCommonBgDeco_UpgradeUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCommonBgDeco_UpgradeUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[ExprUtility.Multiply((-1691519837), (0))] = ((IncreaseStarsSuccessPanelBase)(this)).u_ComCommonBgDeco_UpgradeUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((IncreaseStarsSuccessPanelBase)(this)).u_ComUI_RootIncreaseStarsUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUI_RootIncreaseStarsUIAnimationAdapter")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[1];
			array2[0] = ((IncreaseStarsSuccessPanelBase)(this)).u_ComUI_RootIncreaseStarsUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
			((IncreaseStarsSuccessPanelBase)(this)).u_ComPoint_1UIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComPoint_1UIButton")));
			((IncreaseStarsSuccessPanelBase)(this)).u_ComPoint_2UIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComPoint_2UIButton")));
			((IncreaseStarsSuccessPanelBase)(this)).u_ComCloseBtnUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComCloseBtnUIButton")));
			((IncreaseStarsSuccessPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((IncreaseStarsSuccessPanelBase)(this)).u_ComMedalRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMedalRectTransform")));
			((IncreaseStarsSuccessPanelBase)(this)).u_ComTxt_Medal_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Medal_TitleTextMeshProUGUI")));
			((IncreaseStarsSuccessPanelBase)(this)).u_ComGrowthRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComGrowthRectTransform")));
			((IncreaseStarsSuccessPanelBase)(this)).u_ComTxt_Growth_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Growth_TitleTextMeshProUGUI")));
			((IncreaseStarsSuccessPanelBase)(this)).u_ComStyleRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComStyleRectTransform")));
			((IncreaseStarsSuccessPanelBase)(this)).u_ComTxt_Style_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Style_TitleTextMeshProUGUI")));
			((IncreaseStarsSuccessPanelBase)(this)).u_ComStatusRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComStatusRectTransform")));
			((IncreaseStarsSuccessPanelBase)(this)).u_UIStarItem_B_1 = (StarItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<StarItem>((string)("StarItem_B_1")));
			((IncreaseStarsSuccessPanelBase)(this)).u_UIStarItem_B_2 = (StarItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<StarItem>((string)("StarItem_B_2")));
			((IncreaseStarsSuccessPanelBase)(this)).u_UIStarItem_B_3 = (StarItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<StarItem>((string)("StarItem_B_3")));
			((IncreaseStarsSuccessPanelBase)(this)).u_UIStarItem_B_4 = (StarItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<StarItem>((string)("StarItem_B_4")));
			((IncreaseStarsSuccessPanelBase)(this)).u_UIStarItem_B_5 = (StarItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<StarItem>((string)("StarItem_B_5")));
			((IncreaseStarsSuccessPanelBase)(this)).u_UIItem_IncreaseMedal = (Item_IncreaseMedal)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_IncreaseMedal>((string)("Item_IncreaseMedal")));
			((IncreaseStarsSuccessPanelBase)(this)).u_UIItem_IncreaseMedal_1 = (Item_IncreaseMedal)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_IncreaseMedal>((string)("Item_IncreaseMedal_1")));
			((IncreaseStarsSuccessPanelBase)(this)).u_UIItem_IncreaseMedal_2 = (Item_IncreaseMedal)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_IncreaseMedal>((string)("Item_IncreaseMedal_2")));
			((IncreaseStarsSuccessPanelBase)(this)).u_UIItem_IncreaseMedal_3 = (Item_IncreaseMedal)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_IncreaseMedal>((string)("Item_IncreaseMedal_3")));
			((IncreaseStarsSuccessPanelBase)(this)).u_UIItem_Attribute_1 = (Item_Attribute)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Attribute>((string)("Item_Attribute_1")));
			((IncreaseStarsSuccessPanelBase)(this)).u_UIItem_Attribute_2 = (Item_Attribute)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Attribute>((string)("Item_Attribute_2")));
			((IncreaseStarsSuccessPanelBase)(this)).u_UIItem_Attribute_3 = (Item_Attribute)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Attribute>((string)("Item_Attribute_3")));
			((IncreaseStarsSuccessPanelBase)(this)).u_UIItem_StyleCardSmall_1 = (Item_StyleCardSmall_1)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_StyleCardSmall_1>((string)("Item_StyleCardSmall_1")));
			((IncreaseStarsSuccessPanelBase)(this)).u_UICultivationStatusBrief = (CultivationStatusBrief)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationStatusBrief>((string)("CultivationStatusBrief")));
			((IncreaseStarsSuccessPanelBase)(this)).u_UICultivationStatusBrief_1 = (CultivationStatusBrief)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationStatusBrief>((string)("CultivationStatusBrief_1")));
			((IncreaseStarsSuccessPanelBase)(this)).StarItemList = (List<StarItem>)(new List<StarItem>(5)
			{
				((IncreaseStarsSuccessPanelBase)(this)).u_UIStarItem_B_1,
				((IncreaseStarsSuccessPanelBase)(this)).u_UIStarItem_B_2,
				((IncreaseStarsSuccessPanelBase)(this)).u_UIStarItem_B_3,
				((IncreaseStarsSuccessPanelBase)(this)).u_UIStarItem_B_4,
				((IncreaseStarsSuccessPanelBase)(this)).u_UIStarItem_B_5
			});
			((IncreaseStarsSuccessPanelBase)(this)).Item_IncreaseMedalList = (List<Item_IncreaseMedal>)(new List<Item_IncreaseMedal>(4)
			{
				((IncreaseStarsSuccessPanelBase)(this)).u_UIItem_IncreaseMedal,
				((IncreaseStarsSuccessPanelBase)(this)).u_UIItem_IncreaseMedal_1,
				((IncreaseStarsSuccessPanelBase)(this)).u_UIItem_IncreaseMedal_2,
				((IncreaseStarsSuccessPanelBase)(this)).u_UIItem_IncreaseMedal_3
			});
			((IncreaseStarsSuccessPanelBase)(this)).Item_AttributeList = (List<Item_Attribute>)(new List<Item_Attribute>(3)
			{
				((IncreaseStarsSuccessPanelBase)(this)).u_UIItem_Attribute_1,
				((IncreaseStarsSuccessPanelBase)(this)).u_UIItem_Attribute_2,
				((IncreaseStarsSuccessPanelBase)(this)).u_UIItem_Attribute_3
			});
			((IncreaseStarsSuccessPanelBase)(this)).CultivationStatusBriefList = (List<CultivationStatusBrief>)(new List<CultivationStatusBrief>(2)
			{
				((IncreaseStarsSuccessPanelBase)(this)).u_UICultivationStatusBrief,
				((IncreaseStarsSuccessPanelBase)(this)).u_UICultivationStatusBrief_1
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
