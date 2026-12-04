using CSnap.Core;

namespace CustomGamePlay;

public static class GameRecordObjectCacheMgr
{
	private static readonly ObjectCache _cache = new ObjectCache();

	public static NetPackageRecord GetNetPackageRecord()
	{
		return _cache.Get<NetPackageRecord>();
	}

	public static void PushNetPackageRecord(NetPackageRecord record)
	{
		record.Reset();
		_cache.Release(record);
	}

	public static ConnectChangedEventRecord GetConnectChangedEventRecord()
	{
		return _cache.Get<ConnectChangedEventRecord>();
	}

	public static void PushConnectChangedEventRecord(ConnectChangedEventRecord record)
	{
		record.Reset();
		_cache.Release(record);
	}

	public static NetworkCommandRecord GetNetworkCommandRecord()
	{
		return _cache.Get<NetworkCommandRecord>();
	}

	public static void PushNetworkCommandRecord(NetworkCommandRecord record)
	{
		record.Reset();
		_cache.Release(record);
	}

	public static DsaMsgRecord GetDsaMsgRecord()
	{
		return _cache.Get<DsaMsgRecord>();
	}

	public static void PushDsaMsgRecord(DsaMsgRecord record)
	{
		record.Reset();
		_cache.Release(record);
	}

	public static RandomSeedRecord GetRandomSeedRecord()
	{
		return _cache.Get<RandomSeedRecord>();
	}

	public static void PushRandomSeedRecord(RandomSeedRecord record)
	{
		record.Reset();
		_cache.Release(record);
	}
}
