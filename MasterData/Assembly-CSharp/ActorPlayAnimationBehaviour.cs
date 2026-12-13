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

	public override void OnPlayableCreate(Playable _1)
	{
		Debug.Log("[ActorPlayAnimation] Init.");
		director = _1.GetGraph().GetResolver() as PlayableDirector;
	}

	public override void OnBehaviourPlay(Playable _1, FrameData _1)
	{
		Debug.Log("[ActorPlayAnimation] Play.");
		if (interactionID > 0)
		{
			Singleton<EventManager>.Instance._0024wNb(EventID.CampInteraction, actorID, interactionID);
		}
		else
		{
			Singleton<EventManager>.Instance._0024wNb(EventID.PlayAnimation, actorID, aniStateName);
		}
		base.OnBehaviourPlay(_1, _1);
	}

	public override void OnGraphStop(Playable _1)
	{
		if (interactionID <= 0)
		{
			Singleton<EventManager>.Instance._0024VNb(EventID.RestoreAnimation, actorID);
		}
		base.OnGraphStop(_1);
	}
}
