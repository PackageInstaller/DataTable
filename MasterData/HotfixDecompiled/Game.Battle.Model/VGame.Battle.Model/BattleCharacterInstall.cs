namespace VGame.Battle.Model
{
	public sealed class BattleCharacterInstall
	{
		public int CharacterId;

		public readonly List<int> SkillOwners = new List<int>();

		public readonly List<List<int>> SkillGroups = new List<List<int>>();

		public readonly Dictionary<string, List<SkillGraph>> Skills = new Dictionary<string, List<SkillGraph>>();

		public readonly Dictionary<int, List<UniFSM>> Fsms = new Dictionary<int, List<UniFSM>>();

		public bool CombatStage;
	}
}
