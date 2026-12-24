namespace VGame.YIUI.Common
{
	public abstract class Item_TeamState_TipsBase : BaseComponent
	{
		public enum ETipsColor
		{
			Blue,
			Red
		}

		public enum ETipsContent
		{
			Ready,
			NoTeam,
			Waiting,
			Matching,
			NoInfo
		}

		public enum EMask
		{
			Is,
			No
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_TeamState_Tips";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Battle/Item_TeamState_Tips.prefab";

		public UIStateBinder u_ComTipsColor { get; private set; }

		public UIStateBinder u_ComTipsContent { get; private set; }

		public UIAnimationAdapter u_ComItem_TeamState_TipsUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComItem_TeamState_TipsUIStateBinder { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_TeamState_TipsBase)(this)).u_ComTipsColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTipsColor")));
			((Item_TeamState_TipsBase)(this)).u_ComTipsContent = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTipsContent")));
			((Item_TeamState_TipsBase)(this)).u_ComItem_TeamState_TipsUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_TeamState_TipsUIAnimationAdapter")));
			((Item_TeamState_TipsBase)(this)).u_ComItem_TeamState_TipsUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_TeamState_TipsUIStateBinder")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateTipsColor(ETipsColor stateEnum)
		{
			((UIStateBinder)(((Item_TeamState_TipsBase)(this)).u_ComTipsColor)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateTipsContent(ETipsContent stateEnum)
		{
			((UIStateBinder)(((Item_TeamState_TipsBase)(this)).u_ComTipsContent)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateMask(EMask stateEnum)
		{
			((UIStateBinder)(((Item_TeamState_TipsBase)(this)).u_ComItem_TeamState_TipsUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
