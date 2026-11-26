using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class EnemyGroupRelationNode : BattleRelationNode
{
	public ulong UUID { get; private set; }

	protected override void OnDispose()
	{
		UUID = 0uL;
	}

	protected override void OnInit(CommonArgs args)
	{
		UUID = args.GetValue<ulong>("UUID");
	}

	public override void GetOwnEntity(ref List<EntityHandle> refList)
	{
		EnemyGroupUnit enemyGroup = GetEnemyGroup();
		if (enemyGroup == null)
		{
			return;
		}
		foreach (EnemyUnit enemyUnit in enemyGroup.GetEnemyUnitList())
		{
			if (enemyUnit.Entity != null)
			{
				refList.Add(enemyUnit.Entity);
			}
		}
	}

	public EnemyGroupUnit GetEnemyGroup()
	{
		return AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(UUID);
	}
}
