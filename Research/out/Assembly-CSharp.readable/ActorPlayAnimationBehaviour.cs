using System;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Common;
using UnityEngine.Playables;

[Serializable]
public class ActorPlayAnimationBehaviour : PlayableBehaviour
{
	private PlayableDirector director;

	public int actorID;

	public string aniStateName;

	public int interactionID;

	public override void OnPlayableCreate(Playable p1)
	{
		Debug.Log("[ActorPlayAnimation] Init.");
		director = p1.GetGraph().GetResolver() as PlayableDirector;
	}

	public override void OnBehaviourPlay(Playable p1, FrameData p2)
	{
		Debug.Log("[ActorPlayAnimation] Play.");
		if (interactionID > 0)
		{
			Singleton<EventManager>.Instance._0024cOb(EventID.CampInteraction, actorID, interactionID);
		}
		else
		{
			Singleton<EventManager>.Instance._0024cOb(EventID.PlayAnimation, actorID, aniStateName);
		}
		base.OnBehaviourPlay(p1, p2);
	}

	public override void OnGraphStop(Playable p1)
	{
		if (interactionID <= 0)
		{
			Singleton<EventManager>.Instance._0024BOb(EventID.RestoreAnimation, actorID);
		}
		base.OnGraphStop(p1);
	}
}
