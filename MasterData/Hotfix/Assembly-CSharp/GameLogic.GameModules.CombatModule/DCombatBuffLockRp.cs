namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffLockRp : DCombatBuff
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
		_core.Self.lockRpBuffs.Add(this);
	}

	public override void Cancel()
	{
		_core.Self.lockRpBuffs.Remove(this);
	}
}
