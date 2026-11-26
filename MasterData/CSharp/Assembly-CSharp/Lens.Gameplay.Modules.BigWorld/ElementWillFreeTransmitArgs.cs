namespace Lens.Gameplay.Modules.BigWorld;

public class ElementWillFreeTransmitArgs : BaseTransmitArgs
{
	public IElement Element;

	public override void OnReset()
	{
		base.OnReset();
		Element = null;
	}
}
