using CSnap.Core;

namespace CustomGamePlay;

public interface IAiControllerService : IService
{
	void AddAiController(World _world, in AiControllerRegisterParam _registerParam);

	void RemoveController(World _world, uint _entityId);

	void ChangeAILODLevel(World _world, uint _entityId, EAiLodLevel lodLevel);

	void StartController(World _world, uint _entityId);

	void StopController(World _world, uint _entityId);

	void PauseController(World _world, uint _entityId);

	void ResumeController(World _world, uint _entityId);
}
