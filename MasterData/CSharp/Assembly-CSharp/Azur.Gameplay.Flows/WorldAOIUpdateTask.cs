using Azur.Gameplay.ErrorCode;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Flows;

public class WorldAOIUpdateTask : FlowTask
{
	private TransferTaskArgs m_TaskArgs;

	protected override void OnStart()
	{
		m_TaskArgs = GetRunningArgs<TransferTaskArgs>();
		if (m_TaskArgs == null)
		{
			ErrorCode(EClientErrorCode.MissingTransferTaskArgs);
			return;
		}
		AzurWorld.AOI.UpdateAOI(m_TaskArgs.transPos);
		GameFlow.flowEvent.Dispatch(EGameFlowEvent.AOIUpdateTaskStart);
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnEnd()
	{
	}

	public override float GetTaskProgress()
	{
		return 0f;
	}

	public override bool IsTaskComplete()
	{
		return true;
	}

	protected override void ResetTask()
	{
	}
}
