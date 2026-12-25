using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace ProjectU.LogicComp.Comp.Base;

public interface IGamePlayerRaffleBase
{
	IReadOnlyRaffle GetReadOnlyRaffle();

	Raffle GetRaffle();

	IReadOnlyPinBallSlotMachine GetReadOnlyPinBallSlotMachineById(int p1);

	bool CanDrawFromPinBallSlotMachine(int p1, int p2, int p3, out int p4);
}
