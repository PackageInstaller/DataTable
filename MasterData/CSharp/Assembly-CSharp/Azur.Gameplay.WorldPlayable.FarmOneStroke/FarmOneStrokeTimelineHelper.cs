using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.FarmOneStroke;

internal static class FarmOneStrokeTimelineHelper
{
	public static bool TryPlayTimeline(Transform root, string timelineName)
	{
		if (root == null || string.IsNullOrEmpty(timelineName))
		{
			return false;
		}
		WorldItemTimelineBehaviour[] componentsInChildren = root.GetComponentsInChildren<WorldItemTimelineBehaviour>(includeInactive: true);
		foreach (WorldItemTimelineBehaviour worldItemTimelineBehaviour in componentsInChildren)
		{
			if (!(worldItemTimelineBehaviour == null) && worldItemTimelineBehaviour.HasPerform(timelineName))
			{
				worldItemTimelineBehaviour.Play(timelineName);
				return true;
			}
		}
		return false;
	}
}
