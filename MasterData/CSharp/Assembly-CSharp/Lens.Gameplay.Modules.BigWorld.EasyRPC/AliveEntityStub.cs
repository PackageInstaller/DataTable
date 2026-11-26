namespace Lens.Gameplay.Modules.BigWorld.EasyRPC;

public class AliveEntityStub : ClientStub
{
	public override ulong Uuid { get; protected set; }

	public override bool IsMainControl()
	{
		if (!(GetOwner() is AliveEntity aliveEntity))
		{
			return false;
		}
		return aliveEntity.data.isMainControl;
	}

	public override object GetOwner()
	{
		return EntityManager.GetAliveEntityByUUID(Uuid)?.GetEntity<AliveEntity>();
	}
}
