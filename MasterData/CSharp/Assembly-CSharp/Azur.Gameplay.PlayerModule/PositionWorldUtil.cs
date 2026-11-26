using Lens.Gameplay.Managers.WorldScene;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

internal static class PositionWorldUtil
{
	internal static bool IsUsableWorldPosition(Vector3 position)
	{
		if (position == Vector3.zero)
		{
			return false;
		}
		return WorldSceneManager.IsInCollisionArea(position);
	}
}
