using System.Collections.Generic;
using Framework.Helper;
using Framework.Resource;
using UnityEngine;

public class AudioMgr : MonoBehaviour
{
	public enum Channel
	{
		Normal,
		Voice,
		UI
	}

	public GameObject audioHostPrefab;

	public string musicPrefix = "Prefab/SoundAsset/";

	public float maxNormalEffectVol = 3f;

	private float _mainVol = 1f;

	private float _bgmVol = 1f;

	private uint _effectVol = uint.MaxValue;

	private float _normalEffectTotalVol;

	private AudioControl _music;

	private List<AudioControl> _effectList = new List<AudioControl>();

	private AudioListener _listener;

	public AudioListener Listener => _listener;

	public bool IsPlayingBGM(string music)
	{
		if (_music != null)
		{
			return _music.name == music;
		}
		return false;
	}

	public void SetMainVolume(float vol)
	{
		_mainVol = vol;
		AudioListener.volume = _mainVol;
	}

	public void SetBGMVolume(float vol)
	{
		_bgmVol = vol;
		if (_music != null)
		{
			_music.ApplyVol(vol);
		}
	}

	public void MuteBGM(bool value)
	{
		if (_music != null)
		{
			if (value)
			{
				_music.StartFadeOut();
			}
			else
			{
				_music.StartFadeIn();
			}
		}
	}

	public void SetEffectChannelVolume(Channel channel, float vol)
	{
		SetChannelVol(channel, vol);
		ApplyEffectVol();
	}

	public void PlayBGMAsset(string assetName, float delay = 0f, float volume = 1f)
	{
		Terminate(_music);
		_music = PlayAsset(Singleton<AssetsManager>.Get().Load<GameObject>(musicPrefix + assetName));
		if (_music != null)
		{
			_music.repeatable = true;
			_music.fadeEffect = true;
			_music.BaseVolume = volume;
			_music.Source.priority = 0;
			_music.ApplyVol(_bgmVol);
			_music.Play(delay);
		}
	}

	public AudioControl PlayEffectAsset(string assetPath, Channel channel, float delay, bool loop, float volume)
	{
		AudioControl audioControl = PlayAsset(Singleton<AssetsManager>.Get().Load<GameObject>(assetPath));
		if (audioControl != null)
		{
			_effectList.Add(audioControl);
			audioControl.repeatable = loop;
			audioControl.Channel = channel;
			audioControl.BaseVolume = volume;
			audioControl.Source.priority = 255;
			audioControl.ApplyVol(GetChannelVol(channel));
			audioControl.Play(delay);
			if (channel == Channel.Normal)
			{
				_normalEffectTotalVol += volume;
				ApplyEffectVol();
			}
		}
		return audioControl;
	}

	public void TerminateAll()
	{
		TerminateBGM();
		TerminateEffects();
	}

	public void TerminateBGM()
	{
		Terminate(_music);
	}

	public void TerminateEffects()
	{
		while (_effectList.Count > 0)
		{
			Terminate(_effectList.get_Item(0));
		}
	}

	public void TerminateChannelEffects(Channel channel)
	{
		for (int num = _effectList.Count - 1; num >= 0; num--)
		{
			if (_effectList.get_Item(num).Channel == channel)
			{
				Terminate(_effectList.get_Item(num));
			}
		}
	}

	public void Terminate(AudioControl sound)
	{
		if (!(sound != null))
		{
			return;
		}
		if (_music == sound)
		{
			_music = null;
			sound.Stop();
		}
		else if (_effectList.Remove(sound))
		{
			if (sound.Channel == Channel.Normal)
			{
				_normalEffectTotalVol -= sound.BaseVolume;
			}
			sound.Stop();
			ApplyEffectVol();
		}
	}

	private void Awake()
	{
		GameObject gameObject = new GameObject("Listener");
		_listener = gameObject.AddComponent<AudioListener>();
		Misc.SetParent(gameObject.transform, transform);
		if (maxNormalEffectVol <= 0f)
		{
			maxNormalEffectVol = float.MaxValue;
		}
	}

	private AudioControl PlayAsset(GameObject asset)
	{
		GameObject gameObject = Object.Instantiate(asset);
		AudioControl component = gameObject.GetComponent<AudioControl>();
		if (component != null && gameObject.GetComponent<AudioSource>() != null)
		{
			gameObject.name = asset.name;
			gameObject.transform.parent = transform;
			return component;
		}
		return null;
	}

	private void ApplyEffectVol()
	{
		for (int i = 0; i < _effectList.Count; i++)
		{
			_effectList.get_Item(i).ApplyVol(GetChannelVol(_effectList.get_Item(i).Channel));
		}
	}

	private void ApplyVolByChannel(Channel channel)
	{
		for (int i = 0; i < _effectList.Count; i++)
		{
			if (_effectList.get_Item(i).Channel == channel)
			{
				_effectList.get_Item(i).ApplyVol(GetChannelVol(channel));
			}
		}
	}

	private void SetChannelVol(Channel channel, float vol)
	{
		int num = (int)(vol * 255f) & 0xFF;
		_effectVol &= (uint)(~(255 << (int)channel * 8));
		_effectVol |= (uint)(num << (int)channel * 8);
	}

	private float GetChannelVol(Channel channel)
	{
		float num = (float)((_effectVol & (uint)(255 << (int)channel * 8)) >> (int)channel * 8) / 255f;
		if (channel == Channel.Normal && _normalEffectTotalVol > maxNormalEffectVol)
		{
			num *= maxNormalEffectVol / _normalEffectTotalVol;
		}
		return num;
	}
}
