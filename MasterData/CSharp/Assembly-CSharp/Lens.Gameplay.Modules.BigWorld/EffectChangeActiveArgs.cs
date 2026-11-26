namespace Lens.Gameplay.Modules.BigWorld;

public class EffectChangeActiveArgs : BaseTransmitArgs
{
	public bool isHide;

	public EEffectHiddenType hideType;

	public bool resetHiddenType;

	public EffectChangeActiveArgs Init(bool hide, EEffectHiddenType type, bool reset = false)
	{
		isHide = hide;
		hideType = type;
		resetHiddenType = reset;
		return this;
	}

	public override void OnReset()
	{
		base.OnReset();
	}
}
