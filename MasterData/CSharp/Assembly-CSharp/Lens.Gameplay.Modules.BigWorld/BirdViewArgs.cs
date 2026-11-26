namespace Lens.Gameplay.Modules.BigWorld;

public class BirdViewArgs : BaseEventArgs
{
	public bool isEnable;

	public override void OnReset()
	{
		isEnable = false;
		base.OnReset();
	}
}
