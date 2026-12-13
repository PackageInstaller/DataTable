using System.Collections.Generic;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public interface IReadOnlyRaffle
{
	IReadOnlyPinBallSlotMachine GetReadOnlyPinBallSlotMachineById(int _1);

	IEnumerable<IReadOnlyPinBallSlotMachine> GetAllReadOnlyPinBallSlotMachines();

	bool IsPinBallMachineExist(int _1);

	IEnumerable<IReadOnlyPinBallSlotMachine> GetReadOnlyPinBallSlotMachineByActivityId(int _1);
}
