namespace Lens.Gameplay.Modules.BigWorld;

public class CreateMonsterTransmitArgs : BaseTransmitArgs
{
	public EntityManager.CreateMonsterData createMonsterData;

	public override void OnReset()
	{
		createMonsterData = default;
		base.OnReset();
	}
}
