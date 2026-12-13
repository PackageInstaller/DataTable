using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompShrineBase : GamePlayerCompBase, IGamePlayerCompShrineBase, IGamePlayerShrineBase, IGamePlayerComp, IGameEventPipeListener
{
	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IOperateLog m_operateLog;

	protected IShrineDataContainerBase m_dcBase;

	protected GamePlayerCompShrineBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "Shrine";
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_dcBase = _0024kPB()._0024iLd();
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compConditionBase = _0024kPB()._0024ikD<IGamePlayerCompConditionBase>("Condition");
		m_compEventPipeBase._0024ZMD(this);
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			if (m_dcBase._0024xaE() == ShrineState.Concealment)
			{
				m_dcBase._0024WaE(ShrineState.Demand);
			}
			if (m_dcBase._0024xaE() == ShrineState.Work || m_dcBase._0024xaE() == ShrineState.DailyReward)
			{
				m_dcBase._0024XaE(m_dcBase._0024xaE());
				m_dcBase._0024waE(m_dcBase._0024saE());
				m_dcBase._0024WaE(ShrineState.None);
			}
			m_dcBase._0024TaE();
			m_dcBase._0024ZaE();
			m_dcBase._0024cAE();
			_0024lPB("OnDailyRefresh GameUserId={0} ShrineState={1} CurShrineTributePeriod={2} DailyTributeTimes={3} AccumulateTimes={4} LastShrineState={5} LastTributeTimes={6}", m_compBasicCtxBase._0024PeD(), m_dcBase._0024xaE(), m_dcBase._0024oaE(), m_dcBase._0024saE(), m_dcBase._0024uaE(), m_dcBase._0024yaE(), m_dcBase._0024VaE());
		};
		m_dcBase._0024RaE(m_compBasicCtxBase._0024Jpd());
		return true;
	}

	private int _0024cFc()
	{
		return (int)(m_compBasicCtxBase._0024Jpd() - m_dcBase._0024raE()).TotalMilliseconds;
	}

	public override void _0024ZPd(uint _1)
	{
		base._0024ZPd(_1);
		if (m_dcBase._0024yaE() == ShrineState.Work)
		{
			m_dcBase._0024OaE(_0024cFc());
			if (_0024dFc())
			{
				m_dcBase._0024XaE(ShrineState.DailyReward);
			}
		}
		else if (m_dcBase._0024xaE() == ShrineState.Work)
		{
			m_dcBase._0024OaE(_0024cFc());
			if (_0024CFc())
			{
				m_dcBase._0024WaE(ShrineState.DailyReward);
			}
		}
	}

	public void _0024IGe()
	{
		if (m_dcBase._0024yaE() == ShrineState.Work)
		{
			if (!_0024dFc())
			{
				ConfigDataShrineReward configDataShrineReward = ConfigDataLoader.Instance.GetConfigDataShrineReward(m_dcBase._0024VaE());
				if (configDataShrineReward != null)
				{
					m_dcBase._0024OaE(configDataShrineReward.OnlineTime * 1000);
					m_dcBase._0024XaE(ShrineState.DailyReward);
				}
			}
		}
		else if (m_dcBase._0024xaE() == ShrineState.Work && !_0024CFc())
		{
			ConfigDataShrineReward configDataShrineReward2 = ConfigDataLoader.Instance.GetConfigDataShrineReward(m_dcBase._0024saE());
			if (configDataShrineReward2 != null)
			{
				m_dcBase._0024OaE(configDataShrineReward2.OnlineTime * 1000);
				m_dcBase._0024WaE(ShrineState.DailyReward);
			}
		}
	}

	public bool _0024jGe(int _1, out int _1)
	{
		if (m_dcBase._0024xaE() != ShrineState.Demand)
		{
			_1 = 6607;
			return false;
		}
		m_dcBase._0024SaE();
		m_dcBase._0024WaE(ShrineState.Work);
		m_dcBase._0024paE();
		m_dcBase._0024QaE();
		m_dcBase._0024RaE(m_compBasicCtxBase._0024Jpd());
		m_dcBase._0024vaE(_1);
		foreach (KeyValuePair<int, ConfigDataShrineAccumulateReward> item in ConfigDataLoader.Instance.GetAllConfigDataShrineAccumulateReward())
		{
			if (item.Value.Count <= m_dcBase._0024uaE())
			{
				m_dcBase._0024aAE(item.Key);
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024CFc()
	{
		int num = m_dcBase._0024saE();
		ConfigDataShrineReward configDataShrineReward = ConfigDataLoader.Instance.GetConfigDataShrineReward(num);
		if (configDataShrineReward == null)
		{
			return false;
		}
		return _0024JGe(configDataShrineReward);
	}

	private bool _0024dFc()
	{
		int num = m_dcBase._0024VaE();
		ConfigDataShrineReward configDataShrineReward = ConfigDataLoader.Instance.GetConfigDataShrineReward(num);
		if (configDataShrineReward == null)
		{
			return false;
		}
		return _0024JGe(configDataShrineReward);
	}

	protected virtual bool _0024JGe(ConfigDataShrineReward _1)
	{
		return m_dcBase._0024oaE() + m_dcBase._0024PaE() >= _1.OnlineTime * 1000;
	}

	public int _0024utD()
	{
		return m_dcBase._0024oaE() + m_dcBase._0024PaE();
	}

	public int _0024UtD()
	{
		return m_dcBase._0024uaE();
	}

	public bool _0024vtD(out int _1)
	{
		int dailyTributeTimesMax = ConfigDataShrineReward.GetDailyTributeTimesMax();
		if (m_dcBase._0024saE() >= dailyTributeTimesMax)
		{
			_1 = 6601;
			return false;
		}
		int num = m_dcBase._0024saE() + 1;
		int cost = ConfigDataLoader.Instance.GetConfigDataShrineReward(num).Cost;
		if (!m_compBasicCtxBase._0024reD(CurrencyType.CurrencyType_Gold, cost))
		{
			_1 = 2018;
			return false;
		}
		if (m_dcBase._0024xaE() != ShrineState.Demand)
		{
			_1 = 6607;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024VtD(out int _1)
	{
		if (m_dcBase._0024xaE() != ShrineState.DailyReward)
		{
			_1 = 6606;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024wtD(out int _1)
	{
		if (m_dcBase._0024yaE() != ShrineState.DailyReward)
		{
			_1 = 6606;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024WtD(out int _1)
	{
		if (m_dcBase._0024xaE() != ShrineState.AccumulateReward)
		{
			_1 = 6606;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024xtD()
	{
		if (m_dcBase._0024xaE() == ShrineState.Demand)
		{
			int num = m_dcBase._0024saE() + 1;
			int cost = ConfigDataLoader.Instance.GetConfigDataShrineReward(num).Cost;
			m_compBasicCtxBase._0024FDD(CurrencyType.CurrencyType_Gold, -cost, GameFunctionType.GameFunctionType_Shrine, num.ToString());
			m_dcBase._0024SaE();
			m_dcBase._0024UaE();
			m_dcBase._0024WaE(ShrineState.Work);
			m_dcBase._0024paE();
			m_dcBase._0024QaE();
			m_dcBase._0024RaE(m_compBasicCtxBase._0024Jpd());
			m_operateLog.OutputWebActivityOperateLog("finishtask", WebActivityEventId.WebActivityEventId_ShrineTribute);
			_0024lPB("DailyTributeTimes={0}, AccumulateTributeTimes={1} ShrineState={2}", m_dcBase._0024saE(), m_dcBase._0024uaE(), m_dcBase._0024xaE());
		}
	}

	public bool _0024XtD(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataShrineShowInfo configDataShrineShowInfo = ConfigDataLoader.Instance.GetConfigDataShrineShowInfo(_1);
		if (configDataShrineShowInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (!m_compConditionBase._0024kkD(configDataShrineShowInfo.UnlockCondition, out _1))
		{
			return false;
		}
		return true;
	}

	protected void _0024DFc(int _1)
	{
		m_dcBase._0024dAE(_1);
	}

	public List<int> _0024ytD()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, ConfigDataShrineShowInfo> item in ConfigDataLoader.Instance.GetAllConfigDataShrineShowInfo())
		{
			ConfigDataShrineShowInfo value = item.Value;
			if (m_compConditionBase._0024kkD(value.UnlockCondition, out var _))
			{
				list.Add(value.ID);
			}
		}
		return list;
	}

	public int _0024YtD()
	{
		return m_dcBase._0024CAE();
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine> { GameEventIdDefine.PlayerLogout };
	}

	public void OnEvent(GameEvent _1)
	{
		if (_1.m_eventId == GameEventIdDefine.PlayerLogout)
		{
			_0024FFc();
		}
	}

	private void _0024eFc()
	{
		if (m_dcBase._0024xaE() == ShrineState.Concealment)
		{
			m_dcBase._0024WaE(ShrineState.Demand);
		}
		if (m_dcBase._0024xaE() == ShrineState.Work || m_dcBase._0024xaE() == ShrineState.DailyReward)
		{
			m_dcBase._0024XaE(m_dcBase._0024xaE());
			m_dcBase._0024waE(m_dcBase._0024saE());
			m_dcBase._0024WaE(ShrineState.None);
		}
		m_dcBase._0024TaE();
		m_dcBase._0024ZaE();
		m_dcBase._0024cAE();
		_0024lPB("OnDailyRefresh GameUserId={0} ShrineState={1} CurShrineTributePeriod={2} DailyTributeTimes={3} AccumulateTimes={4} LastShrineState={5} LastTributeTimes={6}", m_compBasicCtxBase._0024PeD(), m_dcBase._0024xaE(), m_dcBase._0024oaE(), m_dcBase._0024saE(), m_dcBase._0024uaE(), m_dcBase._0024yaE(), m_dcBase._0024VaE());
	}

	protected bool _0024EFc()
	{
		foreach (KeyValuePair<int, ConfigDataShrineAccumulateReward> item in ConfigDataLoader.Instance.GetAllConfigDataShrineAccumulateReward())
		{
			if (item.Value.Count <= m_dcBase._0024uaE() && !m_dcBase._0024AAE().Contains(item.Key))
			{
				return true;
			}
		}
		return false;
	}

	protected ConfigDataShrineAccumulateReward _0024fFc()
	{
		int num = m_dcBase._0024uaE();
		foreach (KeyValuePair<int, ConfigDataShrineAccumulateReward> item in ConfigDataLoader.Instance.GetAllConfigDataShrineAccumulateReward())
		{
			if (item.Value.Count <= num && !m_dcBase._0024AAE().Contains(item.Key))
			{
				return item.Value;
			}
		}
		return null;
	}

	private void _0024FFc()
	{
		m_dcBase._0024qaE(m_dcBase._0024oaE());
		m_dcBase._0024paE();
	}
}
