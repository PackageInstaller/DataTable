namespace VGame.YIUI.CultivationSchedule
{
	public abstract class CultivationScheduleTipBase : BaseComponent
	{
		public const string PkgName = "CultivationSchedule";

		public const string ResName = "CultivationScheduleTip";

		public const string ResLoadPath = "VGameUI/CultivationSchedule/Prefabs/Items/CultivationScheduleTip.prefab";

		public RectTransform u_ComText_NoScheduleRectTransform { get; private set; }

		public Animator u_ComCultivationScheduleTipAnimator { get; private set; }

		public YIUIPrefabSlot u_ComSchedule_LiveYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSchedule_TrainingYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSchedule_RestYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSchedule_DateYIUIPrefabSlot { get; private set; }

		public CultivationScheduleItem UuiScheduleItemItemLive { get; private set; }

		public CultivationScheduleItem UuiScheduleItemItemTraining { get; private set; }

		public CultivationScheduleItem UuiScheduleItemItemRest { get; private set; }

		public CultivationScheduleItem UuiScheduleItemItemDate { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationScheduleTipBase)(this)).u_ComText_NoScheduleRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComText_NoScheduleRectTransform")));
			((CultivationScheduleTipBase)(this)).u_ComCultivationScheduleTipAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComCultivationScheduleTipAnimator")));
			((CultivationScheduleTipBase)(this)).u_ComSchedule_LiveYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSchedule_LiveYIUIPrefabSlot")));
			((CultivationScheduleTipBase)(this)).u_ComSchedule_TrainingYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSchedule_TrainingYIUIPrefabSlot")));
			((CultivationScheduleTipBase)(this)).u_ComSchedule_RestYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSchedule_RestYIUIPrefabSlot")));
			((CultivationScheduleTipBase)(this)).u_ComSchedule_DateYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSchedule_DateYIUIPrefabSlot")));
			((CultivationScheduleTipBase)(this)).UuiScheduleItemItemLive = (CultivationScheduleItem)(YIUIFactory.InstantiateResetToFullScreen<CultivationScheduleItem>((RectTransform)(((CultivationScheduleTipBase)(this)).u_ComSchedule_LiveYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("UuiScheduleItemItemLive"), (UIBase)(((CultivationScheduleTipBase)(this)).UuiScheduleItemItemLive));
			((CultivationScheduleTipBase)(this)).u_ComSchedule_LiveYIUIPrefabSlot.rumTimeChildUIBase = ((CultivationScheduleTipBase)(this)).UuiScheduleItemItemLive;
			((CultivationScheduleTipBase)(this)).UuiScheduleItemItemTraining = (CultivationScheduleItem)(YIUIFactory.InstantiateResetToFullScreen<CultivationScheduleItem>((RectTransform)(((CultivationScheduleTipBase)(this)).u_ComSchedule_TrainingYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("UuiScheduleItemItemTraining"), (UIBase)(((CultivationScheduleTipBase)(this)).UuiScheduleItemItemTraining));
			((CultivationScheduleTipBase)(this)).u_ComSchedule_TrainingYIUIPrefabSlot.rumTimeChildUIBase = ((CultivationScheduleTipBase)(this)).UuiScheduleItemItemTraining;
			((CultivationScheduleTipBase)(this)).UuiScheduleItemItemRest = (CultivationScheduleItem)(YIUIFactory.InstantiateResetToFullScreen<CultivationScheduleItem>((RectTransform)(((CultivationScheduleTipBase)(this)).u_ComSchedule_RestYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("UuiScheduleItemItemRest"), (UIBase)(((CultivationScheduleTipBase)(this)).UuiScheduleItemItemRest));
			((CultivationScheduleTipBase)(this)).u_ComSchedule_RestYIUIPrefabSlot.rumTimeChildUIBase = ((CultivationScheduleTipBase)(this)).UuiScheduleItemItemRest;
			((CultivationScheduleTipBase)(this)).UuiScheduleItemItemDate = (CultivationScheduleItem)(YIUIFactory.InstantiateResetToFullScreen<CultivationScheduleItem>((RectTransform)(((CultivationScheduleTipBase)(this)).u_ComSchedule_DateYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("UuiScheduleItemItemDate"), (UIBase)(((CultivationScheduleTipBase)(this)).UuiScheduleItemItemDate));
			((CultivationScheduleTipBase)(this)).u_ComSchedule_DateYIUIPrefabSlot.rumTimeChildUIBase = ((CultivationScheduleTipBase)(this)).UuiScheduleItemItemDate;
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
