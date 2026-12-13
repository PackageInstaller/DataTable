using System;
using System.Collections;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime;

public class AudioManager4CRI : IAudioManager, ITickable
{
	private static AudioManager4CRI m_instance;

	public static AudioManager4CRI Instance => m_instance;

	public static AudioManager4CRI CreateAudioManager()
	{
		if (m_instance == null)
		{
			m_instance = new AudioManager4CRI();
		}
		return m_instance;
	}

	public CRIProvider GetCRIProvider()
	{
		return null;
	}

	public void SetCRIProvider(CRIProvider _1)
	{
	}

	public void Tick()
	{
		throw new NotImplementedException();
	}

	public bool Initlize()
	{
		throw new NotImplementedException();
	}

	public void Uninitlize()
	{
		throw new NotImplementedException();
	}

	public IEnumerator Start(Action<bool> _1, params object[] _1)
	{
		throw new NotImplementedException();
	}

	public void SetVolumeToZero(bool _1, bool _1, bool _1, bool _1)
	{
		throw new NotImplementedException();
	}

	public void SetMuteState(bool _1, bool _1, bool _1, bool _1)
	{
		throw new NotImplementedException();
	}

	public void SetVolume(AudioType _1, float _1)
	{
		throw new NotImplementedException();
	}

	public void PlayBackGroundMusic(string _1, bool _1 = true)
	{
		throw new NotImplementedException();
	}

	public void PlaySpeech(string _1, float _1 = 1f, Action _1 = null)
	{
		throw new NotImplementedException();
	}

	public void PlayPlayerVoice(AudioClip _1, float _1 = 1f)
	{
		throw new NotImplementedException();
	}

	public void PlaySound(string _1, object _1, PlaySoundOption _1, bool _1 = false, float _1 = 1f)
	{
		throw new NotImplementedException();
	}

	public void StopAudio(AudioType _1, string _1 = null)
	{
		throw new NotImplementedException();
	}

	public void StopAll()
	{
		throw new NotImplementedException();
	}

	public bool IsAudioPlaying(AudioType _1, string _1 = null)
	{
		throw new NotImplementedException();
	}

	public void SetSoundParameter(string _1, float _1, GameObject _1 = null)
	{
		throw new NotImplementedException();
	}

	public void ClearSpeechCache()
	{
		throw new NotImplementedException();
	}

	public void SetLocalization(string _1)
	{
		throw new NotImplementedException();
	}

	public void EnableAudioPlugin(bool _1)
	{
		throw new NotImplementedException();
	}
}
