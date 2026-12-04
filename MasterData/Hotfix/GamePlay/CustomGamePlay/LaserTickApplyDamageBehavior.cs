using CSnap.Core;
using Entitas;
using GamePlay;

namespace CustomGamePlay;

[GenerateTemplate]
[LaserBehaviorType(ELaserBehaviorType.TickBehavior, 1)]
public class LaserTickApplyDamageBehavior : LaserTickBehaviorBase
{
	public override void DoTick()
	{
		if (OwnerWorld == null || OwnerEntity == null)
		{
			return;
		}
		LaserDataComponent component = OwnerEntity.GetComponent<LaserDataComponent, Game>();
		if (TickParamA == null || TickParamA.Count < 1)
		{
			return;
		}
		float damageNum = (float)TickParamA[0] / 1000f;
		EntityIdentity entityIdentity = OwnerEntity.ID;
		for (int i = 0; i < component.ImpactHelpList.Count; i++)
		{
			ImpactInfo impactInfo = component.ImpactHelpList[i];
			Entity entity = OwnerWorld.GetEntity(impactInfo.HitEntityId);
			if (entity == null || !entity.HasTag(36))
			{
				continue;
			}
			if (entityIdentity.Usage == EEntityUsage.ClientOnly)
			{
				if (component.NetOwnerID == OwnerWorld.GetSingletonComponent<ReplicatedSessionComponent>().PlayerId)
				{
					ApplyPointDamageInfo takeDamageInfo = ApplyPointDamageInfo.SpawnNew_ApplyPointDamageInfo(impactInfo, impactInfo.HitEntityId, component.OwnerId, damageNum, EDamageWay.EntityLaser, OwnerEntity.ID, -1);
					GamePlayStaticUtils.ApplyDamageTo(OwnerWorld, takeDamageInfo);
				}
			}
			else if (entityIdentity.Usage == EEntityUsage.Replicated && OwnerWorld.IsRunningDedicatedServer())
			{
				ApplyPointDamageInfo takeDamageInfo2 = ApplyPointDamageInfo.SpawnNew_ApplyPointDamageInfo(impactInfo, impactInfo.HitEntityId, component.OwnerId, damageNum, EDamageWay.EntityLaser, OwnerEntity.ID, -1);
				GamePlayStaticUtils.ApplyDamageTo(OwnerWorld, takeDamageInfo2);
			}
		}
	}
}
