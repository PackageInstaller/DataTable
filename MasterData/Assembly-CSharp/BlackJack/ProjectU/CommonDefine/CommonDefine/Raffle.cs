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

	public Raffle(IEnumerable<PinBallSlotMachine> _1)
	{
		PinBallSlotMachines = new List<PinBallSlotMachine>(_1);
	}

	public PinBallSlotMachine GetPinBallSlotMachineById(int _1)
	{
		return PinBallSlotMachines.Find((PinBallSlotMachine pinBallSlotMachine) => pinBallSlotMachine.MachineId == _1);
	}

	public void AddPinBallSlotMachine(int _1, int _1)
	{
		if (PinBallSlotMachines.Find((PinBallSlotMachine pinBallSlotMachine) => pinBallSlotMachine.MachineId == _1) == null)
		{
			PinBallSlotMachine item = new PinBallSlotMachine(_1, _1);
			PinBallSlotMachines.Add(item);
			SetDirty();
		}
	}

	public void RemovePinBallMachineById(int _1)
	{
		PinBallSlotMachines.Remove((PinBallSlotMachine pinBallSlotMachine) => pinBallSlotMachine.MachineId == _1);
		SetDirty();
	}

	public void RegEventOnDataUpdate(Action _1)
	{
		EventOnDataUpdate += _1;
	}

	public IEnumerable<ItemInfo> DrawPinBallSlotMachineWithCount(int _1, int _1, Random _1, out IDictionary<int, int> _1, out IEnumerable<PrizeRecord> _1, DateTime _1, int _1)
	{
		IEnumerable<ItemInfo> result = PinBallSlotMachines.Find((PinBallSlotMachine pinBallSlotMachine) => pinBallSlotMachine.GetMachineId() == _1).DrawWithCount(_1, _1, out _1, out _1, _1, _1);
		SetDirty();
		return result;
	}

	public void OnDrawPinBallSlotMachineWithCountCompleted(int _1, IDictionary<int, int> _1, IEnumerable<PrizeRecord> _1, int _1)
	{
		PinBallSlotMachines.Find((PinBallSlotMachine pinBallSlotMachine) => pinBallSlotMachine.MachineId == _1).OnDrawWithCountCompleted(_1, _1, _1);
		SetDirty();
	}

	public bool IsPinBallMachineExist(int _1)
	{
		return PinBallSlotMachines.Exists((PinBallSlotMachine pinBallSlotMachine) => pinBallSlotMachine.MachineId == _1);
	}

	public IEnumerable<IReadOnlyPinBallSlotMachine> GetReadOnlyPinBallSlotMachineByActivityId(int _1)
	{
		foreach (PinBallSlotMachine pinBallSlotMachine in PinBallSlotMachines)
		{
			if (pinBallSlotMachine.AffiliatedActivityId == _1)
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

	public IReadOnlyPinBallSlotMachine GetReadOnlyPinBallSlotMachineById(int _1)
	{
		return PinBallSlotMachines.Find((PinBallSlotMachine pinBallSlotMachine) => pinBallSlotMachine.MachineId == _1);
	}

	public IEnumerable<IReadOnlyPinBallSlotMachine> GetAllReadOnlyPinBallSlotMachines()
	{
		foreach (PinBallSlotMachine pinBallSlotMachine in PinBallSlotMachines)
		{
			yield return pinBallSlotMachine;
		}
	}
}
