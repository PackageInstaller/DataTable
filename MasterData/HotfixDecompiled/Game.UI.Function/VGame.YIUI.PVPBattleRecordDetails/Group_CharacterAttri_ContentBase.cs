namespace VGame.YIUI.PVPBattleRecordDetails
{
	public abstract class Group_CharacterAttri_ContentBase : BaseComponent
	{
		public enum ESide
		{
			Our,
			Enemy
		}

		public enum EResult
		{
			Win,
			Lose
		}

		public const string PkgName = "PVPBattleRecordDetails";

		public const string ResName = "Group_CharacterAttri_Content";

		public const string ResLoadPath = "VGameUI/PVPBattleRecordDetails/Prefabs/DependentRes/Group_CharacterAttri_Content.prefab";

		public UIStateBinder u_ComGroup_CharacterAttri_ContentUIStateBinder { get; private set; }

		public UIStateBinder u_ComGroup_CharacterAttri_ContentUIStateBinder_1 { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_TimeTextMeshProUGUI { get; private set; }

		public YIUIPrefabSlot u_ComSlot_SkillStatistics_Cell_1YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_SkillStatistics_Cell_2YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_SkillStatistics_Cell_3YIUIPrefabSlot { get; private set; }

		public Item_CharacterAttriList_Cell u_UIItem_CharacterAttriList_Cell_1 { get; private set; }

		public Item_CharacterAttriList_Cell u_UIItem_CharacterAttriList_Cell_2 { get; private set; }

		public Item_CharacterAttriList_Cell u_UIItem_CharacterAttriList_Cell_3 { get; private set; }

		public List<Item_CharacterAttriList_Cell> Item_CharacterAttriList_CellList { get; private set; }

		protected sealed override void UIBind()
		{
			((Group_CharacterAttri_ContentBase)(this)).u_ComGroup_CharacterAttri_ContentUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComGroup_CharacterAttri_ContentUIStateBinder")));
			((Group_CharacterAttri_ContentBase)(this)).u_ComGroup_CharacterAttri_ContentUIStateBinder_1 = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComGroup_CharacterAttri_ContentUIStateBinder_1")));
			((Group_CharacterAttri_ContentBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Group_CharacterAttri_ContentBase)(this)).u_ComTxt_TimeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TimeTextMeshProUGUI")));
			((Group_CharacterAttri_ContentBase)(this)).u_ComSlot_SkillStatistics_Cell_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_SkillStatistics_Cell_1YIUIPrefabSlot")));
			((Group_CharacterAttri_ContentBase)(this)).u_ComSlot_SkillStatistics_Cell_2YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_SkillStatistics_Cell_2YIUIPrefabSlot")));
			((Group_CharacterAttri_ContentBase)(this)).u_ComSlot_SkillStatistics_Cell_3YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_SkillStatistics_Cell_3YIUIPrefabSlot")));
			((Group_CharacterAttri_ContentBase)(this)).u_UIItem_CharacterAttriList_Cell_1 = (Item_CharacterAttriList_Cell)(YIUIFactory.InstantiateResetToFullScreen<Item_CharacterAttriList_Cell>((RectTransform)(((Group_CharacterAttri_ContentBase)(this)).u_ComSlot_SkillStatistics_Cell_1YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_CharacterAttriList_Cell_1"), (UIBase)(((Group_CharacterAttri_ContentBase)(this)).u_UIItem_CharacterAttriList_Cell_1));
			((Group_CharacterAttri_ContentBase)(this)).u_ComSlot_SkillStatistics_Cell_1YIUIPrefabSlot.rumTimeChildUIBase = ((Group_CharacterAttri_ContentBase)(this)).u_UIItem_CharacterAttriList_Cell_1;
			((Group_CharacterAttri_ContentBase)(this)).u_UIItem_CharacterAttriList_Cell_2 = (Item_CharacterAttriList_Cell)(YIUIFactory.InstantiateResetToFullScreen<Item_CharacterAttriList_Cell>((RectTransform)(((Group_CharacterAttri_ContentBase)(this)).u_ComSlot_SkillStatistics_Cell_2YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_CharacterAttriList_Cell_2"), (UIBase)(((Group_CharacterAttri_ContentBase)(this)).u_UIItem_CharacterAttriList_Cell_2));
			((Group_CharacterAttri_ContentBase)(this)).u_ComSlot_SkillStatistics_Cell_2YIUIPrefabSlot.rumTimeChildUIBase = ((Group_CharacterAttri_ContentBase)(this)).u_UIItem_CharacterAttriList_Cell_2;
			((Group_CharacterAttri_ContentBase)(this)).u_UIItem_CharacterAttriList_Cell_3 = (Item_CharacterAttriList_Cell)(YIUIFactory.InstantiateResetToFullScreen<Item_CharacterAttriList_Cell>((RectTransform)(((Group_CharacterAttri_ContentBase)(this)).u_ComSlot_SkillStatistics_Cell_3YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_CharacterAttriList_Cell_3"), (UIBase)(((Group_CharacterAttri_ContentBase)(this)).u_UIItem_CharacterAttriList_Cell_3));
			((Group_CharacterAttri_ContentBase)(this)).u_ComSlot_SkillStatistics_Cell_3YIUIPrefabSlot.rumTimeChildUIBase = ((Group_CharacterAttri_ContentBase)(this)).u_UIItem_CharacterAttriList_Cell_3;
			((Group_CharacterAttri_ContentBase)(this)).Item_CharacterAttriList_CellList = (List<Item_CharacterAttriList_Cell>)(new List<Item_CharacterAttriList_Cell>(3)
			{
				((Group_CharacterAttri_ContentBase)(this)).u_UIItem_CharacterAttriList_Cell_1,
				((Group_CharacterAttri_ContentBase)(this)).u_UIItem_CharacterAttriList_Cell_2,
				((Group_CharacterAttri_ContentBase)(this)).u_UIItem_CharacterAttriList_Cell_3
			});
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateSide(ESide stateEnum)
		{
			((UIStateBinder)(((Group_CharacterAttri_ContentBase)(this)).u_ComGroup_CharacterAttri_ContentUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateResult(EResult stateEnum)
		{
			((UIStateBinder)(((Group_CharacterAttri_ContentBase)(this)).u_ComGroup_CharacterAttri_ContentUIStateBinder_1)).ApplyState(((int)stateEnum));
		}
	}
}
