namespace Lens.Gameplay.Modules.BigWorld;

public class ElementTriggerData_Element : ElementTriggerDataBase, IElementTrigger_Element
{
	public int ElementConfigID { get; set; }

	public override void OnReset()
	{
		base.OnReset();
		ElementConfigID = 0;
	}
}
