namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffPenetration : DCombatBuff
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
		_core.layerApplied.Add(21);
		_core.ApplyLayer();
	}

	public override void Cancel()
	{
		_core.layerApplied.Remove(21);
		_core.ApplyLayer();
		_core.Self.PushOut();
	}
}
