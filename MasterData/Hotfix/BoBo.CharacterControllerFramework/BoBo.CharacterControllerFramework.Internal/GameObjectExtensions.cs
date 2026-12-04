using UnityEngine;

namespace BoBo.CharacterControllerFramework.Internal;

public static class GameObjectExtensions
{
	public static LayerMask GetCollisionMask(this GameObject gameObject)
	{
		int num = 0;
		for (int i = 0; i < 32; i++)
		{
			if (!Physics.GetIgnoreLayerCollision(gameObject.layer, i))
			{
				num |= 1 << i;
			}
		}
		return num;
	}
}
