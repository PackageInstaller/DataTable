namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffGhostInvincible : DCombatBuff
{
	public int level;

	protected override void Start()
	{
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void Trigger()
	{
		level = _buffData.intParam[0];
		_core.ghostInvincibleBuffs.Add(this);
	}

	public override void Cancel()
	{
		_core.ghostInvincibleBuffs.Remove(this);
	}
}
