using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Flows;

public class TryCreatePlayerTask : FlowTask
{
	protected override void OnStart()
	{
		AzurWorld.playerMgr.CreateMyPlayer();
	}

	protected override void OnUpdate()
	{
	}

	public override float GetTaskProgress()
	{
		if (!IsTaskComplete())
		{
			return 0f;
		}
		return 1f;
	}

	public override bool IsTaskComplete()
	{
		if (AzurWorld.playerMgr.myPlayerUnit == null)
		{
			return false;
		}
		if (AzurWorld.playerMgr.myPlayerData.playerEntity == null)
		{
			return false;
		}
		if (!AzurWorld.playerMgr.myPlayerData.playerEntity.IsValid())
		{
			return false;
		}
		return true;
	}

	protected override void ResetTask()
	{
	}

	protected override void OnEnd()
	{
	}
}
