namespace Lens.Gameplay.Modules.BigWorld;

public class ChangeEntityFadeArgs : BaseTransmitArgs
{
	public float fadeValue;

	public override void OnReset()
	{
		fadeValue = 0f;
	}
}
