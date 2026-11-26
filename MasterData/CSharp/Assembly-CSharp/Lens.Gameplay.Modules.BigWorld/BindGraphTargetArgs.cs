namespace Lens.Gameplay.Modules.BigWorld;

public class BindGraphTargetArgs : BaseTransmitArgs
{
	public IGraphTarget target;

	public override void OnReset()
	{
		target = null;
		base.OnReset();
	}
}
