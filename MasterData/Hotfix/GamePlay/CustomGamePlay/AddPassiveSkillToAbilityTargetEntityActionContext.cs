namespace CustomGamePlay;

public class AddPassiveSkillToAbilityTargetEntityActionContext : SkillActionContextBase
{
	public uint LastAddEntityId;

	public bool IsCooldownState;

	public override void Reset()
	{
		base.Reset();
		LastAddEntityId = 0u;
		IsCooldownState = false;
	}
}
