namespace VGame.YIUI.BattleTeamEditor
{
	public sealed class BattleTeamEditorTeamData
	{
		public bool IsMine;

		public bool IsInBattle;

		public bool IsEnemyIntelUnlocked;

		public bool ShowNotObtainedBar;

		public readonly List<BattleTeamEditorRoleData> Roles = new List<BattleTeamEditorRoleData>(3);
	}
}
