using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.HotUpdate;

internal class PatchLogic_DownloadPatchFiles : IPatchLogic, IDisposable
{
	public async UniTask Run(PatchLogicContext patchContext)
	{
		if (patchContext.needDownloadFiles.Count == 0)
		{
			await patchContext.RunPatchLogic<PatchLogic_AfterDownloadComplete>();
			return;
		}
		using PatchDownloadParallel downloader = new PatchDownloadParallel(patchContext, patchContext.needDownloadFiles, 8);
		UpdateUIMgr.ShowCurCount(0L, downloader.TotalDownloadBytes);
		if (downloader.TotalDownloadBytes > 0 && Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork && await UpdateUIMgr.ShowAlert(string.Format(UpdateUIMgr.i18nAset.TextCarrierDataNetwork, UIUpdate.FormatTotalByte(downloader.TotalDownloadBytes)), UpdateUIMgr.i18nAset.TextButtonConform, UpdateUIMgr.i18nAset.TextButtonCancel) == AlertResult.Cancel)
		{
			PatchLogicUtility.QuitGame();
			return;
		}
		int retryCount = 0;
		PatchDownloadParallel.PatchDownloadResult patchDownloadResult;
		while (true)
		{
			UpdateUIMgr.CleanError();
			_ = Time.realtimeSinceStartup;
			patchDownloadResult = await downloader.StartDownloadAsync();
			if (patchDownloadResult == PatchDownloadParallel.PatchDownloadResult.Success)
			{
				UpdateUIMgr.Clean();
				UpdateUIMgr.ShowInfo(UpdateUIMgr.i18nAset.Info_ResPrepare);
				await UniTask.DelayFrame(1);
				await patchContext.RunPatchLogic<PatchLogic_AfterDownloadComplete>();
				return;
			}
			if (retryCount > 3)
			{
				break;
			}
			retryCount++;
			await UniTask.Delay(3000);
		}
		Singleton<EventLogUtil>.Instance.TrackHotUpdate(patchContext, 202, 2, "download err");
		LogGame.LogError($"download patch files failed:{patchDownloadResult} error file:{downloader.failedDownloadFile?.filePath ?? string.Empty}");
		await UpdateUIMgr.ShowAlert(UpdateUIMgr.i18nAset.Err_DownloadPatchFile, UpdateUIMgr.i18nAset.TextButtonQuit);
		PatchLogicUtility.QuitGame();
	}

	public void Dispose()
	{
	}
}
