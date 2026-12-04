using System;
using CustomGamePlay;

namespace BulletGraphInfo;

[Serializable]
public class NodeData
{
	public string nodeId;

	public string nodeType;

	public JsonSerializedVector2 position;

	public bool bIsValidNode;

	public EBulletBehaviorType BulletBehaviorType;

	public BulletBehaviorBase BulletBehavior;
}
