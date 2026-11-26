namespace Lens.Gameplay.Modules.BigWorld;

public class PrefsElementInjectTranmitArgs : BaseTransmitArgs
{
	public enum EStatus
	{
		Inject,
		CancelInject
	}

	public EStatus status { get; set; }

	public IElement element { get; set; }

	public override void OnReset()
	{
		element = null;
		base.OnReset();
	}
}
