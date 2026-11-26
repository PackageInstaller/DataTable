namespace Lens.Gameplay.Managers;

public class FsmRestartDownloadPackageFiles : FsmDownloadPackageFiles
{
	protected override void ProxyToNext()
	{
		_machine.ChangeState<FsmRestartCreatePackageDownloader>();
	}

	protected override void ProxyDownloadOver()
	{
		DownloadPackageOver();
	}

	protected override void DownloadPackageOver()
	{
		if (_proxy != null)
		{
			_proxy.OnDownloadEnd();
		}
		_machine.ChangeState<FsmRestartDownloadPackageOver>();
	}
}
