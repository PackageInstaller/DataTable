namespace Lens.Gameplay.Modules.BigWorld;

public class PetCastUltraSkill : BaseEventArgs
{
	public int petId;

	public int skillId;

	public ulong petGuid;

	public override void OnReset()
	{
		base.OnReset();
	}
}
