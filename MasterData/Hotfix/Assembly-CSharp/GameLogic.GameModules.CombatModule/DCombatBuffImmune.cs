namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffImmune : DCombatBuff
{
	protected override void Start()
	{
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void Trigger()
	{
		_core.immuneBuffs.Add(this);
	}

	public override void Cancel()
	{
		_core.immuneBuffs.Remove(this);
	}
}
