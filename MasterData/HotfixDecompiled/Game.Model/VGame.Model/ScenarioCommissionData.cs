namespace VGame.Model
{
	public class ScenarioCommissionData
	{
		public bool MatchCommission { get; set; }

		public List<int> ClaimableScriptIds { get; set; }

		public Dictionary<int, CommissionCacheData> CacheData { get; set; }
	}
}
