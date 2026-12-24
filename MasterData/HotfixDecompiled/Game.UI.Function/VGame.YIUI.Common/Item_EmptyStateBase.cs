namespace VGame.YIUI.Common
{
	public abstract class Item_EmptyStateBase : BaseComponent
	{
		public enum ETwoColorStyle
		{
			black,
			white
		}

		public enum EState
		{
			show,
			hide
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_EmptyState";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_EmptyState.prefab";

		public UIStateBinder u_ComTwoColorStyle { get; private set; }

		public UIStateBinder u_ComState { get; private set; }

		public TextMeshProUGUI u_ComTxt_1TextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_EmptyStateBase)(this)).u_ComTwoColorStyle = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTwoColorStyle")));
			((Item_EmptyStateBase)(this)).u_ComState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComState")));
			((Item_EmptyStateBase)(this)).u_ComTxt_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_1TextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateTwoColorStyle(ETwoColorStyle stateEnum)
		{
			((UIStateBinder)(((Item_EmptyStateBase)(this)).u_ComTwoColorStyle)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateState(EState stateEnum)
		{
			((UIStateBinder)(((Item_EmptyStateBase)(this)).u_ComState)).ApplyState(((int)stateEnum));
		}
	}
}
