using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Task;

public class TaskClearWorldNpcHandler : TaskBaseHandle
{
	private Dictionary<int, HashSet<long>> m_ClearEntityDics = new Dictionary<int, HashSet<long>>();

	private Dictionary<ulong, HashSet<long>> m_ClearEnemyDics = new Dictionary<ulong, HashSet<long>>();

	private Dictionary<int, HashSet<long>> m_ClearPlayableDic = new Dictionary<int, HashSet<long>>();

	public bool CheckWorldObjectIsHide(int entityId)
	{
		return false;
	}

	public void SetWorldObjectIsHide(int entityId, int taskId, int nodeId, bool isHide)
	{
		long item = ((long)taskId << 32) | nodeId;
		if (m_ClearEntityDics.ContainsKey(entityId))
		{
			if (m_ClearEntityDics.get_Item(entityId).Contains(item))
			{
				if (isHide)
				{
					EntityManager.SetEntityHide(entityId, EEntityHideSource.TaskClearWorld, hide: true);
					return;
				}
				m_ClearEntityDics.get_Item(entityId).Remove(item);
				if (m_ClearEntityDics.get_Item(entityId).Count <= 0)
				{
					EntityManager.SetEntityHide(entityId, EEntityHideSource.TaskClearWorld, hide: false);
				}
			}
			else if (isHide)
			{
				m_ClearEntityDics.get_Item(entityId).Add(item);
				EntityManager.SetEntityHide(entityId, EEntityHideSource.TaskClearWorld, hide: true);
			}
		}
		else if (isHide)
		{
			m_ClearEntityDics.set_Item(entityId, new HashSet<long>());
			m_ClearEntityDics.get_Item(entityId).Add(item);
			EntityManager.SetEntityHide(entityId, EEntityHideSource.TaskClearWorld, hide: true);
		}
	}

	public void SetWorldObjectIsHide(ulong uuid, int taskId, int nodeId, bool isHide)
	{
		long item = ((long)taskId << 32) | nodeId;
		if (m_ClearEnemyDics.ContainsKey(uuid))
		{
			if (m_ClearEnemyDics.get_Item(uuid).Contains(item))
			{
				if (isHide)
				{
					AzurWorld.visbleMgr.SetEnemyGroupVisible(show: false, uuid, EEntityHideSource.TaskClearWorld);
					return;
				}
				m_ClearEnemyDics.get_Item(uuid).Remove(item);
				if (m_ClearEnemyDics.get_Item(uuid).Count <= 0)
				{
					AzurWorld.visbleMgr.SetEnemyGroupVisible(show: true, uuid, EEntityHideSource.TaskClearWorld);
				}
			}
			else if (isHide)
			{
				m_ClearEnemyDics.get_Item(uuid).Add(item);
				AzurWorld.visbleMgr.SetEnemyGroupVisible(show: false, uuid, EEntityHideSource.TaskClearWorld);
			}
		}
		else if (isHide)
		{
			m_ClearEnemyDics.set_Item(uuid, new HashSet<long>());
			m_ClearEnemyDics.get_Item(uuid).Add(item);
			AzurWorld.visbleMgr.SetEnemyGroupVisible(show: false, uuid, EEntityHideSource.TaskClearWorld);
		}
	}

	public void SetPlayableIsHide(PlayableUnit playableUnit, int taskId, int nodeId, bool isHide)
	{
		if (playableUnit == null || playableUnit.id == 0)
		{
			return;
		}
		int id = playableUnit.id;
		long item = ((long)taskId << 32) | nodeId;
		if (m_ClearPlayableDic.TryGetValue(id, out var value))
		{
			if (value.Contains(item))
			{
				if (isHide)
				{
					if (playableUnit.isRunning)
					{
						AzurWorld.PlayableUnitMgr.TryStopPlayable(playableUnit);
					}
					playableUnit.SetVisible(show: false, EEntityHideSource.TaskClearWorld);
				}
				else
				{
					value.Remove(item);
					if (value.Count <= 0)
					{
						playableUnit.SetVisible(show: true, EEntityHideSource.TaskClearWorld);
					}
				}
			}
			else if (isHide)
			{
				value.Add(item);
				if (playableUnit.isRunning)
				{
					AzurWorld.PlayableUnitMgr.TryStopPlayable(playableUnit);
				}
				playableUnit.SetVisible(show: false, EEntityHideSource.TaskClearWorld);
			}
		}
		else if (isHide)
		{
			value = new HashSet<long>();
			m_ClearPlayableDic.set_Item(id, value);
			value.Add(item);
			if (playableUnit.isRunning)
			{
				AzurWorld.PlayableUnitMgr.TryStopPlayable(playableUnit);
			}
			playableUnit.SetVisible(show: false, EEntityHideSource.TaskClearWorld);
		}
	}

	public override void OnCreate()
	{
	}

	public override void OnDispose()
	{
		m_ClearEntityDics.Clear();
		m_ClearEnemyDics.Clear();
		m_ClearPlayableDic.Clear();
	}

	public override void OnUpdate(float deltaTime)
	{
	}
}
