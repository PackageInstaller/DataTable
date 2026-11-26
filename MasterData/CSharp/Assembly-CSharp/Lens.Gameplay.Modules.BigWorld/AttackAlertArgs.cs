namespace Lens.Gameplay.Modules.BigWorld;

public class AttackAlertArgs : BaseEventArgs
{
	public EAttackAlertType attackAlertType;

	public new int entityId;

	public EntityHandle entity;

	public override void OnReset()
	{
		base.OnReset();
		entity = null;
	}
}
