namespace VGame.Base.Time
{
	public static class LocalTimeUtil
	{
		public static TimeSpan GetLocalTimeOfDay()
		{
			if (WrappersManagerImpl.IsPatched(73))
			{
				return WrappersManagerImpl.GetPatch(73).__Gen_Wrap_38();
			}
			return TimeHelper.DateTimeNow().TimeOfDay;
		}

		public static bool TryParseTimeOfDay(string text, out TimeSpan time)
		{
			if (WrappersManagerImpl.IsPatched(75))
			{
				return WrappersManagerImpl.GetPatch(75).__Gen_Wrap_39(text, out time);
			}
			time = default;
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			if (!TimeSpan.TryParseExact(text, "hh\\:mm\\:ss", null, out time))
			{
				return false;
			}
			if (time >= TimeSpan.Zero)
			{
				return time < TimeSpan.FromDays(1.0);
			}
			return false;
		}

		public static bool IsInPeriod(TimeSpan now, string startText, string endText)
		{
			if (WrappersManagerImpl.IsPatched(76))
			{
				return WrappersManagerImpl.GetPatch(76).__Gen_Wrap_40(now, startText, endText);
			}
			if (!TryParseTimeOfDay(startText, out var time) || !TryParseTimeOfDay(endText, out var time2))
			{
				return false;
			}
			if (time == time2)
			{
				return true;
			}
			if (time < time2)
			{
				if (now >= time)
				{
					return now < time2;
				}
				return false;
			}
			if (!(now >= time))
			{
				return now < time2;
			}
			return true;
		}
	}
}
