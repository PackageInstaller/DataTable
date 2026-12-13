using System.Collections.Generic;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace ProjectU.LogicComp.DC.Base;

public interface IRaffleDataContainerBase
{
	IEnumerable<IReadOnlyPinBallSlotMachine> GetAllReadOnlyPinBallSlotMachines();

	IEnumerable<PinBallSlotMachine> GetAllPinBallSlotMachines();

	IReadOnlyPinBallSlotMachine GetReadOnlyPinBallSlotMachineById(int _1);

	IReadOnlyRaffle GetReadOnlyRaffle();

	Raffle GetRaffle();
}
