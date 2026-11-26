using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public class TaskEntityWorldUnitVirtualState : TaskEntityBase
{
	public override void Execute()
	{
		base.Execute();
		PlayVirtualState();
		StepOver();
		Complate();
	}

	private void PlayVirtualState()
	{
		TaskWorldUnitVirtualStateData contentData = GetContentData<TaskWorldUnitVirtualStateData>();
		if (contentData != null)
		{
			AzurWorld.WorldMapMgr.GetWorldMapUnit(contentData.worldMapId)?.GetComponent<WorldUnitVirtualStateComponent>()?.SetVirtualState(contentData.virtualState, contentData.forcePlay);
		}
	}
}
