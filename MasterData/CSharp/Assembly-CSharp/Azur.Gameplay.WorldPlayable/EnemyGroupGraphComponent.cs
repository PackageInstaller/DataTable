using System.Collections.Generic;
using Azur.Gameplay.WorldGraph;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.WorldPlayable;

public class EnemyGroupGraphComponent : AzurUnitGraphComponent
{
	public override bool TryGetAIIntParam(string param, out int value)
	{
		value = 0;
		if (!(m_Target is EnemyGroupUnit enemyGroupUnit))
		{
			return false;
		}
		EntityHandle monsterEntity = EntityManager.GetMonsterEntity(enemyGroupUnit.GetEntityIDByEnemyIndex(0));
		if (monsterEntity == null || !monsterEntity.IsValid())
		{
			return false;
		}
		MonsterEntity entity = monsterEntity.GetEntity<MonsterEntity>();
		IAzurGraphOwner azurGraphOwner;
		Variable value3;
		if (entity.GetMonsterScene() == EEntityScene.Battle)
		{
			if ((bool)entity.ai && entity.ai.blackboard != null && entity.ai.blackboard.variables != null && entity.ai.blackboard.variables.TryGetValue(param, out var value2) && value2 is Variable<int> variable)
			{
				value = variable.value;
				return true;
			}
		}
		else if (entity.worldData.CurrentBevTreeRID > 0 && AzurWorld.GraphOwnerMgr.GetAzurGraphOwner(entity.worldData.CurrentBevTreeRID, out azurGraphOwner) && azurGraphOwner.GetGraphOwner().blackboard.variables.TryGetValue(param, out value3) && value3 is Variable<int> variable2)
		{
			value = variable2.value;
			return true;
		}
		return false;
	}

	public override bool TryGetBlueprintIntParam(string param, out int value)
	{
		value = 0;
		if (!(m_Target is EnemyGroupUnit enemyGroupUnit))
		{
			return false;
		}
		EntityHandle monsterEntity = EntityManager.GetMonsterEntity(enemyGroupUnit.GetEntityIDByEnemyIndex(0));
		if (monsterEntity == null || !monsterEntity.IsValid())
		{
			return false;
		}
		MonsterEntity entity = monsterEntity.GetEntity<MonsterEntity>();
		if (entity.worldData.CurrentBlueprintID > 0 && AzurWorld.GraphOwnerMgr.GetAzurGraphOwner(entity.worldData.CurrentBlueprintID, out var azurGraphOwner) && azurGraphOwner.GetGraphOwner().blackboard.variables.TryGetValue(param, out var value2) && value2 is Variable<int> variable)
		{
			value = variable.value;
			return true;
		}
		return false;
	}

	protected override bool TryApplyAiParams()
	{
		if (!(m_Target is EnemyGroupUnit enemyGroupUnit))
		{
			return false;
		}
		if (enemyGroupUnit.MaxEnemyCount == 0)
		{
			return true;
		}
		for (int i = 0; i < enemyGroupUnit.MaxEnemyCount; i++)
		{
			EntityHandle monsterEntity = EntityManager.GetMonsterEntity(enemyGroupUnit.GetEntityIDByEnemyIndex(i));
			if (monsterEntity == null || !monsterEntity.IsValid())
			{
				continue;
			}
			MonsterEntity entity = monsterEntity.GetEntity<MonsterEntity>();
			if (entity.GetMonsterScene() == EEntityScene.Battle)
			{
				if (!entity.ai || entity.ai.blackboard == null || entity.ai.blackboard.variables == null)
				{
					continue;
				}
				foreach (KeyValuePair<string, int> item in m_CacheAIParamKv)
				{
					if (entity.ai.blackboard.variables.TryGetValue(item.Key, out var value) && value is Variable<int> variable)
					{
						variable.value = item.Value;
					}
				}
				continue;
			}
			OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
			foreach (KeyValuePair<string, int> item2 in m_CacheAIParamKv)
			{
				overrideParamsData.intOverrideParamDict.set_Item(item2.Key, item2.Value);
			}
			entity.Transmit(ETransmitType.OverrideBevTreeParams, overrideParamsData);
			ClassManager.Free(overrideParamsData);
		}
		return true;
	}

	protected override bool TryApplyBlueprintParams()
	{
		if (!(m_Target is EnemyGroupUnit enemyGroupUnit))
		{
			return false;
		}
		if (enemyGroupUnit.MaxEnemyCount == 0)
		{
			return true;
		}
		for (int i = 0; i < enemyGroupUnit.MaxEnemyCount; i++)
		{
			EntityHandle monsterEntity = EntityManager.GetMonsterEntity(enemyGroupUnit.GetEntityIDByEnemyIndex(i));
			if (monsterEntity == null || !monsterEntity.IsValid())
			{
				continue;
			}
			MonsterEntity entity = monsterEntity.GetEntity<MonsterEntity>();
			OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
			foreach (KeyValuePair<string, int> item in m_CacheBlueprintParamKv)
			{
				overrideParamsData.intOverrideParamDict.set_Item(item.Key, item.Value);
			}
			entity.Transmit(ETransmitType.OverrideBlueprintParam, overrideParamsData);
			ClassManager.Free(overrideParamsData);
		}
		return true;
	}

	protected override void OverrideGraphInitParams(AzurUnitInstanceComponentBase worldUnitComp)
	{
	}
}
