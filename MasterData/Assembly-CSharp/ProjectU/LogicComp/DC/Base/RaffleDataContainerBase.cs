using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace ProjectU.LogicComp.DC.Base;

public class RaffleDataContainerBase : IRaffleDataContainerBase
{
	private RaffleDataSectionBase m_ds;

	public void Init(RaffleDataSectionBase p1)
	{
		m_ds = p1;
	}

	public IEnumerable<IReadOnlyPinBallSlotMachine> GetAllReadOnlyPinBallSlotMachines()
	{
		foreach (PinBallSlotMachine pinBallSlotMachine in m_ds.RaffleData.PinBallSlotMachines)
		{
			yield return pinBallSlotMachine;
		}
	}

	public IEnumerable<PinBallSlotMachine> GetAllPinBallSlotMachines()
	{
		return m_ds.RaffleData.PinBallSlotMachines;
	}

	public IReadOnlyPinBallSlotMachine GetReadOnlyPinBallSlotMachineById(int p1)
	{
		return m_ds.RaffleData.PinBallSlotMachines.Find((PinBallSlotMachine pinBallSlotMachine) => pinBallSlotMachine.MachineId == p1);
	}

	public IReadOnlyRaffle GetReadOnlyRaffle()
	{
		return m_ds.RaffleData;
	}

	public Raffle GetRaffle()
	{
		return m_ds.RaffleData;
	}
}
