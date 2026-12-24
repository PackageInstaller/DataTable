namespace VGame.YIUI.GloryMemory
{
	public abstract class GloryMemoryPanelBase : BasePanel
	{
		public const string PkgName = "GloryMemory";

		public const string ResName = "GloryMemoryPanel";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/GloryMemoryPanel.prefab";

		public static string Group_SlotReplaceContent = "VGameUI/GloryMemory/Prefabs/DependentRes/Group_SlotReplaceContent.prefab";

		public static string Group_TeamMembers = "VGameUI/GloryMemory/Prefabs/DependentRes/Group_TeamMembers.prefab";

		public static string Group_TeamStoryChapter = "VGameUI/GloryMemory/Prefabs/DependentRes/Group_TeamStoryChapter.prefab";

		public static string Group_UnlockConditions = "VGameUI/GloryMemory/Prefabs/DependentRes/Group_UnlockConditions.prefab";

		public static string Item_Badge_UnlockCondition = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_Badge_UnlockCondition.prefab";

		public static string Item_CharacterAttribute = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_CharacterAttribute.prefab";

		public static string Item_CharacterDetails = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_CharacterDetails.prefab";

		public static string Item_CharacterDetailsAttri = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_CharacterDetailsAttri.prefab";

		public static string Item_CharacterStar = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_CharacterStar.prefab";

		public static string Item_CharacterStars = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_CharacterStars.prefab";

		public static string Item_Dragging_Teamers = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_Dragging_Teamers.prefab";

		public static string Item_Dragging_Teamers_Cell = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_Dragging_Teamers_Cell.prefab";

		public static string Item_MainBg = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_MainBg.prefab";

		public static string Item_ReplaceViewSlot = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_ReplaceViewSlot.prefab";

		public static string Item_SmallVisualTeamCharacter = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_SmallVisualTeamCharacter.prefab";

		public static string Item_SmallVisualTeamSlot = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_SmallVisualTeamSlot.prefab";

		public static string Item_SwitchListCell = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_SwitchListCell.prefab";

		public static string Item_SwitchTeamGroup = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_SwitchTeamGroup.prefab";

		public static string Item_TeamBadge = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_TeamBadge.prefab";

		public static string Item_TeamCharacter = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_TeamCharacter.prefab";

		public static string Item_TeamLogo = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_TeamLogo.prefab";

		public static string Item_TeamRating_1 = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_TeamRating_1.prefab";

		public static string Item_TeamRating_2 = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_TeamRating_2.prefab";

		public static string Item_TeamRating_3 = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_TeamRating_3.prefab";

		public static string Item_TeamSlot = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_TeamSlot.prefab";

		public static string Item_TeamStoryChapterTab = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_TeamStoryChapterTab.prefab";

		public static string Item_TeamStoryCharacter = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_TeamStoryCharacter.prefab";

		public static string Item_TeamTag = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_TeamTag.prefab";

		public static string Item_UnlockCondition = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_UnlockCondition.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public Item_MainBg u_UIItem_MainBg { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public UIEventP0 u_EventClickTeamStory { get; private set; }

		protected UIEventHandleP0 u_EventClickTeamStoryHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Group_SlotReplaceContent);
			lstRes.Add(Group_TeamMembers);
			lstRes.Add(Group_TeamStoryChapter);
			lstRes.Add(Group_UnlockConditions);
			lstRes.Add(Item_Badge_UnlockCondition);
			lstRes.Add(Item_CharacterAttribute);
			lstRes.Add(Item_CharacterDetails);
			lstRes.Add(Item_CharacterDetailsAttri);
			lstRes.Add(Item_CharacterStar);
			lstRes.Add(Item_CharacterStars);
			lstRes.Add(Item_Dragging_Teamers);
			lstRes.Add(Item_Dragging_Teamers_Cell);
			lstRes.Add(Item_MainBg);
			lstRes.Add(Item_ReplaceViewSlot);
			lstRes.Add(Item_SmallVisualTeamCharacter);
			lstRes.Add(Item_SmallVisualTeamSlot);
			lstRes.Add(Item_SwitchListCell);
			lstRes.Add(Item_SwitchTeamGroup);
			lstRes.Add(Item_TeamBadge);
			lstRes.Add(Item_TeamCharacter);
			lstRes.Add(Item_TeamLogo);
			lstRes.Add(Item_TeamRating_1);
			lstRes.Add(Item_TeamRating_2);
			lstRes.Add(Item_TeamRating_3);
			lstRes.Add(Item_TeamSlot);
			lstRes.Add(Item_TeamStoryChapterTab);
			lstRes.Add(Item_TeamStoryCharacter);
			lstRes.Add(Item_TeamTag);
			lstRes.Add(Item_UnlockCondition);
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((GloryMemoryPanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((GloryMemoryPanelBase)(this)).u_EventClickTeamStory = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickTeamStory")));
			((GloryMemoryPanelBase)(this)).u_EventClickTeamStoryHandle = (UIEventHandleP0)(((UIEventP0)(((GloryMemoryPanelBase)(this)).u_EventClickTeamStory)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickTeamStoryAction))));
			((GloryMemoryPanelBase)(this)).u_UIItem_MainBg = (Item_MainBg)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_MainBg>((string)("Item_MainBg")));
			((GloryMemoryPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((GloryMemoryPanelBase)(this)).u_EventClickTeamStory)).Remove((UIEventHandleP0)(((GloryMemoryPanelBase)(this)).u_EventClickTeamStoryHandle));
		}

		protected virtual void OnEventClickTeamStoryAction()
		{
		}
	}
}
