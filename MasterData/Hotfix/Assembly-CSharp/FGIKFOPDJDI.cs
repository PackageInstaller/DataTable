using Spine.Unity;
using UnityEngine.Playables;

public class FGIKFOPDJDI : PlayableBehaviour
{
	public string LFGOCJJOAIB;

	private SkeletonAnimation EAFJIHCFNDL;

	public override void OnPlayableCreate(Playable GJIMKFDJNAL)
	{
	}

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		if (EAFJIHCFNDL == null && CBJNHMPKKCN.output.GetUserData() is SkeletonAnimation eAFJIHCFNDL)
		{
			EAFJIHCFNDL = eAFJIHCFNDL;
		}
		if (!(EAFJIHCFNDL == null))
		{
			if (MFOJJCADFLK.FNGCCMMKDEK(LFGOCJJOAIB))
			{
				LFGOCJJOAIB = EAFJIHCFNDL.AnimationName;
			}
			EAFJIHCFNDL.AnimationState.ClearTracks();
			EAFJIHCFNDL.AnimationState.SetAnimation(0, LFGOCJJOAIB, loop: false);
		}
	}

	public override void OnBehaviourPause(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
	}

	public override void OnGraphStop(Playable GJIMKFDJNAL)
	{
	}
}
