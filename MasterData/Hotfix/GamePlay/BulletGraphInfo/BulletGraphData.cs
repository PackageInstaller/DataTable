using System;
using System.Collections.Generic;

namespace BulletGraphInfo;

[Serializable]
public class BulletGraphData
{
	public int BehaviorGroupId;

	public List<NodeData> nodes = new List<NodeData>();

	public List<EdgeData> edges = new List<EdgeData>();
}
