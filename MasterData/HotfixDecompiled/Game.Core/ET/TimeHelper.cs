namespace ET
{
	public static class TimeHelper
	{
		public const long OneDay = 86400000L;

		public const long Hour = 3600000L;

		public const long Minute = 60000L;

		public static long ClientNow()
		{
			if (WrappersManagerImpl.IsPatched(255))
			{
				return WrappersManagerImpl.GetPatch(255).__Gen_Wrap_73();
			}
			return Singleton<TimeInfo>.Instance.ClientNow();
		}

		public static long ClientNowSeconds()
		{
			if (WrappersManagerImpl.IsPatched(257))
			{
				return WrappersManagerImpl.GetPatch(257).__Gen_Wrap_73();
			}
			return ClientNow() / 1000;
		}

		public static DateTime DateTimeNow()
		{
			if (WrappersManagerImpl.IsPatched(74))
			{
				return WrappersManagerImpl.GetPatch(74).__Gen_Wrap_37();
			}
			return DateTime.Now;
		}

		public static long ServerNow()
		{
			if (WrappersManagerImpl.IsPatched(258))
			{
				return WrappersManagerImpl.GetPatch(258).__Gen_Wrap_73();
			}
			return Singleton<TimeInfo>.Instance.ServerNow();
		}

		public static long ClientFrameTime()
		{
			if (WrappersManagerImpl.IsPatched(142))
			{
				return WrappersManagerImpl.GetPatch(142).__Gen_Wrap_73();
			}
			return Singleton<TimeInfo>.Instance.ClientFrameTime();
		}

		public static long ServerFrameTime()
		{
			if (WrappersManagerImpl.IsPatched(261))
			{
				return WrappersManagerImpl.GetPatch(261).__Gen_Wrap_73();
			}
			return Singleton<TimeInfo>.Instance.ServerFrameTime();
		}
	}
}
