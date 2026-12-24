namespace VGame.ModelView
{
	public static class DisplayAnimStateExtensions
	{
		public static bool IsIdle(this EDisplayAnimState animState)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (int)animState < 200;
				case 2:
					return (byte)(0) != 0;
				}
				num = (((int)animState >= ExprUtility.Add((-2060908889), (2060908989))) ? 1 : 2);
			}
		}

		public static bool IsShow(this EDisplayAnimState animState)
		{
			return (((int)animState < 200) ? 1 : 0) == 0;
		}
	}
}
