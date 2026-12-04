using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.HotUpdate;

internal class PatchLogic_FinishPatchDone : IPatchLogic, IDisposable
{
	public async UniTask Run(PatchLogicContext patchContext)
	{
		bool flag;
		try
		{
			flag = LoadHotDlls.RequiresRestartAfterPatch();
		}
		catch (Exception arg)
		{
			LogGame.LogError($"安装后校验启动资源失败：{arg}");
			try
			{
				UpdateUIMgr.EnsureUI();
				await UpdateUIMgr.ShowAlert(UpdateUIMgr.i18nAset.Err_DownloadPatchFile, UpdateUIMgr.i18nAset.TextButtonQuit);
				return;
			}
			finally
			{
				PatchLogicUtility.QuitGame();
			}
		}
		LogGame.LogWarning("热更完成!");
		Singleton<EventLogUtil>.Instance.TrackHotUpdate(patchContext, 202);
		if (flag)
		{
			await PatchLogicUtility.RequestRestart();
		}
	}

	public void Dispose()
	{
	}
}
