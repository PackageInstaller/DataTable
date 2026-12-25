using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class SensitiveWordMap
{
	public Dictionary<char, SensitiveWordNode> sensitiveWordMap = new Dictionary<char, SensitiveWordNode>();
}
