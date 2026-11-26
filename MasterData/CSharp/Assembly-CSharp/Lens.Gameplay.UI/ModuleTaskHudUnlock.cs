using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Task;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public abstract class ModuleTaskHudUnlock : BaseUIModulesUnlock
{
	protected abstract bool ShowDungeonTask { get; }

	protected ModuleTaskHudUnlock(string moduleName)
	{
		m_isCheckOnce = false;
		m_moduleName = moduleName;
		isUnlocked = IsUnlock();
	}

	public override bool IsUnlock()
	{
		if (AzurWorld.TaskMgr == null)
		{
			return !ShowDungeonTask;
		}
		TaskUILogicModule taskUIModule = AzurWorld.TaskMgr.GetTaskUIModule();
		return (TaskUILogicModule.IsDungeonTaskHud(AzurWorld.TaskMgr.GetShowTraceTaskHudList()) || (taskUIModule?.IsDungeonTaskHudPresentationActive() ?? false)) == ShowDungeonTask;
	}

	public override void Register(bool isRegist)
	{
		if (AzurWorld.TaskMgr != null)
		{
			if (isRegist)
			{
				AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.UpdateModuleTaskServerData, OnTaskHudUpdated);
			}
			else
			{
				AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.UpdateModuleTaskServerData, OnTaskHudUpdated);
			}
		}
	}

	private void OnTaskHudUpdated(ETaskEvent id, VarList args)
	{
		isUnlocked = IsUnlock();
	}
}
