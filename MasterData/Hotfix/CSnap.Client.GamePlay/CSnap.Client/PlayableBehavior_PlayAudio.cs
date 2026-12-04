using UnityEngine.Playables;

namespace CSnap.Client;

public class PlayableBehavior_PlayAudio : PlayableBehaviorBase
{
	private int mAudioId = -1;

	public void SetAudioId(int _id)
	{
		mAudioId = _id;
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
	}
}
