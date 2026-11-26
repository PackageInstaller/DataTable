namespace Lens.Gameplay.Modules.BigWorld.PetBreak;

public class LockBreakWeakPointAction : EntityAction
{
	public EntityHandle monsterEntityHandle;

	public override void OnEnter()
	{
		base.OnEnter();
		if (monsterEntityHandle.IsValid())
		{
			monsterEntityHandle.GetEntity<AliveEntity>().data.aliveProperty.SetLockBreakWeakPoint(lockBreakWeakPoint: true);
		}
	}

	public override bool IsFinished()
	{
		return true;
	}

	public override void OnReset()
	{
		base.OnReset();
		monsterEntityHandle = null;
	}
}
