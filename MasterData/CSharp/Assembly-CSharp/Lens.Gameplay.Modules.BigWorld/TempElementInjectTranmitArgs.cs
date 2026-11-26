namespace Lens.Gameplay.Modules.BigWorld;

public class TempElementInjectTranmitArgs : BaseTransmitArgs
{
	public IElement element { get; set; }

	public override void OnReset()
	{
		element = null;
		base.OnReset();
	}
}
