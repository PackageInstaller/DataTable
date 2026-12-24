namespace Game.Base.FrameRate
{
	public static class FrameRateController
	{
		private static int s_logicalTargetFps;

		private static bool s_hasLogicalTarget;

		private static int s_driverOverrideFps;

		private static bool s_hasDriverOverride;

		public static int LogicalTargetFps
		{
			get
			{
				if (!s_hasLogicalTarget)
				{
					return 0 switch
					{
						_ => Application.targetFrameRate, 
					};
				}
				return s_logicalTargetFps;
			}
		}

		public static bool HasDriverOverride => s_hasDriverOverride;

		public static int DriverTargetFps
		{
			get
			{
				if (!s_hasDriverOverride)
				{
					return 0 switch
					{
						_ => FrameRateController.LogicalTargetFps, 
					};
				}
				return s_driverOverrideFps;
			}
		}

		public static void SetTargetFrameRate(int fps)
		{
			s_logicalTargetFps = fps;
			s_hasLogicalTarget = (byte)(1) != 0;
			s_driverOverrideFps = 0;
			s_hasDriverOverride = (byte)(0) != 0;
			Application.targetFrameRate = (fps);
		}

		public static void SetDriverTargetOverride(int fps)
		{
			s_driverOverrideFps = fps;
			s_hasDriverOverride = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			Application.targetFrameRate = (fps);
		}

		public static void ClearDriverTargetOverride()
		{
			if (!s_hasDriverOverride)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					Application.targetFrameRate = (s_logicalTargetFps);
					return;
				}
				s_driverOverrideFps = 0;
				s_hasDriverOverride = (byte)(0) != 0;
				if (s_hasLogicalTarget)
				{
					num = 0;
					continue;
				}
				return;
			}
		}
	}
}
