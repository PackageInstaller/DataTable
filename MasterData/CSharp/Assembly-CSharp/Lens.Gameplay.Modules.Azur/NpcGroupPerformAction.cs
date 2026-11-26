using System.Collections.Generic;
using Azur.Gameplay.WorldAbility.Ecology;

namespace Lens.Gameplay.Modules.Azur;

public class NpcGroupPerformAction : IEcologyAction
{
	private Dictionary<int, GroupPerformBase> m_GroupPerforms;

	private Dictionary<int, int> m_ConfigToEcoIdMap;

	private List<int> m_NeedRemoveList;

	public bool Init()
	{
		m_GroupPerforms = new Dictionary<int, GroupPerformBase>();
		m_ConfigToEcoIdMap = new Dictionary<int, int>();
		m_NeedRemoveList = new List<int>();
		return true;
	}

	public bool StartGroupAction(IEcologyData data)
	{
		NpcGroupPerformData npcGroupPerformData = data as NpcGroupPerformData;
		if (m_ConfigToEcoIdMap.TryGetValue(npcGroupPerformData.configId, out var value))
		{
			return false;
		}
		GroupPerformBase groupPerformBase = CreatePerform(npcGroupPerformData);
		if (groupPerformBase != null)
		{
			if (!groupPerformBase.Init(npcGroupPerformData.configId))
			{
				return false;
			}
			value = data.GetEcologyId();
			m_GroupPerforms.set_Item(value, groupPerformBase);
			m_ConfigToEcoIdMap.set_Item(npcGroupPerformData.configId, value);
			return true;
		}
		return false;
	}

	public bool StopGroupAction(int ecologyId)
	{
		if (m_GroupPerforms.TryGetValue(ecologyId, out var value))
		{
			value.Stop();
			m_GroupPerforms.Remove(ecologyId);
			m_ConfigToEcoIdMap.Remove(value.config.id);
		}
		return true;
	}

	public bool Update(float deltaTime)
	{
		foreach (KeyValuePair<int, GroupPerformBase> groupPerform in m_GroupPerforms)
		{
			GroupPerformBase value = groupPerform.Value;
			value.Update(deltaTime);
			if (value.IsStopped)
			{
				m_NeedRemoveList.Add(groupPerform.Key);
			}
		}
		foreach (int needRemove in m_NeedRemoveList)
		{
			StopGroupAction(needRemove);
		}
		m_NeedRemoveList.Clear();
		return true;
	}

	public bool Dispose()
	{
		m_GroupPerforms = null;
		m_ConfigToEcoIdMap = null;
		m_NeedRemoveList = null;
		return true;
	}

	private GroupPerformBase CreatePerform(NpcGroupPerformData data)
	{
		GroupPerformBase result = null;
		if (data.PerformType == NpcGroupPerformData.EPerformType.BubbleChat)
		{
			result = new BubbleMsgChatPerform();
		}
		return result;
	}
}
