namespace VGame.YIUI.Common
{
	public abstract class Item_ChipBoxLogicBase : BaseComponent
	{
		public enum ERank
		{
			State0_white,
			State1_green,
			State2_blue,
			State3_red,
			State4_yellow
		}

		public enum EState
		{
			State0_Value,
			State1_Default,
			State2_Locked,
			State3_Activated,
			State4_Will,
			State5_Show
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_ChipBoxLogic";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_ChipBoxLogic.prefab";

		public YIUIPrefabSlot u_ComSlot_CoreLogicYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_CoreLogic_1YIUIPrefabSlot { get; private set; }

		public TextMeshProUGUI u_ComTitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_DetailTextMeshProUGUI { get; private set; }

		public RectTransform u_ComSelectedRectTransform { get; private set; }

		public UIStateBinder u_ComRank { get; private set; }

		public UIStateBinder u_ComState { get; private set; }

		public TextMeshProUGUI u_ComTxt_checkTextMeshProUGUI { get; private set; }

		public UIButton u_ComPressBtnUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_ActivateTextMeshProUGUI { get; private set; }

		public Item_CoreLogic u_UIItem_CoreLogic { get; private set; }

		public Item_SkillCard_2 u_UIItem_SkillCard_2 { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ChipBoxLogicBase)(this)).u_ComSlot_CoreLogicYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_CoreLogicYIUIPrefabSlot")));
			((Item_ChipBoxLogicBase)(this)).u_ComSlot_CoreLogic_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_CoreLogic_1YIUIPrefabSlot")));
			((Item_ChipBoxLogicBase)(this)).u_ComTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTitleTextMeshProUGUI")));
			((Item_ChipBoxLogicBase)(this)).u_ComTxt_DetailTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DetailTextMeshProUGUI")));
			((Item_ChipBoxLogicBase)(this)).u_ComSelectedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSelectedRectTransform")));
			((Item_ChipBoxLogicBase)(this)).u_ComRank = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComRank")));
			((Item_ChipBoxLogicBase)(this)).u_ComState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComState")));
			((Item_ChipBoxLogicBase)(this)).u_ComTxt_checkTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_checkTextMeshProUGUI")));
			((Item_ChipBoxLogicBase)(this)).u_ComPressBtnUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComPressBtnUIButton")));
			((Item_ChipBoxLogicBase)(this)).u_ComTxt_ActivateTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ActivateTextMeshProUGUI")));
			((Item_ChipBoxLogicBase)(this)).u_UIItem_CoreLogic = (Item_CoreLogic)(YIUIFactory.InstantiateResetToFullScreen<Item_CoreLogic>((RectTransform)(((Item_ChipBoxLogicBase)(this)).u_ComSlot_CoreLogicYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_CoreLogic"), (UIBase)(((Item_ChipBoxLogicBase)(this)).u_UIItem_CoreLogic));
			((Item_ChipBoxLogicBase)(this)).u_ComSlot_CoreLogicYIUIPrefabSlot.rumTimeChildUIBase = ((Item_ChipBoxLogicBase)(this)).u_UIItem_CoreLogic;
			((Item_ChipBoxLogicBase)(this)).u_UIItem_SkillCard_2 = (Item_SkillCard_2)(YIUIFactory.InstantiateResetToFullScreen<Item_SkillCard_2>((RectTransform)(((Item_ChipBoxLogicBase)(this)).u_ComSlot_CoreLogic_1YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_SkillCard_2"), (UIBase)(((Item_ChipBoxLogicBase)(this)).u_UIItem_SkillCard_2));
			((Item_ChipBoxLogicBase)(this)).u_ComSlot_CoreLogic_1YIUIPrefabSlot.rumTimeChildUIBase = ((Item_ChipBoxLogicBase)(this)).u_UIItem_SkillCard_2;
		}

		protected sealed override void UnUIBind()
		{
		}

		protected virtual void ApplyStateRank(ERank stateEnum)
		{
			((UIStateBinder)(((Item_ChipBoxLogicBase)(this)).u_ComRank)).ApplyState(((int)stateEnum));
		}

		protected virtual void ApplyStateState(EState stateEnum)
		{
			((UIStateBinder)(((Item_ChipBoxLogicBase)(this)).u_ComState)).ApplyState(((int)stateEnum));
		}
	}
}
