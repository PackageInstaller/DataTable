namespace Lens.Gameplay.Modules.BigWorld;

public class ElementTriggerData_Mount : ElementTriggerDataBase, IElementTrigger_Mount
{
	public int PreMountState { get; set; }

	public int CurrMountState { get; set; }

	public override void OnReset()
	{
		base.OnReset();
		PreMountState = 0;
		CurrMountState = 0;
	}
}
