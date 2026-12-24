namespace VGame.YIUI.CultivationScheduleWatch
{
	public abstract class CultivationScheduleWatchPanelBase : BasePanel
	{
		public const string PkgName = "CultivationScheduleWatch";

		public const string ResName = "CultivationScheduleWatchPanel";

		public const string ResLoadPath = "VGameUI/CultivationScheduleWatch/Prefabs/CultivationScheduleWatchPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)32;

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public VerticalLayoutGroup u_ComContentVerticalLayoutGroup { get; private set; }

		public RectTransform u_ComContentRectTransform { get; private set; }

		public RectTransform u_ComItemListRectTransform { get; private set; }

		public Animator u_ComCultivationScheduleWatchPanelAnimator { get; private set; }

		public RectTransform u_ComCacheRectTransform { get; private set; }

		public CultivationWatchTitleItem u_UICultivationWatchTitleItem { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationScheduleWatchPanelBase)(this)).u_ComContentVerticalLayoutGroup = (VerticalLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VerticalLayoutGroup>((string)("u_ComContentVerticalLayoutGroup")));
			((CultivationScheduleWatchPanelBase)(this)).u_ComContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContentRectTransform")));
			((CultivationScheduleWatchPanelBase)(this)).u_ComItemListRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItemListRectTransform")));
			((CultivationScheduleWatchPanelBase)(this)).u_ComCultivationScheduleWatchPanelAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComCultivationScheduleWatchPanelAnimator")));
			((CultivationScheduleWatchPanelBase)(this)).u_ComCacheRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCacheRectTransform")));
			((CultivationScheduleWatchPanelBase)(this)).u_UICultivationWatchTitleItem = (CultivationWatchTitleItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationWatchTitleItem>((string)("CultivationWatchTitleItem")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
