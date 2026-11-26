using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.Service;

public abstract class BtActionTaskBase : IClass
{
	public BtTaskStatus status = BtTaskStatus.Resting;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public BtTaskStatus Execute()
	{
		if (status == BtTaskStatus.Running)
		{
			OnUpdate();
			return status;
		}
		status = BtTaskStatus.Running;
		OnExecute();
		if (status == BtTaskStatus.Running)
		{
			OnUpdate();
		}
		return status;
	}

	public void EndAction(bool success)
	{
		if (status == BtTaskStatus.Running)
		{
			status = (success ? BtTaskStatus.Success : BtTaskStatus.Failure);
			OnStop();
		}
	}

	protected virtual void OnExecute()
	{
	}

	protected virtual void OnUpdate()
	{
	}

	protected virtual void OnStop()
	{
		ClassManager.Free(this);
	}

	public void OnReset()
	{
		OnBtReset();
	}

	protected virtual void OnBtReset()
	{
	}
}
