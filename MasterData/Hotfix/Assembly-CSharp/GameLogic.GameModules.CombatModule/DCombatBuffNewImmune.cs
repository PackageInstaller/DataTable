namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffNewImmune : DCombatBuff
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
		_core.newimmuneBuffs.Add(this);
	}

	public override void Cancel()
	{
		_core.newimmuneBuffs.Remove(this);
	}
}
