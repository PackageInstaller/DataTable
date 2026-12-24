namespace VGame.YIUI.ReflectionCardInherit
{
	public abstract class Item_InheritRatingBase : BaseComponent
	{
		public enum EDifferentGrades
		{
			Green,
			Blue,
			Purple,
			Yellow
		}

		public const string PkgName = "ReflectionCardInherit";

		public const string ResName = "Item_InheritRating";

		public const string ResLoadPath = "VGameUI/ReflectionCardInherit/Prefabs/DependentRes/Item_InheritRating.prefab";

		public UIStateBinder u_ComDifferentGrades { get; private set; }

		public TextMeshProUGUI u_ComTxt_PercentageTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_InheritRatingBase)(this)).u_ComDifferentGrades = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComDifferentGrades")));
			((Item_InheritRatingBase)(this)).u_ComTxt_PercentageTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_PercentageTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateDifferentGrades(EDifferentGrades stateEnum)
		{
			((UIStateBinder)(((Item_InheritRatingBase)(this)).u_ComDifferentGrades)).ApplyState(((int)stateEnum));
		}
	}
}
