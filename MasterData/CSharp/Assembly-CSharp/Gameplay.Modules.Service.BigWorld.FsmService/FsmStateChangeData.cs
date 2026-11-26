using Protocal.Cs;

namespace Gameplay.Modules.Service.BigWorld.FsmService;

public struct FsmStateChangeData(FsmStateChange fsmStateChange)
{
	public int sourceStateType = fsmStateChange.sourceStateType;

	public int targetStateType = fsmStateChange.targetStateType;
}
