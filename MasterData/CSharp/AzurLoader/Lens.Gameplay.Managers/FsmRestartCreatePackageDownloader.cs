namespace Lens.Gameplay.Managers;

public class FsmRestartCreatePackageDownloader : FsmCreatePackageDownloader
{
	protected override void ProxyToNextDownloader()
	{
		if (_proxy != null)
		{
			_machine.ChangeState<FsmRestartDownloadPackageOver>();
		}
	}

	protected override void ProxyToDownloader()
	{
		_machine.ChangeState<FsmRestartDownloadPackageFiles>();
	}

	protected override void ProxyToAgain()
	{
		_machine.ChangeState<FsmRestartCreatePackageDownloader>();
	}
}
