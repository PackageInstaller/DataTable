namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffSwitchCombater : DCombatBuff
{
	protected override void Start()
	{
	}

	protected override void Trigger()
	{
		if (_instigator?.combater == null)
		{
			return;
		}
		DCombatTeam team = _instigator.combater.Team;
		if (team == null)
		{
			return;
		}
		for (int i = 1; i <= 2; i++)
		{
			DCombater combaterInQueue = team.GetCombaterInQueue(i);
			if (combaterInQueue == _instigator.combater && combaterInQueue.BindChar != null && !combaterInQueue.InManual && combaterInQueue.Alive)
			{
				_core.Self.RequestSwitch(team.ID, i);
			}
		}
	}
}
