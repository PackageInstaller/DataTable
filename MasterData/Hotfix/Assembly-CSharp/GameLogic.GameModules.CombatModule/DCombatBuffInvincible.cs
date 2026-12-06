namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffInvincible : DCombatBuff
{
	public int level;

	public float range;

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
		range = ((_buffData.floatParam[0] == 0f) ? 360f : _buffData.floatParam[0]);
		_core.invincibleBuffs.Add(this);
	}

	public override void Cancel()
	{
		_core.invincibleBuffs.Remove(this);
	}
}
