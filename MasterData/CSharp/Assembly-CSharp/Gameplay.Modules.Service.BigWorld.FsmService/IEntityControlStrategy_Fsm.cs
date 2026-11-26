using Lens.Gameplay.Modules.BigWorld;

namespace Gameplay.Modules.Service.BigWorld.FsmService;

public interface IEntityControlStrategy_Fsm
{
	void OnIntParamSync(int paramNameIndex, int value);

	void OnFloatParamSync(int paramNameIndex, float value);

	void OnBoolParamSync(int paramNameIndex, bool value);

	void OnTriggerParamSync(int paramNameIndex);

	void OnStateChangeSync(EFsmStateType sourceStateType, EFsmStateType targetStateType, IFsmArgs args = null);
}
