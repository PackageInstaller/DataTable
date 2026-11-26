using Azur.Gameplay.Core.Asset;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Flows;

public class AssetCheckTask : FlowTask
{
	protected override void OnStart()
	{
		EntityManager.DebugAllEntity();
		PrefabManager.Instance.DebugAllSuspiciousGameObjects();
		AssetManager.Instance.DebugAllSuspiciousUsedAssets();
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
		return true;
	}

	protected override void ResetTask()
	{
	}
}
