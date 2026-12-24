namespace VGame.YIUI.BattleSkill
{
	public abstract class BattleSkillPanelBase : BasePanel
	{
		public const string PkgName = "BattleSkill";

		public const string ResName = "BattleSkillPanel";

		public const string ResLoadPath = "VGameUI/BattleSkill/Prefabs/BattleSkillPanel.prefab";

		public static string BattleSkillISmalltem = "VGameUI/BattleSkill/Prefabs/DependentRes/Item/BattleSkillISmalltem.prefab";

		public static string BattleSkillISmalltemRight = "VGameUI/BattleSkill/Prefabs/DependentRes/Item/BattleSkillISmalltemRight.prefab";

		public static string BattleSkillItem = "VGameUI/BattleSkill/Prefabs/DependentRes/Item/BattleSkillItem.prefab";

		public static string BattleSkillItemRight = "VGameUI/BattleSkill/Prefabs/DependentRes/Item/BattleSkillItemRight.prefab";

		public static string UI_pnl_PlayerHead_Effect = "VGameUI/BattleSkill/Prefabs/DependentRes/Item/Effect/UI_pnl_PlayerHead_Effect.prefab";

		public static string UI_pnl_PlayerHead_Effect_1 = "VGameUI/BattleSkill/Prefabs/DependentRes/Item/Effect/UI_pnl_PlayerHead_Effect_1.prefab";

		public static string UI_pnl_SkillIcon_Effect = "VGameUI/BattleSkill/Prefabs/DependentRes/Item/Effect/UI_pnl_SkillIcon_Effect.prefab";

		public static string UI_pnl_SkillIcon_Effect_1 = "VGameUI/BattleSkill/Prefabs/DependentRes/Item/Effect/UI_pnl_SkillIcon_Effect_1.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => 8;

		public BattleSkillGroup u_UIBattleSkillGroupRight { get; private set; }

		public BattleSkillGroup u_UIBattleSkillGroupLeft { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(BattleSkillISmalltem);
			lstRes.Add(BattleSkillISmalltemRight);
			lstRes.Add(BattleSkillItem);
			lstRes.Add(BattleSkillItemRight);
			lstRes.Add(UI_pnl_PlayerHead_Effect);
			lstRes.Add(UI_pnl_PlayerHead_Effect_1);
			lstRes.Add(UI_pnl_SkillIcon_Effect);
			lstRes.Add(UI_pnl_SkillIcon_Effect_1);
		}

		protected sealed override void UIBind()
		{
			((BattleSkillPanelBase)(this)).u_UIBattleSkillGroupRight = (BattleSkillGroup)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<BattleSkillGroup>((string)("BattleSkillGroupRight")));
			((BattleSkillPanelBase)(this)).u_UIBattleSkillGroupLeft = (BattleSkillGroup)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<BattleSkillGroup>((string)("BattleSkillGroupLeft")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
