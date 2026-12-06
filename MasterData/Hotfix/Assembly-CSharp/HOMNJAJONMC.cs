using CommonFrameWork;
using Lobby.World;
using UnityEngine.Playables;

public class HOMNJAJONMC : PlayableBehaviour
{
	private PlayableDirector DGHDEHALJAN;

	public bool NEMEIKAIIFD;

	public override void OnPlayableCreate(Playable GJIMKFDJNAL)
	{
		DGHDEHALJAN = GJIMKFDJNAL.GetGraph().GetResolver() as PlayableDirector;
	}

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		if (!(MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null))
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.NAPGBCPLJIK(NEMEIKAIIFD);
		}
	}

	public override void OnBehaviourPause(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		base.OnBehaviourPause(GJIMKFDJNAL, CBJNHMPKKCN);
		if (!(MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null))
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.NAPGBCPLJIK(DOPNDNCHIAB: false);
		}
	}

	public override void OnGraphStop(Playable GJIMKFDJNAL)
	{
		base.OnGraphStop(GJIMKFDJNAL);
		if (!(MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null))
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.NAPGBCPLJIK(DOPNDNCHIAB: true);
		}
	}
}
