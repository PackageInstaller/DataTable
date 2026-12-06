using UnityEngine;

public class LoopSwitchMusic : HotBehaviour
{
	private AudioSource _audio;

	private string[] _soundPaths = new string[4] { "Sounds/effect/move/move2.wav", "Sounds/effect/move/move4.wav", "Sounds/effect/move/move5.wav", "Sounds/effect/move/move5.wav" };

	private AudioClip[] _soundClips;

	private bool _isPlay;

	private int _curIndex;

	private float _lastSwithTime = -1f;

	public static LoopSwitchMusic Create(Transform parent, float volume)
	{
		GameObject gameObject = new GameObject("loopSwithMusic");
		Common.SetParent(gameObject.transform, parent);
		LoopSwitchMusic loopSwitchMusic = gameObject.AddHotComponent<LoopSwitchMusic>();
		loopSwitchMusic.Init(volume);
		return loopSwitchMusic;
	}

	private void Init(float volume)
	{
		AudioSource audioSource = gameObject.AddComponent<AudioSource>();
		audioSource.playOnAwake = false;
		audioSource.loop = false;
		audioSource.volume = volume;
		_audio = audioSource;
		_soundClips = new AudioClip[_soundPaths.Length];
		for (int i = 0; i < _soundPaths.Length; i++)
		{
			_soundClips[i] = WMResources.Load<AudioClip>(_soundPaths[i]);
		}
	}

	public void Play(bool isPlay)
	{
		if (!isPlay && _isPlay)
		{
			_audio.Stop();
		}
		_isPlay = isPlay;
	}

	public override void Update()
	{
		if (_isPlay)
		{
			float tick = Common.Tick;
			if (!(_lastSwithTime > 0f) || !(tick - _lastSwithTime < 0.5f))
			{
				_lastSwithTime = tick;
				_curIndex = (_curIndex + 1) % _soundClips.Length;
				_audio.clip = _soundClips[_curIndex];
				_audio.Play();
			}
		}
	}
}
