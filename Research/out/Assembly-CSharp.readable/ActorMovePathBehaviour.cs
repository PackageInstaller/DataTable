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

	public override void OnPlayableCreate(Playable p1)
	{
		Debug.Log("[ActorMovePath] Init.");
		director = p1.GetGraph().GetResolver() as PlayableDirector;
	}

	public override void OnBehaviourPlay(Playable p1, FrameData p2)
	{
		Debug.Log("[ActorMovePath] Play.");
		Singleton<EventManager>.Instance._0024cOb(EventID.CampMovePath, actorID, pathID);
		base.OnBehaviourPlay(p1, p2);
	}

	public override void OnGraphStop(Playable p1)
	{
		base.OnGraphStop(p1);
	}
}
