using System;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Common;
using UnityEngine.Playables;

[Serializable]
public class ActiveSceneBehaviour : PlayableBehaviour
{
	public int sceneId;

	public override void OnBehaviourPlay(Playable p1, FrameData p2)
	{
		Debug.Log("[ActiveScene] Play.");
		Singleton<EventManager>.Instance._0024BOb(EventID.Timeline_Active_Scene, sceneId);
		base.OnBehaviourPlay(p1, p2);
	}
}
