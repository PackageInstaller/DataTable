namespace VGame.YIUI.BoardEditorPanel
{
	public abstract class ChessBackUpBase : BaseComponent
	{
		public const string PkgName = "BoardEditorPanel";

		public const string ResName = "ChessBackUp";

		public const string ResLoadPath = "VGameUI/BoardEditorPanel/Prefabs/ChessBackUp.prefab";

		public Animator u_ComChessBackUpAnimator { get; private set; }

		public VGameToggleGroup u_ComSwitchToggleGruopVGameToggleGroup { get; private set; }

		public RectTransform u_ComFliterGroupRootRectTransform { get; private set; }

		public VGameToggleGroup u_ComRefCardIconToggleGruopVGameToggleGroup { get; private set; }

		public VGameToggle u_ComTog_RefCardIcon_AllVGameToggle { get; private set; }

		public UIButton u_ComBtn_HelpYIUIButton { get; private set; }

		public RectTransform u_ComEmptyBackUpRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_EmptyTextMeshProUGUI { get; private set; }

		public ScrollRect u_ComList_SlotRootScrollRect { get; private set; }

		public RectTransform u_ComChessRootRectTransform { get; private set; }

		public GridLayoutGroup u_ComChessRootGridLayoutGroup { get; private set; }

		public RectTransform u_ComTips_HlepDetailRectTransform { get; private set; }

		public RectTransform u_ComPanel_ListRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_FeatureTabTitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_CharacterTabTitleTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((ChessBackUpBase)(this)).u_ComChessBackUpAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComChessBackUpAnimator")));
			((ChessBackUpBase)(this)).u_ComSwitchToggleGruopVGameToggleGroup = (VGameToggleGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameToggleGroup>((string)("u_ComSwitchToggleGruopVGameToggleGroup")));
			((ChessBackUpBase)(this)).u_ComFliterGroupRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComFliterGroupRootRectTransform")));
			((ChessBackUpBase)(this)).u_ComRefCardIconToggleGruopVGameToggleGroup = (VGameToggleGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameToggleGroup>((string)("u_ComRefCardIconToggleGruopVGameToggleGroup")));
			((ChessBackUpBase)(this)).u_ComTog_RefCardIcon_AllVGameToggle = (VGameToggle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameToggle>((string)("u_ComTog_RefCardIcon_AllVGameToggle")));
			((ChessBackUpBase)(this)).u_ComBtn_HelpYIUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_HelpYIUIButton")));
			((ChessBackUpBase)(this)).u_ComEmptyBackUpRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEmptyBackUpRectTransform")));
			((ChessBackUpBase)(this)).u_ComTxt_EmptyTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_EmptyTextMeshProUGUI")));
			((ChessBackUpBase)(this)).u_ComList_SlotRootScrollRect = (ScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ScrollRect>((string)("u_ComList_SlotRootScrollRect")));
			((ChessBackUpBase)(this)).u_ComChessRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComChessRootRectTransform")));
			((ChessBackUpBase)(this)).u_ComChessRootGridLayoutGroup = (GridLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<GridLayoutGroup>((string)("u_ComChessRootGridLayoutGroup")));
			((ChessBackUpBase)(this)).u_ComTips_HlepDetailRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTips_HlepDetailRectTransform")));
			((ChessBackUpBase)(this)).u_ComPanel_ListRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_ListRectTransform")));
			((ChessBackUpBase)(this)).u_ComTxt_FeatureTabTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_FeatureTabTitleTextMeshProUGUI")));
			((ChessBackUpBase)(this)).u_ComTxt_CharacterTabTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CharacterTabTitleTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
