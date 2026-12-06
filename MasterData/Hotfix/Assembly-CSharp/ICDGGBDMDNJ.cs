using System.Collections.Generic;
using UnityEngine.Playables;

public class ICDGGBDMDNJ : PlayableBehaviour
{
	public List<int> CPNOHDHPICH = new List<int>();

	private PlayableDirector DGHDEHALJAN;

	private uint KBOJDEKGPEK;

	public void CJOFACMEMFH(uint EICKOKPLAJM)
	{
		KBOJDEKGPEK = EICKOKPLAJM;
	}

	public void KOOBHJHKLJN(List<int> NNMCDGDLJOM)
	{
		CPNOHDHPICH = NNMCDGDLJOM;
	}

	public override void OnPlayableCreate(Playable GJIMKFDJNAL)
	{
		DGHDEHALJAN = GJIMKFDJNAL.GetGraph().GetResolver() as PlayableDirector;
	}

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
	}

	public override void OnPlayableDestroy(Playable GJIMKFDJNAL)
	{
		KBOJDEKGPEK = 0u;
		base.OnPlayableDestroy(GJIMKFDJNAL);
	}

	private bool PPJAINAKDMM()
	{
		if (CPNOHDHPICH.Count == 0 || KBOJDEKGPEK == 0)
		{
			return false;
		}
		if (CPNOHDHPICH.Contains((int)KBOJDEKGPEK))
		{
			return true;
		}
		return false;
	}

	public override void PrepareFrame(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		float num = (float)GJIMKFDJNAL.GetTime();
		float num2 = (float)GJIMKFDJNAL.GetDuration();
		if (num < num2 && PPJAINAKDMM())
		{
			DGHDEHALJAN.time += num2 - num;
		}
		base.PrepareFrame(GJIMKFDJNAL, CBJNHMPKKCN);
	}
}
