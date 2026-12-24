namespace VGame.Battle.Model
{
	public struct TeamAttrBuildReult
	{
		public Dictionary<int, Dictionary<cfg.numeric.ENumericId, FP>> baseResult;

		public Dictionary<int, Dictionary<cfg.numeric.ENumericId, FP>> result;

		public Dictionary<int, FP> AttrTotalScore;
	}
}
