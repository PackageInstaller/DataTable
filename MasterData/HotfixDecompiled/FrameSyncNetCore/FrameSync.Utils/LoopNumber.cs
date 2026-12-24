namespace FrameSync.Utils
{
	public static class LoopNumber
	{
		public static bool LoopUshortMoreThan(int c1, int c2)
		{
			if (Math.Abs(c1 - c2) > 32767)
			{
				if (c1 < c2)
				{
					c1 = 65536 + c1;
				}
				else
				{
					c2 = 65536 + c2;
				}
			}
			return c1 > c2;
		}

		public static int LoopUshortSub(int c1, int c2)
		{
			if (Math.Abs(c1 - c2) > 32767)
			{
				if (c1 < c2)
				{
					c1 = 65536 + c1;
				}
				else
				{
					c2 = 65536 + c2;
				}
			}
			return c1 - c2;
		}
	}
}
