namespace Lens.Gameplay.Modules.BigWorld;

public class ProcessFSMEventArgs : BaseEventArgs
{
	public int configId;

	public int fsmId;

	public override void OnReset()
	{
		configId = 0;
		fsmId = 0;
		base.OnReset();
	}
}
