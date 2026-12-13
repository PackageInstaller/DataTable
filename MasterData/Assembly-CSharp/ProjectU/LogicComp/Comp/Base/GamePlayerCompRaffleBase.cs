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

	protected GamePlayerCompRaffleBase(IGamePlayerCompOwner _1)
		: base(_1)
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
		IRaffleDataContainerBase raffleDataContainerBase = _0024kPB()._0024XLd();
		ReadOnlyRaffle = raffleDataContainerBase.GetReadOnlyRaffle();
		RaffleObj = raffleDataContainerBase.GetRaffle();
		m_random = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx")._0024yDD();
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compMailBase = _0024kPB()._0024ikD<IGamePlayerCompMailBase>("Mail");
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += OnAddNewPinBallMachineActivity;
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += OnRemovePinBallMachineActivity;
		return true;
	}

	private void OnAddNewPinBallMachineActivity(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() != OperationalActivityType.OperationalActivityType_PinBallMachine)
		{
			return;
		}
		List<int> machineIds = new List<int>();
		_1._0024ECe().OperationalActivityParms.ForEach((ActivityParam activityParam) =>
		{
			machineIds.Add(activityParam.P1);
		});
		foreach (int item in machineIds)
		{
			RaffleObj.AddPinBallSlotMachine(item, _1._0024dCe());
		}
	}

	private void OnRemovePinBallMachineActivity(ILBOperationalActivityBase _1)
	{
		List<int> list = new List<int>();
		IEnumerable<IReadOnlyPinBallSlotMachine> readOnlyPinBallSlotMachineByActivityId = ReadOnlyRaffle.GetReadOnlyPinBallSlotMachineByActivityId(_1._0024dCe());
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

	protected void FireEventOnDrawPinBallMachineCompleted(int _1, int _1)
	{
		if (EventOnDrawPinBallMachineCompleted != null)
		{
			EventOnDrawPinBallMachineCompleted(_1, _1);
		}
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.DrawPinBallMachine, _1);
		m_compEventPipeBase._0024AnD(gameEventDefault);
	}

	protected virtual void AutomaticItemRecovery(IEnumerable<int> _1)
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

	public IReadOnlyPinBallSlotMachine GetReadOnlyPinBallSlotMachineById(int _1)
	{
		return ReadOnlyRaffle.GetReadOnlyPinBallSlotMachineById(_1);
	}

	public bool CanDrawFromPinBallSlotMachine(int _1, int _1, int _1, out int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataPinballSlotMachineInfo(_1) == null)
		{
			_1 = 11300;
			return false;
		}
		if (!ReadOnlyRaffle.IsPinBallMachineExist(_1))
		{
			_1 = 11301;
			return false;
		}
		IReadOnlyPinBallSlotMachine readOnlyPinBallSlotMachineById = ReadOnlyRaffle.GetReadOnlyPinBallSlotMachineById(_1);
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024eTD(readOnlyPinBallSlotMachineById.GetAffiliatedActivityId());
		if (iLBOperationalActivityBase == null)
		{
			_1 = 6906;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (!iLBOperationalActivityBase._0024JCe(dateTime))
		{
			_1 = 6915;
			return false;
		}
		if (iLBOperationalActivityBase._0024lCe())
		{
			_1 = 6928;
			return false;
		}
		if (!readOnlyPinBallSlotMachineById.IsPrizePoolUnlocked(_1))
		{
			_1 = 11306;
			return false;
		}
		if (!readOnlyPinBallSlotMachineById.IsPrizePoolOpen(dateTime, iLBOperationalActivityBase._0024FCe(), _1))
		{
			_1 = 11302;
			return false;
		}
		int signalRaffleMaxCout = ConfigDataLoader.Instance.GetConfigDataPinballSlotMachineInfo(_1).SignalRaffleMaxCout;
		if (_1 <= 0 || _1 % signalRaffleMaxCout != 0)
		{
			_1 = 11304;
			return false;
		}
		if (!readOnlyPinBallSlotMachineById.CanDrawPinBallWithCountInPrizePool(_1, _1))
		{
			_1 = 11305;
			return false;
		}
		if (!m_compBagBase._0024ucD(readOnlyPinBallSlotMachineById.GetDrawWithCountNeedMaterials(_1)))
		{
			_1 = 3002;
			return false;
		}
		if (m_compBagBase._0024TcD(out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}
}
