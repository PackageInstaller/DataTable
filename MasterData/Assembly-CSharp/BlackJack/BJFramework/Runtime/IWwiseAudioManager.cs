using System;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime;

public interface IWwiseAudioManager : IAudioManager, ITickable
{
	uint PlayUISound(string p1, GameObject p2 = null);

	void UpdateAudioListenerLocation(Vector3 p1, Quaternion p2);

	void PlayBGMPlayListFromBeginning();

	bool SetGameObjectVolume(GameObject p1, float p2);

	uint PlayVoice(string p1, GameObject p2 = null, Action p3 = null, int p4 = 0);

	uint PlayVoice(string p1, GameObject p2 = null, uint p3 = 0u, AkCallbackManager.EventCallback p4 = null, int p5 = 0);

	bool SetSwitch(string p1, string p2, GameObject p3 = null);

	bool SetState(string p1, string p2);

	uint PlaySound(string p1, GameObject p2 = null, int p3 = 0, uint p4 = 0u, Action p5 = null);

	uint PlaySound(string p1, GameObject p2 = null, int p3 = 0, uint p4 = 0u, AkCallbackManager.EventCallback p5 = null);

	bool ExecuteActionOnPlayingID(AkActionOnEventType p1, uint p2, int p3 = 0);

	void StopSound(string p1, GameObject p2 = null, int p3 = 0);

	void StopPlayingID(uint p1, int p2 = 0);

	float GetEventLength(string p1);
}
