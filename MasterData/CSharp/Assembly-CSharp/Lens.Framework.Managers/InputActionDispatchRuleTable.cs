using System;
using System.Collections.Generic;

namespace Lens.Framework.Managers;

[Serializable]
public class InputActionDispatchRuleTable
{
	public List<InputActionDispatchRuleMap> maps = new List<InputActionDispatchRuleMap>();
}
