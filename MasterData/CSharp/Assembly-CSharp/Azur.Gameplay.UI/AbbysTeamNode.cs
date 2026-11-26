using System;
using System.Collections.Generic;
using System.Linq;
using Lens.Gameplay.UI.Util;

namespace Azur.Gameplay.UI;

public class AbbysTeamNode
{
	public AbbysLevelNode parent;

	private string key;

	private int nodeName;

	private int buffId;

	private Dictionary<int, AbbysSlotNode> _slotNodes = new Dictionary<int, AbbysSlotNode>();

	public int NodeName => nodeName;

	public int BuffId
	{
		get
		{
			return buffId;
		}
		set
		{
			buffId = value;
		}
	}

	public AbbysTeamNode(int _nodeName, AbbysLevelNode _parent)
	{
		parent = _parent;
		nodeName = _nodeName;
		key = $"{NodeName}{parent.NodeName}{parent.parent.NodeName}_buff";
	}

	public void AddOrUpdateSlotNode(ulong heroGuid, ulong petGuid, int slotId, AbbysSlotNode node)
	{
		if (node == null)
		{
			throw new ArgumentNullException("node", "槽位节点不能为null");
		}
		if (_slotNodes.ContainsKey(slotId))
		{
			if (node.HeroSlot.Guid != heroGuid)
			{
				node.HeroSlot.Guid = heroGuid;
			}
			if (node.PetSlot.Guid != petGuid)
			{
				node.PetSlot.Guid = petGuid;
			}
			_slotNodes.set_Item(slotId, node);
		}
		else
		{
			_slotNodes.Add(slotId, node);
		}
	}

	public AbbysSlotNode GetSlotNode(int slotId)
	{
		_slotNodes.TryGetValue(slotId, out var value);
		return value;
	}

	public bool DeleteSlotNode(int slotId)
	{
		return _slotNodes.Remove(slotId);
	}

	public void DeleteSlotNodeByGuid(ulong guid)
	{
		foreach (KeyValuePair<int, AbbysSlotNode> slotNode in _slotNodes)
		{
			if (slotNode.Value.HeroSlot.Guid == guid && slotNode.Value.HeroSlot.Guid != 0L)
			{
				slotNode.Value.HeroSlot.Guid = 0uL;
				_slotNodes.Remove(slotNode.Key);
				break;
			}
			if (slotNode.Value.PetSlot.Guid == guid && slotNode.Value.PetSlot.Guid != 0L)
			{
				slotNode.Value.PetSlot.Guid = 0uL;
				_slotNodes.Remove(slotNode.Key);
				break;
			}
		}
	}

	public void RemoveAllSlotData()
	{
		foreach (KeyValuePair<int, AbbysSlotNode> slotNode in _slotNodes)
		{
			slotNode.Value.HeroSlot.Guid = 0uL;
			slotNode.Value.PetSlot.Guid = 0uL;
		}
		_slotNodes.Clear();
	}

	public void ClearSlotGuidExceptSlot(int exceptSlotId, ulong heroGuid, ulong petGuid)
	{
		foreach (KeyValuePair<int, AbbysSlotNode> slotNode in _slotNodes)
		{
			if (slotNode.Key != exceptSlotId)
			{
				if (heroGuid != 0L && slotNode.Value.HeroSlot.Guid == heroGuid)
				{
					slotNode.Value.HeroSlot.Guid = 0uL;
				}
				if (petGuid != 0L && slotNode.Value.PetSlot.Guid == petGuid)
				{
					slotNode.Value.PetSlot.Guid = 0uL;
				}
			}
		}
	}

	public AbbysSlotNode GetSlotNodeByGuid(ulong guid)
	{
		foreach (KeyValuePair<int, AbbysSlotNode> slotNode in _slotNodes)
		{
			if (slotNode.Value.HeroSlot.Guid == guid && slotNode.Value.HeroSlot.Guid != 0L)
			{
				return slotNode.Value;
			}
			if (slotNode.Value.PetSlot.Guid == guid && slotNode.Value.PetSlot.Guid != 0L)
			{
				return slotNode.Value;
			}
		}
		return null;
	}

	public void RemoveBuffId()
	{
		GameUtil.ClearLocalValue(key);
		BuffId = 0;
	}

	public void ClearLocalBuffKey()
	{
		GameUtil.ClearLocalValue(key);
	}

	public void OnSetLocelKey()
	{
		GameUtil.SetLocalValue(key, buffId);
		BuffId = 0;
	}

	public List<AbbysSlotNode> GetAllSlotNode()
	{
		return _slotNodes.Values.ToList();
	}
}
