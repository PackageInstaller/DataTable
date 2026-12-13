using System;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Common;
using UnityEngine.Playables;

[Serializable]
public class ActorMovePathBehaviour : PlayableBehaviour
{
	private PlayableDirector director;

	public int actorID;

	public int pathID;

	public override void OnPlayableCreate(Playable _1)
	{
		Debug.Log("[ActorMovePath] Init.");
		director = _1.GetGraph().GetResolver() as PlayableDirector;
	}

	public override void OnBehaviourPlay(Playable _1, FrameData _1)
	{
		Debug.Log("[ActorMovePath] Play.");
		Singleton<EventManager>.Instance._0024SNb(EventID.CampMovePath, actorID, pathID);
		base.OnBehaviourPlay(_1, _1);
	}

	public override void OnGraphStop(Playable _1)
	{
		base.OnGraphStop(_1);
	}
}
