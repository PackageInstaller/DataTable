namespace VGame.YIUI.PVPBattleRecordDetails
{
	public abstract class Group_SkillStatistics_ContentBase : BaseComponent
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

		public const string ResName = "Group_SkillStatistics_Content";

		public const string ResLoadPath = "VGameUI/PVPBattleRecordDetails/Prefabs/DependentRes/Group_SkillStatistics_Content.prefab";

		public UIStateBinder u_ComGroup_SkillStatistics_ContentUIStateBinder_1 { get; private set; }

		public UIStateBinder u_ComGroup_SkillStatistics_ContentUIStateBinder { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_TimeTextMeshProUGUI { get; private set; }

		public YIUIPrefabSlot u_ComSlot_SkillStatistics_Cell_1YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_SkillStatistics_Cell_2YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_SkillStatistics_Cell_3YIUIPrefabSlot { get; private set; }

		public Item_SkillStatisticsList_Cell u_UIItem_SkillStatisticsList_Cell_1 { get; private set; }

		public Item_SkillStatisticsList_Cell u_UIItem_SkillStatisticsList_Cell_2 { get; private set; }

		public Item_SkillStatisticsList_Cell u_UIItem_SkillStatisticsList_Cell_3 { get; private set; }

		public List<Item_SkillStatisticsList_Cell> Item_SkillStatisticsList_CellList { get; private set; }

		protected sealed override void UIBind()
		{
			((Group_SkillStatistics_ContentBase)(this)).u_ComGroup_SkillStatistics_ContentUIStateBinder_1 = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComGroup_SkillStatistics_ContentUIStateBinder_1")));
			((Group_SkillStatistics_ContentBase)(this)).u_ComGroup_SkillStatistics_ContentUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComGroup_SkillStatistics_ContentUIStateBinder")));
			((Group_SkillStatistics_ContentBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Group_SkillStatistics_ContentBase)(this)).u_ComTxt_TimeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TimeTextMeshProUGUI")));
			((Group_SkillStatistics_ContentBase)(this)).u_ComSlot_SkillStatistics_Cell_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_SkillStatistics_Cell_1YIUIPrefabSlot")));
			((Group_SkillStatistics_ContentBase)(this)).u_ComSlot_SkillStatistics_Cell_2YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_SkillStatistics_Cell_2YIUIPrefabSlot")));
			((Group_SkillStatistics_ContentBase)(this)).u_ComSlot_SkillStatistics_Cell_3YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_SkillStatistics_Cell_3YIUIPrefabSlot")));
			((Group_SkillStatistics_ContentBase)(this)).u_UIItem_SkillStatisticsList_Cell_1 = (Item_SkillStatisticsList_Cell)(YIUIFactory.InstantiateResetToFullScreen<Item_SkillStatisticsList_Cell>((RectTransform)(((Group_SkillStatistics_ContentBase)(this)).u_ComSlot_SkillStatistics_Cell_1YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_SkillStatisticsList_Cell_1"), (UIBase)(((Group_SkillStatistics_ContentBase)(this)).u_UIItem_SkillStatisticsList_Cell_1));
			((Group_SkillStatistics_ContentBase)(this)).u_ComSlot_SkillStatistics_Cell_1YIUIPrefabSlot.rumTimeChildUIBase = ((Group_SkillStatistics_ContentBase)(this)).u_UIItem_SkillStatisticsList_Cell_1;
			((Group_SkillStatistics_ContentBase)(this)).u_UIItem_SkillStatisticsList_Cell_2 = (Item_SkillStatisticsList_Cell)(YIUIFactory.InstantiateResetToFullScreen<Item_SkillStatisticsList_Cell>((RectTransform)(((Group_SkillStatistics_ContentBase)(this)).u_ComSlot_SkillStatistics_Cell_2YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_SkillStatisticsList_Cell_2"), (UIBase)(((Group_SkillStatistics_ContentBase)(this)).u_UIItem_SkillStatisticsList_Cell_2));
			((Group_SkillStatistics_ContentBase)(this)).u_ComSlot_SkillStatistics_Cell_2YIUIPrefabSlot.rumTimeChildUIBase = ((Group_SkillStatistics_ContentBase)(this)).u_UIItem_SkillStatisticsList_Cell_2;
			((Group_SkillStatistics_ContentBase)(this)).u_UIItem_SkillStatisticsList_Cell_3 = (Item_SkillStatisticsList_Cell)(YIUIFactory.InstantiateResetToFullScreen<Item_SkillStatisticsList_Cell>((RectTransform)(((Group_SkillStatistics_ContentBase)(this)).u_ComSlot_SkillStatistics_Cell_3YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_SkillStatisticsList_Cell_3"), (UIBase)(((Group_SkillStatistics_ContentBase)(this)).u_UIItem_SkillStatisticsList_Cell_3));
			((Group_SkillStatistics_ContentBase)(this)).u_ComSlot_SkillStatistics_Cell_3YIUIPrefabSlot.rumTimeChildUIBase = ((Group_SkillStatistics_ContentBase)(this)).u_UIItem_SkillStatisticsList_Cell_3;
			((Group_SkillStatistics_ContentBase)(this)).Item_SkillStatisticsList_CellList = (List<Item_SkillStatisticsList_Cell>)(new List<Item_SkillStatisticsList_Cell>(3)
			{
				((Group_SkillStatistics_ContentBase)(this)).u_UIItem_SkillStatisticsList_Cell_1,
				((Group_SkillStatistics_ContentBase)(this)).u_UIItem_SkillStatisticsList_Cell_2,
				((Group_SkillStatistics_ContentBase)(this)).u_UIItem_SkillStatisticsList_Cell_3
			});
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateSide(ESide stateEnum)
		{
			((UIStateBinder)(((Group_SkillStatistics_ContentBase)(this)).u_ComGroup_SkillStatistics_ContentUIStateBinder_1)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateResult(EResult stateEnum)
		{
			((UIStateBinder)(((Group_SkillStatistics_ContentBase)(this)).u_ComGroup_SkillStatistics_ContentUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
