using System;
using System.Threading.Tasks;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using DataSizeUnits;
using Lens.Framework;
using YooAsset;

public class Test_DownloadAudio
{
	private static DownloaderOperation downloaderOperation;

	public static async Task GetAudioResourceSizeByTagAsync(YooAssetSettings.AssetTagFlag tags)
	{
		MJLog.LogError("开始计算tag对应的资源大小数据");
		TagResourceSizePrepareOperation operation = AzurAssets.GetAudioResourceSizeByTagAsync(tags);
		await operation.ToUniTask();
		DataSize arg = new DataSize(operation.TotalBytes).Normalize();
		DataSize arg2 = new DataSize(operation.LocalBytes).Normalize();
		MJLog.LogError("GetAudioResourceSizeByTagAsync, 本地已经下载：{0} 总大小：{1}", arg2, arg);
	}

	public static async Task GetAudioDownloaderByTag(YooAssetSettings.AssetTagFlag tags)
	{
		MJLog.LogError("开始获取对应语言的下载器");
		Test_DownloadAudio.downloaderOperation = await AzurAssets.GetAudioDownloaderByTag(tags);
		DataSize arg = new DataSize(Test_DownloadAudio.downloaderOperation.TotalDownloadBytes).Normalize();
		DataSize arg2 = new DataSize(Test_DownloadAudio.downloaderOperation.CurrentDownloadBytes).Normalize();
		MJLog.LogError("本次需要下载：{0}/{1}", arg2, arg);
		DownloaderOperation downloaderOperation = Test_DownloadAudio.downloaderOperation;
		downloaderOperation.DownloadUpdateCallback = (DownloaderOperation.DownloadUpdate)Delegate.Combine(downloaderOperation.DownloadUpdateCallback, new DownloaderOperation.DownloadUpdate(DownloadUpdateCallback));
		DownloaderOperation downloaderOperation2 = Test_DownloadAudio.downloaderOperation;
		downloaderOperation2.DownloadFinishCallback = (DownloaderOperation.DownloaderFinish)Delegate.Combine(downloaderOperation2.DownloadFinishCallback, new DownloaderOperation.DownloaderFinish(DownloadFinishCallback));
		await Test_DownloadAudio.downloaderOperation.ToUniTask();
		if (Test_DownloadAudio.downloaderOperation.Status == EOperationStatus.Succeed)
		{
			MJLog.LogError("下载成功");
		}
		else
		{
			MJLog.LogError("下载失败");
		}
		MJLog.LogError("下载完成");
	}

	private static void DownloadFinishCallback(DownloaderFinishData data)
	{
		MJLog.LogError("下载资源状态：{0}", data.Succeed);
	}

	private static void DownloadUpdateCallback(DownloadUpdateData data)
	{
		DataSize arg = new DataSize(data.TotalDownloadBytes).Normalize();
		DataSize arg2 = new DataSize(data.CurrentDownloadBytes).Normalize();
		MJLog.LogError("下载中：{0}/{1}", arg2, arg);
	}

	public static async Task DeleteAudioAssetByTag(YooAssetSettings.AssetTagFlag tags)
	{
		MJLog.LogError("开始删除资源");
		ClearCacheFilesOperation operation = AzurAssets.DeleteAudioAssetByTag(tags);
		await operation.ToUniTask();
		MJLog.LogError("删除完毕 Status:{0} Error:{1}", operation.Status, operation.Error);
	}
}
