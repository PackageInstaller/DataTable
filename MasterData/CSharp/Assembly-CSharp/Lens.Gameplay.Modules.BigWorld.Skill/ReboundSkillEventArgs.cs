namespace Lens.Gameplay.Modules.BigWorld.Skill;

public class ReboundSkillEventArgs : BaseSkillEventArgs
{
	public ulong customReboundId;

	public HeroReboundBehaviorData.ReboundType reboundType;

	public CollisionInfo collisionInfo;

	public EntityHandle attacker;
}
