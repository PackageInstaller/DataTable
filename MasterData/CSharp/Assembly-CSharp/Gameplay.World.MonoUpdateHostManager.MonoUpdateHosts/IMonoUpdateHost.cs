using UnityEngine;

namespace Gameplay.World.MonoUpdateHostManager.MonoUpdateHosts;

public interface IMonoUpdateHost
{
	void Init();

	void Release();

	string GetComponentTypeName();

	int Register(MonoBehaviour mono);

	bool Deregister(int id);

	void UpdateAll(float dt);
}
