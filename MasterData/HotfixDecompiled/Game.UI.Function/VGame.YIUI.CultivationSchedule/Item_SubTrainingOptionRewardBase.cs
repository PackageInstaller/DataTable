namespace VGame.YIUI.CultivationSchedule
{
	public abstract class Item_SubTrainingOptionRewardBase : BaseComponent
	{
		public enum EStyle
		{
			Willpower,
			Logic,
			Perception
		}

		public enum Ecolor
		{
			green,
			blue,
			purple,
			yellow
		}

		public enum EAccentColor
		{
			Yes,
			No
		}

		public const string PkgName = "CultivationSchedule";

		public const string ResName = "Item_SubTrainingOptionReward";

		public const string ResLoadPath = "VGameUI/CultivationSchedule/Prefabs/New/Item_SubTrainingOptionReward.prefab";

		public UIStateBinder u_ComRewardTypeBinder { get; private set; }

		public UIStateBinder u_ComColor { get; private set; }

		public UIStateBinder u_ComAccentColor { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SubTrainingOptionRewardBase)(this)).u_ComRewardTypeBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComRewardTypeBinder")));
			((Item_SubTrainingOptionRewardBase)(this)).u_ComColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComColor")));
			((Item_SubTrainingOptionRewardBase)(this)).u_ComAccentColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComAccentColor")));
			((Item_SubTrainingOptionRewardBase)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateStyle(EStyle stateEnum)
		{
			((UIStateBinder)(((Item_SubTrainingOptionRewardBase)(this)).u_ComRewardTypeBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStatecolor(Ecolor stateEnum)
		{
			((UIStateBinder)(((Item_SubTrainingOptionRewardBase)(this)).u_ComColor)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateAccentColor(EAccentColor stateEnum)
		{
			((UIStateBinder)(((Item_SubTrainingOptionRewardBase)(this)).u_ComAccentColor)).ApplyState(((int)stateEnum));
		}
	}
}
