using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("KiBo")]
[Description("Cost满足数值(小于等于)")]
[Name("Cost满足数值", 0)]
public class CostCheck : ActionTask
{
	[Name("cost数值", 0)]
	public BBParameter<int> cost = 0;

	protected override string info
	{
		get
		{
			if (agent is GraphOwner { isRunning: not false })
			{
				switch (KiboDuelAPI.kiboDuelType)
				{
				case ClientKiboDuelType.KiboDuel_PVE:
					if (BattleManager.kiBoFieldEntity != null && BattleManager.kiBoFieldEntity.GetEntity<KiBoFieldEntity>().data.redPlayer != null)
					{
						return $"Cost 当前为{BattleManager.kiBoFieldEntity.GetEntity<KiBoFieldEntity>().data.redPlayer.GetEntity<AliveEntity>().data.aliveProperty.cost} 要达到{cost}";
					}
					break;
				case ClientKiboDuelType.NestCoop_PVE:
					return $"Cost 当前为{entity?.GetEntity<KiBoAIFriendEntity>().data.aliveProperty.cost} 要达到{cost}";
				case ClientKiboDuelType.KiboRing_PVE:
					if (entity.entity.data.entityType == EEntityType.Hero)
					{
						return $"Cost 当前为{KiboDuelAPI.GetPlayerCardGroup().GetCurCost()} 要达到{cost}";
					}
					return $"Cost 当前为{AzurWorld.kiboRingSimulatorSceneMgr?.redKiBoRingSimulatorCardGroup?.GetCurCost()} 要达到{cost}";
				}
			}
			return "Cost满足数值";
		}
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		float num = 0f;
		switch (KiboDuelAPI.kiboDuelType)
		{
		case ClientKiboDuelType.KiboDuel_PVE:
			num = BattleManager.kiBoFieldEntity.GetEntity<KiBoFieldEntity>().data.redPlayer.GetEntity<AliveEntity>().data.aliveProperty.cost;
			break;
		case ClientKiboDuelType.NestCoop_PVE:
			num = entity.GetEntity<KiBoAIFriendEntity>().data.aliveProperty.cost;
			break;
		case ClientKiboDuelType.KiboRing_PVE:
			num = ((entity.entity.data.entityType != EEntityType.Hero) ? ((float)AzurWorld.kiboRingSimulatorSceneMgr.redKiBoRingSimulatorCardGroup.GetCurCost()) : ((float)KiboDuelAPI.GetPlayerCardGroup().GetCurCost()));
			break;
		}
		if ((float)cost.value <= num)
		{
			EndAction(success: true);
		}
	}
}
