using CSnap.Core;

namespace CustomGamePlay;

public interface IFlowService : IService
{
	void AddFlow(World _world, FlowCreateParamStruct _createParam);

	bool CheckHasFlow(World _world, EFlowControllerType _flowType, int _intParam);

	void RemoveFlow(World _world, EFlowControllerType _flowType, int _intParam);

	void ActiveFlow(World _world, EFlowControllerType _flowType, int _intParam);

	void PauseFlow(World _world, EFlowControllerType _flowType, int _intParam);

	void ResumeFlow(World _world, EFlowControllerType _flowType, int _intParam);

	void ActiveFlowType(EFlowControllerType _flowType);

	void DeActiveFlowType(EFlowControllerType _flowType);

	bool CheckFlowTypeActive(EFlowControllerType _flowType);
}
