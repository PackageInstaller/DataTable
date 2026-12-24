namespace cfg.MainInterface
{
	public static class PerformanceEx
	{
		public static bool HasShow0(this CPerformance performance)
		{
			return ((performance != null) ? 1 : 0) switch
			{
				0 => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				_ => (string.IsNullOrEmpty(((CPerformance)(performance)).Show0) ? 1 : 0) == 0, 
			};
		}

		public static bool HasShow0SecondCamera(this CPerformance performance)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (string.IsNullOrEmpty(((CPerformance)(performance)).Show0StationTemplate2) ? 1 : 0) == 0;
				case 1:
					return (byte)(0) != 0;
				}
				num = (((CPerformance)(performance)).HasShow0() ? 0 : 1);
			}
		}

		public static bool HasShow2(this CPerformance performance)
		{
			int num;
			if (performance != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0065;
			IL_0065:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					return (string.IsNullOrEmpty(((CPerformance)(performance)).Show2) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return (byte)(0) != 0;
				}
				if (((CPerformance)(performance)).Show2SplitFrame <= 0)
				{
					break;
				}
				num = 1;
			}
			goto IL_0065;
		}

		public static bool HasPassBy(this CPerformance performance)
		{
			return ((performance == null) ? 1 : 0) switch
			{
				1 => (byte)(0) != 0, 
				_ => (string.IsNullOrEmpty(((CPerformance)(performance)).PassBy) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0)), 
			};
		}

		public static bool IsTouchIgnored(this CPerformance performance, int frame)
		{
			int num;
			if (performance != null)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					return frame < ((CPerformance)(performance)).IgnoreTouchEnd;
				case 1:
					return (byte)(0) != 0;
				}
				if (((CPerformance)(performance)).IgnoreTouchBegin > frame)
				{
					break;
				}
				num = 0;
			}
			goto IL_0040;
		}
	}
}
