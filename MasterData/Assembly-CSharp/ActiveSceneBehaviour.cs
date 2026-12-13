using System;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Common;
using UnityEngine.Playables;

[Serializable]
public class ActiveSceneBehaviour : PlayableBehaviour
{
	public int sceneId;

	public override void OnBehaviourPlay(Playable _1, FrameData _1)
	{
		Debug.Log("[ActiveScene] Play.");
		Singleton<EventManager>.Instance._0024sNb(EventID.Timeline_Active_Scene, sceneId);
		base.OnBehaviourPlay(_1, _1);
	}
}
