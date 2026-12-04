using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

internal class LeaveMatchSendOperationInfoSystem : MatchPhaseSystemBase, IEnterStateSystem, ISystem, ICleanupSystem
{
	public bool OperationSended;

	protected override void OnCreate()
	{
		base.OnCreate();
		OperationSended = false;
	}

	public void EnterState()
	{
		if (!OperationSended && GetWorld().IsRunningClient())
		{
			OperationSended = true;
		}
	}

	public void Cleanup()
	{
		if (!OperationSended && GetWorld().IsRunningClient())
		{
			OperationSended = true;
		}
	}
}
