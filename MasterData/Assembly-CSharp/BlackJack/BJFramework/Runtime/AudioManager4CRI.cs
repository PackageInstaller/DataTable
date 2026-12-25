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

	public void SetCRIProvider(CRIProvider p1)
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

	public IEnumerator Start(Action<bool> p1, params object[] p2)
	{
		throw new NotImplementedException();
	}

	public void SetVolumeToZero(bool p1, bool p2, bool p3, bool p4)
	{
		throw new NotImplementedException();
	}

	public void SetMuteState(bool p1, bool p2, bool p3, bool p4)
	{
		throw new NotImplementedException();
	}

	public void SetVolume(AudioType p1, float p2)
	{
		throw new NotImplementedException();
	}

	public void PlayBackGroundMusic(string p1, bool p2 = true)
	{
		throw new NotImplementedException();
	}

	public void PlaySpeech(string p1, float p2 = 1f, Action p3 = null)
	{
		throw new NotImplementedException();
	}

	public void PlayPlayerVoice(AudioClip p1, float p2 = 1f)
	{
		throw new NotImplementedException();
	}

	public void PlaySound(string p1, object p2, PlaySoundOption p3, bool p4 = false, float p5 = 1f)
	{
		throw new NotImplementedException();
	}

	public void StopAudio(AudioType p1, string p2 = null)
	{
		throw new NotImplementedException();
	}

	public void StopAll()
	{
		throw new NotImplementedException();
	}

	public bool IsAudioPlaying(AudioType p1, string p2 = null)
	{
		throw new NotImplementedException();
	}

	public void SetSoundParameter(string p1, float p2, GameObject p3 = null)
	{
		throw new NotImplementedException();
	}

	public void ClearSpeechCache()
	{
		throw new NotImplementedException();
	}

	public void SetLocalization(string p1)
	{
		throw new NotImplementedException();
	}

	public void EnableAudioPlugin(bool p1)
	{
		throw new NotImplementedException();
	}
}
