namespace VGame.YIUI.CultivationMain
{
	public abstract class CultivationMainPanelBase : BasePanel
	{
		public const string PkgName = "CultivationMain";

		public const string ResName = "CultivationMainPanel";

		public const string ResLoadPath = "VGameUI/CultivationMain/Prefabs/CultivationMainPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(100);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(1);

		public UIAnimationAdapter u_ComCultivationMainPanelUIAnimationAdapter { get; private set; }

		public RectTransform u_ComUI_CultivationMainRectTransform { get; private set; }

		public RectTransform u_ComAllViewParentRectTransform { get; private set; }

		public CultivationCharacterScheduleStatus u_UICultivationCharacterScheduleStatus { get; private set; }

		public CultivationCharacterScheduleStatus u_UICultivationCharacterScheduleStatus_1 { get; private set; }

		public CultivationCharacterScheduleStatus u_UICultivationCharacterScheduleStatus_2 { get; private set; }

		public CultivationCharacterScheduleStatus u_UICultivationCharacterScheduleStatus_3 { get; private set; }

		public CultivationHeaderComp u_UICultivationHeaderComp { get; private set; }

		public List<CultivationCharacterScheduleStatus> CultivationCharacterScheduleStatusList { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationMainPanelBase)(this)).u_ComCultivationMainPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCultivationMainPanelUIAnimationAdapter")));
			((CultivationMainPanelBase)(this)).u_ComUI_CultivationMainRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComUI_CultivationMainRectTransform")));
			((CultivationMainPanelBase)(this)).u_ComAllViewParentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComAllViewParentRectTransform")));
			((CultivationMainPanelBase)(this)).u_UICultivationCharacterScheduleStatus = (CultivationCharacterScheduleStatus)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationCharacterScheduleStatus>((string)("CultivationCharacterScheduleStatus")));
			((CultivationMainPanelBase)(this)).u_UICultivationCharacterScheduleStatus_1 = (CultivationCharacterScheduleStatus)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationCharacterScheduleStatus>((string)("CultivationCharacterScheduleStatus_1")));
			((CultivationMainPanelBase)(this)).u_UICultivationCharacterScheduleStatus_2 = (CultivationCharacterScheduleStatus)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationCharacterScheduleStatus>((string)("CultivationCharacterScheduleStatus_2")));
			((CultivationMainPanelBase)(this)).u_UICultivationCharacterScheduleStatus_3 = (CultivationCharacterScheduleStatus)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationCharacterScheduleStatus>((string)("CultivationCharacterScheduleStatus_3")));
			((CultivationMainPanelBase)(this)).u_UICultivationHeaderComp = (CultivationHeaderComp)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationHeaderComp>((string)("CultivationHeaderComp")));
			((CultivationMainPanelBase)(this)).CultivationCharacterScheduleStatusList = (List<CultivationCharacterScheduleStatus>)(new List<CultivationCharacterScheduleStatus>(4)
			{
				((CultivationMainPanelBase)(this)).u_UICultivationCharacterScheduleStatus,
				((CultivationMainPanelBase)(this)).u_UICultivationCharacterScheduleStatus_1,
				((CultivationMainPanelBase)(this)).u_UICultivationCharacterScheduleStatus_2,
				((CultivationMainPanelBase)(this)).u_UICultivationCharacterScheduleStatus_3
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
