using UnityEngine;

namespace Spine.Unity.Playables;

public abstract class SpinePlayableHandleBase : MonoBehaviour
{
	public abstract SkeletonData SkeletonData { get; }

	public abstract Skeleton Skeleton { get; }

	public event SpineEventDelegate AnimationEvents;

	public virtual void HandleEvents(ExposedList<Event> p1)
	{
		if (p1 != null && AnimationEvents != null)
		{
			int i = 0;
			for (int count = p1.Count; i < count; i++)
			{
				AnimationEvents(p1.Items[i]);
			}
		}
	}
}
