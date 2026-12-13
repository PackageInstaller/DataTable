using System.Collections.Generic;

namespace Poco;

public class AbstractNode
{
	private List<string> requiredAttrs = new List<string> { "name", "type", "visible", "pos", "size", "scale", "anchorPoint", "zOrders" };

	public virtual AbstractNode getParent()
	{
		return null;
	}

	public virtual List<AbstractNode> getChildren()
	{
		return null;
	}

	public virtual object getAttr(string _1)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>
		{
			{ "name", "<Root>" },
			{ "type", "Root" },
			{ "visible", true },
			{
				"pos",
				new List<float> { 0f, 0f }
			},
			{
				"size",
				new List<float> { 0f, 0f }
			},
			{
				"scale",
				new List<float> { 1f, 1f }
			},
			{
				"anchorPoint",
				new List<float> { 0.5f, 0.5f }
			},
			{
				"zOrders",
				new Dictionary<string, object>
				{
					{ "local", 0 },
					{ "global", 0 }
				}
			}
		};
		if (!dictionary.ContainsKey(_1))
		{
			return null;
		}
		return dictionary.get_Item(_1);
	}

	public virtual void setAttr(string _1, object _1)
	{
	}

	public virtual Dictionary<string, object> enumerateAttrs()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (string requiredAttr in requiredAttrs)
		{
			dictionary.Add(requiredAttr, getAttr(requiredAttr));
		}
		return dictionary;
	}
}
