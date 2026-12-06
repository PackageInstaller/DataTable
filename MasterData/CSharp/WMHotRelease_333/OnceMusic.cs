using System.Collections.Generic;
using UnityEngine;

public class OnceMusic : SmoothHotBehaviour
{
	private AudioSource _audio;

	private Dictionary<string, float> _dicLastPlayTimes = new Dictionary<string, float>();

	public string soundPath { get; private set; }

	public static OnceMusic Create(Transform parent)
	{
		GameObject gameObject = new GameObject("onceSwithMusic");
		Common.SetParent(gameObject.transform, parent);
		OnceMusic onceMusic = gameObject.AddHotComponent<OnceMusic>();
		onceMusic.Init();
		return onceMusic;
	}

	private void Init()
	{
		AudioSource audioSource = gameObject.AddComponent<AudioSource>();
		audioSource.playOnAwake = false;
		audioSource.loop = false;
		_audio = audioSource;
	}

	public void Play(bool isPlay, string soundPath, float volume = 1f, float speed = 1f, float minInterval = 0f)
	{
		if (!isPlay)
		{
			_audio.Stop();
		}
		else
		{
			if (_audio.isPlaying && this.soundPath == soundPath)
			{
				return;
			}
			float tick = Common.Tick;
			if (!_dicLastPlayTimes.ContainsKey(soundPath) || !(tick - _dicLastPlayTimes.get_Item(soundPath) < minInterval))
			{
				_dicLastPlayTimes.set_Item(soundPath, tick);
				this.soundPath = soundPath;
				AudioClip audioClip = WMResources.Load<AudioClip>(soundPath);
				if (audioClip == null)
				{
					Debug.LogError("加载音效失败：" + soundPath);
				}
				_audio.clip = audioClip;
				_audio.volume = volume;
				_audio.pitch = speed;
				_audio.Play(0uL);
			}
		}
	}
}
