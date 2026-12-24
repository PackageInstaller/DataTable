namespace VGame.YIUI.ClaimReward
{
	public abstract class ClaimRewardPanelBase : BasePanel
	{
		public const string PkgName = "ClaimReward";

		public const string ResName = "ClaimRewardPanel";

		public const string ResLoadPath = "VGameUI/ClaimReward/Prefabs/ClaimRewardPanel.prefab";

		public static string Item_Claim = "VGameUI/ClaimReward/Prefabs/DependentRes/Item_Claim.prefab";

		public static string Item_ClaimReward = "VGameUI/ClaimReward/Prefabs/DependentRes/Item_ClaimReward.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public RectTransform u_ComBgRectTransform { get; private set; }

		public RectTransform u_ComBgCustomRectTransform { get; private set; }

		public RectTransform u_ComPnl_LeftTapRectTransform { get; private set; }

		public VGameToggleGroup u_ComVGameToggleGruopVGameToggleGroup { get; private set; }

		public TextMeshProUGUI u_ComTxt_MainTitleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComNode_TimeRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TimeTextMeshProUGUI { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_Claim);
			lstRes.Add(Item_ClaimReward);
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((ClaimRewardPanelBase)(this)).u_ComBgRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBgRectTransform")));
			((ClaimRewardPanelBase)(this)).u_ComBgCustomRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBgCustomRectTransform")));
			((ClaimRewardPanelBase)(this)).u_ComPnl_LeftTapRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPnl_LeftTapRectTransform")));
			((ClaimRewardPanelBase)(this)).u_ComVGameToggleGruopVGameToggleGroup = (VGameToggleGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameToggleGroup>((string)("u_ComVGameToggleGruopVGameToggleGroup")));
			((ClaimRewardPanelBase)(this)).u_ComTxt_MainTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_MainTitleTextMeshProUGUI")));
			((ClaimRewardPanelBase)(this)).u_ComNode_TimeRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_TimeRectTransform")));
			((ClaimRewardPanelBase)(this)).u_ComTxt_TimeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TimeTextMeshProUGUI")));
			((ClaimRewardPanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
			((ClaimRewardPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
