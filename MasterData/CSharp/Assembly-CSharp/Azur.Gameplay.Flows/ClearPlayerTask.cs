using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Flows;

public class ClearPlayerTask : FlowTask
{
	protected override void OnStart()
	{
		AzurWorld.playerMgr.DisposeAllPlayerUnit();
		AzurWorld.playerMgr.myPlayerUnit.WorldDispose();
		AzurWorld.playerMgr.playerDataCenter.ClearAllOtherPlayerData();
	}

	protected override void OnUpdate()
	{
	}

	public override float GetTaskProgress()
	{
		return 1f;
	}

	public override bool IsTaskComplete()
	{
		return true;
	}

	protected override void ResetTask()
	{
	}

	protected override void OnEnd()
	{
	}
}
