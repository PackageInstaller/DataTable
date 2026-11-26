using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("KiBo")]
[Description("尝试申请cost，如果cost值不够，如果选择持续申请，则会申请直到cost足够后返回成功，否则立即返回当前申请结果")]
[Name("申请cost", 0)]
public class RequestKiboCost : ActionTask
{
	[Name("奇波索引", 0)]
	public BBParameter<int> cardIdx;

	[Name("是否持续申请", 0)]
	public bool continueRequest;

	protected override void OnUpdate()
	{
		if (cardIdx.value < 0)
		{
			EndAction(success: false);
		}
		if (continueRequest)
		{
			bool flag = false;
			switch (KiboDuelAPI.kiboDuelType)
			{
			case ClientKiboDuelType.KiboDuel_PVE:
			{
				AliveProperty aliveProperty = BattleManager.kiBoFieldEntity.GetEntity<KiBoFieldEntity>().data.redPlayer.GetEntity<AliveEntity>().data.aliveProperty;
				if (aliveProperty == null)
				{
					EndAction(success: false);
				}
				else
				{
					flag = aliveProperty.RequestKiBoCost(cardIdx.value);
				}
				break;
			}
			case ClientKiboDuelType.NestCoop_PVE:
				flag = entity.GetEntity<KiBoAIFriendEntity>().data.kiBoAICardProperty.CheckCostIsEnough(cardIdx.value);
				break;
			case ClientKiboDuelType.KiboRing_PVE:
			{
				KiBoRingPlayerCardGroup.ECostCheckState eCostCheckState;
				if (entity.entity.data.entityType == EEntityType.Hero)
				{
					KiBoRingPlayerCardGroup playerCardGroup = KiboDuelAPI.GetPlayerCardGroup();
					if (playerCardGroup == null)
					{
						MJLog.LogError("[KIBO_COST_TRACE][RequestKiboCost] GetPlayerCardGroup() is null. cardIdx={0}, kiboDuelType={1}", cardIdx.value, KiboDuelAPI.kiboDuelType, ELogModule.KiboArena);
						EndAction(success: false);
						return;
					}
					eCostCheckState = playerCardGroup.CheckCostState(cardIdx.value);
				}
				else
				{
					KiBoRingSimulatorCardGroup redKiBoRingSimulatorCardGroup = AzurWorld.kiboRingSimulatorSceneMgr.redKiBoRingSimulatorCardGroup;
					if (redKiBoRingSimulatorCardGroup == null)
					{
						MJLog.LogError("[KIBO_COST_TRACE][RequestKiboCost] redKiBoRingSimulatorCardGroup is null. cardIdx={0}, kiboDuelType={1}", cardIdx.value, KiboDuelAPI.kiboDuelType, ELogModule.KiboArena);
						EndAction(success: false);
						return;
					}
					eCostCheckState = redKiBoRingSimulatorCardGroup.CheckCostState(cardIdx.value);
				}
				if (eCostCheckState == KiBoRingPlayerCardGroup.ECostCheckState.CardNotFound)
				{
					EndAction(success: false);
					return;
				}
				flag = eCostCheckState == KiBoRingPlayerCardGroup.ECostCheckState.Enough;
				break;
			}
			}
			if (flag)
			{
				EndAction(success: true);
			}
			return;
		}
		switch (KiboDuelAPI.kiboDuelType)
		{
		case ClientKiboDuelType.KiboDuel_PVE:
		{
			AliveProperty aliveProperty2 = BattleManager.kiBoFieldEntity.GetEntity<KiBoFieldEntity>().data.redPlayer.GetEntity<AliveEntity>().data.aliveProperty;
			if (aliveProperty2 == null)
			{
				EndAction(success: false);
			}
			else
			{
				EndAction(aliveProperty2.RequestKiBoCost(cardIdx.value));
			}
			break;
		}
		case ClientKiboDuelType.NestCoop_PVE:
			EndAction(entity.GetEntity<KiBoAIFriendEntity>().data.kiBoAICardProperty.CheckCostIsEnough(cardIdx.value));
			break;
		case ClientKiboDuelType.KiboRing_PVE:
		{
			bool flag2 = false;
			flag2 = ((entity.entity.data.entityType != EEntityType.Hero) ? AzurWorld.kiboRingSimulatorSceneMgr.redKiBoRingSimulatorCardGroup.CheckCostIsEnough(cardIdx.value) : KiboDuelAPI.GetPlayerCardGroup().CheckCostIsEnough(cardIdx.value));
			EndAction(flag2);
			break;
		}
		case ClientKiboDuelType.KiboDuel_PVP:
		case ClientKiboDuelType.NestCoop_PVP:
			break;
		}
	}
}
