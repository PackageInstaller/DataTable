using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Flows;

public class WaitEnemyGroupDataTask : FlowTask
{
	protected override void OnStart()
	{
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnEnd()
	{
	}

	protected override void ResetTask()
	{
	}

	public override bool IsTaskComplete()
	{
		if (AzurWorld.EnemyGroupMgr != null)
		{
			return !AzurWorld.EnemyGroupMgr.DataManager.IsLoading();
		}
		return true;
	}

	public override float GetTaskProgress()
	{
		if (!IsTaskComplete())
		{
			return 0f;
		}
		return 1f;
	}

	public override string OvertimeLog()
	{
		return "EnemyGroupDataLoading:" + !IsTaskComplete();
	}
}
