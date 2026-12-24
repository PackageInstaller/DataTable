namespace Index
{
	public static class ScreenKeepAwake
	{
		private static bool s_enabled = true;

		private static bool s_foreground = true;

		private static int s_applied = int.MinValue;

		public static bool Enabled
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(157))
				{
					return WrappersManagerImpl.GetPatch(157).__Gen_Wrap_3();
				}
				return s_enabled;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(158))
				{
					WrappersManagerImpl.GetPatch(158).__Gen_Wrap_15(value);
				}
				else if (s_enabled != value)
				{
					s_enabled = value;
					Apply();
				}
			}
		}

		public static void OnEnterForeground()
		{
			if (WrappersManagerImpl.IsPatched(2))
			{
				WrappersManagerImpl.GetPatch(2).__Gen_Wrap_1();
				return;
			}
			s_foreground = true;
			Apply();
		}

		public static void OnEnterBackground()
		{
			if (WrappersManagerImpl.IsPatched(109))
			{
				WrappersManagerImpl.GetPatch(109).__Gen_Wrap_1();
				return;
			}
			s_foreground = false;
			Apply();
		}

		private static void Apply()
		{
			if (WrappersManagerImpl.IsPatched(3))
			{
				WrappersManagerImpl.GetPatch(3).__Gen_Wrap_1();
				return;
			}
			int num = ((s_enabled && s_foreground) ? (-1) : (-2));
			if (s_applied != num)
			{
				s_applied = num;
				Screen.sleepTimeout = num;
			}
		}
	}
}
