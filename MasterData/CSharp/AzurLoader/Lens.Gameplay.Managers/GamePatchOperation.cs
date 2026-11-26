using System;
using Lens.Framework;
using YooAsset;

namespace Lens.Gameplay.Managers;

public class GamePatchOperation : GameAsyncOperation
{
	private enum ESteps
	{
		None,
		Update,
		Done
	}

	private readonly StateMachine _machine;

	private ESteps _steps;

	public GamePatchOperation(EPlayMode playMode, GameConfig config, Action finishCallBack)
	{
		_machine = new StateMachine(this);
		_machine.AddNode<FsmInitializePackage>();
		_machine.AddNode<FsmLoadLocalVersion>();
		_machine.AddNode<FsmLoadLocalManifest>();
		_machine.AddNode<FsmCreatePackageDownloader>();
		_machine.AddNode<FsmOpenSplashscreenView>();
		_machine.AddNode<FsmOpenVersionUpdateView>();
		_machine.AddNode<FsmGameSDKLogin>();
		_machine.AddNode<FsmOpenSelectServerView>();
		_machine.AddNode<FsmRequestVersionClient>();
		_machine.AddNode<FsmPreDownloadImportFiles>();
		_machine.AddNode<FsmUpdatePackageVersion>();
		_machine.AddNode<FsmUpdatePackageManifest>();
		_machine.AddNode<FsmShowPagePackageDownloader>();
		_machine.AddNode<FsmDownloadPackageFiles>();
		_machine.AddNode<FsmDownloadPackageOver>();
		_machine.AddNode<FsmImportFiles>();
		_machine.AddNode<FsmClearPackageCache>();
		_machine.AddNode<FsmInitGameDll>();
		_machine.AddNode<FsmShaderWarmUp>();
		_machine.AddNode<FsmVersionUpdateEnd>();
		_machine.AddNode<FsmUpdaterDone>();
		FsmInfoData value = new FsmInfoData
		{
			PackageNames = { AzurAssets.StaticPackageName },
			PlayMode = playMode,
			GameConfig = config,
			FinishCallBack = finishCallBack
		};
		_machine.SetBlackboardValue("FsmInfoData", value);
	}

	protected override void OnStart()
	{
		_steps = ESteps.Update;
		_machine.Run<FsmInitializePackage>();
	}

	protected override void OnUpdate()
	{
		if (_steps != ESteps.None && _steps != ESteps.Done && _steps == ESteps.Update)
		{
			_machine.Update();
			if (_machine.CurrentNode == typeof(FsmUpdaterDone).FullName)
			{
				Status = EOperationStatus.Succeed;
				_steps = ESteps.Done;
			}
		}
	}

	protected override void OnAbort()
	{
	}
}
