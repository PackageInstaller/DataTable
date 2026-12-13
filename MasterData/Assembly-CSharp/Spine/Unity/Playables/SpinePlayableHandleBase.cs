using UnityEngine;

namespace Spine.Unity.Playables;

public abstract class SpinePlayableHandleBase : MonoBehaviour
{
	public abstract SkeletonData SkeletonData { get; }

	public abstract Skeleton Skeleton { get; }

	public event SpineEventDelegate AnimationEvents;

	public virtual void HandleEvents(ExposedList<Event> _1)
	{
		if (_1 != null && AnimationEvents != null)
		{
			int i = 0;
			for (int count = _1.Count; i < count; i++)
			{
				AnimationEvents(_1.Items[i]);
			}
		}
	}
}
