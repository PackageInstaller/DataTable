namespace Lens.Gameplay.Modules.BigWorld;

public class TriggerReboundSkillEventArgs : BaseTransmitArgs
{
	public ulong customReboundId;

	public CollisionInfo collisionInfo;

	public HeroReboundBehaviorData.ReboundType reboundType;

	public EntityHandle attacker;
}
