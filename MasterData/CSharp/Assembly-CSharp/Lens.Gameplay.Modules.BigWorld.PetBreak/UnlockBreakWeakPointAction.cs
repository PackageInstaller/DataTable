namespace Lens.Gameplay.Modules.BigWorld.PetBreak;

public class UnlockBreakWeakPointAction : EntityAction
{
	public EntityHandle monsterEntityHandle;

	public bool isFinished;

	public override void OnEnter()
	{
		base.OnEnter();
		if (monsterEntityHandle.IsValid())
		{
			monsterEntityHandle.GetEntity<AliveEntity>().data.aliveProperty.SetLockBreakWeakPoint(lockBreakWeakPoint: false);
		}
		isFinished = true;
	}

	public override bool IsFinished()
	{
		return isFinished;
	}

	public override void OnReset()
	{
		if (!isFinished && monsterEntityHandle.IsValid())
		{
			monsterEntityHandle.GetEntity<AliveEntity>().data.aliveProperty.SetLockBreakWeakPoint(lockBreakWeakPoint: false);
		}
		monsterEntityHandle = null;
		isFinished = false;
		base.OnReset();
	}
}
