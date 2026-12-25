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

	protected GamePlayerCompShrineBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "Shrine";
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_dcBase = _0024NrB()._0024nrd();
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compConditionBase = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		m_compEventPipeBase._0024RtD(this);
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			if (m_dcBase._0024wiE() == ShrineState.Concealment)
			{
				m_dcBase._0024ViE(ShrineState.Demand);
			}
			if (m_dcBase._0024wiE() == ShrineState.Work || m_dcBase._0024wiE() == ShrineState.DailyReward)
			{
				m_dcBase._0024WiE(m_dcBase._0024wiE());
				m_dcBase._0024viE(m_dcBase._0024riE());
				m_dcBase._0024ViE(ShrineState.None);
			}
			m_dcBase._0024SiE();
			m_dcBase._0024YiE();
			m_dcBase._0024bIE();
			_0024OrB("OnDailyRefresh GameUserId={0} ShrineState={1} CurShrineTributePeriod={2} DailyTributeTimes={3} AccumulateTimes={4} LastShrineState={5} LastTributeTimes={6}", m_compBasicCtxBase._0024qkD(), m_dcBase._0024wiE(), m_dcBase._0024niE(), m_dcBase._0024riE(), m_dcBase._0024tiE(), m_dcBase._0024xiE(), m_dcBase._0024UiE());
		};
		m_dcBase._0024QiE(m_compBasicCtxBase._0024PUd());
		return true;
	}

	private int _0024PIc()
	{
		return (int)(m_compBasicCtxBase._0024PUd() - m_dcBase._0024qiE()).TotalMilliseconds;
	}

	public override void _0024FVd(uint p1)
	{
		base._0024FVd(p1);
		if (m_dcBase._0024xiE() == ShrineState.Work)
		{
			m_dcBase._0024NiE(_0024PIc());
			if (_0024QIc())
			{
				m_dcBase._0024WiE(ShrineState.DailyReward);
			}
		}
		else if (m_dcBase._0024wiE() == ShrineState.Work)
		{
			m_dcBase._0024NiE(_0024PIc());
			if (_0024qIc())
			{
				m_dcBase._0024ViE(ShrineState.DailyReward);
			}
		}
	}

	public void _0024Joe()
	{
		if (m_dcBase._0024xiE() == ShrineState.Work)
		{
			if (!_0024QIc())
			{
				ConfigDataShrineReward configDataShrineReward = ConfigDataLoader.Instance.GetConfigDataShrineReward(m_dcBase._0024UiE());
				if (configDataShrineReward != null)
				{
					m_dcBase._0024NiE(configDataShrineReward.OnlineTime * 1000);
					m_dcBase._0024WiE(ShrineState.DailyReward);
				}
			}
		}
		else if (m_dcBase._0024wiE() == ShrineState.Work && !_0024qIc())
		{
			ConfigDataShrineReward configDataShrineReward2 = ConfigDataLoader.Instance.GetConfigDataShrineReward(m_dcBase._0024riE());
			if (configDataShrineReward2 != null)
			{
				m_dcBase._0024NiE(configDataShrineReward2.OnlineTime * 1000);
				m_dcBase._0024ViE(ShrineState.DailyReward);
			}
		}
	}

	public bool _0024koe(int p1, out int p2)
	{
		if (m_dcBase._0024wiE() != ShrineState.Demand)
		{
			p2 = 6607;
			return false;
		}
		m_dcBase._0024RiE();
		m_dcBase._0024ViE(ShrineState.Work);
		m_dcBase._0024oiE();
		m_dcBase._0024PiE();
		m_dcBase._0024QiE(m_compBasicCtxBase._0024PUd());
		m_dcBase._0024uiE(p1);
		foreach (KeyValuePair<int, ConfigDataShrineAccumulateReward> item in ConfigDataLoader.Instance.GetAllConfigDataShrineAccumulateReward())
		{
			if (item.Value.Count <= m_dcBase._0024tiE())
			{
				m_dcBase._0024ziE(item.Key);
			}
		}
		p2 = 0;
		return true;
	}

	private bool _0024qIc()
	{
		int p = m_dcBase._0024riE();
		ConfigDataShrineReward configDataShrineReward = ConfigDataLoader.Instance.GetConfigDataShrineReward(p);
		if (configDataShrineReward == null)
		{
			return false;
		}
		return _0024Koe(configDataShrineReward);
	}

	private bool _0024QIc()
	{
		int p = m_dcBase._0024UiE();
		ConfigDataShrineReward configDataShrineReward = ConfigDataLoader.Instance.GetConfigDataShrineReward(p);
		if (configDataShrineReward == null)
		{
			return false;
		}
		return _0024Koe(configDataShrineReward);
	}

	protected virtual bool _0024Koe(ConfigDataShrineReward p1)
	{
		return m_dcBase._0024niE() + m_dcBase._0024OiE() >= p1.OnlineTime * 1000;
	}

	public int _0024NZD()
	{
		return m_dcBase._0024niE() + m_dcBase._0024OiE();
	}

	public int _0024oZD()
	{
		return m_dcBase._0024tiE();
	}

	public bool _0024OZD(out int p1)
	{
		int dailyTributeTimesMax = ConfigDataShrineReward.GetDailyTributeTimesMax();
		if (m_dcBase._0024riE() >= dailyTributeTimesMax)
		{
			p1 = 6601;
			return false;
		}
		int p2 = m_dcBase._0024riE() + 1;
		int cost = ConfigDataLoader.Instance.GetConfigDataShrineReward(p2).Cost;
		if (!m_compBasicCtxBase._0024RkD(CurrencyType.CurrencyType_Gold, cost))
		{
			p1 = 2018;
			return false;
		}
		if (m_dcBase._0024wiE() != ShrineState.Demand)
		{
			p1 = 6607;
			return false;
		}
		p1 = 0;
		return true;
	}

	public bool _0024pZD(out int p1)
	{
		if (m_dcBase._0024wiE() != ShrineState.DailyReward)
		{
			p1 = 6606;
			return false;
		}
		p1 = 0;
		return true;
	}

	public bool _0024PZD(out int p1)
	{
		if (m_dcBase._0024xiE() != ShrineState.DailyReward)
		{
			p1 = 6606;
			return false;
		}
		p1 = 0;
		return true;
	}

	public bool _0024qZD(out int p1)
	{
		if (m_dcBase._0024wiE() != ShrineState.AccumulateReward)
		{
			p1 = 6606;
			return false;
		}
		p1 = 0;
		return true;
	}

	public void _0024QZD()
	{
		if (m_dcBase._0024wiE() == ShrineState.Demand)
		{
			int p = m_dcBase._0024riE() + 1;
			int cost = ConfigDataLoader.Instance.GetConfigDataShrineReward(p).Cost;
			m_compBasicCtxBase._0024gJD(CurrencyType.CurrencyType_Gold, -cost, GameFunctionType.GameFunctionType_Shrine, p.ToString());
			m_dcBase._0024RiE();
			m_dcBase._0024TiE();
			m_dcBase._0024ViE(ShrineState.Work);
			m_dcBase._0024oiE();
			m_dcBase._0024PiE();
			m_dcBase._0024QiE(m_compBasicCtxBase._0024PUd());
			m_operateLog.OutputWebActivityOperateLog("finishtask", WebActivityEventId.WebActivityEventId_ShrineTribute);
			_0024OrB("DailyTributeTimes={0}, AccumulateTributeTimes={1} ShrineState={2}", m_dcBase._0024riE(), m_dcBase._0024tiE(), m_dcBase._0024wiE());
		}
	}

	public bool _0024rZD(int p1, out int p2)
	{
		p2 = 0;
		ConfigDataShrineShowInfo configDataShrineShowInfo = ConfigDataLoader.Instance.GetConfigDataShrineShowInfo(p1);
		if (configDataShrineShowInfo == null)
		{
			p2 = -111;
			return false;
		}
		if (!m_compConditionBase._0024cQD(configDataShrineShowInfo.UnlockCondition, out p2))
		{
			return false;
		}
		return true;
	}

	protected void _0024rIc(int p1)
	{
		m_dcBase._0024cIE(p1);
	}

	public List<int> _0024RZD()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, ConfigDataShrineShowInfo> item in ConfigDataLoader.Instance.GetAllConfigDataShrineShowInfo())
		{
			ConfigDataShrineShowInfo value = item.Value;
			if (m_compConditionBase._0024cQD(value.UnlockCondition, out var _))
			{
				list.Add(value.ID);
			}
		}
		return list;
	}

	public int _0024sZD()
	{
		return m_dcBase._0024BIE();
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine> { GameEventIdDefine.PlayerLogout };
	}

	public void OnEvent(GameEvent p1)
	{
		if (p1.m_eventId == GameEventIdDefine.PlayerLogout)
		{
			_0024tIc();
		}
	}

	private void _0024RIc()
	{
		if (m_dcBase._0024wiE() == ShrineState.Concealment)
		{
			m_dcBase._0024ViE(ShrineState.Demand);
		}
		if (m_dcBase._0024wiE() == ShrineState.Work || m_dcBase._0024wiE() == ShrineState.DailyReward)
		{
			m_dcBase._0024WiE(m_dcBase._0024wiE());
			m_dcBase._0024viE(m_dcBase._0024riE());
			m_dcBase._0024ViE(ShrineState.None);
		}
		m_dcBase._0024SiE();
		m_dcBase._0024YiE();
		m_dcBase._0024bIE();
		_0024OrB("OnDailyRefresh GameUserId={0} ShrineState={1} CurShrineTributePeriod={2} DailyTributeTimes={3} AccumulateTimes={4} LastShrineState={5} LastTributeTimes={6}", m_compBasicCtxBase._0024qkD(), m_dcBase._0024wiE(), m_dcBase._0024niE(), m_dcBase._0024riE(), m_dcBase._0024tiE(), m_dcBase._0024xiE(), m_dcBase._0024UiE());
	}

	protected bool _0024sIc()
	{
		foreach (KeyValuePair<int, ConfigDataShrineAccumulateReward> item in ConfigDataLoader.Instance.GetAllConfigDataShrineAccumulateReward())
		{
			if (item.Value.Count <= m_dcBase._0024tiE() && !m_dcBase._0024ZiE().Contains(item.Key))
			{
				return true;
			}
		}
		return false;
	}

	protected ConfigDataShrineAccumulateReward _0024SIc()
	{
		int num = m_dcBase._0024tiE();
		foreach (KeyValuePair<int, ConfigDataShrineAccumulateReward> item in ConfigDataLoader.Instance.GetAllConfigDataShrineAccumulateReward())
		{
			if (item.Value.Count <= num && !m_dcBase._0024ZiE().Contains(item.Key))
			{
				return item.Value;
			}
		}
		return null;
	}

	private void _0024tIc()
	{
		m_dcBase._0024piE(m_dcBase._0024niE());
		m_dcBase._0024oiE();
	}
}
