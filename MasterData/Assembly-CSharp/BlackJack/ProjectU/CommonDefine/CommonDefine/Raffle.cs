using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class Raffle : IReadOnlyRaffle
{
	public List<PinBallSlotMachine> PinBallSlotMachines { get; }

	private event Action EventOnDataUpdate;

	public Raffle()
	{
		PinBallSlotMachines = new List<PinBallSlotMachine>();
	}

	public Raffle(IEnumerable<PinBallSlotMachine> p1)
	{
		PinBallSlotMachines = new List<PinBallSlotMachine>(p1);
	}

	public PinBallSlotMachine GetPinBallSlotMachineById(int p1)
	{
		return PinBallSlotMachines.Find((PinBallSlotMachine pinBallSlotMachine) => pinBallSlotMachine.MachineId == p1);
	}

	public void AddPinBallSlotMachine(int p1, int p2)
	{
		if (PinBallSlotMachines.Find((PinBallSlotMachine pinBallSlotMachine) => pinBallSlotMachine.MachineId == p1) == null)
		{
			PinBallSlotMachine item = new PinBallSlotMachine(p1, p2);
			PinBallSlotMachines.Add(item);
			SetDirty();
		}
	}

	public void RemovePinBallMachineById(int p1)
	{
		PinBallSlotMachines.Remove((PinBallSlotMachine pinBallSlotMachine) => pinBallSlotMachine.MachineId == p1);
		SetDirty();
	}

	public void RegEventOnDataUpdate(Action p1)
	{
		EventOnDataUpdate += p1;
	}

	public IEnumerable<ItemInfo> DrawPinBallSlotMachineWithCount(int p1, int p2, Random p3, out IDictionary<int, int> p4, out IEnumerable<PrizeRecord> p5, DateTime p6, int p7)
	{
		IEnumerable<ItemInfo> result = PinBallSlotMachines.Find((PinBallSlotMachine pinBallSlotMachine) => pinBallSlotMachine.GetMachineId() == p1).DrawWithCount(p2, p3, out p4, out p5, p6, p7);
		SetDirty();
		return result;
	}

	public void OnDrawPinBallSlotMachineWithCountCompleted(int p1, IDictionary<int, int> p2, IEnumerable<PrizeRecord> p3, int p4)
	{
		PinBallSlotMachines.Find((PinBallSlotMachine pinBallSlotMachine) => pinBallSlotMachine.MachineId == p1).OnDrawWithCountCompleted(p2, p3, p4);
		SetDirty();
	}

	public bool IsPinBallMachineExist(int p1)
	{
		return PinBallSlotMachines.Exists((PinBallSlotMachine pinBallSlotMachine) => pinBallSlotMachine.MachineId == p1);
	}

	public IEnumerable<IReadOnlyPinBallSlotMachine> GetReadOnlyPinBallSlotMachineByActivityId(int p1)
	{
		foreach (PinBallSlotMachine pinBallSlotMachine in PinBallSlotMachines)
		{
			if (pinBallSlotMachine.AffiliatedActivityId == p1)
			{
				yield return pinBallSlotMachine;
			}
		}
	}

	private void SetDirty()
	{
		if (EventOnDataUpdate != null)
		{
			EventOnDataUpdate();
		}
	}

	public IReadOnlyPinBallSlotMachine GetReadOnlyPinBallSlotMachineById(int p1)
	{
		return PinBallSlotMachines.Find((PinBallSlotMachine pinBallSlotMachine) => pinBallSlotMachine.MachineId == p1);
	}

	public IEnumerable<IReadOnlyPinBallSlotMachine> GetAllReadOnlyPinBallSlotMachines()
	{
		foreach (PinBallSlotMachine pinBallSlotMachine in PinBallSlotMachines)
		{
			yield return pinBallSlotMachine;
		}
	}
}
