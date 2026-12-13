using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompBackFlowBase : GamePlayerCompBase, IGamePlayerCompBackFlowBase, IGamePlayerComp, IGamePlayerBackFlowBase, IGameEventPipeListener
{
	private IBackFlowDataContainerBase _0024mHb;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompExchangeStoreBase m_compExchangeStoreBase;

	private static readonly List<GameEventIdDefine> _0024MHb = new List<GameEventIdDefine>
	{
		GameEventIdDefine.OperationalActivityAdded,
		GameEventIdDefine.OperationalActivityRemoved
	};

	protected GamePlayerCompBackFlowBase(IGamePlayerCompOwner _1)
		: base(_1)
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
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compConditionBase = _0024fQB()._0024ypD<IGamePlayerCompConditionBase>("Condition");
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compExchangeStoreBase = _0024fQB()._0024ypD<IGamePlayerCompExchangeStoreBase>("ExchangeStore");
		_0024mHb = _0024fQB()._0024fQd();
		m_compEventPipeBase._0024PsD(this);
		return true;
	}

	public bool _0024ihD(int _1, out int _1)
	{
		if (!_0024mHb._0024fte().Contains(_1))
		{
			_1 = 13201;
			return false;
		}
		if (_0024mHb._0024gte().Contains(_1))
		{
			_1 = 13202;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024xYD(OperationalActivityType.OperationalActivityType_BackFlow);
		if (iLBOperationalActivityBase == null || iLBOperationalActivityBase._0024UIe(m_compBasicCtxBase._0024NTd()) || iLBOperationalActivityBase._0024pIe() != _0024mHb._0024ete())
		{
			_1 = 6906;
			return false;
		}
		_1 = 0;
		return true;
	}

	public List<int> _0024IhD(BackFlowBlessFunType _1)
	{
		List<int> list = new List<int>();
		if (m_compOperationalActivityBase._0024azD())
		{
			return null;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024xYD(OperationalActivityType.OperationalActivityType_BackFlow);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024tIe(m_compBasicCtxBase._0024NTd()))
		{
			return null;
		}
		ConfigDataBackFlowActivity configDataBackFlowActivity = OperationalActivityHelper._0024Wjb(iLBOperationalActivityBase._0024pIe(), BackFlowType.BackFlowType_Bless);
		if (configDataBackFlowActivity == null)
		{
			return null;
		}
		foreach (ActivityParam operationalActivityParm in configDataBackFlowActivity.OperationalActivityParms)
		{
			ConfigDataBackFlowBlessItemInfo configDataBackFlowBlessItemInfo = ConfigDataLoader.Instance.GetConfigDataBackFlowBlessItemInfo(operationalActivityParm.P1);
			if (configDataBackFlowBlessItemInfo == null || (configDataBackFlowBlessItemInfo.UnlockConds.Count > 0 && !m_compConditionBase._0024aPD(configDataBackFlowBlessItemInfo.UnlockConds, out var _)))
			{
				continue;
			}
			foreach (int item in configDataBackFlowBlessItemInfo.FunBless)
			{
				ConfigDataBackFlowBlessInfo configDataBackFlowBlessInfo = ConfigDataLoader.Instance.GetConfigDataBackFlowBlessInfo(item);
				if (configDataBackFlowBlessInfo != null && configDataBackFlowBlessInfo.FunType == _1 && (configDataBackFlowBlessInfo.Conditions.Count <= 0 || m_compConditionBase._0024aPD(configDataBackFlowBlessInfo.Conditions, out var _)) && configDataBackFlowBlessInfo.AssistIds.Count > 0)
				{
					list.AddRange(configDataBackFlowBlessInfo.AssistIds);
				}
			}
		}
		return list;
	}

	protected void _0024aLB(int _1)
	{
		_0024mHb._0024Gte(_1);
	}

	protected void _0024ALB()
	{
		_0024mHb._0024Ete(0);
		_0024mHb._0024Fte(null);
		_0024mHb._0024hte();
	}

	protected void _0024bLB(int _1)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(_1);
		if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_BackFlow)
		{
			_0024ALB();
		}
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
	}

	public virtual void OnEvent(GameEvent _1)
	{
		if (_1.m_eventId == GameEventIdDefine.OperationalActivityRemoved)
		{
			_0024bLB(((GameEventDefault)_1).m_p1);
		}
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024MHb;
	}
}
