namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffLockHp : DCombatBuff
{
	public int lockType;

	protected override void Start()
	{
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void Trigger()
	{
		lockType = _buffData.intParam[0];
		_core.lockHpBuffs.Add(this);
	}

	public override void Cancel()
	{
		_core.lockHpBuffs.Remove(this);
	}
}
