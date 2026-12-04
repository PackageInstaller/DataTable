using System;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class IdGenerater : IDisposable
{
	public const int Mask18bit = 262143;

	public const int Mask31bit = int.MaxValue;

	public const long Mask32bit = 4294967295L;

	public static IdGenerater Instance = new IdGenerater();

	public const int MaxZone = 1024;

	private long epoch2020;

	private ushort value;

	private uint lastIdTime;

	private long epochThisYear;

	private uint instanceIdValue;

	private uint lastInstanceIdTime;

	private ushort unitIdValue;

	private uint lastUnitIdTime;

	private long curGenerateTick;

	private long curGenerateTick2;

	public IdGenerater()
	{
		long num = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).Ticks / 10000;
		epoch2020 = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc).Ticks / 10000 - num;
		epochThisYear = new DateTime(DateTime.Now.Year, 1, 1, 0, 0, 0, DateTimeKind.Utc).Ticks / 10000 - num;
		lastInstanceIdTime = TimeSinceThisYear();
		if (lastInstanceIdTime == 0)
		{
			LogGame.LogWarning($"lastInstanceIdTime less than 0: {lastInstanceIdTime}");
			lastInstanceIdTime = 1u;
		}
		lastIdTime = TimeSince2020();
		if (lastIdTime == 0)
		{
			LogGame.LogWarning($"lastIdTime less than 0: {lastIdTime}");
			lastIdTime = 1u;
		}
		lastUnitIdTime = TimeSince2020();
		if (lastUnitIdTime == 0)
		{
			LogGame.LogWarning($"lastUnitIdTime less than 0: {lastUnitIdTime}");
			lastUnitIdTime = 1u;
		}
	}

	public void Dispose()
	{
		epoch2020 = 0L;
		epochThisYear = 0L;
		value = 0;
	}

	private uint TimeSince2020()
	{
		return (uint)((DateTime.Now.Ticks / 10000 - epoch2020) / 1000);
	}

	private uint TimeSinceThisYear()
	{
		return (uint)((default(DateTime).Ticks / 10000 - epochThisYear) / 1000);
	}

	public long GenerateInstanceId()
	{
		uint num = TimeSinceThisYear();
		if (num > lastInstanceIdTime)
		{
			lastInstanceIdTime = num;
			instanceIdValue = 0u;
		}
		else
		{
			instanceIdValue++;
			if (instanceIdValue > 262142)
			{
				lastInstanceIdTime++;
				instanceIdValue = 0u;
				LogGame.LogError($"instanceid count per sec overflow: {num} {lastInstanceIdTime}");
			}
		}
		return new InstanceIdStruct(lastInstanceIdTime, 1, instanceIdValue).ToLong();
	}

	public long GenerateId()
	{
		uint num = TimeSince2020();
		if (num > lastIdTime)
		{
			lastIdTime = num;
			value = 0;
		}
		else
		{
			value++;
			if (value > 65534)
			{
				value = 0;
				lastIdTime++;
				LogGame.LogError($"id count per sec overflow: {num} {lastIdTime}");
			}
		}
		return new IdStruct(lastIdTime, 1, value).ToLong();
	}

	public long GenerateIntTick()
	{
		long num = Math.Abs(DateTime.Now.Ticks - 638527742438435994L << 18);
		if (curGenerateTick < num)
		{
			curGenerateTick = num;
			return num;
		}
		return ++curGenerateTick;
	}

	public long GenerateIntTick2()
	{
		long num = (DateTime.Now.Ticks - 638527742438435994L) / 100000000;
		if (curGenerateTick2 < num)
		{
			curGenerateTick2 = num;
			return num;
		}
		return ++curGenerateTick2;
	}
}
