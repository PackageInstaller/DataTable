namespace Lens.Gameplay.Modules.BigWorld;

public class EnterBattleTriggerParams : BaseTriggerParams
{
	public int fieldEntityId;

	public override void OnReset()
	{
		fieldEntityId = 0;
	}
}
