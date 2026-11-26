using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Service;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class BattleAirWallCenter
{
	private Dictionary<int, int> m_staticWallDic = new Dictionary<int, int>();

	public void OnCreate()
	{
		m_staticWallDic.Clear();
		EventAdapter<EServiceEvent>.instance.Listen(EServiceEvent.OnAirWallAdd, OnAirWallAdd);
		EventAdapter<EServiceEvent>.instance.Listen(EServiceEvent.OnAirWallRemove, OnAirWallRemove);
	}

	private void OnAirWallAdd(EServiceEvent id, VarList args)
	{
		int configId = args.GetInt(0);
		DoCreateAirWall(configId);
	}

	private void DoCreateAirWall(int configId)
	{
		if (!m_staticWallDic.ContainsKey(configId))
		{
			int num = EntityManager.CreateGenericEntity(OnWallCreate);
			EntityHandle entity = EntityManager.GetEntity(num);
			m_staticWallDic.Add(configId, num);
			if (entity != null)
			{
				RefreshWall(configId, entity);
			}
		}
	}

	private int GetConfigByEntityID(int entityId)
	{
		foreach (KeyValuePair<int, int> item in m_staticWallDic)
		{
			if (item.Value == entityId)
			{
				return item.Key;
			}
		}
		return -1;
	}

	private void OnWallCreate(EntityHandle obj)
	{
		UniTask.Void(async () =>
		{
			AzurWorld.Instance.SetEntityAttachToNode(obj, "[Node-BattleField]");
			Entity e = obj.GetEntity<Entity>();
			e.data.transform.gameObject.name = $"MutiPlayer AirWall-{e.data.entityId}";
			await e.AddSystem(ClassManager.Get<AirWallSystem>());
			int configByEntityID = GetConfigByEntityID(e.data.entityId);
			if (configByEntityID != -1)
			{
				RefreshWall(configByEntityID, obj);
			}
		});
	}

	private void RefreshWall(int configId, EntityHandle obj)
	{
		AzurWorld.service.entity.TryGetAirWallSyncBlockByConfigId(configId, out var syncBattleProperty);
		TDWorldEnemyGroup data = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(configId);
		using LeaveWallTransmitArgs leaveWallTransmitArgs = ClassManager.Get<LeaveWallTransmitArgs>();
		Entity entity = obj.GetEntity<Entity>();
		leaveWallTransmitArgs.radius = data.battleRadius;
		leaveWallTransmitArgs.leaveWallType = ELeaveWallType.Circle;
		leaveWallTransmitArgs.centerPos = syncBattleProperty.pos * 0.01f;
		leaveWallTransmitArgs.disableEffect = false;
		leaveWallTransmitArgs.setParentToEntity = false;
		leaveWallTransmitArgs.isOneSide = true;
		entity.Transmit(ETransmitType.CreateLeaveWall, leaveWallTransmitArgs);
	}

	private void OnAirWallRemove(EServiceEvent id, VarList args)
	{
		int key = args.GetInt(0);
		if (m_staticWallDic.TryGetValue(key, out var value))
		{
			EntityManager.RemoveImmediateEntityWithEntityId(value);
			m_staticWallDic.Remove(key);
		}
	}

	public void OnUpdate()
	{
	}

	public void ResetForFullReconnect()
	{
		foreach (int value in m_staticWallDic.Values)
		{
			EntityManager.RemoveImmediateEntityWithEntityId(value);
		}
		m_staticWallDic.Clear();
	}

	public void OnDispose()
	{
		foreach (int value in m_staticWallDic.Values)
		{
			EntityManager.RemoveImmediateEntityWithEntityId(value);
		}
		EventAdapter<EServiceEvent>.instance.Cancel(EServiceEvent.OnAirWallAdd, OnAirWallAdd);
		EventAdapter<EServiceEvent>.instance.Cancel(EServiceEvent.OnAirWallRemove, OnAirWallRemove);
		m_staticWallDic.Clear();
	}
}
