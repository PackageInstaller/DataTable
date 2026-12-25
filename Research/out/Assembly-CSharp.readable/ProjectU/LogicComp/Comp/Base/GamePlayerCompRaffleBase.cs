using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using ProjectU.LogicComp.DC.Base;

namespace ProjectU.LogicComp.Comp.Base;

public abstract class GamePlayerCompRaffleBase : GamePlayerCompBase, IGamePlayerCompRaffleBase, IGamePlayerComp, IGamePlayerRaffleBase
{
	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected Random m_random;

	private IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerMailBase m_compMailBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IReadOnlyRaffle ReadOnlyRaffle { get; private set; }

	protected Raffle RaffleObj { get; private set; }

	public event Action<int, int> EventOnDrawPinBallMachineCompleted;

	protected GamePlayerCompRaffleBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "Raffle";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		IRaffleDataContainerBase raffleDataContainerBase = _0024NrB()._0024CRd();
		ReadOnlyRaffle = raffleDataContainerBase.GetReadOnlyRaffle();
		RaffleObj = raffleDataContainerBase.GetRaffle();
		m_random = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx")._0024YJD();
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compMailBase = _0024NrB()._0024aQD<IGamePlayerCompMailBase>("Mail");
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += OnAddNewPinBallMachineActivity;
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += OnRemovePinBallMachineActivity;
		return true;
	}

	private void OnAddNewPinBallMachineActivity(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() != OperationalActivityType.OperationalActivityType_PinBallMachine)
		{
			return;
		}
		List<int> machineIds = new List<int>();
		p1._0024Fke().OperationalActivityParms.ForEach((ActivityParam activityParam) =>
		{
			machineIds.Add(activityParam.P1);
		});
		foreach (int item in machineIds)
		{
			RaffleObj.AddPinBallSlotMachine(item, p1._0024eke());
		}
	}

	private void OnRemovePinBallMachineActivity(ILBOperationalActivityBase p1)
	{
		List<int> list = new List<int>();
		IEnumerable<IReadOnlyPinBallSlotMachine> readOnlyPinBallSlotMachineByActivityId = ReadOnlyRaffle.GetReadOnlyPinBallSlotMachineByActivityId(p1._0024eke());
		if (readOnlyPinBallSlotMachineByActivityId == null)
		{
			return;
		}
		list.AddRange(readOnlyPinBallSlotMachineByActivityId.Select((IReadOnlyPinBallSlotMachine readOnlyPinBallSlotMachine) => readOnlyPinBallSlotMachine.GetMachineId()));
		foreach (int item in list)
		{
			RaffleObj.RemovePinBallMachineById(item);
		}
		AutomaticItemRecovery(list);
	}

	protected void FireEventOnDrawPinBallMachineCompleted(int p1, int p2)
	{
		if (EventOnDrawPinBallMachineCompleted != null)
		{
			EventOnDrawPinBallMachineCompleted(p1, p2);
		}
		GameEventDefault p3 = new GameEventDefault(GameEventIdDefine.DrawPinBallMachine, p2);
		m_compEventPipeBase._0024StD(p3);
	}

	protected virtual void AutomaticItemRecovery(IEnumerable<int> p1)
	{
	}

	public IReadOnlyRaffle GetReadOnlyRaffle()
	{
		return ReadOnlyRaffle;
	}

	public Raffle GetRaffle()
	{
		return RaffleObj;
	}

	public IReadOnlyPinBallSlotMachine GetReadOnlyPinBallSlotMachineById(int p1)
	{
		return ReadOnlyRaffle.GetReadOnlyPinBallSlotMachineById(p1);
	}

	public bool CanDrawFromPinBallSlotMachine(int p1, int p2, int p3, out int p4)
	{
		if (ConfigDataLoader.Instance.GetConfigDataPinballSlotMachineInfo(p1) == null)
		{
			p4 = 11300;
			return false;
		}
		if (!ReadOnlyRaffle.IsPinBallMachineExist(p1))
		{
			p4 = 11301;
			return false;
		}
		IReadOnlyPinBallSlotMachine readOnlyPinBallSlotMachineById = ReadOnlyRaffle.GetReadOnlyPinBallSlotMachineById(p1);
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(readOnlyPinBallSlotMachineById.GetAffiliatedActivityId());
		if (iLBOperationalActivityBase == null)
		{
			p4 = 6906;
			return false;
		}
		DateTime p5 = m_compBasicCtxBase._0024PUd();
		if (!iLBOperationalActivityBase._0024Kke(p5))
		{
			p4 = 6915;
			return false;
		}
		if (iLBOperationalActivityBase._0024mke())
		{
			p4 = 6928;
			return false;
		}
		if (!readOnlyPinBallSlotMachineById.IsPrizePoolUnlocked(p3))
		{
			p4 = 11306;
			return false;
		}
		if (!readOnlyPinBallSlotMachineById.IsPrizePoolOpen(p5, iLBOperationalActivityBase._0024Gke(), p3))
		{
			p4 = 11302;
			return false;
		}
		int signalRaffleMaxCout = ConfigDataLoader.Instance.GetConfigDataPinballSlotMachineInfo(p1).SignalRaffleMaxCout;
		if (p2 <= 0 || p2 % signalRaffleMaxCout != 0)
		{
			p4 = 11304;
			return false;
		}
		if (!readOnlyPinBallSlotMachineById.CanDrawPinBallWithCountInPrizePool(p2, p3))
		{
			p4 = 11305;
			return false;
		}
		if (!m_compBagBase._0024UiD(readOnlyPinBallSlotMachineById.GetDrawWithCountNeedMaterials(p2)))
		{
			p4 = 3002;
			return false;
		}
		if (m_compBagBase._0024uiD(out p4))
		{
			return false;
		}
		p4 = 0;
		return true;
	}
}
