namespace VGame.YIUI.Common
{
	public abstract class Item_ChipBoxLogic_SmallBase : BaseComponent
	{
		public enum EState
		{
			State0_Nomal,
			State1_Locked,
			State2_Show
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_ChipBoxLogic_Small";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_ChipBoxLogic_Small.prefab";

		public YIUIPrefabSlot u_ComSlot_CoreLogicYIUIPrefabSlot { get; private set; }

		public TextMeshProUGUI u_ComTitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_DetailTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_checkTextMeshProUGUI { get; private set; }

		public RectTransform u_ComSelectedRectTransform { get; private set; }

		public UIButton u_ComPressBtnUIButton { get; private set; }

		public UIStateBinder u_ComState { get; private set; }

		public TextMeshProUGUI u_ComTxt_ActivateTextMeshProUGUI { get; private set; }

		public Item_LogicSkill_2 u_UIItem_LogicSkill_2 { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ChipBoxLogic_SmallBase)(this)).u_ComSlot_CoreLogicYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_CoreLogicYIUIPrefabSlot")));
			((Item_ChipBoxLogic_SmallBase)(this)).u_ComTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTitleTextMeshProUGUI")));
			((Item_ChipBoxLogic_SmallBase)(this)).u_ComTxt_DetailTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DetailTextMeshProUGUI")));
			((Item_ChipBoxLogic_SmallBase)(this)).u_ComTxt_checkTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_checkTextMeshProUGUI")));
			((Item_ChipBoxLogic_SmallBase)(this)).u_ComSelectedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSelectedRectTransform")));
			((Item_ChipBoxLogic_SmallBase)(this)).u_ComPressBtnUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComPressBtnUIButton")));
			((Item_ChipBoxLogic_SmallBase)(this)).u_ComState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComState")));
			((Item_ChipBoxLogic_SmallBase)(this)).u_ComTxt_ActivateTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ActivateTextMeshProUGUI")));
			((Item_ChipBoxLogic_SmallBase)(this)).u_UIItem_LogicSkill_2 = (Item_LogicSkill_2)(YIUIFactory.InstantiateResetToFullScreen<Item_LogicSkill_2>((RectTransform)(((Item_ChipBoxLogic_SmallBase)(this)).u_ComSlot_CoreLogicYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_LogicSkill_2"), (UIBase)(((Item_ChipBoxLogic_SmallBase)(this)).u_UIItem_LogicSkill_2));
			((Item_ChipBoxLogic_SmallBase)(this)).u_ComSlot_CoreLogicYIUIPrefabSlot.rumTimeChildUIBase = ((Item_ChipBoxLogic_SmallBase)(this)).u_UIItem_LogicSkill_2;
		}

		protected sealed override void UnUIBind()
		{
		}

		protected virtual void ApplyStateState(EState stateEnum)
		{
			((UIStateBinder)(((Item_ChipBoxLogic_SmallBase)(this)).u_ComState)).ApplyState(((int)stateEnum));
		}
	}
}
