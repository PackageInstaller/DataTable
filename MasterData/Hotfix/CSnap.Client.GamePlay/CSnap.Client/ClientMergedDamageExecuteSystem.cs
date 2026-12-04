using System.Collections.Generic;
using CSnap.CPURaster;
using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientMergedDamageExecuteSystem : SystemBase, IExecuteSystem, ISystem
{
	public void Execute()
	{
		World world = GetWorld();
		ClientMergeDamageNotifySingletonComponent singletonComponent = world.GetSingletonComponent<ClientMergeDamageNotifySingletonComponent>();
		if (singletonComponent == null)
		{
			return;
		}
		foreach (var (id, damageInfo) in singletonComponent.MergeDamageMap)
		{
			Entity entity = world.GetEntity(id);
			if (entity != null)
			{
				bool isVisible = !(entity.GetEntityActor<TPSBaseEntityActorClient>() is ICPURasterDynamicOccludee { IsRegisterInCPURaster: not false } iCPURasterDynamicOccludee) || iCPURasterDynamicOccludee.DepthTestResult;
				entity.GetComponent<BaseCombatActorComponent>().BaseCombatActor?.TakeDamage_Client(damageInfo, isVisible);
			}
		}
		CommonObjectPool.Instance().RecycleContainerAllToPool(singletonComponent.MergeDamageMap);
	}
}
