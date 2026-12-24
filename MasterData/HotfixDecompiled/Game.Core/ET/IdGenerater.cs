namespace ET
{
	public class IdGenerater : Singleton<IdGenerater>
	{
		public const int Mask18bit = 262143;

		public const int MaxZone = 1024;

		private long epoch2020;

		private ushort value;

		private long _selfAddId;

		private uint lastIdTime;

		private long epochThisYear;

		private uint instanceIdValue;

		private uint lastInstanceIdTime;

		private ushort unitIdValue;

		private uint lastUnitIdTime;

		public IdGenerater()
		{
			long num = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).Ticks / 10000;
			epoch2020 = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc).Ticks / 10000 - num;
			epochThisYear = new DateTime(DateTime.Now.Year, 1, 1, 0, 0, 0, DateTimeKind.Utc).Ticks / 10000 - num;
			lastInstanceIdTime = TimeSinceThisYear();
			if (lastInstanceIdTime == 0)
			{
				Log.Warning($"lastInstanceIdTime less than 0: {lastInstanceIdTime}");
				lastInstanceIdTime = 1u;
			}
			lastIdTime = TimeSince2020();
			if (lastIdTime == 0)
			{
				Log.Warning($"lastIdTime less than 0: {lastIdTime}");
				lastIdTime = 1u;
			}
			lastUnitIdTime = TimeSince2020();
			if (lastUnitIdTime == 0)
			{
				Log.Warning($"lastUnitIdTime less than 0: {lastUnitIdTime}");
				lastUnitIdTime = 1u;
			}
		}

		private uint TimeSince2020()
		{
			if (WrappersManagerImpl.IsPatched(423))
			{
				return WrappersManagerImpl.GetPatch(423).__Gen_Wrap_96(this);
			}
			return (uint)((Singleton<TimeInfo>.Instance.FrameTime - epoch2020) / 1000);
		}

		private uint TimeSinceThisYear()
		{
			if (WrappersManagerImpl.IsPatched(202))
			{
				return WrappersManagerImpl.GetPatch(202).__Gen_Wrap_96(this);
			}
			return (uint)((Singleton<TimeInfo>.Instance.FrameTime - epochThisYear) / 1000);
		}

		public long GenerateInstanceId()
		{
			if (WrappersManagerImpl.IsPatched(201))
			{
				return WrappersManagerImpl.GetPatch(201).__Gen_Wrap_72(this);
			}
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
					Log.Error($"instanceid count per sec overflow: {num} {lastInstanceIdTime}");
				}
			}
			return new InstanceIdStruct(lastInstanceIdTime, 1, instanceIdValue).ToLong();
		}

		public long GenerateId()
		{
			if (WrappersManagerImpl.IsPatched(233))
			{
				return WrappersManagerImpl.GetPatch(233).__Gen_Wrap_72(this);
			}
			_selfAddId++;
			return _selfAddId;
		}

		public long GenerateUnitId(int zone)
		{
			if (WrappersManagerImpl.IsPatched(424))
			{
				return WrappersManagerImpl.GetPatch(424).__Gen_Wrap_171(this, zone);
			}
			if (zone > 1024)
			{
				throw new Exception($"zone > MaxZone: {zone}");
			}
			uint num = TimeSince2020();
			if (num > lastUnitIdTime)
			{
				lastUnitIdTime = num;
				unitIdValue = 0;
			}
			else
			{
				unitIdValue++;
				if (unitIdValue > 65534)
				{
					unitIdValue = 0;
					lastUnitIdTime++;
					Log.Error($"unitid count per sec overflow: {num} {lastUnitIdTime}");
				}
			}
			return new UnitIdStruct(zone, 1, lastUnitIdTime, unitIdValue).ToLong();
		}
	}
}
