using UnityEngine.Playables;

public class KMEIALHAFLK : PlayableBehaviour
{
	private PlayableDirector DGHDEHALJAN;

	public override void OnPlayableCreate(Playable GJIMKFDJNAL)
	{
		DGHDEHALJAN = GJIMKFDJNAL.GetGraph().GetResolver() as PlayableDirector;
	}

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
	}

	public override void PrepareFrame(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		float num = (float)GJIMKFDJNAL.GetTime();
		float num2 = (float)GJIMKFDJNAL.GetDuration();
		if (num < num2)
		{
			DGHDEHALJAN.time += num2 - num;
		}
		base.PrepareFrame(GJIMKFDJNAL, CBJNHMPKKCN);
	}
}
