namespace VGame.Battle.Model
{
	public class ChessHelper
	{
		public static FP GetWillPowerPercent(FP minPercent, FP maxPercent, FP maxWillpowerNeed, FP willpower)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return TSMath.Lerp((minPercent), (maxPercent), ((willpower) / (maxWillpowerNeed)));
				case 0:
					return (FP)(ExprUtility.Xor((-2097817526), (-2097817525)));
				}
				num = ((maxWillpowerNeed) > ((FP)(ExprUtility.Multiply((-1691519837), (0)))) ? 2 : 0);
			}
		}
	}
}
