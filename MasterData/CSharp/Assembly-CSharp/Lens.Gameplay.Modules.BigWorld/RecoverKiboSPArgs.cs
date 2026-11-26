namespace Lens.Gameplay.Modules.BigWorld;

public class RecoverKiboSPArgs : BaseTransmitArgs
{
	public bool isAttacker;

	public float recoverSp;

	public float level;

	public float damage;

	public float baseDamage;

	public override void OnReset()
	{
		base.OnReset();
		isAttacker = false;
		recoverSp = 0f;
		level = 0f;
		damage = 0f;
		baseDamage = 0f;
	}
}
