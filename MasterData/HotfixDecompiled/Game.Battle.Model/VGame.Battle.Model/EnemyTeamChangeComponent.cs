namespace VGame.Battle.Model
{
	[ComponentOf(typeof(TeamEntity))]
	public class EnemyTeamChangeComponent : Entity, IAwake, IDestroy
	{
		public string PresetTeamFileName = "";

		public int ChallengeTeamId;

		public int AppliedForRound = -1;
	}
}
