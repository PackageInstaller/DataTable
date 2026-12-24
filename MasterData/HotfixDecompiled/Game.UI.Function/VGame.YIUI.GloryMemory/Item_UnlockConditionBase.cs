namespace VGame.YIUI.GloryMemory
{
	public abstract class Item_UnlockConditionBase : BaseComponent
	{
		public enum EIsCompleted
		{
			Yes,
			No
		}

		public const string PkgName = "GloryMemory";

		public const string ResName = "Item_UnlockCondition";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_UnlockCondition.prefab";

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComIsCompleted { get; private set; }

		public TextMeshProUGUI u_ComTxt_ConditionTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_UnlockConditionBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_UnlockConditionBase)(this)).u_ComIsCompleted = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsCompleted")));
			((Item_UnlockConditionBase)(this)).u_ComTxt_ConditionTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ConditionTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateIsCompleted(EIsCompleted stateEnum)
		{
			((UIStateBinder)(((Item_UnlockConditionBase)(this)).u_ComIsCompleted)).ApplyState(((int)stateEnum));
		}
	}
}
