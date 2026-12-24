namespace VGame.YIUI.DungeonPrep
{
	public abstract class DungeonPrepPanelBase : BasePanel
	{
		public const string PkgName = "DungeonPrep";

		public const string ResName = "DungeonPrepPanel";

		public const string ResLoadPath = "VGameUI/DungeonPrep/Prefabs/DungeonPrepPanel.prefab";

		public static string Group_Difficulty_List = "VGameUI/DungeonPrep/Prefabs/DependentRes/Group_Difficulty_List.prefab";

		public static string Group_RecordText = "VGameUI/DungeonPrep/Prefabs/DependentRes/Group_RecordText.prefab";

		public static string Item_Dungeon_AssistCard = "VGameUI/DungeonPrep/Prefabs/DependentRes/Item_Dungeon_AssistCard.prefab";

		public static string Item_Dungeon_Difficulty = "VGameUI/DungeonPrep/Prefabs/DependentRes/Item_Dungeon_Difficulty.prefab";

		public static string Item_Dungeon_MatchRecord = "VGameUI/DungeonPrep/Prefabs/DependentRes/Item_Dungeon_MatchRecord.prefab";

		public static string Item_Dungeon_TeamRole = "VGameUI/DungeonPrep/Prefabs/DependentRes/Item_Dungeon_TeamRole.prefab";

		public static string Item_PrgTab = "VGameUI/DungeonPrep/Prefabs/DependentRes/Item_PrgTab.prefab";

		public static string Item_Reward_Text = "VGameUI/DungeonPrep/Prefabs/DependentRes/Item_Reward_Text.prefab";

		public static string Tips_Commission_CountDown = "VGameUI/DungeonPrep/Prefabs/DependentRes/Tips_Commission_CountDown.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Xor((-1372218489), (-1372218429));

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public UIAnimationAdapter u_ComDungeonPrepPanelUIAnimationAdapter { get; private set; }

		public RectTransform u_ComCommissionTipsRectTransform { get; private set; }

		public YIUIMatchUIElementSlot u_ComPanel_TabBarYIUIMatchUIElementSlot { get; private set; }

		public RectTransform u_ComNode_SkillNumRectTransform { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointBubbleUIAnimationAdapter { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public Btn_Common_Big u_UIBtn_AssistSkill { get; private set; }

		public Btn_Common_Big u_UIBtn_Confirm { get; private set; }

		public List<Btn_Common_Big> Btn_Common_BigList { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Group_Difficulty_List);
			lstRes.Add(Group_RecordText);
			lstRes.Add(Item_Dungeon_AssistCard);
			lstRes.Add(Item_Dungeon_Difficulty);
			lstRes.Add(Item_Dungeon_MatchRecord);
			lstRes.Add(Item_Dungeon_TeamRole);
			lstRes.Add(Item_PrgTab);
			lstRes.Add(Item_Reward_Text);
			lstRes.Add(Tips_Commission_CountDown);
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((DungeonPrepPanelBase)(this)).u_ComDungeonPrepPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComDungeonPrepPanelUIAnimationAdapter")));
			((DungeonPrepPanelBase)(this)).u_ComCommissionTipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCommissionTipsRectTransform")));
			((DungeonPrepPanelBase)(this)).u_ComPanel_TabBarYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComPanel_TabBarYIUIMatchUIElementSlot")));
			((DungeonPrepPanelBase)(this)).u_ComNode_SkillNumRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_SkillNumRectTransform")));
			((DungeonPrepPanelBase)(this)).u_ComItem_RedPointBubbleUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointBubbleUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[0] = ((DungeonPrepPanelBase)(this)).u_ComItem_RedPointBubbleUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((DungeonPrepPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
			((DungeonPrepPanelBase)(this)).u_UIBtn_AssistSkill = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("Btn_AssistSkill")));
			((DungeonPrepPanelBase)(this)).u_UIBtn_Confirm = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("Btn_Confirm")));
			((DungeonPrepPanelBase)(this)).Btn_Common_BigList = (List<Btn_Common_Big>)(new List<Btn_Common_Big>(2)
			{
				((DungeonPrepPanelBase)(this)).u_UIBtn_AssistSkill,
				((DungeonPrepPanelBase)(this)).u_UIBtn_Confirm
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
