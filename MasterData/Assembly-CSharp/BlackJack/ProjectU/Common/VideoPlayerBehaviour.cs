using System;
using UnityEngine.Playables;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class VideoPlayerBehaviour : PlayableBehaviour
{
	public override void OnBehaviourPlay(Playable _1, FrameData _1)
	{
		Debug.Log("[VideoPlayer] Play.");
		Singleton<EventManager>.Instance._0024vNb(EventID.Timeline_Video_Play);
		base.OnBehaviourPlay(_1, _1);
	}

	public override void OnBehaviourPause(Playable _1, FrameData _1)
	{
		Debug.Log("[VideoPlayer] Pause.");
		Singleton<EventManager>.Instance._0024vNb(EventID.Timeline_Video_Pause);
		base.OnBehaviourPause(_1, _1);
	}

	public override void OnPlayableDestroy(Playable _1)
	{
		Debug.Log("[VideoPlayer] Destroy.");
		Singleton<EventManager>.Instance._0024vNb(EventID.Timeline_Video_Stop);
		base.OnPlayableDestroy(_1);
	}
}
