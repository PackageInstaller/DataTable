using System;
using System.Collections.Generic;

namespace Lens.Framework.Managers;

[Serializable]
public class InputActionDispatchRuleMap
{
	public string actionMapName;

	public string mapName;

	public int mapType;

	public bool matched;

	public List<InputActionDispatchRule> rules = new List<InputActionDispatchRule>();
}
