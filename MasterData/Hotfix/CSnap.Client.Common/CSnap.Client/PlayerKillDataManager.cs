using System.Collections.Generic;
using CSnap.Core;

namespace CSnap.Client;

public class PlayerKillDataManager
{
	private static PlayerKillDataManager m_instance;

	private Dictionary<uint, PlayerKillData> m_dicPlayerKillNum;

	public static PlayerKillDataManager Instance
	{
		get
		{
			if (m_instance == null)
			{
				m_instance = new PlayerKillDataManager();
			}
			return m_instance;
		}
	}

	public void Init()
	{
		m_dicPlayerKillNum = CollectionPool<Dictionary<uint, PlayerKillData>, KeyValuePair<uint, PlayerKillData>>.Get();
	}

	public void Clear()
	{
		if (m_dicPlayerKillNum != null)
		{
			foreach (KeyValuePair<uint, PlayerKillData> item in m_dicPlayerKillNum)
			{
				GenericPool<PlayerKillData>.Release(item.Value);
			}
			CollectionPool<Dictionary<uint, PlayerKillData>, KeyValuePair<uint, PlayerKillData>>.Release(m_dicPlayerKillNum);
		}
		m_dicPlayerKillNum = null;
	}

	public void AddPlayerKillNum(uint playerEntityId, uint num = 1u)
	{
		if (m_dicPlayerKillNum != null)
		{
			if (m_dicPlayerKillNum.TryGetValue(playerEntityId, out var value))
			{
				value.aliveKillNum += num;
				return;
			}
			value = GenericPool<PlayerKillData>.Get();
			value.aliveKillNum = num;
			m_dicPlayerKillNum.set_Item(playerEntityId, value);
		}
	}

	public void SetPlayerKillNum(uint playerEntityId, uint num)
	{
		if (m_dicPlayerKillNum != null)
		{
			if (m_dicPlayerKillNum.TryGetValue(playerEntityId, out var value))
			{
				value.aliveKillNum = num;
				return;
			}
			value = GenericPool<PlayerKillData>.Get();
			value.aliveKillNum = num;
			m_dicPlayerKillNum.set_Item(playerEntityId, value);
		}
	}

	public uint GetPlayerKillNum(uint playerEntityId)
	{
		if (m_dicPlayerKillNum != null && m_dicPlayerKillNum.TryGetValue(playerEntityId, out var value))
		{
			return value.aliveKillNum;
		}
		return 0u;
	}

	public void SetPlayerStreakKillNum(uint playerEntityId, uint num)
	{
		if (m_dicPlayerKillNum != null)
		{
			if (m_dicPlayerKillNum.TryGetValue(playerEntityId, out var value))
			{
				value.streakKillNum = num;
				return;
			}
			value = GenericPool<PlayerKillData>.Get();
			value.streakKillNum = num;
			m_dicPlayerKillNum.set_Item(playerEntityId, value);
		}
	}

	public uint GetPlayerStreakKillNum(uint playerEntityId)
	{
		if (m_dicPlayerKillNum != null && m_dicPlayerKillNum.TryGetValue(playerEntityId, out var value))
		{
			return value.streakKillNum;
		}
		return 0u;
	}
}
