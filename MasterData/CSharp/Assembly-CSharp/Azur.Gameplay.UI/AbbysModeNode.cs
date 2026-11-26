using System;
using System.Collections.Generic;
using System.Linq;
using Protocal.Cs;

namespace Azur.Gameplay.UI;

public class AbbysModeNode
{
	public AbbysRootNode parent;

	private AbyssModeType nodeName;

	private Dictionary<int, AbbysLevelNode> _levelNodes = new Dictionary<int, AbbysLevelNode>();

	public AbyssModeType NodeName => nodeName;

	public AbbysModeNode(AbyssModeType _mode, AbbysRootNode parent)
	{
		nodeName = _mode;
		this.parent = parent;
	}

	public void AddOrUpdateLevelNode(int level, AbbysLevelNode node)
	{
		if (node == null)
		{
			throw new ArgumentNullException("node", "等级节点不能为null");
		}
		if (_levelNodes.ContainsKey(level))
		{
			_levelNodes.set_Item(level, node);
		}
		else
		{
			_levelNodes.Add(level, node);
		}
	}

	public AbbysLevelNode GetLevelNode(int level)
	{
		_levelNodes.TryGetValue(level, out var value);
		return value;
	}

	public bool DeleteLevelNode(int level)
	{
		return _levelNodes.Remove(level);
	}

	public List<int> GetAllLevels()
	{
		return _levelNodes.Keys.ToList();
	}

	public AbbysTeamNode GetTeamNodeByGUID(int levelInde, ulong guid)
	{
		return GetLevelNode(levelInde)?.GetTeamNodeByGUID(guid);
	}

	public void RemoveAllTeamData()
	{
		foreach (KeyValuePair<int, AbbysLevelNode> levelNode in _levelNodes)
		{
			foreach (AbbysTeamNode item in levelNode.Value.GetAllTeamNode())
			{
				foreach (AbbysSlotNode item2 in item.GetAllSlotNode())
				{
					item2.HeroSlot.RemoveLocalKey();
					item2.PetSlot.RemoveLocalKey();
				}
				item.RemoveBuffId();
			}
		}
		_levelNodes.Clear();
	}
}
