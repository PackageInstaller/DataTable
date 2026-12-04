using System;

namespace CSnap.Client;

public interface ISystemScreenShotListenerProxy
{
	void Init();

	void Dispose();

	void OnApplicationPause(bool pauseStatus);

	void MonoUpdate();

	void StartListen();

	void StopListen();

	void SetListenCallback(Action<string> callback);
}
