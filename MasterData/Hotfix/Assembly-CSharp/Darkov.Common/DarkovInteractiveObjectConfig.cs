using System;
using System.Collections.Generic;

namespace Darkov.Common;

[Serializable]
public class DarkovInteractiveObjectConfig
{
	public List<DarkovInteractiveObjectInstanceConfig> dynamicInstances = new List<DarkovInteractiveObjectInstanceConfig>();
}
