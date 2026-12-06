using UnityEngine.Playables;

public class NJEMJOFFNDO : PlayableBehaviour
{
	private PlayableDirector DGHDEHALJAN;

	public override void OnPlayableCreate(Playable GJIMKFDJNAL)
	{
		DGHDEHALJAN = GJIMKFDJNAL.GetGraph().GetResolver() as PlayableDirector;
	}
}
