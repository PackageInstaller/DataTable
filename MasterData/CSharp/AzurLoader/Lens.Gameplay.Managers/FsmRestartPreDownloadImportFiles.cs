using Azur.Gameplay.Log;
using Azur.VersionCheck;

namespace Lens.Gameplay.Managers;

public class FsmRestartPreDownloadImportFiles : FsmPreDownloadImportFiles
{
	protected override void PrxoyToDownloaderPackage(bool isSuccess, GameLaunchResponse data)
	{
		((FsmInfoData)_machine.GetBlackboardValue("FsmInfoData")).DownloadType = EDownloadType.None;
		MJLog.LogImportant("[游戏资源重新下载阶段] PC PS5 等 直接进入正常下载流程, 已经无需选择部分资料进入游戏了", ELogModule.Login);
		ProxyToNext();
	}

	protected override void ProxyToAgain()
	{
		_machine.ChangeState<FsmRestartPreDownloadImportFiles>();
	}

	protected override void ProxyToNext()
	{
		_machine.ChangeState<FsmRestartCreatePackageDownloader>();
	}
}
