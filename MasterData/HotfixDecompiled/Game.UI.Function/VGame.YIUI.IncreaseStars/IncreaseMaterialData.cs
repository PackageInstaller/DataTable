namespace VGame.YIUI.IncreaseStars
{
	public class IncreaseMaterialData
	{
		public int ItemId;

		public string Tips;

		public int CostNum;

		public int HasNum;

		public bool Enough => ((HasNum < CostNum) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
	}
}
