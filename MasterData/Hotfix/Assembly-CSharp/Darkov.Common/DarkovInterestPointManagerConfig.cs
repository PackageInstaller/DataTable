using System;
using System.Collections.Generic;

namespace Darkov.Common;

[Serializable]
public class DarkovInterestPointManagerConfig
{
	public List<DarkovInterestPointManagerInstanceConfig> managers = new List<DarkovInterestPointManagerInstanceConfig>();
}
