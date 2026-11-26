namespace Lens.Gameplay.Modules.BigWorld;

public class EffectShowOrHideArgs : BaseTransmitArgs
{
	public int effectId;

	public bool isShow;

	public override void OnReset()
	{
		isShow = false;
		effectId = -1;
	}
}
