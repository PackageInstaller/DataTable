using System;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Common;
using UnityEngine.Playables;

[Serializable]
public class ChangeSceneBehaviour : PlayableBehaviour
{
	public int sceneId;

	public override void OnBehaviourPlay(Playable p1, FrameData p2)
	{
		Debug.Log("[ChangeScene] Play.");
		Singleton<EventManager>.Instance._0024BOb(EventID.Timeline_Change_Scene, sceneId);
		base.OnBehaviourPlay(p1, p2);
	}
}
