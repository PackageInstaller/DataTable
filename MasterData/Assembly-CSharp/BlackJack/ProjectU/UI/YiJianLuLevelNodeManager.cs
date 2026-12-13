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
		return m_levelNodeGroupVOsDict.Values.OrderBy((YiJianLuLevelNodeGroupVO yiJianLuLevelNodeGroupVO) => yiJianLuLevelNodeGroupVO.Group).ToList();
	}

	public int[] GetLevelNodeGroupKeys()
	{
		return m_levelNodeGroupVOsDict.Keys.OrderBy((int result) => result).ToArray();
	}

	public YiJianLuLevelNodeGroupVO GetGroupVO(int _1)
	{
		m_levelNodeGroupVOsDict.TryGetValue(_1, out var value);
		return value;
	}

	public void Fill(List<ConfigDataSwordCompetitionPointInfo> _1)
	{
		m_levelNodeGroupVOsDict.Clear();
		if (_1.IsNullOrEmpty())
		{
			return;
		}
		foreach (ConfigDataSwordCompetitionPointInfo item in _1)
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

	public int FindGroupByLevelId(int _1)
	{
		if (IsEmpty())
		{
			return -1;
		}
		foreach (YiJianLuLevelNodeGroupVO levelNodeGroupVO in GetLevelNodeGroupVOs())
		{
			if (levelNodeGroupVO.GetNodeByLevelId(_1) != null)
			{
				return levelNodeGroupVO.Group;
			}
		}
		return -1;
	}

	public bool HasBottomNeighbor(YiJianLuLevelNodeVO _1)
	{
		return TryGetBottomNeighbor(_1) != null;
	}

	public YiJianLuLevelNodeVO TryGetBottomNeighbor(YiJianLuLevelNodeVO _1)
	{
		int key = _1.Group + 1;
		if (m_levelNodeGroupVOsDict.ContainsKey(key))
		{
			return m_levelNodeGroupVOsDict.get_Item(key).GetNodeByIndex(_1.Index);
		}
		return null;
	}

	public bool HasTopNeighbor(YiJianLuLevelNodeVO _1)
	{
		return TryTopNeighbor(_1) != null;
	}

	public YiJianLuLevelNodeVO TryTopNeighbor(YiJianLuLevelNodeVO _1)
	{
		int key = _1.Group - 1;
		if (m_levelNodeGroupVOsDict.ContainsKey(key))
		{
			return m_levelNodeGroupVOsDict.get_Item(key).GetNodeByIndex(_1.Index);
		}
		return null;
	}

	public bool HasLeftNeighbor(YiJianLuLevelNodeVO _1)
	{
		return TryGetLeftNeighbor(_1) != null;
	}

	public YiJianLuLevelNodeVO TryGetLeftNeighbor(YiJianLuLevelNodeVO _1)
	{
		int key = _1.Group;
		if (m_levelNodeGroupVOsDict.ContainsKey(key))
		{
			int num = _1.Index - 1;
			return m_levelNodeGroupVOsDict.get_Item(key).GetNodeByIndex(num);
		}
		return null;
	}

	public bool HasRightNeighbor(YiJianLuLevelNodeVO _1)
	{
		return TryGetRightNeighbor(_1) != null;
	}

	public YiJianLuLevelNodeVO TryGetRightNeighbor(YiJianLuLevelNodeVO _1)
	{
		int key = _1.Group;
		if (m_levelNodeGroupVOsDict.ContainsKey(key))
		{
			int num = _1.Index + 1;
			return m_levelNodeGroupVOsDict.get_Item(key).GetNodeByIndex(num);
		}
		return null;
	}

	public static void Log(string _1, bool _1 = false)
	{
		if (_1)
		{
			Debug.Log($"[YiJianLuLevelNodeManager] <color=#FF3535>{_1}</color>");
		}
		else
		{
			Debug.Log($"[YiJianLuLevelNodeManager] {_1}");
		}
	}

	public static void LogError(string _1)
	{
		Debug.LogError($"[YiJianLuLevelNodeManager] {_1}");
	}
}
