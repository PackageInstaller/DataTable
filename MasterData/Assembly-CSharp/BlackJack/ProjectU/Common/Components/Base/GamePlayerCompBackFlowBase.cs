using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompBackFlowBase : GamePlayerCompBase, IGamePlayerCompBackFlowBase, IGamePlayerComp, IGamePlayerBackFlowBase, IGameEventPipeListener
{
	private IBackFlowDataContainerBase _0024MFb;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompExchangeStoreBase m_compExchangeStoreBase;

	private static readonly List<GameEventIdDefine> _0024nFb = new List<GameEventIdDefine>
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
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compConditionBase = _0024kPB()._0024ikD<IGamePlayerCompConditionBase>("Condition");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compExchangeStoreBase = _0024kPB()._0024ikD<IGamePlayerCompExchangeStoreBase>("ExchangeStore");
		_0024MFb = _0024kPB()._0024cmd();
		m_compEventPipeBase._0024ZMD(this);
		return true;
	}

	public bool _0024JcD(int _1, out int _1)
	{
		if (!_0024MFb._0024lMe().Contains(_1))
		{
			_1 = 13201;
			return false;
		}
		if (_0024MFb._0024mMe().Contains(_1))
		{
			_1 = 13202;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024FTD(OperationalActivityType.OperationalActivityType_BackFlow);
		if (iLBOperationalActivityBase == null || iLBOperationalActivityBase._0024ICe(m_compBasicCtxBase._0024Jpd()) || iLBOperationalActivityBase._0024dCe() != _0024MFb._0024kMe())
		{
			_1 = 6906;
			return false;
		}
		_1 = 0;
		return true;
	}

	public List<int> _0024kcD(BackFlowBlessFunType _1)
	{
		List<int> list = new List<int>();
		if (m_compOperationalActivityBase._0024ITD())
		{
			return null;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024FTD(OperationalActivityType.OperationalActivityType_BackFlow);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024hCe(m_compBasicCtxBase._0024Jpd()))
		{
			return null;
		}
		ConfigDataBackFlowActivity configDataBackFlowActivity = OperationalActivityHelper._0024tjb(iLBOperationalActivityBase._0024dCe(), BackFlowType.BackFlowType_Bless);
		if (configDataBackFlowActivity == null)
		{
			return null;
		}
		foreach (ActivityParam operationalActivityParm in configDataBackFlowActivity.OperationalActivityParms)
		{
			ConfigDataBackFlowBlessItemInfo configDataBackFlowBlessItemInfo = ConfigDataLoader.Instance.GetConfigDataBackFlowBlessItemInfo(operationalActivityParm.P1);
			if (configDataBackFlowBlessItemInfo == null || (configDataBackFlowBlessItemInfo.UnlockConds.Count > 0 && !m_compConditionBase._0024kkD(configDataBackFlowBlessItemInfo.UnlockConds, out var _)))
			{
				continue;
			}
			foreach (int item in configDataBackFlowBlessItemInfo.FunBless)
			{
				ConfigDataBackFlowBlessInfo configDataBackFlowBlessInfo = ConfigDataLoader.Instance.GetConfigDataBackFlowBlessInfo(item);
				if (configDataBackFlowBlessInfo != null && configDataBackFlowBlessInfo.FunType == _1 && (configDataBackFlowBlessInfo.Conditions.Count <= 0 || m_compConditionBase._0024kkD(configDataBackFlowBlessInfo.Conditions, out var _)) && configDataBackFlowBlessInfo.AssistIds.Count > 0)
				{
					list.AddRange(configDataBackFlowBlessInfo.AssistIds);
				}
			}
		}
		return list;
	}

	protected void _0024bKB(int _1)
	{
		_0024MFb._0024MMe(_1);
	}

	protected void _0024BKB()
	{
		_0024MFb._0024KMe(0);
		_0024MFb._0024LMe(null);
		_0024MFb._0024nMe();
	}

	protected void _0024cKB(int _1)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(_1);
		if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_BackFlow)
		{
			_0024BKB();
		}
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public virtual void OnEvent(GameEvent _1)
	{
		if (_1.m_eventId == GameEventIdDefine.OperationalActivityRemoved)
		{
			_0024cKB(((GameEventDefault)_1).m_p1);
		}
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024nFb;
	}
}
