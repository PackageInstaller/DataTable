using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleTaskInfoBase : UIModule
{
	public bool isShow;

	public override void Created()
	{
	}

	public virtual void ShowTask(int typeId, bool playAnim = false)
	{
	}

	public virtual void HideTask()
	{
	}

	public virtual bool RefreshTaskByType(int typeId)
	{
		return false;
	}

	public virtual void RefreshTaskTraceInfo()
	{
	}

	public virtual void RefreshTask(int taskId)
	{
	}

	public virtual void OnSelectRewardTab(int tabId)
	{
	}

	public virtual void SetDefaultOpenTaskId(int taskId)
	{
	}

	public virtual void RefreshTrace()
	{
	}
}
