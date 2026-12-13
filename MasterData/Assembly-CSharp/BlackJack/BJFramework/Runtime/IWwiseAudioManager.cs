using System;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime;

public interface IWwiseAudioManager : IAudioManager, ITickable
{
	uint PlayUISound(string _1, GameObject _1 = null);

	void UpdateAudioListenerLocation(Vector3 _1, Quaternion _1);

	void PlayBGMPlayListFromBeginning();

	bool SetGameObjectVolume(GameObject _1, float _1);

	uint PlayVoice(string _1, GameObject _1 = null, Action _1 = null, int _1 = 0);

	uint PlayVoice(string _1, GameObject _1 = null, uint _1 = 0u, AkCallbackManager.EventCallback _1 = null, int _1 = 0);

	bool SetSwitch(string _1, string _1, GameObject _1 = null);

	bool SetState(string _1, string _1);

	uint PlaySound(string _1, GameObject _1 = null, int _1 = 0, uint _1 = 0u, Action _1 = null);

	uint PlaySound(string _1, GameObject _1 = null, int _1 = 0, uint _1 = 0u, AkCallbackManager.EventCallback _1 = null);

	bool ExecuteActionOnPlayingID(AkActionOnEventType _1, uint _1, int _1 = 0);

	void StopSound(string _1, GameObject _1 = null, int _1 = 0);

	void StopPlayingID(uint _1, int _1 = 0);

	float GetEventLength(string _1);
}
