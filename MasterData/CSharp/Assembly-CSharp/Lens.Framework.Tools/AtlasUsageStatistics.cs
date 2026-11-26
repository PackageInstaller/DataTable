using System;
using System.Collections.Generic;
using Lens.Framework.Managers;

namespace Lens.Framework.Tools;

[Serializable]
public class AtlasUsageStatistics
{
	public int totalNodes;

	public int dynamicAtlasCount;

	public int staticAtlasCount;

	public int directSpriteCount;

	public int invalidCount;

	public long totalMemoryUsage;

	public Dictionary<EAtlasLogicType, int> dynamicAtlasTypeCount = new Dictionary<EAtlasLogicType, int>();

	public Dictionary<string, int> staticAtlasUsageCount = new Dictionary<string, int>();
}
