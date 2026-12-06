namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffShieldPointSet : DCombatBuff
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
		int num = _buffData.intParam[0];
		if (_core.ShieldPoint > 0)
		{
			_core.RemoveAllShieldPointShell();
			_core.EarnShieldPoint(num - _core.ShieldPoint);
		}
	}
}
