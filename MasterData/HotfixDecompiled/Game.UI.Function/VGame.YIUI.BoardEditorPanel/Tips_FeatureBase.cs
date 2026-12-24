namespace VGame.YIUI.BoardEditorPanel
{
	public abstract class Tips_FeatureBase : BaseComponent
	{
		public enum E_TypeColor
		{
			White,
			Green,
			Blue,
			Purple,
			Yellow
		}

		public const string PkgName = "BoardEditorPanel";

		public const string ResName = "Tips_Feature";

		public const string ResLoadPath = "VGameUI/BoardEditorPanel/Prefabs/Tips_Feature.prefab";

		public UIStateBinder u_ComTips_FeatureUIStateBinder { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComNameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComLevelTextMeshProUGUI { get; private set; }

		public RectTransform u_ComStarsRectTransform { get; private set; }

		public RectTransform u_ComStar_MoreThanSixRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_StarNumTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TypeTextMeshProUGUI { get; private set; }

		public Image u_ComTypeIconImage { get; private set; }

		public TextMeshProUGUI u_ComAttr1TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComAttr2TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComAttr3TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComAttr4TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComFeatureTextMeshProUGUI { get; private set; }

		public RectTransform u_ComBuffTitleRectTransform { get; private set; }

		public TextMeshProUGUI u_ComBuffTxtTextMeshProUGUI { get; private set; }

		public Image u_ComPlacementCheckImage { get; private set; }

		public RectTransform u_ComFeatureRectTransform { get; private set; }

		public TextMeshProUGUI u_ComCharacteristicNameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComFeatureNameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComCostTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComCTTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComDescTextMeshProUGUI { get; private set; }

		public RectTransform u_ComNormalEffectRectTransform { get; private set; }

		public TextMeshProUGUI u_ComNormalTitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComNormalDescTextMeshProUGUI { get; private set; }

		public RectTransform u_ComAgainstWinEffectRectTransform { get; private set; }

		public TextMeshProUGUI u_ComAgainstWinTitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComAgainstWinDescTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_LogicHintTextMeshProUGUI { get; private set; }

		public Item_Star u_UIStar1 { get; private set; }

		public Item_Star u_UIStar2 { get; private set; }

		public Item_Star u_UIStar3 { get; private set; }

		public Item_Star u_UIStar4 { get; private set; }

		public Item_Star u_UIStar5 { get; private set; }

		public Item_Star u_UIStar6 { get; private set; }

		public Item_Star u_UIStar7 { get; private set; }

		public Item_Star u_UIStar8 { get; private set; }

		public Item_Star u_UIStar9 { get; private set; }

		public Item_Star u_UIStar10 { get; private set; }

		public Item_Star u_UIStar11 { get; private set; }

		public Item_Star u_UIStar12 { get; private set; }

		public List<Item_Star> Item_StarList { get; private set; }

		protected sealed override void UIBind()
		{
			((Tips_FeatureBase)(this)).u_ComTips_FeatureUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTips_FeatureUIStateBinder")));
			((Tips_FeatureBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Tips_FeatureBase)(this)).u_ComNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComNameTextMeshProUGUI")));
			((Tips_FeatureBase)(this)).u_ComLevelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComLevelTextMeshProUGUI")));
			((Tips_FeatureBase)(this)).u_ComStarsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComStarsRectTransform")));
			((Tips_FeatureBase)(this)).u_ComStar_MoreThanSixRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComStar_MoreThanSixRectTransform")));
			((Tips_FeatureBase)(this)).u_ComTxt_StarNumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_StarNumTextMeshProUGUI")));
			((Tips_FeatureBase)(this)).u_ComTxt_TypeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TypeTextMeshProUGUI")));
			((Tips_FeatureBase)(this)).u_ComTypeIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComTypeIconImage")));
			((Tips_FeatureBase)(this)).u_ComAttr1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComAttr1TextMeshProUGUI")));
			((Tips_FeatureBase)(this)).u_ComAttr2TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComAttr2TextMeshProUGUI")));
			((Tips_FeatureBase)(this)).u_ComAttr3TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComAttr3TextMeshProUGUI")));
			((Tips_FeatureBase)(this)).u_ComAttr4TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComAttr4TextMeshProUGUI")));
			((Tips_FeatureBase)(this)).u_ComFeatureTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComFeatureTextMeshProUGUI")));
			((Tips_FeatureBase)(this)).u_ComBuffTitleRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBuffTitleRectTransform")));
			((Tips_FeatureBase)(this)).u_ComBuffTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComBuffTxtTextMeshProUGUI")));
			((Tips_FeatureBase)(this)).u_ComPlacementCheckImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPlacementCheckImage")));
			((Tips_FeatureBase)(this)).u_ComFeatureRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComFeatureRectTransform")));
			((Tips_FeatureBase)(this)).u_ComCharacteristicNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComCharacteristicNameTextMeshProUGUI")));
			((Tips_FeatureBase)(this)).u_ComFeatureNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComFeatureNameTextMeshProUGUI")));
			((Tips_FeatureBase)(this)).u_ComCostTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComCostTextMeshProUGUI")));
			((Tips_FeatureBase)(this)).u_ComCTTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComCTTextMeshProUGUI")));
			((Tips_FeatureBase)(this)).u_ComDescTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComDescTextMeshProUGUI")));
			((Tips_FeatureBase)(this)).u_ComNormalEffectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNormalEffectRectTransform")));
			((Tips_FeatureBase)(this)).u_ComNormalTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComNormalTitleTextMeshProUGUI")));
			((Tips_FeatureBase)(this)).u_ComNormalDescTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComNormalDescTextMeshProUGUI")));
			((Tips_FeatureBase)(this)).u_ComAgainstWinEffectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComAgainstWinEffectRectTransform")));
			((Tips_FeatureBase)(this)).u_ComAgainstWinTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComAgainstWinTitleTextMeshProUGUI")));
			((Tips_FeatureBase)(this)).u_ComAgainstWinDescTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComAgainstWinDescTextMeshProUGUI")));
			((Tips_FeatureBase)(this)).u_ComTxt_LogicHintTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LogicHintTextMeshProUGUI")));
			((Tips_FeatureBase)(this)).u_UIStar1 = (Item_Star)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Star>((string)("Star1")));
			((Tips_FeatureBase)(this)).u_UIStar2 = (Item_Star)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Star>((string)("Star2")));
			((Tips_FeatureBase)(this)).u_UIStar3 = (Item_Star)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Star>((string)("Star3")));
			((Tips_FeatureBase)(this)).u_UIStar4 = (Item_Star)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Star>((string)("Star4")));
			((Tips_FeatureBase)(this)).u_UIStar5 = (Item_Star)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Star>((string)("Star5")));
			((Tips_FeatureBase)(this)).u_UIStar6 = (Item_Star)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Star>((string)("Star6")));
			((Tips_FeatureBase)(this)).u_UIStar7 = (Item_Star)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Star>((string)("Star7")));
			((Tips_FeatureBase)(this)).u_UIStar8 = (Item_Star)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Star>((string)("Star8")));
			((Tips_FeatureBase)(this)).u_UIStar9 = (Item_Star)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Star>((string)("Star9")));
			((Tips_FeatureBase)(this)).u_UIStar10 = (Item_Star)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Star>((string)("Star10")));
			((Tips_FeatureBase)(this)).u_UIStar11 = (Item_Star)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Star>((string)("Star11")));
			((Tips_FeatureBase)(this)).u_UIStar12 = (Item_Star)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Star>((string)("Star12")));
			((Tips_FeatureBase)(this)).Item_StarList = (List<Item_Star>)(new List<Item_Star>(12)
			{
				((Tips_FeatureBase)(this)).u_UIStar1,
				((Tips_FeatureBase)(this)).u_UIStar2,
				((Tips_FeatureBase)(this)).u_UIStar3,
				((Tips_FeatureBase)(this)).u_UIStar4,
				((Tips_FeatureBase)(this)).u_UIStar5,
				((Tips_FeatureBase)(this)).u_UIStar6,
				((Tips_FeatureBase)(this)).u_UIStar7,
				((Tips_FeatureBase)(this)).u_UIStar8,
				((Tips_FeatureBase)(this)).u_UIStar9,
				((Tips_FeatureBase)(this)).u_UIStar10,
				((Tips_FeatureBase)(this)).u_UIStar11,
				((Tips_FeatureBase)(this)).u_UIStar12
			});
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyState_TypeColor(E_TypeColor stateEnum)
		{
			((UIStateBinder)(((Tips_FeatureBase)(this)).u_ComTips_FeatureUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
