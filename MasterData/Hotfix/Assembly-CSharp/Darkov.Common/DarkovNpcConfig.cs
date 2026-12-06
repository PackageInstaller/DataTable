using System;
using System.Collections.Generic;

namespace Darkov.Common;

[Serializable]
public class DarkovNpcConfig
{
	public List<DarkovNpcInstanceConfig> instances = new List<DarkovNpcInstanceConfig>();
}
