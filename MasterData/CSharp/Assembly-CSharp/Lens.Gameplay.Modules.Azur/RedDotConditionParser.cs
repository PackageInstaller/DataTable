using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

public class RedDotConditionParser
{
	private Dictionary<string, Func<RedDotNode, bool>> funcBridge = new Dictionary<string, Func<RedDotNode, bool>>();

	public Func<RedDotNode, bool> GetCheckRule(string id)
	{
		if (funcBridge.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public void Register(string id, Func<RedDotNode, bool> check)
	{
		funcBridge.ContainsKey(id);
		funcBridge.set_Item(id, check);
	}

	public void Clear()
	{
		funcBridge.Clear();
	}
}
