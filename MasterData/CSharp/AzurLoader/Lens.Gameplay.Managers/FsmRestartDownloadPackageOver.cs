namespace Lens.Gameplay.Managers;

internal class FsmRestartDownloadPackageOver : FsmDownloadPackageOver
{
	protected override void ProxyToNext()
	{
		_machine.ChangeState<FsmRestartImportFiles>();
	}
}
