using System;
using System.Collections;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime;

public interface IAudioManager : ITickable
{
	bool Initlize();

	void Uninitlize();

	IEnumerator Start(Action<bool> p1, params object[] p2);

	void SetVolumeToZero(bool p1, bool p2, bool p3, bool p4);

	void SetMuteState(bool p1, bool p2, bool p3, bool p4);

	void SetVolume(AudioType p1, float p2);

	void PlayBackGroundMusic(string p1, bool p2 = true);

	void PlaySpeech(string p1, float p2 = 1f, Action p3 = null);

	void PlayPlayerVoice(AudioClip p1, float p2 = 1f);

	void PlaySound(string p1, object p2, PlaySoundOption p3, bool p4 = false, float p5 = 1f);

	void StopAudio(AudioType p1, string p2 = null);

	void StopAll();

	bool IsAudioPlaying(AudioType p1, string p2 = null);

	void SetSoundParameter(string p1, float p2, GameObject p3 = null);

	void ClearSpeechCache();

	void SetLocalization(string p1);

	void EnableAudioPlugin(bool p1);
}
