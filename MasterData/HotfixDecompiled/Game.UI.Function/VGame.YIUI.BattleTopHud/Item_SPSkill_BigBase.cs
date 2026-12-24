namespace VGame.YIUI.BattleTopHud
{
	public abstract class Item_SPSkill_BigBase : BaseComponent
	{
		public const string PkgName = "BattleTopHud";

		public const string ResName = "Item_SPSkill_Big";

		public const string ResLoadPath = "VGameUI/BattleTopHud/Prefabs/DependentRes/Item/Item_SPSkill_Big.prefab";

		public UIStateBinder u_ComSPSkillType { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SPSkill_BigBase)(this)).u_ComSPSkillType = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSPSkillType")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
