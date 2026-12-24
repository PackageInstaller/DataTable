namespace VGame.Function
{
	public static class MemoryCardDetailDataExtensions
	{
		public static VGame.Battle.Model.TeamExtraBuildData ConstructTeamExtraBuildData(this MemoryCardDetailData self)
		{
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = new VGame.Battle.Model.TeamExtraBuildData
			{
				fans = ((MemoryCardBriefData)(((MemoryCardDetailData)(self)).BriefData)).Fans
			};
			(string, string) tuple = CultivationUtil.GetTeamNameConfig((((MemoryCardBriefData)(((MemoryCardDetailData)(self)).BriefData)).TeamID));
			var (teamName, _) = tuple;
			TraceRt.ViewDirect((234175729));
			teamExtraBuildData.teamName = teamName;
			string item = tuple.Item2;
			TraceRt.ViewDirect((ExprUtility.Multiply((-1889301713), (-620895468))));
			teamExtraBuildData.teamIcon = item;
			return teamExtraBuildData;
		}
	}
}
