using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld.EasyRPC;

public class EnemyGroupStub : ClientStub
{
	public override ulong Uuid { get; protected set; }

	public override bool IsMainControl()
	{
		return AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(Uuid).IsObjectControled;
	}

	public override object GetOwner()
	{
		return AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(Uuid);
	}
}
