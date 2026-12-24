namespace VGame.YIUI.PVPBattleRecordDetails
{
	public abstract class Item_CharacterAttriList_CellBase : BaseComponent
	{
		public enum EIsMVP
		{
			Normal,
			Mvp,
			Svp
		}

		public const string PkgName = "PVPBattleRecordDetails";

		public const string ResName = "Item_CharacterAttriList_Cell";

		public const string ResLoadPath = "VGameUI/PVPBattleRecordDetails/Prefabs/DependentRes/Item_CharacterAttriList_Cell.prefab";

		public UIStateBinder u_ComItem_CharacterAttriList_CellUIStateBinder { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public YIUIPrefabSlot u_ComSlot_HeadYIUIPrefabSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_LabelTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_SubNameTextMeshProUGUI { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_SkillsYIUIMatchUIElementSlot_1 { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_AttributesYIUIMatchUIElementSlot { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_Group_TokenYIUIMatchUIElementSlot { get; private set; }

		public Item_PVPPeak_Head u_UIItem_PVPPeak_Head { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CharacterAttriList_CellBase)(this)).u_ComItem_CharacterAttriList_CellUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_CharacterAttriList_CellUIStateBinder")));
			((Item_CharacterAttriList_CellBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_CharacterAttriList_CellBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_CharacterAttriList_CellBase)(this)).u_ComSlot_HeadYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_HeadYIUIPrefabSlot")));
			((Item_CharacterAttriList_CellBase)(this)).u_ComTxt_LabelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LabelTextMeshProUGUI")));
			((Item_CharacterAttriList_CellBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_CharacterAttriList_CellBase)(this)).u_ComTxt_SubNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SubNameTextMeshProUGUI")));
			((Item_CharacterAttriList_CellBase)(this)).u_ComSlot_SkillsYIUIMatchUIElementSlot_1 = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_SkillsYIUIMatchUIElementSlot_1")));
			((Item_CharacterAttriList_CellBase)(this)).u_ComSlot_AttributesYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_AttributesYIUIMatchUIElementSlot")));
			((Item_CharacterAttriList_CellBase)(this)).u_ComSlot_Group_TokenYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_Group_TokenYIUIMatchUIElementSlot")));
			((Item_CharacterAttriList_CellBase)(this)).u_UIItem_PVPPeak_Head = (Item_PVPPeak_Head)(YIUIFactory.InstantiateResetToFullScreen<Item_PVPPeak_Head>((RectTransform)(((Item_CharacterAttriList_CellBase)(this)).u_ComSlot_HeadYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_PVPPeak_Head"), (UIBase)(((Item_CharacterAttriList_CellBase)(this)).u_UIItem_PVPPeak_Head));
			((Item_CharacterAttriList_CellBase)(this)).u_ComSlot_HeadYIUIPrefabSlot.rumTimeChildUIBase = ((Item_CharacterAttriList_CellBase)(this)).u_UIItem_PVPPeak_Head;
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateIsMVP(EIsMVP stateEnum)
		{
			((UIStateBinder)(((Item_CharacterAttriList_CellBase)(this)).u_ComItem_CharacterAttriList_CellUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
