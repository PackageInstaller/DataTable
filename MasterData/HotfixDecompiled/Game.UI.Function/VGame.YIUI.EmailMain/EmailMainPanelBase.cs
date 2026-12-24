namespace VGame.YIUI.EmailMain
{
	public abstract class EmailMainPanelBase : BasePanel
	{
		public const string PkgName = "EmailMain";

		public const string ResName = "EmailMainPanel";

		public const string ResLoadPath = "VGameUI/EmailMain/Prefabs/EmailMainPanel.prefab";

		public static string IconCollect = "VGameUI/EmailMain/Prefabs/DependentRes/IconCollect.prefab";

		public static string IconCollect_1 = "VGameUI/EmailMain/Prefabs/DependentRes/IconCollect_1.prefab";

		public static string Item_Collect = "VGameUI/EmailMain/Prefabs/DependentRes/Item_Collect.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public Animator u_ComEmailMainPanelAnimator { get; private set; }

		public UIAnimationAdapter u_ComEmailMainPanelUIAnimationAdapter { get; private set; }

		public UIButton u_ComBtn_FavoritesUIButton { get; private set; }

		public RectTransform u_ComPanel_EmailContentRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TimeTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_SenderTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TimeTextMeshProUGUI_1 { get; private set; }

		public TextMeshProUGUI u_ComTxt_EmailTextMeshProUGUI { get; private set; }

		public RectTransform u_ComItemGroupRectTransform { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect u_ComLoopScrollHorizontalLoopHorizontalScrollRect { get; private set; }

		public RectTransform u_ComBtnGroupRectTransform_1 { get; private set; }

		public UIButton u_ComBtn_DanTiaoDeleteUIButton { get; private set; }

		public UIButton u_ComBtn_CollectUIButton { get; private set; }

		public RectTransform u_ComGreenRectTransform { get; private set; }

		public RectTransform u_ComRedRectTransform { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		public RectTransform u_ComNode_LeftEmptyRectTransform { get; private set; }

		public RectTransform u_ComEmailNumRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxtNumTextMeshProUGUI { get; private set; }

		public RectTransform u_ComBtnGroupRectTransform { get; private set; }

		public UIButton u_ComBtn_DeleteUIButton { get; private set; }

		public UIButton u_ComBtn_ClaimUIButton { get; private set; }

		public RectTransform u_ComItemEmptyRectTransform { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public IconCollect u_UIIconCollect { get; private set; }

		public IconCollect_1 u_UIIconCollect_1 { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(IconCollect);
			lstRes.Add(IconCollect_1);
			lstRes.Add(Item_Collect);
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((EmailMainPanelBase)(this)).u_ComEmailMainPanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComEmailMainPanelAnimator")));
			((EmailMainPanelBase)(this)).u_ComEmailMainPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComEmailMainPanelUIAnimationAdapter")));
			((EmailMainPanelBase)(this)).u_ComBtn_FavoritesUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_FavoritesUIButton")));
			((EmailMainPanelBase)(this)).u_ComPanel_EmailContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_EmailContentRectTransform")));
			((EmailMainPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((EmailMainPanelBase)(this)).u_ComTxt_TimeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TimeTextMeshProUGUI")));
			((EmailMainPanelBase)(this)).u_ComTxt_SenderTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SenderTextMeshProUGUI")));
			((EmailMainPanelBase)(this)).u_ComTxt_TimeTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TimeTextMeshProUGUI_1")));
			((EmailMainPanelBase)(this)).u_ComTxt_EmailTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_EmailTextMeshProUGUI")));
			((EmailMainPanelBase)(this)).u_ComItemGroupRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItemGroupRectTransform")));
			((EmailMainPanelBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect>((string)("u_ComLoopScrollHorizontalLoopHorizontalScrollRect")));
			((EmailMainPanelBase)(this)).u_ComBtnGroupRectTransform_1 = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtnGroupRectTransform_1")));
			((EmailMainPanelBase)(this)).u_ComBtn_DanTiaoDeleteUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_DanTiaoDeleteUIButton")));
			((EmailMainPanelBase)(this)).u_ComBtn_CollectUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CollectUIButton")));
			((EmailMainPanelBase)(this)).u_ComGreenRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComGreenRectTransform")));
			((EmailMainPanelBase)(this)).u_ComRedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRedRectTransform")));
			((EmailMainPanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
			((EmailMainPanelBase)(this)).u_ComNode_LeftEmptyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_LeftEmptyRectTransform")));
			((EmailMainPanelBase)(this)).u_ComEmailNumRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEmailNumRectTransform")));
			((EmailMainPanelBase)(this)).u_ComTxtNumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtNumTextMeshProUGUI")));
			((EmailMainPanelBase)(this)).u_ComBtnGroupRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtnGroupRectTransform")));
			((EmailMainPanelBase)(this)).u_ComBtn_DeleteUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_DeleteUIButton")));
			((EmailMainPanelBase)(this)).u_ComBtn_ClaimUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_ClaimUIButton")));
			((EmailMainPanelBase)(this)).u_ComItemEmptyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItemEmptyRectTransform")));
			((EmailMainPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
			((EmailMainPanelBase)(this)).u_UIIconCollect = (IconCollect)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<IconCollect>((string)("IconCollect")));
			((EmailMainPanelBase)(this)).u_UIIconCollect_1 = (IconCollect_1)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<IconCollect_1>((string)("IconCollect_1")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
