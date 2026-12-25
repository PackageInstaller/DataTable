using System.Collections.Generic;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public interface IReadOnlyRaffle
{
	IReadOnlyPinBallSlotMachine GetReadOnlyPinBallSlotMachineById(int p1);

	IEnumerable<IReadOnlyPinBallSlotMachine> GetAllReadOnlyPinBallSlotMachines();

	bool IsPinBallMachineExist(int p1);

	IEnumerable<IReadOnlyPinBallSlotMachine> GetReadOnlyPinBallSlotMachineByActivityId(int p1);
}
