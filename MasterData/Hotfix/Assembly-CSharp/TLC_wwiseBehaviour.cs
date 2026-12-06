using Framework.Helper;
using UnityEngine.Playables;

public class TLC_wwiseBehaviour : PlayableBehaviour
{
	public static uint NowPlayingId;

	public string WwiseBank;

	public string WwiseEvent;

	public override void OnBehaviourPlay(Playable playable, FrameData frameData)
	{
		if (MonoSingleton<WwiseAudioMgr>.Valid())
		{
			if (NowPlayingId != 0)
			{
				MonoSingleton<WwiseAudioMgr>.Get().CommonWwise_stop(NowPlayingId);
			}
			NowPlayingId = MonoSingleton<WwiseAudioMgr>.Get().CommonWwise_play(WwiseBank, WwiseEvent);
		}
	}

	public override void ProcessFrame(Playable playable, FrameData frameData, object playerData)
	{
	}
}
