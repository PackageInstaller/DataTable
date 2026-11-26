namespace Lens.Gameplay.Modules.BigWorld;

public class TmpPauseInputArgs : BaseEventArgs
{
	public bool pause;

	public override void OnReset()
	{
		pause = false;
		base.OnReset();
	}
}
