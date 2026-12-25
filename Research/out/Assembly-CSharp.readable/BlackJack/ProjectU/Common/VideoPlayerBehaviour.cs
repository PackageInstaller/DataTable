using System;
using UnityEngine.Playables;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class VideoPlayerBehaviour : PlayableBehaviour
{
	public override void OnBehaviourPlay(Playable p1, FrameData p2)
	{
		Debug.Log("[VideoPlayer] Play.");
		Singleton<EventManager>.Instance._0024bOb(EventID.Timeline_Video_Play);
		base.OnBehaviourPlay(p1, p2);
	}

	public override void OnBehaviourPause(Playable p1, FrameData p2)
	{
		Debug.Log("[VideoPlayer] Pause.");
		Singleton<EventManager>.Instance._0024bOb(EventID.Timeline_Video_Pause);
		base.OnBehaviourPause(p1, p2);
	}

	public override void OnPlayableDestroy(Playable p1)
	{
		Debug.Log("[VideoPlayer] Destroy.");
		Singleton<EventManager>.Instance._0024bOb(EventID.Timeline_Video_Stop);
		base.OnPlayableDestroy(p1);
	}
}
