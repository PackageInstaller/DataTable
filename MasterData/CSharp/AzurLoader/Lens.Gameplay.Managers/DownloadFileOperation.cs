using System;
using Lens.Framework;
using Lens.Framework.Managers;
using YooAsset;

namespace Lens.Gameplay.Managers;

public class DownloadFileOperation : GameAsyncOperation
{
	private enum ESteps
	{
		None,
		Update,
		Done
	}

	private readonly StateMachine _machine;

	private ESteps _steps;

	public DownloadFileOperation(EPlayMode playMode, GameConfig config, Action finishCallBack)
	{
		_machine = new StateMachine(this);
		_machine.AddNode<FsmRestartUpdatePackageVersion>();
		_machine.AddNode<FsmRestartOpenVersionUpdateView>();
		_machine.AddNode<FsmRestartUpdatePackageManifest>();
		_machine.AddNode<FsmRestartPreDownloadImportFiles>();
		_machine.AddNode<FsmRestartCreatePackageDownloader>();
		_machine.AddNode<FsmRestartDownloadPackageFiles>();
		_machine.AddNode<FsmRestartDownloadPackageOver>();
		_machine.AddNode<FsmRestartImportFiles>();
		FsmInfoData fsmInfoData = new FsmInfoData();
		for (int i = 0; i < AzurAssets.AllPackageNames.Count; i++)
		{
			fsmInfoData.PackageNames.Add(AzurAssets.AllPackageNames.get_Item(i));
		}
		fsmInfoData.PlayMode = playMode;
		fsmInfoData.GameConfig = config;
		fsmInfoData.FinishCallBack = finishCallBack;
		_machine.SetBlackboardValue("FsmInfoData", fsmInfoData);
	}

	protected override void OnStart()
	{
		YooAssets.SetAllRemotePackageVersion(InfoManager.AssetVersion);
		_steps = ESteps.Update;
		_machine.Run<FsmRestartUpdatePackageVersion>();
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
