using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class BulletHitResult : IClass
{
	public List<EntityHandle> customCheckTargetHandle = new List<EntityHandle>(16);

	public List<CollisionInfo> collisionInfos = new List<CollisionInfo>(16);

	public ulong collisionLayer { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		customCheckTargetHandle.Clear();
		collisionInfos.Clear();
	}
}
