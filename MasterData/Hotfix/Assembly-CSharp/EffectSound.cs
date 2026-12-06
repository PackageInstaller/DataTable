using Framework.Helper;
using Framework.Signal;

public class EffectSound : EffectSegment
{
	private CommonEffect _param;

	private float _delayTime;

	private bool _played;

	private AudioControl _audioControl;

	public override void Init(CommonEffect effect)
	{
		_param = effect;
		_delayTime = _param.delayForAudio;
		_played = false;
	}

	public override void Tick(float deltaTime)
	{
		if (!_played)
		{
			_delayTime -= deltaTime;
			if (_delayTime <= 0f)
			{
				Play();
			}
		}
	}

	private void OnDisable()
	{
		if (_played && _param.audioLifeDependent)
		{
			if (_audioControl != null)
			{
				MonoSingleton<AudioMgr>.Get().Terminate(_audioControl);
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_EffectAudioStop>()?.Invoke(_param.gameObject);
			}
		}
	}

	private void Play()
	{
		if (!_param.audioCheckVisible || IsVisible())
		{
			if (_param.useInternalAudio)
			{
				if (!string.IsNullOrEmpty(_param.audioSoundEffect.Path))
				{
					_audioControl = MonoSingleton<AudioMgr>.Get().PlayEffectAsset(_param.audioSoundEffect.Path, _param.audioChannel, 0f, _param.audioLoop, _param.audioVolume);
					if (_audioControl != null)
					{
						FollowTransform.Follow(_audioControl.transform, _param.transform);
					}
				}
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_EffectAudioPlay>()?.Invoke(_param.gameObject);
			}
		}
		_played = true;
	}
}
