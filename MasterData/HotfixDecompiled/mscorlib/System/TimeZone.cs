namespace System
{
	[Serializable]
	[Obsolete("System.TimeZone has been deprecated.  Please investigate the use of System.TimeZoneInfo instead.")]
	public abstract class TimeZone
	{
		private static volatile TimeZone currentTimeZone;

		private static object s_InternalSyncObject;

		private static object InternalSyncObject
		{
			get
			{
				if (s_InternalSyncObject == null)
				{
					object value = new object();
					Interlocked.CompareExchange<object>(ref s_InternalSyncObject, value, (object)null);
				}
				return s_InternalSyncObject;
			}
		}

		public static TimeZone CurrentTimeZone
		{
			get
			{
				TimeZone timeZone = currentTimeZone;
				if (timeZone == null)
				{
					lock (InternalSyncObject)
					{
						if (currentTimeZone == null)
						{
							currentTimeZone = new CurrentSystemTimeZone();
						}
						timeZone = currentTimeZone;
					}
				}
				return timeZone;
			}
		}

		public virtual DateTime ToLocalTime(DateTime time)
		{
			if (time.Kind == DateTimeKind.Local)
			{
				return time;
			}
			bool isAmbiguousLocalDst = false;
			long utcOffsetFromUniversalTime = ((CurrentSystemTimeZone)CurrentTimeZone).GetUtcOffsetFromUniversalTime(time, ref isAmbiguousLocalDst);
			return new DateTime(time.Ticks + utcOffsetFromUniversalTime, DateTimeKind.Local, isAmbiguousLocalDst);
		}

		public abstract DaylightTime GetDaylightChanges(int year);

		internal static void ClearCachedData()
		{
			currentTimeZone = null;
		}
	}
}
