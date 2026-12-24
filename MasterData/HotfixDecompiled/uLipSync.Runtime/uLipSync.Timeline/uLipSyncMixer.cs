namespace uLipSync.Timeline
{
	public class uLipSyncMixer : PlayableBehaviour
	{
		private uLipSyncTimelineEvent _target;

		private Dictionary<string, float> _phonemeRatio = new Dictionary<string, float>();

		public uLipSyncTrack track { get; set; }

		public TimelineClip[] clips { get; set; }

		public override void OnBehaviourPause(Playable playable, FrameData info)
		{
			if ((bool)_target)
			{
				_target.OnStop();
			}
		}

		public override void ProcessFrame(Playable playable, FrameData info, object playerData)
		{
			_target = playerData as uLipSyncTimelineEvent;
			if (!_target)
			{
				return;
			}
			float num = 0f;
			_phonemeRatio.Clear();
			for (int i = 0; i < clips.Length; i++)
			{
				_ = clips[i];
				uLipSyncClip uLipSyncClip2 = clips[i].asset as uLipSyncClip;
				uLipSyncBehaviour behaviour = uLipSyncClip2.behaviour;
				float inputWeight = playable.GetInputWeight(i);
				num += behaviour.frame.volume * uLipSyncClip2.volume * inputWeight;
				foreach (BakedPhonemeRatio phoneme in behaviour.frame.phonemes)
				{
					if (!_phonemeRatio.ContainsKey(phoneme.phoneme))
					{
						_phonemeRatio.Add(phoneme.phoneme, 0f);
					}
					_phonemeRatio[phoneme.phoneme] += phoneme.ratio * inputWeight;
				}
			}
			BakedFrame zero = BakedFrame.zero;
			zero.volume = num;
			foreach (KeyValuePair<string, float> item in _phonemeRatio)
			{
				zero.phonemes.Add(new BakedPhonemeRatio
				{
					phoneme = item.Key,
					ratio = item.Value
				});
			}
			_target.OnFrame(zero);
		}
	}
}
