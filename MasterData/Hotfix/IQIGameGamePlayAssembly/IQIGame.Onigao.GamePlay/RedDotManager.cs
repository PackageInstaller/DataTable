using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class RedDotManager : Singleton<RedDotManager>
{
	private readonly Dictionary<RedDotTreeKey, RedDotTreeNode> m_Nodes = new Dictionary<RedDotTreeKey, RedDotTreeNode>();

	private RedDotManager()
	{
	}

	public void Init()
	{
		CleanAll();
		foreach (CfgRedDot data in TableCenter.redDot.DataList)
		{
			RedDotTreeNode redDotTreeNode = new RedDotTreeNode(data);
			m_Nodes.Add(redDotTreeNode.nodeKey, redDotTreeNode);
		}
		foreach (RedDotTreeNode value in m_Nodes.Values)
		{
			if (value.cfg.Parent != 0)
			{
				RedDotTreeNode redDotTreeNode2 = m_Nodes.get_Item(new RedDotTreeKey(value.cfg.Parent));
				if (!redDotTreeNode2.cfg.FunctionNode)
				{
					value.parent = redDotTreeNode2;
					redDotTreeNode2.childrens.Add(value.nodeKey, value);
				}
				else
				{
					LogGame.LogError($"Function Node Cann't Be Parent, RedDotId = {redDotTreeNode2.id}");
				}
			}
		}
	}

	public void AddNode(RedDotId id, long dynamicId, long parentDynamicId = 0L)
	{
		CfgRedDot cfgRedDot = TableCenter.redDot.Get((int)id);
		RedDotTreeNode redDotTreeNode = new RedDotTreeNode(cfgRedDot, dynamicId);
		m_Nodes.Add(redDotTreeNode.nodeKey, redDotTreeNode);
		if (cfgRedDot.Parent != 0)
		{
			RedDotTreeNode redDotTreeNode2 = m_Nodes.get_Item(new RedDotTreeKey(cfgRedDot.Parent, parentDynamicId));
			if (!redDotTreeNode2.cfg.FunctionNode)
			{
				redDotTreeNode.parent = redDotTreeNode2;
				redDotTreeNode2.childrens.Add(redDotTreeNode.nodeKey, redDotTreeNode);
			}
			else
			{
				LogGame.LogError($"Function Node Cann't Be Parent, RedDotId = {redDotTreeNode2.id}");
			}
		}
	}

	public void RemoveNode(int id, long dynamicId)
	{
		RedDotTreeKey key = new RedDotTreeKey(id, dynamicId);
		if (m_Nodes.Remove(key, out var value))
		{
			RedDotTreeNode parent = value.parent;
			parent?.childrens.Remove(key);
			value.parent = null;
			ClearChildrens(value);
			parent?.RefreshValueFromChildren();
		}
	}

	private void ClearChildrens(RedDotTreeNode node)
	{
		foreach (RedDotTreeNode value in node.childrens.Values)
		{
			m_Nodes.Remove(value.nodeKey);
			value.parent = null;
			ClearChildrens(value);
		}
		node.childrens.Clear();
	}

	public void CleanAll()
	{
		if (m_Nodes.Count != 0)
		{
			m_Nodes.Clear();
			MsgDispatcher.Broadcast(MsgEventType.RedDotReset);
		}
	}

	public int GetRedDotValue(int id, long dynamicId = 0L)
	{
		if (m_Nodes.TryGetValue(new RedDotTreeKey(id, dynamicId), out var value))
		{
			return value.value;
		}
		return 0;
	}

	public void SetRedDotValue(RedDotId id, int value)
	{
		SetRedDotValue(id, 0L, value);
	}

	public void SetRedDotValue(RedDotId id, long dynamicId, int value)
	{
		if (m_Nodes.TryGetValue(new RedDotTreeKey((int)id, dynamicId), out var value2))
		{
			if (!value2.cfg.FunctionNode)
			{
				LogGame.LogError($"Not FunctionNode, RedDotId = {id}, dynamicId = {dynamicId}");
			}
			else
			{
				value2.ChangeValue(value);
			}
		}
		else
		{
			LogGame.LogError($"Not Find RedDotId = {id}, dynamicId = {dynamicId}");
		}
	}
}
