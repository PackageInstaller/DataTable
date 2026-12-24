namespace VGame.YIUI.SideHud
{
	public abstract class RT_Team1VPBase : BaseComponent
	{
		public const string PkgName = "SideHud";

		public const string ResName = "RT_Team1VP";

		public const string ResLoadPath = "VGameUI/SideHud/Prefabs/RT_Team1VP.prefab";

		public UIButton u_ComW_T1Button { get; private set; }

		public RectTransform u_ComRT_T1RootRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_CardNameTextMeshProUGUI { get; private set; }

		public Image u_ComPic_IconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_CardExplainTextMeshProUGUI { get; private set; }

		public RectTransform u_ComPnl_CardExpandRectTransform { get; private set; }

		public RectTransform u_ComPnl_CardCollapseRectTransform { get; private set; }

		public RectTransform u_ComW_T1_EmptyRectTransform { get; private set; }

		public Animator u_ComW_T1Animator { get; private set; }

		public TextMeshProUGUI u_ComTxt_Num_1TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Num_2TextMeshProUGUI { get; private set; }

		public Progress u_ComProgressProgress { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public DynamicGridGenerator u_ComProgressDynamicGridGenerator { get; private set; }

		public Progress u_ComTimesProgressProgress { get; private set; }

		public UIStateBinder u_ComTeam1CardState { get; private set; }

		protected sealed override void UIBind()
		{
			((RT_Team1VPBase)(this)).u_ComW_T1Button = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComW_T1Button")));
			((RT_Team1VPBase)(this)).u_ComRT_T1RootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_T1RootRectTransform")));
			((RT_Team1VPBase)(this)).u_ComTxt_CardNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CardNameTextMeshProUGUI")));
			((RT_Team1VPBase)(this)).u_ComPic_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_IconImage")));
			((RT_Team1VPBase)(this)).u_ComTxt_CardExplainTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CardExplainTextMeshProUGUI")));
			((RT_Team1VPBase)(this)).u_ComPnl_CardExpandRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_CardExpandRectTransform")));
			((RT_Team1VPBase)(this)).u_ComPnl_CardCollapseRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_CardCollapseRectTransform")));
			((RT_Team1VPBase)(this)).u_ComW_T1_EmptyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComW_T1_EmptyRectTransform")));
			((RT_Team1VPBase)(this)).u_ComW_T1Animator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComW_T1Animator")));
			((RT_Team1VPBase)(this)).u_ComTxt_Num_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Num_1TextMeshProUGUI")));
			((RT_Team1VPBase)(this)).u_ComTxt_Num_2TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Num_2TextMeshProUGUI")));
			((RT_Team1VPBase)(this)).u_ComProgressProgress = (Progress)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Progress>((string)("u_ComProgressProgress")));
			((RT_Team1VPBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((RT_Team1VPBase)(this)).u_ComProgressDynamicGridGenerator = (DynamicGridGenerator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<DynamicGridGenerator>((string)("u_ComProgressDynamicGridGenerator")));
			((RT_Team1VPBase)(this)).u_ComTimesProgressProgress = (Progress)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Progress>((string)("u_ComTimesProgressProgress")));
			((RT_Team1VPBase)(this)).u_ComTeam1CardState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTeam1CardState")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
