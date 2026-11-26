using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Flows;

public class UnloadAssetTask : FlowTask
{
	private bool m_isFinish;

	protected override void OnStart()
	{
		m_isFinish = false;
		if (Macro.isJumpAllLoadingGC && !SmartGC.Instance.CanClearOnLoadingClose())
		{
			if (!Macro.isCutWorldTaskCostSummary)
			{
			}
		}
		else
		{
			SmartGC.Instance.GCClearFull(ignoreDelayDestroyTime: false);
		}
		m_isFinish = true;
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnEnd()
	{
	}

	public override float GetTaskProgress()
	{
		return 1f;
	}

	public override bool IsTaskComplete()
	{
		return m_isFinish;
	}

	protected override void ResetTask()
	{
	}
}
