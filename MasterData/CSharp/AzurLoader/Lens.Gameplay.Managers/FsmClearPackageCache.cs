using Cysharp.Threading.Tasks;
using Lens.Framework;

namespace Lens.Gameplay.Managers;

internal class FsmClearPackageCache : IStateNode
{
	private StateMachine _machine;

	private FsmInfoData _fsmInfoData;

	private VersionUpdateUI _proxy;

	void IStateNode.OnCreate(StateMachine machine)
	{
		_machine = machine;
	}

	void IStateNode.OnEnter()
	{
		ClearUnusedFiles().Forget();
	}

	private async UniTaskVoid ClearUnusedFiles()
	{
		_fsmInfoData = (FsmInfoData)_machine.GetBlackboardValue("FsmInfoData");
		_proxy = _fsmInfoData.VersionUpdateProxy as VersionUpdateUI;
		_proxy?.OnClearUnusedCache();
		await AzurAssets.ClearUnusedFilesAsync(AzurAssets.AfterUpdateClearCachePackages);
		_machine.ChangeState<FsmInitGameDll>();
	}

	void IStateNode.OnUpdate()
	{
	}

	void IStateNode.OnExit()
	{
	}
}
