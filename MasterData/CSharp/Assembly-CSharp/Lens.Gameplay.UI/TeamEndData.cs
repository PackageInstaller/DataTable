using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.UI;

public class TeamEndData : IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public ulong m_MvpPlayerId { get; private set; }

	public Dictionary<ulong, float> m_PLayerSourceMap { get; private set; }

	public Dictionary<ulong, int> m_levelMap { get; private set; }

	public Dictionary<ulong, int> m_Heroes { get; private set; }

	public Dictionary<ulong, string> m_HeroNames { get; private set; }

	public Dictionary<ulong, int> m_ClothingIds { get; private set; }

	public void OnReset()
	{
		m_MvpPlayerId = 0uL;
		m_PLayerSourceMap?.Clear();
		m_levelMap.Clear();
		m_Heroes.Clear();
		m_HeroNames.Clear();
		m_ClothingIds.Clear();
	}

	public TeamEndData()
	{
		m_PLayerSourceMap = new Dictionary<ulong, float>();
		m_levelMap = new Dictionary<ulong, int>();
		m_Heroes = new Dictionary<ulong, int>();
		m_HeroNames = new Dictionary<ulong, string>();
		m_ClothingIds = new Dictionary<ulong, int>();
	}

	public void InitMvp(ulong mvpPlayerId)
	{
		m_MvpPlayerId = mvpPlayerId;
	}

	public void AddPlayer(ulong playerId, float source, int level, int heroId, string name, int clothingId)
	{
		if (m_PLayerSourceMap == null)
		{
			m_PLayerSourceMap = new Dictionary<ulong, float>();
		}
		m_PLayerSourceMap.set_Item(playerId, source);
		if (m_levelMap == null)
		{
			m_levelMap = new Dictionary<ulong, int>();
		}
		m_levelMap.set_Item(playerId, level);
		if (m_Heroes == null)
		{
			m_Heroes = new Dictionary<ulong, int>();
		}
		m_Heroes.set_Item(playerId, heroId);
		if (m_HeroNames == null)
		{
			m_HeroNames = new Dictionary<ulong, string>();
		}
		m_HeroNames.set_Item(playerId, name);
		if (m_ClothingIds == null)
		{
			m_ClothingIds = new Dictionary<ulong, int>();
		}
		m_ClothingIds.set_Item(playerId, clothingId);
	}

	public void RemovePlayer(ulong playerId)
	{
		m_PLayerSourceMap.Remove(playerId);
	}

	public int GetClothingId(ulong playerId)
	{
		if (m_ClothingIds != null && m_ClothingIds.TryGetValue(playerId, out var value))
		{
			return value;
		}
		if (m_Heroes != null && m_Heroes.TryGetValue(playerId, out var value2))
		{
			return value2;
		}
		return 0;
	}

	public bool GetPlayerList(ref List<ulong> playerList)
	{
		playerList.Clear();
		foreach (KeyValuePair<ulong, float> item in m_PLayerSourceMap)
		{
			playerList.Add(item.Key);
		}
		return playerList.Count > 0;
	}
}
