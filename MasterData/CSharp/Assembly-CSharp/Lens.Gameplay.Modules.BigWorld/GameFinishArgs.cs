namespace Lens.Gameplay.Modules.BigWorld;

public class GameFinishArgs : BaseEventArgs
{
	public bool win;

	public override void OnReset()
	{
		base.OnReset();
		win = true;
	}
}
