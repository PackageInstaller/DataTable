namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoBattleBornLimitWallTransmitArgs : BaseTransmitArgs
{
	public int kiboMapId;

	public override void OnReset()
	{
		base.OnReset();
		kiboMapId = 0;
	}
}
