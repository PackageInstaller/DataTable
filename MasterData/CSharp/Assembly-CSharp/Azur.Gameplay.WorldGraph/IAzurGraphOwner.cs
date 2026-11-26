using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.WorldGraph;

public interface IAzurGraphOwner : IClass
{
	EAzurGraphOwnerType GetOwnerType();

	EntityHandle GetAttachEntity();

	GraphOwner GetGraphOwner();

	void CreateGraphOwner(AzurGraphOwnerCreateDataBase paramData);

	IGraphOperateComponent GetComponent(EOperateType type);

	ulong GetUnitId();

	bool CheckInitialized();

	void Start();

	void Stop();

	void Update(float deltaTime);

	void Pause();

	void Resume();

	AzurGraphOwnerBase.EAzurGraphOwnerStatus GetStatus();

	bool SetExposedParameterValue<T>(string key, T value);

	bool GetExposedParameterValue<T>(string key, out T value);

	int GetRid();
}
