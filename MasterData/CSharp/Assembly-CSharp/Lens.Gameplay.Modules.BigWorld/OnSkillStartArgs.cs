namespace Lens.Gameplay.Modules.BigWorld;

public class OnSkillStartArgs : BaseEventArgs
{
	public int skillId;

	public new int entityId;

	public int slotId;

	public override void OnReset()
	{
		skillId = -1;
		entityId = -1;
		slotId = -1;
	}
}
