using System;

namespace BulletGraphInfo;

[Serializable]
public class EdgeData
{
	public string outputNodeID;

	public string outputPortName;

	public string inputNodeId;

	public string inputPortName;
}
