namespace VGame.YIUI.GloryMemory
{
	public abstract class TeamStoryViewBase : BaseView
	{
		public const string PkgName = "GloryMemory";

		public const string ResName = "TeamStoryView";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/TeamStoryView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(1);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(1);

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public VGameToggleGroup u_ComTabGroupVGameToggleGroup { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Member_1YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Member_2YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Member_3YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Member_4YIUIPrefabSlot { get; private set; }

		public YIUIMatchUIElementSlot u_ComConditionYIUIMatchUIElementSlot { get; private set; }

		public Item_TeamStoryChapterTab u_UIItem_TeamStoryChapterTab { get; private set; }

		public Item_TeamStoryChapterTab u_UIItem_TeamStoryChapterTab_1 { get; private set; }

		public Item_TeamStoryChapterTab u_UIItem_TeamStoryChapterTab_2 { get; private set; }

		public Item_TeamStoryChapterTab u_UIItem_TeamStoryChapterTab_3 { get; private set; }

		public Group_TeamMembers u_UIGroup_TeamMembers { get; private set; }

		public Group_TeamStoryChapter u_UIGroup_TeamStoryChapter { get; private set; }

		public Group_UnlockConditions u_UIGroup_UnlockConditions { get; private set; }

		public List<Item_TeamStoryChapterTab> Item_TeamStoryChapterTabList { get; private set; }

		public UIEventP0 u_EventClose { get; private set; }

		protected UIEventHandleP0 u_EventCloseHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((TeamStoryViewBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((TeamStoryViewBase)(this)).u_ComTabGroupVGameToggleGroup = (VGameToggleGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameToggleGroup>((string)("u_ComTabGroupVGameToggleGroup")));
			((TeamStoryViewBase)(this)).u_ComSlot_Member_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Member_1YIUIPrefabSlot")));
			((TeamStoryViewBase)(this)).u_ComSlot_Member_2YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Member_2YIUIPrefabSlot")));
			((TeamStoryViewBase)(this)).u_ComSlot_Member_3YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Member_3YIUIPrefabSlot")));
			((TeamStoryViewBase)(this)).u_ComSlot_Member_4YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Member_4YIUIPrefabSlot")));
			((TeamStoryViewBase)(this)).u_ComConditionYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComConditionYIUIMatchUIElementSlot")));
			((TeamStoryViewBase)(this)).u_EventClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose")));
			((TeamStoryViewBase)(this)).u_EventCloseHandle = (UIEventHandleP0)(((UIEventP0)(((TeamStoryViewBase)(this)).u_EventClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseAction))));
			((TeamStoryViewBase)(this)).u_UIItem_TeamStoryChapterTab = (Item_TeamStoryChapterTab)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_TeamStoryChapterTab>((string)("Item_TeamStoryChapterTab")));
			((TeamStoryViewBase)(this)).u_UIItem_TeamStoryChapterTab_1 = (Item_TeamStoryChapterTab)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_TeamStoryChapterTab>((string)("Item_TeamStoryChapterTab_1")));
			((TeamStoryViewBase)(this)).u_UIItem_TeamStoryChapterTab_2 = (Item_TeamStoryChapterTab)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_TeamStoryChapterTab>((string)("Item_TeamStoryChapterTab_2")));
			((TeamStoryViewBase)(this)).u_UIItem_TeamStoryChapterTab_3 = (Item_TeamStoryChapterTab)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_TeamStoryChapterTab>((string)("Item_TeamStoryChapterTab_3")));
			((TeamStoryViewBase)(this)).u_UIGroup_TeamMembers = (Group_TeamMembers)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Group_TeamMembers>((string)("Group_TeamMembers")));
			((TeamStoryViewBase)(this)).u_UIGroup_TeamStoryChapter = (Group_TeamStoryChapter)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Group_TeamStoryChapter>((string)("Group_TeamStoryChapter")));
			((TeamStoryViewBase)(this)).u_UIGroup_UnlockConditions = (Group_UnlockConditions)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Group_UnlockConditions>((string)("Group_UnlockConditions")));
			((TeamStoryViewBase)(this)).Item_TeamStoryChapterTabList = (List<Item_TeamStoryChapterTab>)(new List<Item_TeamStoryChapterTab>(ExprUtility.Add((2018297415), (-2018297411)))
			{
				((TeamStoryViewBase)(this)).u_UIItem_TeamStoryChapterTab,
				((TeamStoryViewBase)(this)).u_UIItem_TeamStoryChapterTab_1,
				((TeamStoryViewBase)(this)).u_UIItem_TeamStoryChapterTab_2,
				((TeamStoryViewBase)(this)).u_UIItem_TeamStoryChapterTab_3
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((TeamStoryViewBase)(this)).u_EventClose)).Remove((UIEventHandleP0)(((TeamStoryViewBase)(this)).u_EventCloseHandle));
		}

		protected virtual void OnEventCloseAction()
		{
		}
	}
}
