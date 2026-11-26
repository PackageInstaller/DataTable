using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World.Proxy;

public class TaskSPC : SProxyComponent
{
	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		AzurWorld.TaskMgr.SetTaskCancelled(cancell: false);
	}

	public void OnScenePrepared()
	{
		AzurWorld.TaskMgr.SetTaskCancelled(cancell: true);
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskToOperationReadiness);
	}
}
