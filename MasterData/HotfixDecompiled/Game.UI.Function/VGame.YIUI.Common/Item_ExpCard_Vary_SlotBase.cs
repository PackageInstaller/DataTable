namespace VGame.YIUI.Common
{
	public abstract class Item_ExpCard_Vary_SlotBase : BaseComponent
	{
		public enum ETypeStatus
		{
			Normal,
			Select,
			Gray,
			None,
			Locked
		}

		public enum EPtStatue
		{
			PTNoExceed,
			PTExceed
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_ExpCard_Vary_Slot";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_ExpCard_Vary_Slot.prefab";

		public UIStateBinder u_ComTypeStatus { get; private set; }

		public UIStateBinder u_ComPtStatue { get; private set; }

		public TextMeshProUGUI u_ComText_ExceedTextMeshProUGUI { get; private set; }

		public Item_ExpCard_Vary u_UIItem_ExpCard_Vary { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ExpCard_Vary_SlotBase)(this)).u_ComTypeStatus = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTypeStatus")));
			((Item_ExpCard_Vary_SlotBase)(this)).u_ComPtStatue = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComPtStatue")));
			((Item_ExpCard_Vary_SlotBase)(this)).u_ComText_ExceedTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_ExceedTextMeshProUGUI")));
			((Item_ExpCard_Vary_SlotBase)(this)).u_UIItem_ExpCard_Vary = (Item_ExpCard_Vary)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_ExpCard_Vary>((string)("Item_ExpCard_Vary")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateTypeStatus(ETypeStatus stateEnum)
		{
			((UIStateBinder)(((Item_ExpCard_Vary_SlotBase)(this)).u_ComTypeStatus)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStatePtStatue(EPtStatue stateEnum)
		{
			((UIStateBinder)(((Item_ExpCard_Vary_SlotBase)(this)).u_ComPtStatue)).ApplyState(((int)stateEnum));
		}
	}
}
