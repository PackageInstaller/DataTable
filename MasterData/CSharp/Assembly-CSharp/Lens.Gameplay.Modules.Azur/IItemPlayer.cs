using System.Collections.Generic;
using Azur.Gameplay.Core.Event;

namespace Lens.Gameplay.Modules.Azur;

public interface IItemPlayer
{
	void Pause();

	void Resume();

	void Play(string stateName);

	void Stop(string stateName);

	void StopAll();

	bool HasState(string stateName);

	string GetCurrentState();

	void SetSpeed(float speed);

	void SetTimeByRatio(string stateName, float ratio);

	void RegisterItemPlayerEvent(string stateName, EWorldItemPlayerEventType eventType, IEventDispatcher<EWorldItemPlayerEventType>.Listener callback);

	void UnRegisterItemPlayerEvent(string stateName, EWorldItemPlayerEventType eventType, IEventDispatcher<EWorldItemPlayerEventType>.Listener callback);

	void ClearItemPlayerEvent(string stateName);

	string GetPlayerName();

	IEnumerable<string> GetAllStateName();
}
