using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class PlayerRelationNode : BattleRelationNode
{
	public ulong PlayerId { get; private set; }

	protected override void OnDispose()
	{
		PlayerId = 0uL;
	}

	protected override void OnInit(CommonArgs args)
	{
		PlayerId = args.GetValue<ulong>("UUID");
	}

	public override void GetOwnEntity(ref List<EntityHandle> refList)
	{
		EntityHandle playerEntity = AzurWorld.playerMgr.myPlayerData.playerEntity;
		if (playerEntity == null || !playerEntity.IsValid())
		{
			return;
		}
		foreach (EntityHandle childEntity in playerEntity.GetEntity<PlayerEntity>().data.childEntities)
		{
			refList.Add(childEntity);
		}
	}
}
