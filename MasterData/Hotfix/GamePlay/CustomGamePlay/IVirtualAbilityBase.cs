using System;

namespace CustomGamePlay;

public interface IVirtualAbilityBase
{
	void FinishVirtualAbility();

	bool CheckAvailable();

	void RegisterOnVirtualAbilityInterrupt(Action callback);

	void UnregisterOnVirtualAbilityInterrupt(Action callback);
}
