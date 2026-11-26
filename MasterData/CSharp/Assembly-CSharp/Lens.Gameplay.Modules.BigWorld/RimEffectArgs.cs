namespace Lens.Gameplay.Modules.BigWorld;

public class RimEffectArgs : BaseTransmitArgs
{
	public bool enable;

	public float fadeTime;

	public float lightTime;

	public float blackTime;

	public float minValue;

	public float maxValue;

	public float power;

	public override void OnReset()
	{
		enable = false;
		fadeTime = 0f;
		lightTime = 0f;
		blackTime = 0f;
		minValue = 0f;
		maxValue = 0f;
		power = 0f;
	}
}
