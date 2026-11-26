using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Azur.Gameplay.WorldAbility;
using Azur.Gameplay.WorldGraph.AzurGraphOwner;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class EnemyGroupAIComponent : AzurUnitComponent
{
	private int m_AIConfigID;

	private GameObject m_AIObject;

	private int m_GroupOwnerID;

	private bool m_IsCreateAI;

	public EnemyGroupUnit BelongGroup => (EnemyGroupUnit)m_Target;

	protected override void OnCreate()
	{
		int aIConfigID = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(BelongGroup.GroupID).enemyGroupAI;
		if (BelongGroup.ObjType == FightObjType.FOMonster)
		{
			TDWorldmap data = TDWorldmapTable.GetData(BelongGroup.ObjID, BelongGroup.WorldID);
			if (data != null && data.aiTree > 0)
			{
				aIConfigID = data.aiTree;
			}
		}
		m_AIConfigID = aIConfigID;
		BelongGroup.EventOnAllEnemyCreated.Add(OnEnemyEntityAllCreated);
		BelongGroup.EventOnEnemyRemoved.Add(OnEnemyEntityRemoved);
	}

	protected override void OnDispose()
	{
		BelongGroup.EventOnAllEnemyCreated.Remove(OnEnemyEntityAllCreated);
		BelongGroup.EventOnEnemyRemoved.Remove(OnEnemyEntityRemoved);
		StopAI();
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
		if (m_GroupOwnerID != 0)
		{
			AzurWorld.GraphOwnerMgr.Update(m_GroupOwnerID, deltaTime);
		}
	}

	public bool SetParam(Variable param)
	{
		if (m_GroupOwnerID != 0)
		{
			return false;
		}
		AzurWorld.GraphOwnerMgr.SetExposedParameterValueToVariable(m_GroupOwnerID, param.name, param);
		return true;
	}

	public void RefreshGroupAI()
	{
		bool flag = CanOpenGroupAI();
		if (flag != m_IsCreateAI)
		{
			if (flag)
			{
				StartAI();
			}
			else
			{
				StopAI();
			}
		}
	}

	public bool CanOpenGroupAI()
	{
		if (!BelongGroup.IsAllEnemyEntityCreated())
		{
			return false;
		}
		for (int i = 0; i < BelongGroup.CurrentEnemyCount; i++)
		{
			if (!BelongGroup.GetEnemyUnitBySlotIndex(i).IsInGroupBehavior)
			{
				return false;
			}
		}
		return true;
	}

	private bool StartAI()
	{
		if (m_GroupOwnerID != 0)
		{
			return false;
		}
		CreateAI();
		return true;
	}

	private bool StopAI()
	{
		if (m_GroupOwnerID == 0)
		{
			return false;
		}
		AzurWorld.GraphOwnerMgr.StopGraphOwner(m_GroupOwnerID);
		m_GroupOwnerID = 0;
		m_IsCreateAI = false;
		Object.DestroyImmediate(m_AIObject);
		m_AIObject = null;
		return true;
	}

	private void CreateAI()
	{
		if (!m_IsCreateAI && m_AIConfigID != 0 && !(TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetData(m_AIConfigID) == null))
		{
			m_IsCreateAI = true;
			if (m_AIObject == null)
			{
				m_AIObject = new GameObject(StringTool.Format("EnemyGroupAI_{0}_{1}", BelongGroup.ObjID, BelongGroup.GroupID));
				AzurWorld.Instance.SetGameObjectAttachToNode(m_AIObject, "[Node-EnemyGroup]");
			}
			AzurBehaviourTreeGraphOwnerCreateData azurBehaviourTreeGraphOwnerCreateData = PoolManager.Instance.FastGet<AzurBehaviourTreeGraphOwnerCreateData>();
			azurBehaviourTreeGraphOwnerCreateData.SetDeserializeCallback(OnBehaviourTreeDeserialize);
			azurBehaviourTreeGraphOwnerCreateData.SetInitSuccessCallback(OnBehaviourTreeInitSuccess);
			azurBehaviourTreeGraphOwnerCreateData.SetAttachObj(m_AIObject);
			azurBehaviourTreeGraphOwnerCreateData.SetConfigId(m_AIConfigID);
			AzurWorld.GraphOwnerMgr.CreateAzurGraphOwner(azurBehaviourTreeGraphOwnerCreateData, out m_GroupOwnerID);
			azurBehaviourTreeGraphOwnerCreateData.OnReset();
			PoolManager.Instance.FastRecycle(azurBehaviourTreeGraphOwnerCreateData);
		}
	}

	private void OnBehaviourTreeDeserialize()
	{
		TDWorldAi data = TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetData(m_AIConfigID);
		if (!(data == null) && AzurWorld.GraphOwnerMgr.GetAzurGraphOwner(m_GroupOwnerID, out var azurGraphOwner))
		{
			GraphHelper.SetWorldAIParamData(data, azurGraphOwner.GetGraphOwner() as BehaviourTreeOwner);
			AzurWorld.GraphOwnerMgr.SetExposedParameterValue(m_GroupOwnerID, "worldEnemysId", BelongGroup.ObjID);
		}
	}

	private void OnBehaviourTreeInitSuccess()
	{
		AzurWorld.GraphOwnerMgr.StartGraphOwner(m_GroupOwnerID);
	}

	private void OnEnemyEntityAllCreated(EnemyGroupUnit groupUnit)
	{
		if (m_AIConfigID != 0)
		{
			StartGroupAI();
		}
	}

	private void OnEnemyEntityRemoved(EnemyGroupUnit groupUnit, int index)
	{
		if (m_AIConfigID != 0)
		{
			StopGroupAI();
		}
	}

	private void StartGroupAI()
	{
		for (int i = 0; i < BelongGroup.CurrentEnemyCount; i++)
		{
			EntityHandle entity = EntityManager.GetEntity(BelongGroup.GetEntityIDBySlotIndex(i));
			if (entity != null && entity.entity != null)
			{
				TagAbilityManager.AddTagAbilityToEntity(entity, "Logic/GroupBehavior", ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Ecology);
			}
		}
	}

	private void StopGroupAI()
	{
		for (int i = 0; i < BelongGroup.CurrentEnemyCount; i++)
		{
			EnemyUnit enemyUnitBySlotIndex = BelongGroup.GetEnemyUnitBySlotIndex(i);
			enemyUnitBySlotIndex?.SetBornPosition(enemyUnitBySlotIndex.GetPosition());
			EntityHandle entity = EntityManager.GetEntity(BelongGroup.GetEntityIDBySlotIndex(i));
			if (entity != null && entity.entity != null)
			{
				entity.entity.data.SetBornPos(entity.entity.data.GetPosition());
				TagAbilityManager.RemoveTagAbilityFromEntity(entity, "Logic/GroupBehavior", ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Ecology);
			}
		}
	}
}
