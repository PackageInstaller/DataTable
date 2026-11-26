using Azur.Gameplay.Graph.Blueprint;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.CommonAction;

public class PuzzleGuaranteeAction : BaseCommonAction
{
	protected override void OnExecute()
	{
		PuzzleGuaranteeData puzzleGuaranteeData = GetConfigData<PuzzleGuaranteeData>();
		if (puzzleGuaranteeData == null)
		{
			MJLog.LogError("[PuzzleGuaranteeAction] actionData 为空", ELogModule.CommonAction);
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		if (string.IsNullOrEmpty(puzzleGuaranteeData.guaranteeTag))
		{
			MJLog.LogError("[PuzzleGuaranteeAction] guaranteeTag 为空", ELogModule.CommonAction);
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		switch (puzzleGuaranteeData.controlMode)
		{
		case EPuzzleGuaranteeControlMode.Activate:
			PuzzleGuaranteeRegistry.Activate(puzzleGuaranteeData.guaranteeTag);
			break;
		case EPuzzleGuaranteeControlMode.Deactivate:
			PuzzleGuaranteeRegistry.Deactivate(puzzleGuaranteeData.guaranteeTag);
			break;
		case EPuzzleGuaranteeControlMode.Suspend:
			PuzzleGuaranteeRegistry.Suspend(puzzleGuaranteeData.guaranteeTag);
			break;
		}
		SetStatus(ECommonActionStatus.Success);
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	protected override void OnStop()
	{
	}
}
