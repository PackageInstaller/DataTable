namespace Lens.Gameplay.Modules.BigWorld;

public class CreateSwitchPlayerEffectArgs : BaseTransmitArgs
{
	public string effectName;

	public int entityId;

	public float effectTime;

	public override void OnReset()
	{
		effectName = null;
		entityId = 0;
		effectTime = 0f;
		base.OnReset();
	}
}
