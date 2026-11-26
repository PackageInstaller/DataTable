using System.Collections.Generic;
using Azur.Gameplay.WorldGraph;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.Azur.Playable;

public class PlayableObjectGraphComponent : BaseObjectComponent
{
	private Dictionary<string, int> m_CacheAIParamKv = new Dictionary<string, int>();

	protected Dictionary<string, int> m_CacheBlueprintParamKv = new Dictionary<string, int>();

	protected override void OnDispose()
	{
		base.OnDispose();
		m_CacheAIParamKv.Clear();
		m_CacheBlueprintParamKv.Clear();
	}

	protected override void OnEntityCreated(PlayableObject playableObject)
	{
		base.OnEntityCreated(playableObject);
		ApplyAIParam();
		ApplyBlueprintParam();
	}

	protected override void OnEnemyGroupAllEnemyCreated(EnemyGroupUnit enemyGroupUnit)
	{
		base.OnEnemyGroupAllEnemyCreated(enemyGroupUnit);
		ApplyAIParam();
		ApplyBlueprintParam();
	}

	protected override void OnEnemyGroupStatusChange(PlayableObject playableObject, PlayableObject.EnemyGroupStatus status)
	{
		base.OnEnemyGroupStatusChange(playableObject, status);
		ApplyAIParam();
		ApplyBlueprintParam();
	}

	public void SetAIIntParam(string param, int value)
	{
		m_CacheAIParamKv.set_Item(param, value);
		ApplyAIParam();
	}

	public int GetAIIntParam(string param)
	{
		if (BelongObject.IsEnemyGroup())
		{
			if (BelongObject.enemyGroup == null)
			{
				return 0;
			}
			EntityHandle monsterEntity = EntityManager.GetMonsterEntity(BelongObject.enemyGroup.GetEntityIDByEnemyIndex(0));
			if (monsterEntity == null || !monsterEntity.IsValid())
			{
				return 0;
			}
			MonsterEntity entity = monsterEntity.GetEntity<MonsterEntity>();
			IAzurGraphOwner azurGraphOwner;
			Variable value2;
			if (entity.GetMonsterScene() == EEntityScene.Battle)
			{
				if ((bool)entity.ai && entity.ai.blackboard != null && entity.ai.blackboard.variables != null && entity.ai.blackboard.variables.TryGetValue(param, out var value) && value is Variable<int> variable)
				{
					return variable.value;
				}
			}
			else if (entity.worldData.CurrentBevTreeRID > 0 && AzurWorld.GraphOwnerMgr.GetAzurGraphOwner(entity.worldData.CurrentBevTreeRID, out azurGraphOwner) && azurGraphOwner.GetGraphOwner().blackboard.variables.TryGetValue(param, out value2) && value2 is Variable<int> variable2)
			{
				return variable2.value;
			}
		}
		else
		{
			if (BelongObject.entity == null)
			{
				return 0;
			}
			if (BelongObject.entity.worldData.CurrentBevTreeRID > 0 && AzurWorld.GraphOwnerMgr.GetAzurGraphOwner(BelongObject.entity.worldData.CurrentBevTreeRID, out var azurGraphOwner2) && azurGraphOwner2.GetGraphOwner().blackboard.variables.TryGetValue(param, out var value3) && value3 is Variable<int> variable3)
			{
				return variable3.value;
			}
		}
		return 0;
	}

	public void SetBlueprintIntParam(string param, int value)
	{
		m_CacheBlueprintParamKv.set_Item(param, value);
		ApplyBlueprintParam();
	}

	public int GetBlueprintIntParam(string param)
	{
		if (BelongObject.IsEnemyGroup())
		{
			if (BelongObject.enemyGroup == null)
			{
				return 0;
			}
			EntityHandle monsterEntity = EntityManager.GetMonsterEntity(BelongObject.enemyGroup.GetEntityIDByEnemyIndex(0));
			if (monsterEntity == null || !monsterEntity.IsValid())
			{
				return 0;
			}
			MonsterEntity entity = monsterEntity.GetEntity<MonsterEntity>();
			if (entity.GetMonsterScene() == EEntityScene.Battle)
			{
				return 0;
			}
			if (entity.worldData.CurrentBlueprintID > 0 && AzurWorld.GraphOwnerMgr.GetAzurGraphOwner(entity.worldData.CurrentBlueprintID, out var azurGraphOwner) && azurGraphOwner.GetGraphOwner().blackboard.variables.TryGetValue(param, out var value) && value is Variable<int> variable)
			{
				return variable.value;
			}
		}
		else
		{
			if (BelongObject.entity == null)
			{
				return 0;
			}
			if (BelongObject.entity.worldData.CurrentBlueprintID > 0 && AzurWorld.GraphOwnerMgr.GetAzurGraphOwner(BelongObject.entity.worldData.CurrentBlueprintID, out var azurGraphOwner2) && azurGraphOwner2.GetGraphOwner().blackboard.variables.TryGetValue(param, out var value2) && value2 is Variable<int> variable2)
			{
				return variable2.value;
			}
		}
		return 0;
	}

	private void ApplyAIParam()
	{
		if (m_CacheAIParamKv.Count == 0)
		{
			return;
		}
		if (BelongObject.IsEnemyGroup())
		{
			if (BelongObject.enemyGroup == null || BelongObject.enemyGroup.MaxEnemyCount == 0)
			{
				return;
			}
			for (int i = 0; i < BelongObject.enemyGroup.MaxEnemyCount; i++)
			{
				EntityHandle monsterEntity = EntityManager.GetMonsterEntity(BelongObject.enemyGroup.GetEntityIDByEnemyIndex(i));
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
		}
		else
		{
			if (BelongObject.entity == null)
			{
				return;
			}
			OverrideParamsData overrideParamsData2 = ClassManager.Get<OverrideParamsData>();
			foreach (KeyValuePair<string, int> item3 in m_CacheAIParamKv)
			{
				overrideParamsData2.intOverrideParamDict.set_Item(item3.Key, item3.Value);
			}
			BelongObject.entity.Transmit(ETransmitType.OverrideBevTreeParams, overrideParamsData2);
			ClassManager.Free(overrideParamsData2);
		}
	}

	private void ApplyBlueprintParam()
	{
		if (m_CacheBlueprintParamKv.Count == 0)
		{
			return;
		}
		if (BelongObject.IsEnemyGroup())
		{
			if (BelongObject.enemyGroup == null || BelongObject.enemyGroup.MaxEnemyCount == 0)
			{
				return;
			}
			for (int i = 0; i < BelongObject.enemyGroup.MaxEnemyCount; i++)
			{
				EntityHandle monsterEntity = EntityManager.GetMonsterEntity(BelongObject.enemyGroup.GetEntityIDByEnemyIndex(i));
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
					foreach (KeyValuePair<string, int> item in m_CacheBlueprintParamKv)
					{
						if (entity.ai.blackboard.variables.TryGetValue(item.Key, out var value) && value is Variable<int> variable)
						{
							variable.value = item.Value;
						}
					}
					continue;
				}
				OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
				foreach (KeyValuePair<string, int> item2 in m_CacheBlueprintParamKv)
				{
					overrideParamsData.intOverrideParamDict.set_Item(item2.Key, item2.Value);
				}
				entity.Transmit(ETransmitType.OverrideBlueprintParam, overrideParamsData);
				ClassManager.Free(overrideParamsData);
			}
		}
		else
		{
			if (BelongObject.entity == null)
			{
				return;
			}
			OverrideParamsData overrideParamsData2 = ClassManager.Get<OverrideParamsData>();
			foreach (KeyValuePair<string, int> item3 in m_CacheBlueprintParamKv)
			{
				overrideParamsData2.intOverrideParamDict.set_Item(item3.Key, item3.Value);
			}
			BelongObject.entity.Transmit(ETransmitType.OverrideBlueprintParam, overrideParamsData2);
			ClassManager.Free(overrideParamsData2);
		}
	}
}
