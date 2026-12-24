namespace VGame.YIUI.BattlePrepare
{
	public abstract class Item_Realtion_HeadBase : BaseComponent
	{
		public enum EHeadStates
		{
			Normal,
			NoPerson
		}

		public const string PkgName = "BattlePrepare";

		public const string ResName = "Item_Realtion_Head";

		public const string ResLoadPath = "VGameUI/BattlePrepare/Prefabs/Item/Item_Realtion_Head.prefab";

		public UIStateBinder u_ComHeadStates { get; private set; }

		public Image u_ComImg_HeadImage { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Realtion_HeadBase)(this)).u_ComHeadStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComHeadStates")));
			((Item_Realtion_HeadBase)(this)).u_ComImg_HeadImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_HeadImage")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateHeadStates(EHeadStates stateEnum)
		{
			((UIStateBinder)(((Item_Realtion_HeadBase)(this)).u_ComHeadStates)).ApplyState(((int)stateEnum));
		}
	}
}
