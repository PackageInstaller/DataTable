namespace VGame.Battle.Model
{
	public class PuppetInfo
	{
		public Unit puppet;

		public bool bAlive = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public bool bShow = (byte)(1) != 0;

		public Dictionary<cfg.battle_point_event.EStateTag, int> stateList = new Dictionary<cfg.battle_point_event.EStateTag, int>();

		public List<string> eventList = new List<string>();

		public EPuppetFollowMode followMode;
	}
}
