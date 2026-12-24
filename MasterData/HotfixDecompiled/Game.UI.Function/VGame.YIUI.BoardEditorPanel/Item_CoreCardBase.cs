namespace VGame.YIUI.BoardEditorPanel
{
	public abstract class Item_CoreCardBase : BaseComponent
	{
		public enum ETypeColor
		{
			White,
			Green,
			Blue,
			Purple,
			Yellow
		}

		public enum ERefresh
		{
			Nomal,
			Grey
		}

		public const string PkgName = "BoardEditorPanel";

		public const string ResName = "Item_CoreCard";

		public const string ResLoadPath = "VGameUI/BoardEditorPanel/Prefabs/Item_CoreCard.prefab";

		public UIStateBinder u_ComTypeColor { get; private set; }

		public UIStateBinder u_ComRefresh { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public ChessSlot u_ComItem_CoreCardChessSlot { get; private set; }

		public RectTransform u_ComEmptyRectTransform { get; private set; }

		public RectTransform u_ComContentRectTransform { get; private set; }

		public Image u_ComIconImage { get; private set; }

		public Image u_ComImg_ItemRankImage { get; private set; }

		public TextMeshProUGUI u_ComText_NameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_PtTextMeshProUGUI { get; private set; }

		public YIUIPrefabSlot u_ComSlot_RefCardIconYIUIPrefabSlot { get; private set; }

		public RectTransform u_ComTapAlreadyRectTransform { get; private set; }

		public UIButton u_ComBtn_RefreshUIButton { get; private set; }

		public RectTransform u_ComUI_VFX_RefreshRectTransform { get; private set; }

		public RectTransform u_ComChessRootRectTransform { get; private set; }

		public Item_RefCardIcon_1 u_UIItem_RefCardIcon_1 { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CoreCardBase)(this)).u_ComTypeColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTypeColor")));
			((Item_CoreCardBase)(this)).u_ComRefresh = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComRefresh")));
			((Item_CoreCardBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_CoreCardBase)(this)).u_ComItem_CoreCardChessSlot = (ChessSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ChessSlot>((string)("u_ComItem_CoreCardChessSlot")));
			((Item_CoreCardBase)(this)).u_ComEmptyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEmptyRectTransform")));
			((Item_CoreCardBase)(this)).u_ComContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContentRectTransform")));
			((Item_CoreCardBase)(this)).u_ComIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIconImage")));
			((Item_CoreCardBase)(this)).u_ComImg_ItemRankImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_ItemRankImage")));
			((Item_CoreCardBase)(this)).u_ComText_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_NameTextMeshProUGUI")));
			((Item_CoreCardBase)(this)).u_ComText_PtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_PtTextMeshProUGUI")));
			((Item_CoreCardBase)(this)).u_ComSlot_RefCardIconYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_RefCardIconYIUIPrefabSlot")));
			((Item_CoreCardBase)(this)).u_ComTapAlreadyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTapAlreadyRectTransform")));
			((Item_CoreCardBase)(this)).u_ComBtn_RefreshUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_RefreshUIButton")));
			((Item_CoreCardBase)(this)).u_ComUI_VFX_RefreshRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComUI_VFX_RefreshRectTransform")));
			((Item_CoreCardBase)(this)).u_ComChessRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComChessRootRectTransform")));
			((Item_CoreCardBase)(this)).u_UIItem_RefCardIcon_1 = (Item_RefCardIcon_1)(YIUIFactory.InstantiateResetToFullScreen<Item_RefCardIcon_1>((RectTransform)(((Item_CoreCardBase)(this)).u_ComSlot_RefCardIconYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_RefCardIcon_1"), (UIBase)(((Item_CoreCardBase)(this)).u_UIItem_RefCardIcon_1));
			((Item_CoreCardBase)(this)).u_ComSlot_RefCardIconYIUIPrefabSlot.rumTimeChildUIBase = ((Item_CoreCardBase)(this)).u_UIItem_RefCardIcon_1;
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateTypeColor(ETypeColor stateEnum)
		{
			((UIStateBinder)(((Item_CoreCardBase)(this)).u_ComTypeColor)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateRefresh(ERefresh stateEnum)
		{
			((UIStateBinder)(((Item_CoreCardBase)(this)).u_ComRefresh)).ApplyState(((int)stateEnum));
		}
	}
}
