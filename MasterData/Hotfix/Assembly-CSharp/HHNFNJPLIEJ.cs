using CommonFrameWork;
using Lobby.World;
using UnityEngine.Playables;

public class HHNFNJPLIEJ : PlayableBehaviour
{
	private PlayableDirector DGHDEHALJAN;

	public ONJBKAJMPKI KAEPCNCBLBI;

	public override void OnPlayableCreate(Playable GJIMKFDJNAL)
	{
		DGHDEHALJAN = GJIMKFDJNAL.GetGraph().GetResolver() as PlayableDirector;
	}

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		base.OnBehaviourPlay(GJIMKFDJNAL, CBJNHMPKKCN);
		if (!(MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null))
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EJNCBIPMFDL(KAEPCNCBLBI);
		}
	}
}
