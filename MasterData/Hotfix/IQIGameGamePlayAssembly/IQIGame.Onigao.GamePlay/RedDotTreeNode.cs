using System.Collections.Generic;
using CfgTable;

namespace IQIGame.Onigao.GamePlay;

public class RedDotTreeNode
{
	public long dynamicId;

	public readonly CfgRedDot cfg;

	public RedDotTreeNode parent;

	public readonly Dictionary<RedDotTreeKey, RedDotTreeNode> childrens = new Dictionary<RedDotTreeKey, RedDotTreeNode>();

	public int id => cfg.Id;

	public RedDotTreeKey nodeKey => new RedDotTreeKey(id, dynamicId);

	public int value { get; private set; }

	public RedDotTreeNode(CfgRedDot cfg)
	{
		this.cfg = cfg;
	}

	public RedDotTreeNode(CfgRedDot cfg, long dynamicId)
	{
		this.cfg = cfg;
		this.dynamicId = dynamicId;
	}

	public void ChangeValue(int value)
	{
		if (this.value != value)
		{
			this.value = value;
			MsgDispatcher.Broadcast(MsgEventType.RedDotValueChange, nodeKey, value);
			parent?.RefreshValueFromChildren();
		}
	}

	internal void RefreshValueFromChildren()
	{
		int num = 0;
		foreach (RedDotTreeNode value in childrens.Values)
		{
			num += value.value;
		}
		if (num != this.value)
		{
			ChangeValue(num);
		}
	}

	public void CleanValue()
	{
		value = 0;
	}
}
