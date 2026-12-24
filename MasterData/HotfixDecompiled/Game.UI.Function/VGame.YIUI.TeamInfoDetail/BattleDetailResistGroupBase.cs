namespace VGame.YIUI.TeamInfoDetail
{
	public abstract class BattleDetailResistGroupBase : BaseComponent
	{
		public const string PkgName = "TeamInfoDetail";

		public const string ResName = "BattleDetailResistGroup";

		public const string ResLoadPath = "VGameUI/TeamInfoDetail/Prefabs/BattleDetailsPopup/BattleDetailResistGroup.prefab";

		public YIUIMatchUIElementSlot u_ComSlot_AttriValueYIUIMatchUIElementSlot { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleDetailResistGroupBase)(this)).u_ComSlot_AttriValueYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_AttriValueYIUIMatchUIElementSlot")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
