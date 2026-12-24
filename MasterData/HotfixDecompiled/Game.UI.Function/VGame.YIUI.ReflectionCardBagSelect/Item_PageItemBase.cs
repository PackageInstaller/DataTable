namespace VGame.YIUI.ReflectionCardBagSelect
{
	public abstract class Item_PageItemBase : BaseComponent
	{
		public enum EState
		{
			Default,
			Select
		}

		public const string PkgName = "ReflectionCardBagSelect";

		public const string ResName = "Item_PageItem";

		public const string ResLoadPath = "VGameUI/ReflectionCardBagSelect/Prefabs/DependentRes/Item_PageItem.prefab";

		public UIStateBinder u_ComState { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_PageItemBase)(this)).u_ComState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComState")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateState(EState stateEnum)
		{
			((UIStateBinder)(((Item_PageItemBase)(this)).u_ComState)).ApplyState(((int)stateEnum));
		}
	}
}
