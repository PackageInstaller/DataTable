using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework;

namespace Azur.Gameplay.WorldAbility.Ecology;

public class EcologyNpcGroupMoveSubManager : IEcologyAction
{
	private Dictionary<int, NpcGroupMoveExecutor> m_NpcGroupMoveExecutors = new Dictionary<int, NpcGroupMoveExecutor>();

	private List<NpcGroupMoveExecutor> m_UpdateList = new List<NpcGroupMoveExecutor>();

	private Dictionary<int, NpcGroupMoveExecutor> m_ExecutorByGroupId = new Dictionary<int, NpcGroupMoveExecutor>();

	public bool Init()
	{
		m_NpcGroupMoveExecutors = new Dictionary<int, NpcGroupMoveExecutor>();
		m_UpdateList = new List<NpcGroupMoveExecutor>();
		m_ExecutorByGroupId = new Dictionary<int, NpcGroupMoveExecutor>();
		return true;
	}

	public bool Dispose()
	{
		foreach (NpcGroupMoveExecutor value in m_NpcGroupMoveExecutors.Values)
		{
			ClassManager.Free(value);
		}
		m_NpcGroupMoveExecutors.Clear();
		m_NpcGroupMoveExecutors = null;
		m_UpdateList.Clear();
		m_UpdateList = null;
		m_ExecutorByGroupId.Clear();
		m_ExecutorByGroupId = null;
		return true;
	}

	public bool IsGroupActionStarted(int npcGroupId)
	{
		return m_ExecutorByGroupId.ContainsKey(npcGroupId);
	}

	public bool StartGroupAction(IEcologyData data)
	{
		if (!(data is NpcGroupMoveData npcGroupMoveData))
		{
			return false;
		}
		if (!m_ExecutorByGroupId.TryGetValue(npcGroupMoveData.npcGroupId, out var value))
		{
			value = CreateExecutor(npcGroupMoveData);
			return value != null;
		}
		return false;
	}

	public bool JoinGroupAction(int npcGroupId, int worldMapId, IReadOnlyList<NpcGroupMovePerformData> performData, NpcGroupMoveJoinedOnOnceFinish tOnceFinishCallback = null)
	{
		if (!m_ExecutorByGroupId.TryGetValue(npcGroupId, out var value))
		{
			return false;
		}
		value.Join(worldMapId, performData, tOnceFinishCallback);
		return true;
	}

	public bool LeaveGroupAction(int npcGroupId, int worldMapId, NpcGroupMoveJoinedOnOnceFinish tOnceFinishCallback = null)
	{
		if (!m_ExecutorByGroupId.TryGetValue(npcGroupId, out var value))
		{
			return false;
		}
		value.Leave(worldMapId, tOnceFinishCallback);
		return true;
	}

	public bool StopGroupAction(int ecologyId)
	{
		if (!m_NpcGroupMoveExecutors.TryGetValue(ecologyId, out var value))
		{
			return false;
		}
		value.Stop();
		DisposeExecutor(ecologyId);
		return true;
	}

	public bool Update(float deltaTime)
	{
		for (int i = 0; i < m_UpdateList.Count; i++)
		{
			m_UpdateList.get_Item(i).Update(deltaTime);
		}
		return true;
	}

	private NpcGroupMoveExecutor CreateExecutor(NpcGroupMoveData data, bool needUpdate = true)
	{
		NpcGroupMoveExecutor npcGroupMoveExecutor = ClassManager.Get<NpcGroupMoveExecutor>();
		npcGroupMoveExecutor.Init(data);
		npcGroupMoveExecutor.needUpdate = needUpdate;
		m_NpcGroupMoveExecutors.set_Item(data.ecologyId, npcGroupMoveExecutor);
		if (!m_ExecutorByGroupId.ContainsKey(data.npcGroupId))
		{
			m_ExecutorByGroupId.set_Item(data.npcGroupId, npcGroupMoveExecutor);
			if (needUpdate)
			{
				m_UpdateList.Add(npcGroupMoveExecutor);
			}
			return npcGroupMoveExecutor;
		}
		MJLog.LogError("NPC组移动错误: NpcGroupId重复: {0}", data.npcGroupId, ELogModule.WorldNpc);
		ClassManager.Free(npcGroupMoveExecutor);
		return null;
	}

	private void DisposeExecutor(int ecologyId)
	{
		if (m_NpcGroupMoveExecutors.Remove(ecologyId, out var value))
		{
			if (value.needUpdate)
			{
				m_UpdateList.Remove(value);
			}
			m_ExecutorByGroupId.Remove(value.npcGroupId);
			ClassManager.Free(value);
		}
	}

	public static NpcGroupMoveData GetNpcGroupMoveData()
	{
		return ClassManager.Get<NpcGroupMoveData>();
	}

	public static void FreeNpcGroupMoveData(NpcGroupMoveData data)
	{
		ClassManager.Free(data);
	}
}
