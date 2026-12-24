namespace VGame.YIUI.CultivationSchedule
{
	public abstract class CultivationScheduleRewardBase : BaseComponent
	{
		public enum Ecolor
		{
			State0_green,
			State1_blue,
			State2_purple,
			State3_yellow
		}

		public enum Estates
		{
			State0_has,
			State1_no
		}

		public const string PkgName = "CultivationSchedule";

		public const string ResName = "CultivationScheduleReward";

		public const string ResLoadPath = "VGameUI/CultivationSchedule/Prefabs/Items/CultivationScheduleReward.prefab";

		public TextMeshProUGUI u_ComText_RewardTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComColor { get; private set; }

		public UIStateBinder u_ComStates { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationScheduleRewardBase)(this)).u_ComText_RewardTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_RewardTextMeshProUGUI")));
			((CultivationScheduleRewardBase)(this)).u_ComColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComColor")));
			((CultivationScheduleRewardBase)(this)).u_ComStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComStates")));
		}

		protected sealed override void UnUIBind()
		{
		}

		protected virtual void ApplyStatecolor(Ecolor stateEnum)
		{
			((UIStateBinder)(((CultivationScheduleRewardBase)(this)).u_ComColor)).ApplyState(((int)stateEnum));
		}

		protected virtual void ApplyStatestates(Estates stateEnum)
		{
			((UIStateBinder)(((CultivationScheduleRewardBase)(this)).u_ComStates)).ApplyState(((int)stateEnum));
		}
	}
}
