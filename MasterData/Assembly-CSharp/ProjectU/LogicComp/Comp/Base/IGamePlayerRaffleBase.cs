using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace ProjectU.LogicComp.Comp.Base;

public interface IGamePlayerRaffleBase
{
	IReadOnlyRaffle GetReadOnlyRaffle();

	Raffle GetRaffle();

	IReadOnlyPinBallSlotMachine GetReadOnlyPinBallSlotMachineById(int _1);

	bool CanDrawFromPinBallSlotMachine(int _1, int _1, int _1, out int _1);
}
