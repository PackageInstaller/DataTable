namespace Lens.Gameplay.Modules.BigWorld;

public class TaskTipHUDArgs : BaseTransmitArgs, ITransmitArgs
{
	public bool IsShow;

	public int TaskId;

	public override void OnReset()
	{
		IsShow = false;
		TaskId = 0;
	}
}
