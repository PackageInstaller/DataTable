using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Flows;

public class WorldAOITask : FlowTask
{
	private float aoiOvertime = TDGameTable.QueryFloat(ConstType.AOI_TASK_LOAD_OVER_TIME, 15f);

	protected override float OvertimeDuration => aoiOvertime;

	protected override bool ShouldReportOvertimeError => false;

	protected override void OnStart()
	{
		_ = AzurWorld.Instance.CurWorldId;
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
		if (TimeElapsed > aoiOvertime)
		{
			AzurWorld.AOI.DumpLoadState();
			AzurWorld.AOI.IsAllLoadDone();
			return true;
		}
		return AzurWorld.AOI.IsAllLoadDone();
	}

	protected override void ResetTask()
	{
	}
}
