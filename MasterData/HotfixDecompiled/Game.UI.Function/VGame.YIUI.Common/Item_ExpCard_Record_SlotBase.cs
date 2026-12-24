namespace VGame.YIUI.Common
{
	public abstract class Item_ExpCard_Record_SlotBase : BaseComponent
	{
		public enum ESwitchBg
		{
			BgWithSlot,
			BgNoSlot
		}

		public enum ETypeStatus
		{
			Normal,
			None,
			HighLight,
			Gray,
			Locked
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_ExpCard_Record_Slot";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_ExpCard_Record_Slot.prefab";

		public UIStateBinder u_ComSwitchBg { get; private set; }

		public UIStateBinder u_ComTypeStatus { get; private set; }

		public RectTransform u_ComNode_BlackRectTransform { get; private set; }

		public RectTransform u_ComNode_HighLightRectTransform { get; private set; }

		public RectTransform u_ComCEdgeDetectRectTransform { get; private set; }

		public CEdgeDetect u_ComCEdgeDetectCEdgeDetect { get; private set; }

		public Item_ExpCard_Record u_UIItem_ExpCard_Record { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ExpCard_Record_SlotBase)(this)).u_ComSwitchBg = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSwitchBg")));
			((Item_ExpCard_Record_SlotBase)(this)).u_ComTypeStatus = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTypeStatus")));
			((Item_ExpCard_Record_SlotBase)(this)).u_ComNode_BlackRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_BlackRectTransform")));
			((Item_ExpCard_Record_SlotBase)(this)).u_ComNode_HighLightRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_HighLightRectTransform")));
			((Item_ExpCard_Record_SlotBase)(this)).u_ComCEdgeDetectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCEdgeDetectRectTransform")));
			((Item_ExpCard_Record_SlotBase)(this)).u_ComCEdgeDetectCEdgeDetect = (CEdgeDetect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CEdgeDetect>((string)("u_ComCEdgeDetectCEdgeDetect")));
			((Item_ExpCard_Record_SlotBase)(this)).u_UIItem_ExpCard_Record = (Item_ExpCard_Record)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_ExpCard_Record>((string)("Item_ExpCard_Record")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateSwitchBg(ESwitchBg stateEnum)
		{
			((UIStateBinder)(((Item_ExpCard_Record_SlotBase)(this)).u_ComSwitchBg)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateTypeStatus(ETypeStatus stateEnum)
		{
			((UIStateBinder)(((Item_ExpCard_Record_SlotBase)(this)).u_ComTypeStatus)).ApplyState(((int)stateEnum));
		}
	}
}
