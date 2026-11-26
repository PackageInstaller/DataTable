namespace Lens.Gameplay.Modules.BigWorld;

public class ShowRestrainTP : BaseTriggerParams
{
	public int entityId;

	public int type;

	public override void OnReset()
	{
		base.OnReset();
		entityId = 0;
		type = 0;
	}
}
