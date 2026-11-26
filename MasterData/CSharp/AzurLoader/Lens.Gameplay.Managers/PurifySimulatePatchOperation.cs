using Lens.Framework;
using YooAsset;

namespace Lens.Gameplay.Managers;

public class PurifySimulatePatchOperation : GameAsyncOperation
{
	private enum ESteps
	{
		None,
		Update,
		Done
	}

	private readonly StateMachine _machine;

	private ESteps _steps;

	public PurifySimulatePatchOperation(EPlayMode playMode, GameConfig config)
	{
		_machine = new StateMachine(this);
		_machine.AddNode<FsmInitializePackage>();
		_machine.AddNode<FsmLoadLocalVersion>();
		_machine.AddNode<FsmLoadLocalManifest>();
		_machine.AddNode<FsmEditorLoadGameScene>();
		_machine.AddNode<FsmUpdaterDone>();
		FsmInfoData fsmInfoData = new FsmInfoData();
		fsmInfoData.PackageNames.AddRange(AzurAssets.AllPackageNames);
		fsmInfoData.PlayMode = playMode;
		fsmInfoData.GameConfig = config;
		_machine.SetBlackboardValue("FsmInfoData", fsmInfoData);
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
