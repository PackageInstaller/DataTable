namespace VGame.YIUI.BoardEditorPanel
{
	public abstract class FeatureListBase : BaseComponent
	{
		public const string PkgName = "BoardEditorPanel";

		public const string ResName = "FeatureList";

		public const string ResLoadPath = "VGameUI/BoardEditorPanel/Prefabs/FeatureList.prefab";

		public Animator u_ComFeatureListAnimator { get; private set; }

		public RectTransform u_ComTitleRectTransform { get; private set; }

		public UIButton u_ComBtn_BoardSwitchUIButton { get; private set; }

		public RectTransform u_ComTitle_1RectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		public UIButton u_ComBtn_HelpYIUIButton { get; private set; }

		public RectTransform u_ComTips_HlepDetailRectTransform { get; private set; }

		public RectTransform u_ComPanel_ListRectTransform { get; private set; }

		public RectTransform u_ComPnl_CardDetailsRectTransform { get; private set; }

		public RectTransform u_ComLoopScrollVerticalRectTransform { get; private set; }

		public ScrollRect u_ComLoopScrollVerticalScrollRect { get; private set; }

		public RectTransform u_ComFeatureRootRectTransform { get; private set; }

		public RectTransform u_ComSwitchToggleGruopRectTransform { get; private set; }

		public UIStateBinder u_ComTog_QualityUIStateBinder { get; private set; }

		public UIButton u_ComTog_QualityUIButton { get; private set; }

		public UIStateBinder u_ComTog_StateUIStateBinder { get; private set; }

		public UIButton u_ComTog_StateUIButton { get; private set; }

		public RectTransform u_ComSwitchCoreRootRectTransform { get; private set; }

		public RectTransform u_ComCoreBoxRootRectTransform { get; private set; }

		public RectTransform u_ComCoverRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((FeatureListBase)(this)).u_ComFeatureListAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComFeatureListAnimator")));
			((FeatureListBase)(this)).u_ComTitleRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTitleRectTransform")));
			((FeatureListBase)(this)).u_ComBtn_BoardSwitchUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_BoardSwitchUIButton")));
			((FeatureListBase)(this)).u_ComTitle_1RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTitle_1RectTransform")));
			((FeatureListBase)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
			((FeatureListBase)(this)).u_ComBtn_HelpYIUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_HelpYIUIButton")));
			((FeatureListBase)(this)).u_ComTips_HlepDetailRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTips_HlepDetailRectTransform")));
			((FeatureListBase)(this)).u_ComPanel_ListRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_ListRectTransform")));
			((FeatureListBase)(this)).u_ComPnl_CardDetailsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_CardDetailsRectTransform")));
			((FeatureListBase)(this)).u_ComLoopScrollVerticalRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLoopScrollVerticalRectTransform")));
			((FeatureListBase)(this)).u_ComLoopScrollVerticalScrollRect = (ScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ScrollRect>((string)("u_ComLoopScrollVerticalScrollRect")));
			((FeatureListBase)(this)).u_ComFeatureRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComFeatureRootRectTransform")));
			((FeatureListBase)(this)).u_ComSwitchToggleGruopRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSwitchToggleGruopRectTransform")));
			((FeatureListBase)(this)).u_ComTog_QualityUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTog_QualityUIStateBinder")));
			((FeatureListBase)(this)).u_ComTog_QualityUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComTog_QualityUIButton")));
			((FeatureListBase)(this)).u_ComTog_StateUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTog_StateUIStateBinder")));
			((FeatureListBase)(this)).u_ComTog_StateUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComTog_StateUIButton")));
			((FeatureListBase)(this)).u_ComSwitchCoreRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSwitchCoreRootRectTransform")));
			((FeatureListBase)(this)).u_ComCoreBoxRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCoreBoxRootRectTransform")));
			((FeatureListBase)(this)).u_ComCoverRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCoverRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
