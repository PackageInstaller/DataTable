namespace VGame.YIUI.BattleSkill
{
	public abstract class BattleSkillGroupBase : BaseComponent
	{
		public const string PkgName = "BattleSkill";

		public const string ResName = "BattleSkillGroup";

		public const string ResLoadPath = "VGameUI/BattleSkill/Prefabs/BattleSkillGroup.prefab";

		public RectTransform u_ComBattleSkillItemQueRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleSkillGroupBase)(this)).u_ComBattleSkillItemQueRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBattleSkillItemQueRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
