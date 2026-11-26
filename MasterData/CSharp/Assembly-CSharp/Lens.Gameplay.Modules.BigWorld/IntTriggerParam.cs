namespace Lens.Gameplay.Modules.BigWorld;

public class IntTriggerParam : BaseTriggerParams
{
	public int IntParam { get; set; }

	public override void OnReset()
	{
		base.OnReset();
		IntParam = 0;
	}
}
