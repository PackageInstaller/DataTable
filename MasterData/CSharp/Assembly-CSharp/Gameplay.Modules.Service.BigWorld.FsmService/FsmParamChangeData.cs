using Protocal.Cs;

namespace Gameplay.Modules.Service.BigWorld.FsmService;

public struct FsmParamChangeData(FsmParamChange fsmParamChange)
{
	public string paramName = fsmParamChange.paramName;

	public uint paramNameIndex = fsmParamChange.paramNameIndex;

	public int paramType = fsmParamChange.paramType;

	public int intValue = fsmParamChange.intValue;

	public float floatValue = fsmParamChange.floatValue;

	public bool boolValue = fsmParamChange.boolValue;
}
