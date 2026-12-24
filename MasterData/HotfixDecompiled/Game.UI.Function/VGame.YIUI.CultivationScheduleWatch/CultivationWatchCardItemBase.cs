namespace VGame.YIUI.CultivationScheduleWatch
{
	public abstract class CultivationWatchCardItemBase : BaseComponent
	{
		public const string PkgName = "CultivationScheduleWatch";

		public const string ResName = "CultivationWatchCardItem";

		public const string ResLoadPath = "VGameUI/CultivationScheduleWatch/Prefabs/Item/CultivationWatchCardItem.prefab";

		public TextMeshProUGUI u_ComCardName_TMPTextMeshProUGUI { get; private set; }

		public Animator u_ComCultivationWatchCardItemAnimator { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationWatchCardItemBase)(this)).u_ComCardName_TMPTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComCardName_TMPTextMeshProUGUI")));
			((CultivationWatchCardItemBase)(this)).u_ComCultivationWatchCardItemAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComCultivationWatchCardItemAnimator")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
