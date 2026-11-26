namespace Lens.Gameplay.Modules.BigWorld;

public class EnterWeakStateTransmitArgs : BaseTransmitArgs
{
	public EntityHandle attacker;

	public override void OnReset()
	{
		base.OnReset();
		attacker = null;
	}
}
