namespace VGame.Model
{
	public class PVPMatchComponent : Entity, IAwake, IUpdate
	{
		public EnumPvpFightType FightType { get; set; }

		public long MatchStartTime { get; set; }

		public int MatchTimeout { get; set; }

		public int OpponentPlayerId { get; set; }

		public List<int> OpponentTeamCharacterIds { get; set; }

		public bool Cancelling { get; set; }

		public bool TimeoutNotified { get; set; }
	}
}
