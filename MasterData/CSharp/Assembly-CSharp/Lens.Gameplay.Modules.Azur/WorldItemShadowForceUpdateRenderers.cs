using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

internal static class WorldItemShadowForceUpdateRenderers
{
	private static Dictionary<MeshRenderer, int> s_ReferenceCounts;

	internal static bool Acquire(MeshRenderer renderer)
	{
		if (!renderer)
		{
			return false;
		}
		if (s_ReferenceCounts == null)
		{
			s_ReferenceCounts = new Dictionary<MeshRenderer, int>();
		}
		if (s_ReferenceCounts.TryGetValue(renderer, out var value))
		{
			s_ReferenceCounts.set_Item(renderer, value + 1);
			return false;
		}
		s_ReferenceCounts.Add(renderer, 1);
		renderer.staticShadowCaster = false;
		return true;
	}

	internal static bool Release(MeshRenderer renderer)
	{
		if ((object)renderer == null || s_ReferenceCounts == null || !s_ReferenceCounts.TryGetValue(renderer, out var value))
		{
			return false;
		}
		if (value > 1)
		{
			s_ReferenceCounts.set_Item(renderer, value - 1);
			return false;
		}
		s_ReferenceCounts.Remove(renderer);
		if (!renderer)
		{
			return false;
		}
		renderer.staticShadowCaster = true;
		return true;
	}
}
