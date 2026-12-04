using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public interface IInteract
{
	void SetInteractInfor_Server(World _world, InteractBase _interactBase, Entity entityActor);

	void SetInteractInfor_Client(World _world, InteractNetDataComponent interactNetDataComponent, Entity entityActor);

	void DynamicInit(int dynamicInitParamIndex);

	InteractSpawnDataBase GetInteractData();

	void UpdateDataSet(InteractNetDataComponent netData, TransformPositionComponent positionComponent, TransformRotationComponent rotationComponent);

	void GetNotify();

	void GetTriggerEnterNotify();

	void GetTriggerStayNotify();

	void GetTriggerExitNotify();

	void Execute();
}
