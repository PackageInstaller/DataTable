using System.Collections.Generic;

namespace Azur.Gameplay.WorldGraph;

public struct GraphOwnerSetParamData
{
	public Dictionary<string, float> floatParamDict;

	public Dictionary<string, string> stringParamDict;

	public Dictionary<string, int> intParamDict;

	public Dictionary<string, bool> boolParamDict;
}
