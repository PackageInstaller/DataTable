namespace VGame.Model
{
	public struct CultivationMatchChangeInfo : ICultivationTeamPropertyChangeInfo
	{
		public Dictionary<int, List<CultivationMatchConditionData>> NextMatchConditions;
	}
}
