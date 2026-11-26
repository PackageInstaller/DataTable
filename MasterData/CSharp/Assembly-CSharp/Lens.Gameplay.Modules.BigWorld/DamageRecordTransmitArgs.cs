namespace Lens.Gameplay.Modules.BigWorld;

public class DamageRecordTransmitArgs : BaseTransmitArgs
{
	public ECampType damagedCamp;

	public float damage;

	public override void OnReset()
	{
		damage = 0f;
		base.OnReset();
	}
}
