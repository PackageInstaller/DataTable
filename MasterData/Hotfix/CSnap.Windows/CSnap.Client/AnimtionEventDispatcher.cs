using UnityEngine;

namespace CSnap.Client;

public class AnimtionEventDispatcher : MonoBehaviour
{
	public void AnimEvent(E_ANIM_EVENT_TYPE type)
	{
		Signals.Get<AnimationEventSignal>().Dispatch(type);
	}
}
