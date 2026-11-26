using Lens.Framework;
using YooAsset;

namespace Lens.Gameplay.Managers;

internal class FsmRestartUpdatePackageVersion : FsmUpdatePackageVersion
{
	protected override void ProxyToAgain()
	{
		_machine.ChangeState<FsmRestartUpdatePackageVersion>();
	}

	protected override void ProxyToNext()
	{
		YooAssets.SetDefaultPackage(YooAssets.GetPackage(AzurAssets.StaticPackageName));
		_machine.ChangeState<FsmRestartOpenVersionUpdateView>();
	}
}
