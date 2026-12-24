namespace VGame.YIUI.BattleTeamEditor
{
	public sealed class BattleTeamEditorRoleData
	{
		public int ConfigId;

		public long UnitId;

		public int Index;

		public bool IsMine;

		public bool IsForbidOnStage;

		public bool IsInBattle;

		public bool IsUnlocked;

		public bool IsEmpty;

		public float GuardPercent;

		public int ManaValue;

		public readonly List<BattleTeamEditorAttributeData> Attributes = new List<BattleTeamEditorAttributeData>(4);
	}
}
