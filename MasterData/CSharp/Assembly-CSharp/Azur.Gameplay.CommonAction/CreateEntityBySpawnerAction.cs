using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public class CreateEntityBySpawnerAction : BaseCommonAction, IWorldInstanceCreatedCallback
{
	private int m_Index;

	private int m_EntityId;

	private int m_SpawnerId;

	private Vector3 m_Position;

	private Vector3 m_Rotation;

	private Vector3 m_CenterPoint;

	private Transform m_EntityParent;

	private List<CreateEntityActionData> m_CreateEntityActionDatas;

	protected override void OnExecute()
	{
		if (GetConfigData<CreateEntityBySpawnerActionData>() == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		CreateEntityBySpawnerActionData createEntityBySpawnerActionData = GetConfigData<CreateEntityBySpawnerActionData>();
		m_SpawnerId = createEntityBySpawnerActionData.spawnerId;
		m_Index = createEntityBySpawnerActionData.index;
		m_Position = createEntityBySpawnerActionData.position;
		m_Rotation = createEntityBySpawnerActionData.rotation;
		if (!m_CommonBlackBoard.GetValue<Transform>("entityParent", out m_EntityParent))
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		m_CommonBlackBoard.GetValue<Vector3>("centerPoint", out m_CenterPoint);
		if (!m_CommonBlackBoard.GetValue<List<CreateEntityActionData>>("createEntityIdList", out m_CreateEntityActionDatas))
		{
			m_CreateEntityActionDatas = new List<CreateEntityActionData>();
		}
		CreateEntity();
		SetStatus(ECommonActionStatus.Running);
	}

	private void CreateEntity()
	{
		if (TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(m_SpawnerId) == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		m_EntityId = EntityManager.CreateWorldEntity(new WorldInstanceCreationData
		{
			spawnerId = m_SpawnerId,
			pos = m_CenterPoint + m_Position,
			rot = Quaternion.Euler(m_Rotation),
			callback = this,
			dynamic = true
		});
	}

	void IWorldInstanceCreatedCallback.OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		OnEntityCreated(worldInstance);
	}

	private void OnEntityCreated(IWorldInstance worldInstance)
	{
		WorldEntity worldEntity = worldInstance as WorldEntity;
		m_EntityId = worldEntity.data.entityId;
		worldEntity.transform.SetParent(m_EntityParent);
		CreateEntityActionData item = new CreateEntityActionData
		{
			entityId = m_EntityId,
			index = m_Index
		};
		m_CreateEntityActionDatas.Add(item);
		m_CommonBlackBoard.SetValue("createEntityIdList", m_CreateEntityActionDatas);
		SetStatus(ECommonActionStatus.Success);
	}

	protected override void OnStop()
	{
		m_Index = 0;
		m_EntityId = 0;
		m_SpawnerId = 0;
		m_Position = Vector3.zero;
		m_Rotation = Vector3.zero;
		m_CenterPoint = Vector3.zero;
		m_EntityParent = null;
		m_CommonBlackBoard = null;
		m_CreateEntityActionDatas.Clear();
		m_CreateEntityActionDatas = null;
	}
}
