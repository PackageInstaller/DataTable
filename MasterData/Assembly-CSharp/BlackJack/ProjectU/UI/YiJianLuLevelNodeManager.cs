using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class YiJianLuLevelNodeManager
{
	private Dictionary<int, YiJianLuLevelNodeGroupVO> m_levelNodeGroupVOsDict;

	public YiJianLuLevelNodeManager()
	{
		m_levelNodeGroupVOsDict = new Dictionary<int, YiJianLuLevelNodeGroupVO>();
	}

	public bool IsEmpty()
	{
		return m_levelNodeGroupVOsDict.IsNullOrEmpty();
	}

	public List<YiJianLuLevelNodeGroupVO> GetLevelNodeGroupVOs()
	{
		return m_levelNodeGroupVOsDict.Values.OrderBy((YiJianLuLevelNodeGroupVO p1) => p1.Group).ToList();
	}

	public int[] GetLevelNodeGroupKeys()
	{
		return m_levelNodeGroupVOsDict.Keys.OrderBy((int p1) => p1).ToArray();
	}

	public YiJianLuLevelNodeGroupVO GetGroupVO(int p1)
	{
		m_levelNodeGroupVOsDict.TryGetValue(p1, out var value);
		return value;
	}

	public void Fill(List<ConfigDataSwordCompetitionPointInfo> p1)
	{
		m_levelNodeGroupVOsDict.Clear();
		if (p1.IsNullOrEmpty())
		{
			return;
		}
		foreach (ConfigDataSwordCompetitionPointInfo item in p1)
		{
			if (item.NameNums.Count < 2)
			{
				LogError($"'{item.ID} {item.Name}'关卡节点配置错误");
				continue;
			}
			int nodeGroup = item.GetNodeGroup();
			if (nodeGroup < 0)
			{
				LogError($"'{item.ID} {item.Name}'关卡节点配置错误，group < 0");
				continue;
			}
			if (!m_levelNodeGroupVOsDict.ContainsKey(nodeGroup))
			{
				m_levelNodeGroupVOsDict.Add(nodeGroup, new YiJianLuLevelNodeGroupVO(nodeGroup));
			}
			m_levelNodeGroupVOsDict.get_Item(nodeGroup).AddNode(item);
		}
	}

	public ConfigDataSwordCompetitionPointInfo FindDefaultDisplayLevelNodeInfo()
	{
		if (IsEmpty())
		{
			return null;
		}
		ConfigDataSwordCompetitionPointInfo result = null;
		int[] levelNodeGroupKeys = GetLevelNodeGroupKeys();
		foreach (int key in levelNodeGroupKeys)
		{
			YiJianLuLevelNodeVO nodeByViewType = m_levelNodeGroupVOsDict.get_Item(key).GetNodeByViewType(YiJianLuLevelNodeViewType.Main);
			if (nodeByViewType != null)
			{
				if (!YiJianLuHelper.IsLevelUnlock(nodeByViewType.LevelInfo))
				{
					break;
				}
				result = nodeByViewType.LevelInfo;
			}
		}
		return result;
	}

	public int FindGroupByLevelId(int p1)
	{
		if (IsEmpty())
		{
			return -1;
		}
		foreach (YiJianLuLevelNodeGroupVO levelNodeGroupVO in GetLevelNodeGroupVOs())
		{
			if (levelNodeGroupVO.GetNodeByLevelId(p1) != null)
			{
				return levelNodeGroupVO.Group;
			}
		}
		return -1;
	}

	public bool HasBottomNeighbor(YiJianLuLevelNodeVO p1)
	{
		return TryGetBottomNeighbor(p1) != null;
	}

	public YiJianLuLevelNodeVO TryGetBottomNeighbor(YiJianLuLevelNodeVO p1)
	{
		int key = p1.Group + 1;
		if (m_levelNodeGroupVOsDict.ContainsKey(key))
		{
			return m_levelNodeGroupVOsDict.get_Item(key).GetNodeByIndex(p1.Index);
		}
		return null;
	}

	public bool HasTopNeighbor(YiJianLuLevelNodeVO p1)
	{
		return TryTopNeighbor(p1) != null;
	}

	public YiJianLuLevelNodeVO TryTopNeighbor(YiJianLuLevelNodeVO p1)
	{
		int key = p1.Group - 1;
		if (m_levelNodeGroupVOsDict.ContainsKey(key))
		{
			return m_levelNodeGroupVOsDict.get_Item(key).GetNodeByIndex(p1.Index);
		}
		return null;
	}

	public bool HasLeftNeighbor(YiJianLuLevelNodeVO p1)
	{
		return TryGetLeftNeighbor(p1) != null;
	}

	public YiJianLuLevelNodeVO TryGetLeftNeighbor(YiJianLuLevelNodeVO p1)
	{
		int key = p1.Group;
		if (m_levelNodeGroupVOsDict.ContainsKey(key))
		{
			int p2 = p1.Index - 1;
			return m_levelNodeGroupVOsDict.get_Item(key).GetNodeByIndex(p2);
		}
		return null;
	}

	public bool HasRightNeighbor(YiJianLuLevelNodeVO p1)
	{
		return TryGetRightNeighbor(p1) != null;
	}

	public YiJianLuLevelNodeVO TryGetRightNeighbor(YiJianLuLevelNodeVO p1)
	{
		int key = p1.Group;
		if (m_levelNodeGroupVOsDict.ContainsKey(key))
		{
			int p2 = p1.Index + 1;
			return m_levelNodeGroupVOsDict.get_Item(key).GetNodeByIndex(p2);
		}
		return null;
	}

	public static void Log(string p1, bool p2 = false)
	{
		if (p2)
		{
			Debug.Log($"[YiJianLuLevelNodeManager] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[YiJianLuLevelNodeManager] {p1}");
		}
	}

	public static void LogError(string p1)
	{
		Debug.LogError($"[YiJianLuLevelNodeManager] {p1}");
	}
}
