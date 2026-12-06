using System;
using System.Collections.Generic;

namespace Darkov.Common;

[Serializable]
public class DarkovDeathPosPlanSource
{
	public bool initialized;

	public List<DarkovDeathPosPlan> plans = new List<DarkovDeathPosPlan>();
}
