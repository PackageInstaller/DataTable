using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public class EEPChangeBehaviorTreeAction : EEPEntityGroupAction
{
	protected override void OnExecute()
	{
		base.OnExecute();
		EEPChangeBehaviorTreeActionData configEEPData = GetConfigEEPData<EEPChangeBehaviorTreeActionData>();
		if (configEEPData == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		bool flag = InitActionEntities(configEEPData, list);
		AzurCollectionPool<List<int>, int>.Release(list);
		if (!flag)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		SetStatus(ECommonActionStatus.Running);
		TryChangeBehaviorTree();
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		TryChangeBehaviorTree();
	}

	private bool HaveAllInGroupBehavior()
	{
		foreach (int entityId in m_EntityIdList)
		{
			MonsterEntity entity = EntityManager.GetAliveEntity(entityId).GetEntity<MonsterEntity>();
			if (entity != null && !entity.data.BelongUnit.IsInGroupBehavior)
			{
				return false;
			}
		}
		return true;
	}

	private void TryChangeBehaviorTree()
	{
		if (!HaveAllInGroupBehavior())
		{
			return;
		}
		EEPChangeBehaviorTreeActionData configEEPData = GetConfigEEPData<EEPChangeBehaviorTreeActionData>();
		if (configEEPData == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		bool flag = false;
		foreach (int entityId in m_EntityIdList)
		{
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(entityId);
			if (aliveEntity == null)
			{
				Debug.LogError($"Not found entity: {entityId}");
				continue;
			}
			WorldEntity entity = aliveEntity.GetEntity<WorldEntity>();
			if (entity == null)
			{
				continue;
			}
			int behaviorTreeId = TDWorldMonsterAiMapTable.GetBehaviorTreeId(entity.worldData.unitConfig.id, configEEPData.behaviorTreeKey);
			if (behaviorTreeId == 0)
			{
				flag = true;
				continue;
			}
			CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
			commonArgs.SetValue("BevTreeId", behaviorTreeId);
			entity.Transmit(ETransmitType.SetWorldAIBevTree, commonArgs);
			commonArgs.Free();
			if (configEEPData.blackboardOverrideParams == null)
			{
				continue;
			}
			OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
			foreach (BlackboardOverrideParam blackboardOverrideParam in configEEPData.blackboardOverrideParams)
			{
				switch (blackboardOverrideParam.paramType)
				{
				case BlackboardOverrideParamType.Int:
					overrideParamsData.intOverrideParamDict.set_Item(blackboardOverrideParam.paramName, blackboardOverrideParam.intValue);
					entity.worldData.PropertyVariable.SetRuntimeData(blackboardOverrideParam.paramName, blackboardOverrideParam.intValue);
					break;
				case BlackboardOverrideParamType.Float:
					overrideParamsData.floatOverrideParamDict.set_Item(blackboardOverrideParam.paramName, blackboardOverrideParam.floatValue);
					entity.worldData.PropertyVariable.SetRuntimeData(blackboardOverrideParam.paramName, blackboardOverrideParam.floatValue);
					break;
				case BlackboardOverrideParamType.Bool:
					overrideParamsData.boolOverrideParamDict.set_Item(blackboardOverrideParam.paramName, blackboardOverrideParam.boolValue);
					entity.worldData.PropertyVariable.SetRuntimeData(blackboardOverrideParam.paramName, blackboardOverrideParam.boolValue);
					break;
				case BlackboardOverrideParamType.String:
					overrideParamsData.stringOverrideParamDict.set_Item(blackboardOverrideParam.paramName, blackboardOverrideParam.stringValue);
					entity.worldData.PropertyVariable.SetRuntimeData(blackboardOverrideParam.paramName, blackboardOverrideParam.stringValue);
					break;
				case BlackboardOverrideParamType.Vector3:
					overrideParamsData.v3OverrideParamDict.set_Item(blackboardOverrideParam.paramName, blackboardOverrideParam.vector3Value);
					entity.worldData.PropertyVariable.SetRuntimeData(blackboardOverrideParam.paramName, blackboardOverrideParam.vector3Value);
					break;
				case BlackboardOverrideParamType.FilterGroup:
				{
					List<int> entityIDList = null;
					if (m_FindEntity.GetEntity(blackboardOverrideParam.filterGroup, ref entityIDList) || entityIDList.Count == 0)
					{
						overrideParamsData.listIntOverrideParamDict.set_Item(blackboardOverrideParam.paramName, entityIDList);
						entity.worldData.PropertyVariable.SetRuntimeData(blackboardOverrideParam.paramName, entityIDList);
					}
					break;
				}
				}
			}
			ClassManager.Free(overrideParamsData);
		}
		if (flag)
		{
			SetStatus(ECommonActionStatus.Fail);
		}
		else
		{
			SetStatus(ECommonActionStatus.Success);
		}
	}
}
