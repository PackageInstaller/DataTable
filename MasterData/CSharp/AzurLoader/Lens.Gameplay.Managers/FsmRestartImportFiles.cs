using Azur.VersionCheck;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Utility;
using YooAsset;

namespace Lens.Gameplay.Managers;

public class FsmRestartImportFiles : FsmImportFiles
{
	protected override void ProxyToNextDownloadOver()
	{
		RestartGame();
	}

	protected override void ProxyToNext()
	{
		RestartGame();
	}

	private void RestartGame()
	{
		switch (InfoManager.DownloadType)
		{
		case EInGameUpdateType.InGameForceUpdate:
			SaveNewestAssetVersion();
			CommonUtil.OpenSimpleTip(ResCheckHelper.QuitAndRestartApp, BuiltInLangStringUtility.Get("update_complete_restart"));
			break;
		case EInGameUpdateType.InGamePrologueUpdate:
		case EInGameUpdateType.InGameManualPrologueUpdate:
			VersionUpdateEnd().Forget();
			break;
		}
	}

	private async UniTaskVoid VersionUpdateEnd()
	{
		FsmInfoData fsmInfoData = (FsmInfoData)_machine.GetBlackboardValue("FsmInfoData");
		ResourcePackage package = YooAssets.GetPackage(AzurAssets.DefaultPackageName);
		YooAssets.SetDefaultPackage(package);
		package.ReleaseHistoryManifest();
		await UniTask.Yield();
		fsmInfoData.FinishCallBack?.Invoke();
		CallBackHelper.Invoke(CallBackHelper.Stage.DownLoadPackageComplete);
		fsmInfoData.VersionUpdatePage?.Release();
		await UniTask.DelayFrame(1);
	}

	private void SaveNewestAssetVersion()
	{
		YooAssets.SetAllCachePackageVersion(InfoManager.AssetVersion);
		YooAssets.SaveCacheVersion(InfoManager.AssetVersion);
		PlayerPrefsUtility.Save();
	}
}
