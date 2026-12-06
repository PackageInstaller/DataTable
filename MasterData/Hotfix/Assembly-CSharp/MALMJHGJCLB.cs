using CriTimeline.Atom;
using UnityEngine;
using UnityEngine.Playables;

public class MALMJHGJCLB : PlayableBehaviour
{
	public CriAtomAisacControlAsset LPGLJLFKGKP;

	public GameObject IMJEPJKHLDA;

	private GameObject GPBHNJFINOF;

	private void KJHIMHFJBPI(bool DOPNDNCHIAB)
	{
		if (LPGLJLFKGKP.atomAisacType == GALDLLMJJGJ.LobbyBGM && JFIJHGMFIDH.IMEHFOJFKKB != null && IMJEPJKHLDA != null)
		{
			if (DOPNDNCHIAB)
			{
				JFIJHGMFIDH.IMEHFOJFKKB.KOONIHAAGEJ(IMJEPJKHLDA, LPGLJLFKGKP.furnitureDistance);
			}
			else
			{
				JFIJHGMFIDH.IMEHFOJFKKB.OKGKDFAHOMC(IMJEPJKHLDA);
			}
		}
	}

	public override void OnGraphStop(Playable GJIMKFDJNAL)
	{
		if (LPGLJLFKGKP != null)
		{
			KJHIMHFJBPI(DOPNDNCHIAB: false);
		}
	}

	public override void OnBehaviourPause(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		if (LPGLJLFKGKP != null)
		{
			KJHIMHFJBPI(DOPNDNCHIAB: false);
		}
	}

	public override void OnPlayableDestroy(Playable GJIMKFDJNAL)
	{
		if (LPGLJLFKGKP != null)
		{
			KJHIMHFJBPI(DOPNDNCHIAB: false);
		}
	}

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		if (LPGLJLFKGKP != null && Application.isPlaying)
		{
			KJHIMHFJBPI(DOPNDNCHIAB: true);
		}
	}
}
