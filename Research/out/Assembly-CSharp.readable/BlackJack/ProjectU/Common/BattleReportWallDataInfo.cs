namespace BlackJack.ProjectU.Common;

public class BattleReportWallDataInfo
{
	public BattleReportWallDataStorageInfo StorageInfo = new BattleReportWallDataStorageInfo();

	public BattleReportWallDataCacheInfo CacheInfo = new BattleReportWallDataCacheInfo();

	public ulong Id => StorageInfo.BattleReportInfo.PeakArenaReport.ReportInfo.InstanceId;
}
