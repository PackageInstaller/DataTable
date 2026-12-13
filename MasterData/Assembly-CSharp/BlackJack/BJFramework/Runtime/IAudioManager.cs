using System;
using System.Collections;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime;

public interface IAudioManager : ITickable
{
	bool Initlize();

	void Uninitlize();

	IEnumerator Start(Action<bool> _1, params object[] _1);

	void SetVolumeToZero(bool _1, bool _1, bool _1, bool _1);

	void SetMuteState(bool _1, bool _1, bool _1, bool _1);

	void SetVolume(AudioType _1, float _1);

	void PlayBackGroundMusic(string _1, bool _1 = true);

	void PlaySpeech(string _1, float _1 = 1f, Action _1 = null);

	void PlayPlayerVoice(AudioClip _1, float _1 = 1f);

	void PlaySound(string _1, object _1, PlaySoundOption _1, bool _1 = false, float _1 = 1f);

	void StopAudio(AudioType _1, string _1 = null);

	void StopAll();

	bool IsAudioPlaying(AudioType _1, string _1 = null);

	void SetSoundParameter(string _1, float _1, GameObject _1 = null);

	void ClearSpeechCache();

	void SetLocalization(string _1);

	void EnableAudioPlugin(bool _1);
}
