using System;
using System.Collections.Generic;

namespace Lens.Framework.Managers;

[Serializable]
public class InputDispatchRuleTable
{
	public List<InputDispatchRuleJsonRoot> maps = new List<InputDispatchRuleJsonRoot>();
}
