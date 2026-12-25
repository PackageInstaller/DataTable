using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompBackFlowBase : GamePlayerCompBase, IGamePlayerCompBackFlowBase, IGamePlayerComp, IGamePlayerBackFlowBase, IGameEventPipeListener
{
	private IBackFlowDataContainerBase _0024Jib;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompExchangeStoreBase m_compExchangeStoreBase;

	private static readonly List<GameEventIdDefine> _0024kib = new List<GameEventIdDefine>
	{
		GameEventIdDefine.OperationalActivityAdded,
		GameEventIdDefine.OperationalActivityRemoved
	};

	protected GamePlayerCompBackFlowBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "BackFlow";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compConditionBase = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compExchangeStoreBase = _0024NrB()._0024aQD<IGamePlayerCompExchangeStoreBase>("ExchangeStore");
		_0024Jib = _0024NrB()._0024hRd();
		m_compEventPipeBase._0024RtD(this);
		return true;
	}

	public bool _0024kiD(int p1, out int p2)
	{
		if (!_0024Jib._0024uue().Contains(p1))
		{
			p2 = 13201;
			return false;
		}
		if (_0024Jib._0024vue().Contains(p1))
		{
			p2 = 13202;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024zZD(OperationalActivityType.OperationalActivityType_BackFlow);
		if (iLBOperationalActivityBase == null || iLBOperationalActivityBase._0024Jke(m_compBasicCtxBase._0024PUd()) || iLBOperationalActivityBase._0024eke() != _0024Jib._0024tue())
		{
			p2 = 6906;
			return false;
		}
		p2 = 0;
		return true;
	}

	public List<int> _0024KiD(BackFlowBlessFunType p1)
	{
		List<int> list = new List<int>();
		if (m_compOperationalActivityBase._0024cae())
		{
			return null;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024zZD(OperationalActivityType.OperationalActivityType_BackFlow);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(m_compBasicCtxBase._0024PUd()))
		{
			return null;
		}
		ConfigDataBackFlowActivity configDataBackFlowActivity = OperationalActivityHelper._0024Ckb(iLBOperationalActivityBase._0024eke(), BackFlowType.BackFlowType_Bless);
		if (configDataBackFlowActivity == null)
		{
			return null;
		}
		foreach (ActivityParam operationalActivityParm in configDataBackFlowActivity.OperationalActivityParms)
		{
			ConfigDataBackFlowBlessItemInfo configDataBackFlowBlessItemInfo = ConfigDataLoader.Instance.GetConfigDataBackFlowBlessItemInfo(operationalActivityParm.P1);
			if (configDataBackFlowBlessItemInfo == null || (configDataBackFlowBlessItemInfo.UnlockConds.Count > 0 && !m_compConditionBase._0024cQD(configDataBackFlowBlessItemInfo.UnlockConds, out var _)))
			{
				continue;
			}
			foreach (int item in configDataBackFlowBlessItemInfo.FunBless)
			{
				ConfigDataBackFlowBlessInfo configDataBackFlowBlessInfo = ConfigDataLoader.Instance.GetConfigDataBackFlowBlessInfo(item);
				if (configDataBackFlowBlessInfo != null && configDataBackFlowBlessInfo.FunType == p1 && (configDataBackFlowBlessInfo.Conditions.Count <= 0 || m_compConditionBase._0024cQD(configDataBackFlowBlessInfo.Conditions, out var _)) && configDataBackFlowBlessInfo.AssistIds.Count > 0)
				{
					list.AddRange(configDataBackFlowBlessInfo.AssistIds);
				}
			}
		}
		return list;
	}

	protected void _0024ImB(int p1)
	{
		_0024Jib._0024Vue(p1);
	}

	protected void _0024jmB()
	{
		_0024Jib._0024Tue(0);
		_0024Jib._0024Uue(null);
		_0024Jib._0024wue();
	}

	protected void _0024JmB(int p1)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(p1);
		if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_BackFlow)
		{
			_0024jmB();
		}
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public virtual void OnEvent(GameEvent p1)
	{
		if (p1.m_eventId == GameEventIdDefine.OperationalActivityRemoved)
		{
			_0024JmB(((GameEventDefault)p1).m_p1);
		}
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024kib;
	}
}
