namespace VGame.Model
{
	public class PVPBattleReportCache
	{
		public int DungeonId;

		public int RandomSeed;

		public int GameId;

		public int BattleTimeMs;

		public int MvpScore;

		public List<PvpGameResult> Results = new List<PvpGameResult>();
	}
}
