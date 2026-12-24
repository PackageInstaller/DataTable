namespace VGame.YIUI.Common
{
	public abstract class Group_StyleSkillCardBase : BaseComponent
	{
		public enum EType
		{
			Other,
			Board,
			NoTittle
		}

		public const string PkgName = "Common";

		public const string ResName = "Group_StyleSkillCard";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Group_StyleSkillCard.prefab";

		public UIStateBinder u_ComType { get; private set; }

		public UIAnimationAdapter u_ComGroup_StyleSkillCardUIAnimationAdapter { get; private set; }

		public ToggleGroup u_ComCardsToggleGroup { get; private set; }

		public YIUIPrefabSlot u_ComSlot_StyleCard_1YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_StyleCard_2YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_StyleCard_3YIUIPrefabSlot { get; private set; }

		public Item_StyleCardSmall_2 u_UIItem_StyleCardSmall_2_1 { get; private set; }

		public Item_StyleCardSmall_2 u_UIItem_StyleCardSmall_2_2 { get; private set; }

		public Item_StyleCardSmall_2 u_UIItem_StyleCardSmall_2_3 { get; private set; }

		public List<Item_StyleCardSmall_2> Item_StyleCardSmall_2List { get; private set; }

		protected sealed override void UIBind()
		{
			((Group_StyleSkillCardBase)(this)).u_ComType = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComType")));
			((Group_StyleSkillCardBase)(this)).u_ComGroup_StyleSkillCardUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComGroup_StyleSkillCardUIAnimationAdapter")));
			((Group_StyleSkillCardBase)(this)).u_ComCardsToggleGroup = (ToggleGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ToggleGroup>((string)("u_ComCardsToggleGroup")));
			((Group_StyleSkillCardBase)(this)).u_ComSlot_StyleCard_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_StyleCard_1YIUIPrefabSlot")));
			((Group_StyleSkillCardBase)(this)).u_ComSlot_StyleCard_2YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_StyleCard_2YIUIPrefabSlot")));
			((Group_StyleSkillCardBase)(this)).u_ComSlot_StyleCard_3YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_StyleCard_3YIUIPrefabSlot")));
			((Group_StyleSkillCardBase)(this)).u_UIItem_StyleCardSmall_2_1 = (Item_StyleCardSmall_2)(YIUIFactory.InstantiateResetToFullScreen<Item_StyleCardSmall_2>((RectTransform)(((Group_StyleSkillCardBase)(this)).u_ComSlot_StyleCard_1YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_StyleCardSmall_2_1"), (UIBase)(((Group_StyleSkillCardBase)(this)).u_UIItem_StyleCardSmall_2_1));
			((Group_StyleSkillCardBase)(this)).u_ComSlot_StyleCard_1YIUIPrefabSlot.rumTimeChildUIBase = ((Group_StyleSkillCardBase)(this)).u_UIItem_StyleCardSmall_2_1;
			((Group_StyleSkillCardBase)(this)).u_UIItem_StyleCardSmall_2_2 = (Item_StyleCardSmall_2)(YIUIFactory.InstantiateResetToFullScreen<Item_StyleCardSmall_2>((RectTransform)(((Group_StyleSkillCardBase)(this)).u_ComSlot_StyleCard_2YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_StyleCardSmall_2_2"), (UIBase)(((Group_StyleSkillCardBase)(this)).u_UIItem_StyleCardSmall_2_2));
			((Group_StyleSkillCardBase)(this)).u_ComSlot_StyleCard_2YIUIPrefabSlot.rumTimeChildUIBase = ((Group_StyleSkillCardBase)(this)).u_UIItem_StyleCardSmall_2_2;
			((Group_StyleSkillCardBase)(this)).u_UIItem_StyleCardSmall_2_3 = (Item_StyleCardSmall_2)(YIUIFactory.InstantiateResetToFullScreen<Item_StyleCardSmall_2>((RectTransform)(((Group_StyleSkillCardBase)(this)).u_ComSlot_StyleCard_3YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_StyleCardSmall_2_3"), (UIBase)(((Group_StyleSkillCardBase)(this)).u_UIItem_StyleCardSmall_2_3));
			((Group_StyleSkillCardBase)(this)).u_ComSlot_StyleCard_3YIUIPrefabSlot.rumTimeChildUIBase = ((Group_StyleSkillCardBase)(this)).u_UIItem_StyleCardSmall_2_3;
			((Group_StyleSkillCardBase)(this)).Item_StyleCardSmall_2List = (List<Item_StyleCardSmall_2>)(new List<Item_StyleCardSmall_2>(3)
			{
				((Group_StyleSkillCardBase)(this)).u_UIItem_StyleCardSmall_2_1,
				((Group_StyleSkillCardBase)(this)).u_UIItem_StyleCardSmall_2_2,
				((Group_StyleSkillCardBase)(this)).u_UIItem_StyleCardSmall_2_3
			});
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateType(EType stateEnum)
		{
			((UIStateBinder)(((Group_StyleSkillCardBase)(this)).u_ComType)).ApplyState(((int)stateEnum));
		}
	}
}
