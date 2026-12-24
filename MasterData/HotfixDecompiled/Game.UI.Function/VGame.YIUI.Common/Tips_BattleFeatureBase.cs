namespace VGame.YIUI.Common
{
	public abstract class Tips_BattleFeatureBase : BaseComponent
	{
		public enum ETypeColor
		{
			White,
			Green,
			Blue,
			Purple,
			Yellow
		}

		public enum Eupgrade
		{
			OriginalEffect,
			UpgradeEffect
		}

		public const string PkgName = "Common";

		public const string ResName = "Tips_BattleFeature";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Battle/Tips_BattleFeature.prefab";

		public UIStateBinder u_ComTypeColor { get; private set; }

		public UIStateBinder u_ComUpgrade { get; private set; }

		public UIAnimationAdapter u_ComTips_BattleFeatureUIAnimationAdapter { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		public TextMeshProUGUI u_ComAttr1TextMeshProUGUI { get; private set; }

		public Image u_ComImg_ArrowImage { get; private set; }

		public TextMeshProUGUI u_ComBuffTxtTextMeshProUGUI { get; private set; }

		public RectTransform u_ComFeatureRectTransform { get; private set; }

		public TextMeshProUGUI u_ComCostTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComCTTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComDescTextMeshProUGUI { get; private set; }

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
			((Tips_BattleFeatureBase)(this)).u_ComTypeColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTypeColor")));
			((Tips_BattleFeatureBase)(this)).u_ComUpgrade = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComUpgrade")));
			((Tips_BattleFeatureBase)(this)).u_ComTips_BattleFeatureUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComTips_BattleFeatureUIAnimationAdapter")));
			((Tips_BattleFeatureBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
			((Tips_BattleFeatureBase)(this)).u_ComAttr1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComAttr1TextMeshProUGUI")));
			((Tips_BattleFeatureBase)(this)).u_ComImg_ArrowImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_ArrowImage")));
			((Tips_BattleFeatureBase)(this)).u_ComBuffTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComBuffTxtTextMeshProUGUI")));
			((Tips_BattleFeatureBase)(this)).u_ComFeatureRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComFeatureRectTransform")));
			((Tips_BattleFeatureBase)(this)).u_ComCostTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComCostTextMeshProUGUI")));
			((Tips_BattleFeatureBase)(this)).u_ComCTTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComCTTextMeshProUGUI")));
			((Tips_BattleFeatureBase)(this)).u_ComDescTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComDescTextMeshProUGUI")));
			((Tips_BattleFeatureBase)(this)).u_UIStar1 = (Item_Star)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Star>((string)("Star1")));
			((Tips_BattleFeatureBase)(this)).u_UIStar2 = (Item_Star)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Star>((string)("Star2")));
			((Tips_BattleFeatureBase)(this)).u_UIStar3 = (Item_Star)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Star>((string)("Star3")));
			((Tips_BattleFeatureBase)(this)).u_UIStar4 = (Item_Star)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Star>((string)("Star4")));
			((Tips_BattleFeatureBase)(this)).u_UIStar5 = (Item_Star)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Star>((string)("Star5")));
			((Tips_BattleFeatureBase)(this)).u_UIStar6 = (Item_Star)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Star>((string)("Star6")));
			((Tips_BattleFeatureBase)(this)).u_UIStar7 = (Item_Star)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Star>((string)("Star7")));
			((Tips_BattleFeatureBase)(this)).u_UIStar8 = (Item_Star)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Star>((string)("Star8")));
			((Tips_BattleFeatureBase)(this)).u_UIStar9 = (Item_Star)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Star>((string)("Star9")));
			((Tips_BattleFeatureBase)(this)).u_UIStar10 = (Item_Star)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Star>((string)("Star10")));
			((Tips_BattleFeatureBase)(this)).u_UIStar11 = (Item_Star)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Star>((string)("Star11")));
			((Tips_BattleFeatureBase)(this)).u_UIStar12 = (Item_Star)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Star>((string)("Star12")));
			((Tips_BattleFeatureBase)(this)).Item_StarList = (List<Item_Star>)(new List<Item_Star>(12)
			{
				((Tips_BattleFeatureBase)(this)).u_UIStar1,
				((Tips_BattleFeatureBase)(this)).u_UIStar2,
				((Tips_BattleFeatureBase)(this)).u_UIStar3,
				((Tips_BattleFeatureBase)(this)).u_UIStar4,
				((Tips_BattleFeatureBase)(this)).u_UIStar5,
				((Tips_BattleFeatureBase)(this)).u_UIStar6,
				((Tips_BattleFeatureBase)(this)).u_UIStar7,
				((Tips_BattleFeatureBase)(this)).u_UIStar8,
				((Tips_BattleFeatureBase)(this)).u_UIStar9,
				((Tips_BattleFeatureBase)(this)).u_UIStar10,
				((Tips_BattleFeatureBase)(this)).u_UIStar11,
				((Tips_BattleFeatureBase)(this)).u_UIStar12
			});
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateTypeColor(ETypeColor stateEnum)
		{
			((UIStateBinder)(((Tips_BattleFeatureBase)(this)).u_ComTypeColor)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateupgrade(Eupgrade stateEnum)
		{
			((UIStateBinder)(((Tips_BattleFeatureBase)(this)).u_ComUpgrade)).ApplyState(((int)stateEnum));
		}
	}
}
