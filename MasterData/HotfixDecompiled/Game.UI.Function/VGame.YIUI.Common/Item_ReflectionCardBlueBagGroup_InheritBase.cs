namespace VGame.YIUI.Common
{
	public abstract class Item_ReflectionCardBlueBagGroup_InheritBase : BaseComponent
	{
		public enum EBagTag_Editor
		{
			UnLock,
			Locked
		}

		public enum EBagTag_ShowNumber
		{
			ShowNum,
			NoShowNum
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_ReflectionCardBlueBagGroup_Inherit";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_ReflectionCardBlueBagGroup_Inherit.prefab";

		public UIAnimationAdapter u_ComReflectionCardBoardBgUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComBagTag_Editor { get; private set; }

		public UIStateBinder u_ComBagTag_ShowNumber { get; private set; }

		public UIAnimationAdapter u_ComBagTagUIAnimationAdapter { get; private set; }

		public UIButton u_ComBtn_SpaceUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public RectTransform u_ComCardListRectTransform { get; private set; }

		public UIAnimationAdapter u_ComCardListUIAnimationAdapter { get; private set; }

		public RectTransform u_ComPrivilegeTipsRectTransform { get; private set; }

		public RectTransform u_ComCEdgeDetectRectTransform { get; private set; }

		public CEdgeDetect u_ComCEdgeDetectCEdgeDetect { get; private set; }

		public RectTransform u_ComUnlockRectTransform { get; private set; }

		public Item_ReflectionCardBlueBag u_UIBagState { get; private set; }

		public Item_ExpCard_Record_Slot u_UIItem_ExpCard_Record_Slot { get; private set; }

		public Item_ExpCard_Record_Slot u_UIItem_ExpCard_Record_Slot_1 { get; private set; }

		public Item_ExpCard_Record_Slot u_UIItem_ExpCard_Record_Slot_2 { get; private set; }

		public Item_ExpCard_Record_Slot u_UIItem_ExpCard_Record_Slot_3 { get; private set; }

		public Item_ExpCard_Record_Slot u_UIItem_ExpCard_Record_Slot_4 { get; private set; }

		public List<Item_ExpCard_Record_Slot> Item_ExpCard_Record_SlotList { get; private set; }

		public UIEventP0 u_EventUnlockBag { get; private set; }

		protected UIEventHandleP0 u_EventUnlockBagHandle { get; private set; }

		public UIEventP0 u_EventReNameBag { get; private set; }

		protected UIEventHandleP0 u_EventReNameBagHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComReflectionCardBoardBgUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComReflectionCardBoardBgUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[ExprUtility.Multiply((-1691519837), (0))] = ((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComReflectionCardBoardBgUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComBagTag_Editor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBagTag_Editor")));
			((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComBagTag_ShowNumber = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBagTag_ShowNumber")));
			((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComBagTagUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComBagTagUIAnimationAdapter")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array2[0] = ((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComBagTagUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
			((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComBtn_SpaceUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_SpaceUIButton")));
			((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComCardListRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCardListRectTransform")));
			((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComCardListUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCardListUIAnimationAdapter")));
			UIAnimationAdapter[] array3 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array3[ExprUtility.Multiply((-1691519837), (0))] = ((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComCardListUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array3));
			((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComPrivilegeTipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPrivilegeTipsRectTransform")));
			((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComCEdgeDetectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCEdgeDetectRectTransform")));
			((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComCEdgeDetectCEdgeDetect = (CEdgeDetect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CEdgeDetect>((string)("u_ComCEdgeDetectCEdgeDetect")));
			((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComUnlockRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComUnlockRectTransform")));
			((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_EventUnlockBag = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventUnlockBag")));
			((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_EventUnlockBagHandle = (UIEventHandleP0)(((UIEventP0)(((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_EventUnlockBag)).Add((UIEventDelegate)(new UIEventDelegate(OnEventUnlockBagAction))));
			((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_EventReNameBag = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventReNameBag")));
			((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_EventReNameBagHandle = (UIEventHandleP0)(((UIEventP0)(((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_EventReNameBag)).Add((UIEventDelegate)(new UIEventDelegate(OnEventReNameBagAction))));
			((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_UIBagState = (Item_ReflectionCardBlueBag)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_ReflectionCardBlueBag>((string)("BagState")));
			((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_UIItem_ExpCard_Record_Slot = (Item_ExpCard_Record_Slot)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_ExpCard_Record_Slot>((string)("Item_ExpCard_Record_Slot")));
			((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_UIItem_ExpCard_Record_Slot_1 = (Item_ExpCard_Record_Slot)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_ExpCard_Record_Slot>((string)("Item_ExpCard_Record_Slot_1")));
			((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_UIItem_ExpCard_Record_Slot_2 = (Item_ExpCard_Record_Slot)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_ExpCard_Record_Slot>((string)("Item_ExpCard_Record_Slot_2")));
			((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_UIItem_ExpCard_Record_Slot_3 = (Item_ExpCard_Record_Slot)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_ExpCard_Record_Slot>((string)("Item_ExpCard_Record_Slot_3")));
			((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_UIItem_ExpCard_Record_Slot_4 = (Item_ExpCard_Record_Slot)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_ExpCard_Record_Slot>((string)("Item_ExpCard_Record_Slot_4")));
			((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).Item_ExpCard_Record_SlotList = (List<Item_ExpCard_Record_Slot>)(new List<Item_ExpCard_Record_Slot>(5)
			{
				((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_UIItem_ExpCard_Record_Slot,
				((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_UIItem_ExpCard_Record_Slot_1,
				((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_UIItem_ExpCard_Record_Slot_2,
				((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_UIItem_ExpCard_Record_Slot_3,
				((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_UIItem_ExpCard_Record_Slot_4
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_EventUnlockBag)).Remove((UIEventHandleP0)(((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_EventUnlockBagHandle));
			((UIEventP0)(((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_EventReNameBag)).Remove((UIEventHandleP0)(((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_EventReNameBagHandle));
		}

		protected virtual void OnEventUnlockBagAction()
		{
		}

		protected virtual void OnEventReNameBagAction()
		{
		}

		public virtual void ApplyStateBagTag_Editor(EBagTag_Editor stateEnum)
		{
			((UIStateBinder)(((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComBagTag_Editor)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateBagTag_ShowNumber(EBagTag_ShowNumber stateEnum)
		{
			((UIStateBinder)(((Item_ReflectionCardBlueBagGroup_InheritBase)(this)).u_ComBagTag_ShowNumber)).ApplyState(((int)stateEnum));
		}
	}
}
