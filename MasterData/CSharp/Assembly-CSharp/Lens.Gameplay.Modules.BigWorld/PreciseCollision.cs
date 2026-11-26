using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PreciseCollision : MonoBehaviour
{
	public List<Collider> colliders = new List<Collider>();

	public List<PreciseCollisionType> collisionTypes = new List<PreciseCollisionType>();

	public PreciseCollisionType GetPreciseCollisionType(Collider collider)
	{
		for (int i = 0; i < colliders.Count; i++)
		{
			if (colliders.get_Item(i) == collider)
			{
				return collisionTypes.get_Item(i);
			}
		}
		return PreciseCollisionType.Head;
	}

	public void CollectColliders()
	{
		if (colliders == null)
		{
			colliders = new List<Collider>();
		}
		if (collisionTypes == null)
		{
			collisionTypes = new List<PreciseCollisionType>();
		}
		Collider[] componentsInChildren = transform.GetComponentsInChildren<Collider>();
		foreach (Collider collider in componentsInChildren)
		{
			bool flag = false;
			for (int j = 0; j < colliders.Count; j++)
			{
				if (collider == colliders.get_Item(j))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				colliders.Add(collider);
				collisionTypes.Add(PreciseCollisionType.Head);
			}
		}
	}
}
