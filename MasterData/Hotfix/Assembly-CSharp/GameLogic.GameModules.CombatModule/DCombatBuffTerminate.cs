namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffTerminate : DCombatBuff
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
		_core.Self.ConfirmSpecialHarm(_core.Hp, this, fromBuff: true, continueBuff: false, in_showDamageText: false);
	}
}
