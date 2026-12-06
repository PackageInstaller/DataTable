using System;

namespace Google.Protobuf.WellKnownTypes;

public static class TimeExtensions : Object
{
	public static Timestamp ToTimestamp(this DateTime dateTime)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Timestamp.FromDateTime(dateTime);
	}

	public static Timestamp ToTimestamp(this DateTimeOffset dateTimeOffset)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Timestamp.FromDateTimeOffset(dateTimeOffset);
	}

	public static Duration ToDuration(this TimeSpan timeSpan)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Duration.FromTimeSpan(timeSpan);
	}
}
