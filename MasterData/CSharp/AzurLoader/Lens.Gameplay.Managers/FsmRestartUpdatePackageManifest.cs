namespace Lens.Gameplay.Managers;

public class FsmRestartUpdatePackageManifest : FsmUpdatePackageManifest
{
	protected override void ProxyToAgain()
	{
		_machine.ChangeState<FsmRestartUpdatePackageManifest>();
	}

	protected override void ProxyToNext()
	{
		_machine.ChangeState<FsmRestartPreDownloadImportFiles>();
	}
}
