namespace VGame.YIUI.BoardEditorPanel
{
	public abstract class ChessSlotItemBase : BaseComponent
	{
		public const string PkgName = "BoardEditorPanel";

		public const string ResName = "ChessSlotItem";

		public const string ResLoadPath = "VGameUI/BoardEditorPanel/Prefabs/ChessSlotItem.prefab";

		public ChessSlot u_ComChessSlotItemChessSlot { get; private set; }

		public Animator u_ComChessSlotItemAnimator { get; private set; }

		public RectTransform u_ComFeatureRootRectTransform { get; private set; }

		public Image u_ComIconImage { get; private set; }

		public Image u_ComImg_ItemRankImage { get; private set; }

		public TextMeshProUGUI u_ComNameTextTextMeshProUGUI { get; private set; }

		public RectTransform u_ComTapAlreadyRectTransform { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public RectTransform u_ComCharacterRootRectTransform { get; private set; }

		public UIStateBinder u_ComCharacterColorUIStateBinder { get; private set; }

		public Image u_ComImg_CharaterImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComViewBtnRectTransform { get; private set; }

		public RectTransform u_ComViewSkillsRectTransform { get; private set; }

		public TextMeshProUGUI u_ComViewBtnTxtTextMeshProUGUI { get; private set; }

		public RectTransform u_ComSelectedImgRectTransform { get; private set; }

		public Item_RefCardIcon_1 u_UIItem_RefCardIcon { get; private set; }

		protected sealed override void UIBind()
		{
			((ChessSlotItemBase)(this)).u_ComChessSlotItemChessSlot = (ChessSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ChessSlot>((string)("u_ComChessSlotItemChessSlot")));
			((ChessSlotItemBase)(this)).u_ComChessSlotItemAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComChessSlotItemAnimator")));
			((ChessSlotItemBase)(this)).u_ComFeatureRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComFeatureRootRectTransform")));
			((ChessSlotItemBase)(this)).u_ComIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIconImage")));
			((ChessSlotItemBase)(this)).u_ComImg_ItemRankImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_ItemRankImage")));
			((ChessSlotItemBase)(this)).u_ComNameTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComNameTextTextMeshProUGUI")));
			((ChessSlotItemBase)(this)).u_ComTapAlreadyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTapAlreadyRectTransform")));
			((ChessSlotItemBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((ChessSlotItemBase)(this)).u_ComUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((ChessSlotItemBase)(this)).u_ComCharacterRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCharacterRootRectTransform")));
			((ChessSlotItemBase)(this)).u_ComCharacterColorUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCharacterColorUIStateBinder")));
			((ChessSlotItemBase)(this)).u_ComImg_CharaterImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_CharaterImage")));
			((ChessSlotItemBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((ChessSlotItemBase)(this)).u_ComViewBtnRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComViewBtnRectTransform")));
			((ChessSlotItemBase)(this)).u_ComViewSkillsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComViewSkillsRectTransform")));
			((ChessSlotItemBase)(this)).u_ComViewBtnTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComViewBtnTxtTextMeshProUGUI")));
			((ChessSlotItemBase)(this)).u_ComSelectedImgRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSelectedImgRectTransform")));
			((ChessSlotItemBase)(this)).u_UIItem_RefCardIcon = (Item_RefCardIcon_1)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_RefCardIcon_1>((string)("Item_RefCardIcon")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
