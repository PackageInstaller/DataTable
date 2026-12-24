namespace VGame.YIUI.DungeonPrep
{
	public abstract class AssistSkillViewBase : BaseView
	{
		public const string PkgName = "DungeonPrep";

		public const string ResName = "AssistSkillView";

		public const string ResLoadPath = "VGameUI/DungeonPrep/Prefabs/AssistSkillView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)(1);

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public UIAnimationAdapter u_ComAssistSkillViewUIAnimationAdapter { get; private set; }

		public RectTransform u_ComCountDownTipsRectTransform { get; private set; }

		public Item_Dungeon_AssistCard u_UIItem_AssistCard_1 { get; private set; }

		public Item_Dungeon_AssistCard u_UIItem_AssistCard_2 { get; private set; }

		public Tips_Commission_CountDown u_UITips_Commission_CountDown { get; private set; }

		public List<Item_Dungeon_AssistCard> Item_Dungeon_AssistCardList { get; private set; }

		protected sealed override void UIBind()
		{
			((AssistSkillViewBase)(this)).u_ComAssistSkillViewUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComAssistSkillViewUIAnimationAdapter")));
			((AssistSkillViewBase)(this)).u_ComCountDownTipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCountDownTipsRectTransform")));
			((AssistSkillViewBase)(this)).u_UIItem_AssistCard_1 = (Item_Dungeon_AssistCard)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Dungeon_AssistCard>((string)("Item_AssistCard_1")));
			((AssistSkillViewBase)(this)).u_UIItem_AssistCard_2 = (Item_Dungeon_AssistCard)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Dungeon_AssistCard>((string)("Item_AssistCard_2")));
			((AssistSkillViewBase)(this)).u_UITips_Commission_CountDown = (Tips_Commission_CountDown)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Tips_Commission_CountDown>((string)("Tips_Commission_CountDown")));
			((AssistSkillViewBase)(this)).Item_Dungeon_AssistCardList = (List<Item_Dungeon_AssistCard>)(new List<Item_Dungeon_AssistCard>(2)
			{
				((AssistSkillViewBase)(this)).u_UIItem_AssistCard_1,
				((AssistSkillViewBase)(this)).u_UIItem_AssistCard_2
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
