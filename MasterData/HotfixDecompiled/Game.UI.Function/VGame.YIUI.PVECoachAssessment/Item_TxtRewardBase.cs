namespace VGame.YIUI.PVECoachAssessment
{
	public abstract class Item_TxtRewardBase : BaseComponent
	{
		public enum EColor
		{
			State0_Low_Level,
			State1_Intermediate,
			State2_Advanced
		}

		public const string PkgName = "PVECoachAssessment";

		public const string ResName = "Item_TxtReward";

		public const string ResLoadPath = "VGameUI/PVECoachAssessment/Prefabs/DependentRes/Item_TxtReward.prefab";

		public TextMeshProUGUI u_ComTxtTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComItem_TxtRewardUIStateBinder { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_TxtRewardBase)(this)).u_ComTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtTextMeshProUGUI")));
			((Item_TxtRewardBase)(this)).u_ComItem_TxtRewardUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_TxtRewardUIStateBinder")));
		}

		protected sealed override void UnUIBind()
		{
		}

		protected virtual void ApplyStateColor(EColor stateEnum)
		{
			((UIStateBinder)(((Item_TxtRewardBase)(this)).u_ComItem_TxtRewardUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
