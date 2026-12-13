using System;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Common;
using UnityEngine.Playables;

[Serializable]
public class ChangeSceneBehaviour : PlayableBehaviour
{
	public int sceneId;

	public override void OnBehaviourPlay(Playable _1, FrameData _1)
	{
		Debug.Log("[ChangeScene] Play.");
		Singleton<EventManager>.Instance._0024sNb(EventID.Timeline_Change_Scene, sceneId);
		base.OnBehaviourPlay(_1, _1);
	}
}
