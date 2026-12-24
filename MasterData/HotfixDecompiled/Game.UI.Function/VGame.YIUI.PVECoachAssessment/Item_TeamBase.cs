namespace VGame.YIUI.PVECoachAssessment
{
	public abstract class Item_TeamBase : BaseComponent
	{
		public enum ESelectionState
		{
			Selected,
			Nomal,
			Select
		}

		public enum ERank
		{
			D,
			Dplus,
			C,
			Cplus,
			B,
			Bplus,
			A,
			Aplus,
			S,
			SS,
			SSS
		}

		public const string PkgName = "PVECoachAssessment";

		public const string ResName = "Item_Team";

		public const string ResLoadPath = "VGameUI/PVECoachAssessment/Prefabs/DependentRes/Item_Team.prefab";

		public UIStateBinder u_ComSelectionState { get; private set; }

		public UIStateBinder u_ComRank { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_RankLevelTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public YIUIPrefabSlot u_ComSlot_tagYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_tag_1YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_tag_2YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_tag_3YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_HeadYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Head_1YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Head_2YIUIPrefabSlot { get; private set; }

		public Item_Tag u_UIItem_Tag_1 { get; private set; }

		public Item_Tag u_UIItem_Tag_2 { get; private set; }

		public Item_Tag u_UIItem_Tag_3 { get; private set; }

		public Item_Tag u_UIItem_Tag_4 { get; private set; }

		public List<Item_Tag> Item_TagList { get; private set; }

		public Item_Head u_UIItem_Head_1 { get; private set; }

		public Item_Head u_UIItem_Head_2 { get; private set; }

		public Item_Head u_UIItem_Head_3 { get; private set; }

		public List<Item_Head> Item_HeadList { get; private set; }

		public UIEventP0 u_EventClickSelectTeam { get; private set; }

		protected UIEventHandleP0 u_EventClickSelectTeamHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_TeamBase)(this)).u_ComSelectionState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSelectionState")));
			((Item_TeamBase)(this)).u_ComRank = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComRank")));
			((Item_TeamBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_TeamBase)(this)).u_ComTxt_RankLevelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RankLevelTextMeshProUGUI")));
			((Item_TeamBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_TeamBase)(this)).u_ComSlot_tagYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_tagYIUIPrefabSlot")));
			((Item_TeamBase)(this)).u_ComSlot_tag_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_tag_1YIUIPrefabSlot")));
			((Item_TeamBase)(this)).u_ComSlot_tag_2YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_tag_2YIUIPrefabSlot")));
			((Item_TeamBase)(this)).u_ComSlot_tag_3YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_tag_3YIUIPrefabSlot")));
			((Item_TeamBase)(this)).u_ComSlot_HeadYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_HeadYIUIPrefabSlot")));
			((Item_TeamBase)(this)).u_ComSlot_Head_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Head_1YIUIPrefabSlot")));
			((Item_TeamBase)(this)).u_ComSlot_Head_2YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Head_2YIUIPrefabSlot")));
			((Item_TeamBase)(this)).u_EventClickSelectTeam = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickSelectTeam")));
			((Item_TeamBase)(this)).u_EventClickSelectTeamHandle = (UIEventHandleP0)(((UIEventP0)(((Item_TeamBase)(this)).u_EventClickSelectTeam)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickSelectTeamAction))));
			((Item_TeamBase)(this)).u_UIItem_Tag_1 = (Item_Tag)(YIUIFactory.InstantiateResetToFullScreen<Item_Tag>((RectTransform)(((Item_TeamBase)(this)).u_ComSlot_tagYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_Tag_1"), (UIBase)(((Item_TeamBase)(this)).u_UIItem_Tag_1));
			((Item_TeamBase)(this)).u_ComSlot_tagYIUIPrefabSlot.rumTimeChildUIBase = ((Item_TeamBase)(this)).u_UIItem_Tag_1;
			((Item_TeamBase)(this)).u_UIItem_Tag_2 = (Item_Tag)(YIUIFactory.InstantiateResetToFullScreen<Item_Tag>((RectTransform)(((Item_TeamBase)(this)).u_ComSlot_tag_1YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_Tag_2"), (UIBase)(((Item_TeamBase)(this)).u_UIItem_Tag_2));
			((Item_TeamBase)(this)).u_ComSlot_tag_1YIUIPrefabSlot.rumTimeChildUIBase = ((Item_TeamBase)(this)).u_UIItem_Tag_2;
			((Item_TeamBase)(this)).u_UIItem_Tag_3 = (Item_Tag)(YIUIFactory.InstantiateResetToFullScreen<Item_Tag>((RectTransform)(((Item_TeamBase)(this)).u_ComSlot_tag_2YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_Tag_3"), (UIBase)(((Item_TeamBase)(this)).u_UIItem_Tag_3));
			((Item_TeamBase)(this)).u_ComSlot_tag_2YIUIPrefabSlot.rumTimeChildUIBase = ((Item_TeamBase)(this)).u_UIItem_Tag_3;
			((Item_TeamBase)(this)).u_UIItem_Tag_4 = (Item_Tag)(YIUIFactory.InstantiateResetToFullScreen<Item_Tag>((RectTransform)(((Item_TeamBase)(this)).u_ComSlot_tag_3YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_Tag_4"), (UIBase)(((Item_TeamBase)(this)).u_UIItem_Tag_4));
			((Item_TeamBase)(this)).u_ComSlot_tag_3YIUIPrefabSlot.rumTimeChildUIBase = ((Item_TeamBase)(this)).u_UIItem_Tag_4;
			((Item_TeamBase)(this)).u_UIItem_Head_1 = (Item_Head)(YIUIFactory.InstantiateResetToFullScreen<Item_Head>((RectTransform)(((Item_TeamBase)(this)).u_ComSlot_HeadYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_Head_1"), (UIBase)(((Item_TeamBase)(this)).u_UIItem_Head_1));
			((Item_TeamBase)(this)).u_ComSlot_HeadYIUIPrefabSlot.rumTimeChildUIBase = ((Item_TeamBase)(this)).u_UIItem_Head_1;
			((Item_TeamBase)(this)).u_UIItem_Head_2 = (Item_Head)(YIUIFactory.InstantiateResetToFullScreen<Item_Head>((RectTransform)(((Item_TeamBase)(this)).u_ComSlot_Head_1YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_Head_2"), (UIBase)(((Item_TeamBase)(this)).u_UIItem_Head_2));
			((Item_TeamBase)(this)).u_ComSlot_Head_1YIUIPrefabSlot.rumTimeChildUIBase = ((Item_TeamBase)(this)).u_UIItem_Head_2;
			((Item_TeamBase)(this)).u_UIItem_Head_3 = (Item_Head)(YIUIFactory.InstantiateResetToFullScreen<Item_Head>((RectTransform)(((Item_TeamBase)(this)).u_ComSlot_Head_2YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_Head_3"), (UIBase)(((Item_TeamBase)(this)).u_UIItem_Head_3));
			((Item_TeamBase)(this)).u_ComSlot_Head_2YIUIPrefabSlot.rumTimeChildUIBase = ((Item_TeamBase)(this)).u_UIItem_Head_3;
			((Item_TeamBase)(this)).Item_TagList = (List<Item_Tag>)(new List<Item_Tag>(4)
			{
				((Item_TeamBase)(this)).u_UIItem_Tag_1,
				((Item_TeamBase)(this)).u_UIItem_Tag_2,
				((Item_TeamBase)(this)).u_UIItem_Tag_3,
				((Item_TeamBase)(this)).u_UIItem_Tag_4
			});
			((Item_TeamBase)(this)).Item_HeadList = (List<Item_Head>)(new List<Item_Head>(3)
			{
				((Item_TeamBase)(this)).u_UIItem_Head_1,
				((Item_TeamBase)(this)).u_UIItem_Head_2,
				((Item_TeamBase)(this)).u_UIItem_Head_3
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_TeamBase)(this)).u_EventClickSelectTeam)).Remove((UIEventHandleP0)(((Item_TeamBase)(this)).u_EventClickSelectTeamHandle));
		}

		protected virtual void OnEventClickSelectTeamAction()
		{
		}

		public virtual void ApplyStateSelectionState(ESelectionState stateEnum)
		{
			((UIStateBinder)(((Item_TeamBase)(this)).u_ComSelectionState)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateRank(ERank stateEnum)
		{
			((UIStateBinder)(((Item_TeamBase)(this)).u_ComRank)).ApplyState(((int)stateEnum));
		}
	}
}
