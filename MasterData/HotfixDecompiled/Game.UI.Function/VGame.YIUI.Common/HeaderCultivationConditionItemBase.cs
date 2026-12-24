namespace VGame.YIUI.Common
{
	public abstract class HeaderCultivationConditionItemBase : BaseComponent
	{
		public enum EConditionStates
		{
			Normal,
			Achieved,
			Influence
		}

		public const string PkgName = "Common";

		public const string ResName = "HeaderCultivationConditionItem";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/HeaderCultivationConditionItem.prefab";

		public Animator u_ComHeaderCultivationConditionItemAnimator { get; private set; }

		public UIStateBinder u_ComConditionStates { get; private set; }

		public TextMeshProUGUI u_ComText_ConditionTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((HeaderCultivationConditionItemBase)(this)).u_ComHeaderCultivationConditionItemAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComHeaderCultivationConditionItemAnimator")));
			((HeaderCultivationConditionItemBase)(this)).u_ComConditionStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComConditionStates")));
			((HeaderCultivationConditionItemBase)(this)).u_ComText_ConditionTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_ConditionTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateConditionStates(EConditionStates stateEnum)
		{
			((UIStateBinder)(((HeaderCultivationConditionItemBase)(this)).u_ComConditionStates)).ApplyState(((int)stateEnum));
		}
	}
}
