namespace VGame.YIUI.TeamInfoDetail
{
	public abstract class BattleDetailValueGroupBase : BaseComponent
	{
		public const string PkgName = "TeamInfoDetail";

		public const string ResName = "BattleDetailValueGroup";

		public const string ResLoadPath = "VGameUI/TeamInfoDetail/Prefabs/BattleDetailsPopup/BattleDetailValueGroup.prefab";

		public YIUIMatchUIElementSlot u_ComSlot_Attri_ListYIUIMatchUIElementSlot { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_Bonus_ListYIUIMatchUIElementSlot { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleDetailValueGroupBase)(this)).u_ComSlot_Attri_ListYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_Attri_ListYIUIMatchUIElementSlot")));
			((BattleDetailValueGroupBase)(this)).u_ComSlot_Bonus_ListYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_Bonus_ListYIUIMatchUIElementSlot")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
