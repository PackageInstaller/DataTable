using System;
using System.Collections.Generic;

namespace Lens.Framework.Managers;

[Serializable]
public class InputDispatchRuleJsonRoot
{
	public string mapName;

	public int mapType;

	public List<InputDispatchRuleConfigData> rules = new List<InputDispatchRuleConfigData>();
}
