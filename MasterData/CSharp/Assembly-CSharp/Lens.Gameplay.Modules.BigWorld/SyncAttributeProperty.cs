namespace Lens.Gameplay.Modules.BigWorld;

public class SyncAttributeProperty : BaseProperty
{
	public bool lastOnGround;

	public override void OnReset()
	{
		lastOnGround = false;
		base.OnReset();
	}
}
