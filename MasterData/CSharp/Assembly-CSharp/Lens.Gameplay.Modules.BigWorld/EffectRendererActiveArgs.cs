namespace Lens.Gameplay.Modules.BigWorld;

public class EffectRendererActiveArgs : BaseTransmitArgs
{
	public string rendererName;

	public bool active;

	public override void OnReset()
	{
		rendererName = string.Empty;
		active = false;
	}
}
