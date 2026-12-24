namespace VGame.YIUI.PVPBattleRecordDetails
{
	public abstract class Item_SkillStatisticsList_CellBase : BaseComponent
	{
		public enum EIsMvp
		{
			Normal,
			Mvp,
			Svp
		}

		public const string PkgName = "PVPBattleRecordDetails";

		public const string ResName = "Item_SkillStatisticsList_Cell";

		public const string ResLoadPath = "VGameUI/PVPBattleRecordDetails/Prefabs/DependentRes/Item_SkillStatisticsList_Cell.prefab";

		public UIStateBinder u_ComIsMvp { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public YIUIPrefabSlot u_ComSlot_HeadYIUIPrefabSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_SubNameTextMeshProUGUI { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_SkillsYIUIMatchUIElementSlot_1 { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_SkillsYIUIMatchUIElementSlot { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_Group_TokenYIUIMatchUIElementSlot { get; private set; }

		public Item_PVPPeak_Head u_UIItem_PVPPeak_Head { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SkillStatisticsList_CellBase)(this)).u_ComIsMvp = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsMvp")));
			((Item_SkillStatisticsList_CellBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_SkillStatisticsList_CellBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_SkillStatisticsList_CellBase)(this)).u_ComSlot_HeadYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_HeadYIUIPrefabSlot")));
			((Item_SkillStatisticsList_CellBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_SkillStatisticsList_CellBase)(this)).u_ComTxt_SubNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SubNameTextMeshProUGUI")));
			((Item_SkillStatisticsList_CellBase)(this)).u_ComSlot_SkillsYIUIMatchUIElementSlot_1 = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_SkillsYIUIMatchUIElementSlot_1")));
			((Item_SkillStatisticsList_CellBase)(this)).u_ComSlot_SkillsYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_SkillsYIUIMatchUIElementSlot")));
			((Item_SkillStatisticsList_CellBase)(this)).u_ComSlot_Group_TokenYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_Group_TokenYIUIMatchUIElementSlot")));
			((Item_SkillStatisticsList_CellBase)(this)).u_UIItem_PVPPeak_Head = (Item_PVPPeak_Head)(YIUIFactory.InstantiateResetToFullScreen<Item_PVPPeak_Head>((RectTransform)(((Item_SkillStatisticsList_CellBase)(this)).u_ComSlot_HeadYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_PVPPeak_Head"), (UIBase)(((Item_SkillStatisticsList_CellBase)(this)).u_UIItem_PVPPeak_Head));
			((Item_SkillStatisticsList_CellBase)(this)).u_ComSlot_HeadYIUIPrefabSlot.rumTimeChildUIBase = ((Item_SkillStatisticsList_CellBase)(this)).u_UIItem_PVPPeak_Head;
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateIsMvp(EIsMvp stateEnum)
		{
			((UIStateBinder)(((Item_SkillStatisticsList_CellBase)(this)).u_ComIsMvp)).ApplyState(((int)stateEnum));
		}
	}
}
