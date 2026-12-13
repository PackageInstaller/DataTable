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

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_dcBase = _0024fQB()._0024lqd();
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compConditionBase = _0024fQB()._0024ypD<IGamePlayerCompConditionBase>("Condition");
		m_compEventPipeBase._0024PsD(this);
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			if (m_dcBase._0024FhE() == ShrineState.Concealment)
			{
				m_dcBase._0024fhE(ShrineState.Demand);
			}
			if (m_dcBase._0024FhE() == ShrineState.Work || m_dcBase._0024FhE() == ShrineState.DailyReward)
			{
				m_dcBase._0024ghE(m_dcBase._0024FhE());
				m_dcBase._0024EhE(m_dcBase._0024AhE());
				m_dcBase._0024fhE(ShrineState.None);
			}
			m_dcBase._0024chE();
			m_dcBase._0024ihE();
			m_dcBase._0024KhE();
			_0024gQB("OnDailyRefresh GameUserId={0} ShrineState={1} CurShrineTributePeriod={2} DailyTributeTimes={3} AccumulateTimes={4} LastShrineState={5} LastTributeTimes={6}", m_compBasicCtxBase._0024ojD(), m_dcBase._0024FhE(), m_dcBase._0024WGE(), m_dcBase._0024AhE(), m_dcBase._0024ChE(), m_dcBase._0024GhE(), m_dcBase._0024ehE());
		};
		m_dcBase._0024ahE(m_compBasicCtxBase._0024NTd());
		return true;
	}

	private int _0024Bic()
	{
		return (int)(m_compBasicCtxBase._0024NTd() - m_dcBase._0024ZGE()).TotalMilliseconds;
	}

	public override void _0024DUd(uint _1)
	{
		base._0024DUd(_1);
		if (m_dcBase._0024GhE() == ShrineState.Work)
		{
			m_dcBase._0024xGE(_0024Bic());
			if (_0024Cic())
			{
				m_dcBase._0024ghE(ShrineState.DailyReward);
			}
		}
		else if (m_dcBase._0024FhE() == ShrineState.Work)
		{
			m_dcBase._0024xGE(_0024Bic());
			if (_0024cic())
			{
				m_dcBase._0024fhE(ShrineState.DailyReward);
			}
		}
	}

	public void _0024UMe()
	{
		if (m_dcBase._0024GhE() == ShrineState.Work)
		{
			if (!_0024Cic())
			{
				ConfigDataShrineReward configDataShrineReward = ConfigDataLoader.Instance.GetConfigDataShrineReward(m_dcBase._0024ehE());
				if (configDataShrineReward != null)
				{
					m_dcBase._0024xGE(configDataShrineReward.OnlineTime * 1000);
					m_dcBase._0024ghE(ShrineState.DailyReward);
				}
			}
		}
		else if (m_dcBase._0024FhE() == ShrineState.Work && !_0024cic())
		{
			ConfigDataShrineReward configDataShrineReward2 = ConfigDataLoader.Instance.GetConfigDataShrineReward(m_dcBase._0024AhE());
			if (configDataShrineReward2 != null)
			{
				m_dcBase._0024xGE(configDataShrineReward2.OnlineTime * 1000);
				m_dcBase._0024fhE(ShrineState.DailyReward);
			}
		}
	}

	public bool _0024vMe(int _1, out int _1)
	{
		if (m_dcBase._0024FhE() != ShrineState.Demand)
		{
			_1 = 6607;
			return false;
		}
		m_dcBase._0024bhE();
		m_dcBase._0024fhE(ShrineState.Work);
		m_dcBase._0024XGE();
		m_dcBase._0024zGE();
		m_dcBase._0024ahE(m_compBasicCtxBase._0024NTd());
		m_dcBase._0024DhE(_1);
		foreach (KeyValuePair<int, ConfigDataShrineAccumulateReward> item in ConfigDataLoader.Instance.GetAllConfigDataShrineAccumulateReward())
		{
			if (item.Value.Count <= m_dcBase._0024ChE())
			{
				m_dcBase._0024IhE(item.Key);
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024cic()
	{
		int num = m_dcBase._0024AhE();
		ConfigDataShrineReward configDataShrineReward = ConfigDataLoader.Instance.GetConfigDataShrineReward(num);
		if (configDataShrineReward == null)
		{
			return false;
		}
		return _0024VMe(configDataShrineReward);
	}

	private bool _0024Cic()
	{
		int num = m_dcBase._0024ehE();
		ConfigDataShrineReward configDataShrineReward = ConfigDataLoader.Instance.GetConfigDataShrineReward(num);
		if (configDataShrineReward == null)
		{
			return false;
		}
		return _0024VMe(configDataShrineReward);
	}

	protected virtual bool _0024VMe(ConfigDataShrineReward _1)
	{
		return m_dcBase._0024WGE() + m_dcBase._0024yGE() >= _1.OnlineTime * 1000;
	}

	public int _0024LYD()
	{
		return m_dcBase._0024WGE() + m_dcBase._0024yGE();
	}

	public int _0024mYD()
	{
		return m_dcBase._0024ChE();
	}

	public bool _0024MYD(out int _1)
	{
		int dailyTributeTimesMax = ConfigDataShrineReward.GetDailyTributeTimesMax();
		if (m_dcBase._0024AhE() >= dailyTributeTimesMax)
		{
			_1 = 6601;
			return false;
		}
		int num = m_dcBase._0024AhE() + 1;
		int cost = ConfigDataLoader.Instance.GetConfigDataShrineReward(num).Cost;
		if (!m_compBasicCtxBase._0024PjD(CurrencyType.CurrencyType_Gold, cost))
		{
			_1 = 2018;
			return false;
		}
		if (m_dcBase._0024FhE() != ShrineState.Demand)
		{
			_1 = 6607;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024nYD(out int _1)
	{
		if (m_dcBase._0024FhE() != ShrineState.DailyReward)
		{
			_1 = 6606;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024NYD(out int _1)
	{
		if (m_dcBase._0024GhE() != ShrineState.DailyReward)
		{
			_1 = 6606;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024oYD(out int _1)
	{
		if (m_dcBase._0024FhE() != ShrineState.AccumulateReward)
		{
			_1 = 6606;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024OYD()
	{
		if (m_dcBase._0024FhE() == ShrineState.Demand)
		{
			int num = m_dcBase._0024AhE() + 1;
			int cost = ConfigDataLoader.Instance.GetConfigDataShrineReward(num).Cost;
			m_compBasicCtxBase._0024eID(CurrencyType.CurrencyType_Gold, -cost, GameFunctionType.GameFunctionType_Shrine, num.ToString());
			m_dcBase._0024bhE();
			m_dcBase._0024dhE();
			m_dcBase._0024fhE(ShrineState.Work);
			m_dcBase._0024XGE();
			m_dcBase._0024zGE();
			m_dcBase._0024ahE(m_compBasicCtxBase._0024NTd());
			m_operateLog.OutputWebActivityOperateLog("finishtask", WebActivityEventId.WebActivityEventId_ShrineTribute);
			_0024gQB("DailyTributeTimes={0}, AccumulateTributeTimes={1} ShrineState={2}", m_dcBase._0024AhE(), m_dcBase._0024ChE(), m_dcBase._0024FhE());
		}
	}

	public bool _0024pYD(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataShrineShowInfo configDataShrineShowInfo = ConfigDataLoader.Instance.GetConfigDataShrineShowInfo(_1);
		if (configDataShrineShowInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (!m_compConditionBase._0024aPD(configDataShrineShowInfo.UnlockCondition, out _1))
		{
			return false;
		}
		return true;
	}

	protected void _0024dic(int _1)
	{
		m_dcBase._0024LhE(_1);
	}

	public List<int> _0024PYD()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, ConfigDataShrineShowInfo> item in ConfigDataLoader.Instance.GetAllConfigDataShrineShowInfo())
		{
			ConfigDataShrineShowInfo value = item.Value;
			if (m_compConditionBase._0024aPD(value.UnlockCondition, out var _))
			{
				list.Add(value.ID);
			}
		}
		return list;
	}

	public int _0024qYD()
	{
		return m_dcBase._0024lhE();
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine> { GameEventIdDefine.PlayerLogout };
	}

	public void OnEvent(GameEvent _1)
	{
		if (_1.m_eventId == GameEventIdDefine.PlayerLogout)
		{
			_0024fic();
		}
	}

	private void _0024Dic()
	{
		if (m_dcBase._0024FhE() == ShrineState.Concealment)
		{
			m_dcBase._0024fhE(ShrineState.Demand);
		}
		if (m_dcBase._0024FhE() == ShrineState.Work || m_dcBase._0024FhE() == ShrineState.DailyReward)
		{
			m_dcBase._0024ghE(m_dcBase._0024FhE());
			m_dcBase._0024EhE(m_dcBase._0024AhE());
			m_dcBase._0024fhE(ShrineState.None);
		}
		m_dcBase._0024chE();
		m_dcBase._0024ihE();
		m_dcBase._0024KhE();
		_0024gQB("OnDailyRefresh GameUserId={0} ShrineState={1} CurShrineTributePeriod={2} DailyTributeTimes={3} AccumulateTimes={4} LastShrineState={5} LastTributeTimes={6}", m_compBasicCtxBase._0024ojD(), m_dcBase._0024FhE(), m_dcBase._0024WGE(), m_dcBase._0024AhE(), m_dcBase._0024ChE(), m_dcBase._0024GhE(), m_dcBase._0024ehE());
	}

	protected bool _0024eic()
	{
		foreach (KeyValuePair<int, ConfigDataShrineAccumulateReward> item in ConfigDataLoader.Instance.GetAllConfigDataShrineAccumulateReward())
		{
			if (item.Value.Count <= m_dcBase._0024ChE() && !m_dcBase._0024jhE().Contains(item.Key))
			{
				return true;
			}
		}
		return false;
	}

	protected ConfigDataShrineAccumulateReward _0024Eic()
	{
		int num = m_dcBase._0024ChE();
		foreach (KeyValuePair<int, ConfigDataShrineAccumulateReward> item in ConfigDataLoader.Instance.GetAllConfigDataShrineAccumulateReward())
		{
			if (item.Value.Count <= num && !m_dcBase._0024jhE().Contains(item.Key))
			{
				return item.Value;
			}
		}
		return null;
	}

	private void _0024fic()
	{
		m_dcBase._0024YGE(m_dcBase._0024WGE());
		m_dcBase._0024XGE();
	}
}
