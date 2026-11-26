using System;

namespace Lens.Gameplay.Modules.Azur.CommonUnitState;

public interface IUnitStateOwner
{
	ECommonUnitStateType GetCurrentStateType();

	void ChangeUnitState(ECommonUnitStateType stateType);

	void RegisterStateChange(Action<ECommonUnitStateType> callback);

	void UnregisterStateChange(Action<ECommonUnitStateType> callback);
}
