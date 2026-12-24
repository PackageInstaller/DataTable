namespace VGame.YIUI.Common
{
	public abstract class Item_ReflectionCardBlueBagGroupBase : BaseComponent
	{
		public enum EEditor
		{
			UnLock,
			Locked
		}

		public enum EShowNumber
		{
			ShowNum,
			NoShowNum
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_ReflectionCardBlueBagGroup";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_ReflectionCardBlueBagGroup.prefab";

		public UIAnimationAdapter u_ComItem_ReflectionCardBlueBagGroupUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComReflectionCardBoardBgUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComExpCardNameUIStateBinder { get; private set; }

		public UIStateBinder u_ComExpCardNameUIStateBinder_1 { get; private set; }

		public UIAnimationAdapter u_ComExpCardNameUIAnimationAdapter { get; private set; }

		public UIButton u_ComBtn_SpaceUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComNode_ModifyRectTransform { get; private set; }

		public RectTransform u_ComNode_DecoCircleRectTransform { get; private set; }

		public RectTransform u_ComNode_IndexRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_ExpCardList_1YIUIMatchUIElementSlot { get; private set; }

		public UIAnimationAdapter u_ComSlot_ExpCardList_1UIAnimationAdapter { get; private set; }

		public RectTransform u_ComPrivilegeTipsRectTransform { get; private set; }

		public RectTransform u_ComNode_CommissionRectTransform { get; private set; }

		public UIButton u_ComClickUnlockBtnUIButton { get; private set; }

		public Item_ReflectionCardBlueBag u_UIExpCardItem { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComItem_ReflectionCardBlueBagGroupUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_ReflectionCardBlueBagGroupUIAnimationAdapter")));
			((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComReflectionCardBoardBgUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComReflectionCardBoardBgUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComReflectionCardBoardBgUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComExpCardNameUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComExpCardNameUIStateBinder")));
			((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComExpCardNameUIStateBinder_1 = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComExpCardNameUIStateBinder_1")));
			((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComExpCardNameUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComExpCardNameUIAnimationAdapter")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array2[0] = ((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComExpCardNameUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
			((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComBtn_SpaceUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_SpaceUIButton")));
			((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComNode_ModifyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_ModifyRectTransform")));
			((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComNode_DecoCircleRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_DecoCircleRectTransform")));
			((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComNode_IndexRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_IndexRectTransform")));
			((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComSlot_ExpCardList_1YIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_ExpCardList_1YIUIMatchUIElementSlot")));
			((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComSlot_ExpCardList_1UIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComSlot_ExpCardList_1UIAnimationAdapter")));
			UIAnimationAdapter[] array3 = new UIAnimationAdapter[1];
			array3[0] = ((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComSlot_ExpCardList_1UIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array3));
			((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComPrivilegeTipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPrivilegeTipsRectTransform")));
			((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComNode_CommissionRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_CommissionRectTransform")));
			((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComClickUnlockBtnUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickUnlockBtnUIButton")));
			((Item_ReflectionCardBlueBagGroupBase)(this)).u_UIExpCardItem = (Item_ReflectionCardBlueBag)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_ReflectionCardBlueBag>((string)("ExpCardItem")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateEditor(EEditor stateEnum)
		{
			((UIStateBinder)(((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComExpCardNameUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateShowNumber(EShowNumber stateEnum)
		{
			((UIStateBinder)(((Item_ReflectionCardBlueBagGroupBase)(this)).u_ComExpCardNameUIStateBinder_1)).ApplyState(((int)stateEnum));
		}
	}
}
