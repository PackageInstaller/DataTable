namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffAttackCombo : DCombatBuff
{
	public int skill;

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
		skill = _buffData.intParam[0];
		range = ((_buffData.floatParam[0] == 0f) ? 360f : _buffData.floatParam[0]);
		_core.attackComboBuffs.Add(this);
	}

	public override void Cancel()
	{
		_core.attackComboBuffs.Remove(this);
	}
}
