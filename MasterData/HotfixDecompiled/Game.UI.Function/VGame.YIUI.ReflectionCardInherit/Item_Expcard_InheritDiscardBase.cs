namespace VGame.YIUI.ReflectionCardInherit
{
	public abstract class Item_Expcard_InheritDiscardBase : BaseComponent
	{
		public enum EDiscardStatus
		{
			ShowDiscard,
			Garbage
		}

		public const string PkgName = "ReflectionCardInherit";

		public const string ResName = "Item_Expcard_InheritDiscard";

		public const string ResLoadPath = "VGameUI/ReflectionCardInherit/Prefabs/DependentRes/Item_Expcard_InheritDiscard.prefab";

		public UIStateBinder u_ComDiscardStatus { get; private set; }

		public Item_ExpCard_Record u_UIItem_ExpCard_Record { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Expcard_InheritDiscardBase)(this)).u_ComDiscardStatus = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComDiscardStatus")));
			((Item_Expcard_InheritDiscardBase)(this)).u_UIItem_ExpCard_Record = (Item_ExpCard_Record)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_ExpCard_Record>((string)("Item_ExpCard_Record")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateDiscardStatus(EDiscardStatus stateEnum)
		{
			((UIStateBinder)(((Item_Expcard_InheritDiscardBase)(this)).u_ComDiscardStatus)).ApplyState(((int)stateEnum));
		}
	}
}
