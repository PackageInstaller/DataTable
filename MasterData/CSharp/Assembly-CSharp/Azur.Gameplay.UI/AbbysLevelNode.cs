using System;
using System.Collections.Generic;
using System.Linq;

namespace Azur.Gameplay.UI;

public class AbbysLevelNode
{
	public AbbysModeNode parent;

	private int nodeName;

	private Dictionary<int, AbbysTeamNode> _teamNodes = new Dictionary<int, AbbysTeamNode>();

	public int NodeName => nodeName;

	public AbbysLevelNode(int _nodeName, AbbysModeNode _parent)
	{
		parent = _parent;
		nodeName = _nodeName;
	}

	public void AddOrUpdateTeamNode(int teamId, AbbysTeamNode node)
	{
		if (node == null)
		{
			throw new ArgumentNullException("node", "队伍节点不能为null");
		}
		if (_teamNodes.ContainsKey(teamId))
		{
			_teamNodes.set_Item(teamId, node);
		}
		else
		{
			_teamNodes.Add(teamId, node);
		}
	}

	public AbbysTeamNode GetTeamNode(int teamId)
	{
		_teamNodes.TryGetValue(teamId, out var value);
		return value;
	}

	public bool DeleteTeamNode(int teamId)
	{
		return _teamNodes.Remove(teamId);
	}

	public List<AbbysTeamNode> GetAllTeamNode()
	{
		return _teamNodes.Values.ToList();
	}

	public AbbysTeamNode GetTeamNodeByGUID(ulong guid)
	{
		foreach (AbbysTeamNode item in GetAllTeamNode())
		{
			if (item.GetSlotNodeByGuid(guid) != null)
			{
				return item;
			}
		}
		return null;
	}

	public void ClearSlotGuidExceptSlot(int exceptTeamId, int exceptSlotId, ulong heroGuid, ulong petGuid)
	{
		foreach (KeyValuePair<int, AbbysTeamNode> teamNode in _teamNodes)
		{
			teamNode.Value.ClearSlotGuidExceptSlot((teamNode.Key == exceptTeamId) ? exceptSlotId : (-1), heroGuid, petGuid);
		}
	}
}
