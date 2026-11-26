namespace Lens.Gameplay.Modules.BigWorld;

public class KiboCardStateChangePrarams : BaseTriggerParams
{
	public ulong source_pet_guid;

	public ulong guid;

	public override void OnReset()
	{
		base.OnReset();
		source_pet_guid = 0uL;
		guid = 0uL;
	}
}
