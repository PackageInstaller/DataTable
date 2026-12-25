using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class SensitiveWordNode
{
	public char name;

	public bool end;

	public Dictionary<char, SensitiveWordNode> nodes;
}
