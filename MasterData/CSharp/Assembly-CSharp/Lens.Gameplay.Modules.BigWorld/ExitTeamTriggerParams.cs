namespace Lens.Gameplay.Modules.BigWorld;

public class ExitTeamTriggerParams : BaseTriggerParams
{
	public int id;

	public override void OnReset()
	{
		base.OnReset();
		id = 0;
	}
}
