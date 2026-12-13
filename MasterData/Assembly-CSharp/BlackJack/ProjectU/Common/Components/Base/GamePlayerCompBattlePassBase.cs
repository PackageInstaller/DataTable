using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompBattlePassBase : GamePlayerCompBase, IGamePlayerCompBattlePassBase, IGamePlayerComp, IGamePlayerBattlePassBase
{
	protected ConfigDataBattlePassInfo m_config;

	private IBattlePassDataContainerBase _0024jib;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected GamePlayerCompBattlePassBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "BattlePass";
	}

	public override void _0024ZVd()
	{
		base._0024ZVd();
		if (m_compOperationalActivityBase == null)
		{
			return;
		}
		m_compOperationalActivityBase.EventOnAddNewOperationActivity -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_BattlePass && ConfigDataBattlePassInfo.OperationalActivityId2BattlePassIdDic.TryGetValue(iLBOperationalActivityBase._0024pIe(), out var value) && value != _0024jib._0024NTe())
			{
				_0024SJD();
				_0024tJD(value);
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (ConfigDataBattlePassInfo.OperationalActivityId2BattlePassIdDic.TryGetValue(iLBOperationalActivityBase._0024pIe(), out var value) && value == _0024jib._0024NTe())
			{
				_0024SJD();
			}
		};
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024jib = _0024fQB()._0024Uqd();
		m_config = ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(_0024jib._0024NTe());
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_BattlePass && ConfigDataBattlePassInfo.OperationalActivityId2BattlePassIdDic.TryGetValue(iLBOperationalActivityBase._0024pIe(), out var value) && value != _0024jib._0024NTe())
			{
				_0024SJD();
				_0024tJD(value);
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (ConfigDataBattlePassInfo.OperationalActivityId2BattlePassIdDic.TryGetValue(iLBOperationalActivityBase._0024pIe(), out var value) && value == _0024jib._0024NTe())
			{
				_0024SJD();
			}
		};
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		int num = _0024jib._0024NTe();
		if (num > 0 && ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(num) == null)
		{
			_0024HQB("GamePlayerCompBattlePassBase::PostInit config error. reset data. userId={0} battlePassId={1} level={2} exp={3} levelOfNormalRewardInvalid={4}  levelOfAdvanceRewardInvalid={5} isActivated={6}", m_compBasicCtxBase._0024ojD(), _0024jib._0024NTe(), _0024jib._0024OTe(), _0024jib._0024PTe(), _0024jib._0024RTe(), _0024jib._0024STe(), _0024jib._0024TTe());
			_0024jib._0024pTe(0);
			_0024jib._0024qTe(0);
			_0024jib._0024rTe(0);
			_0024jib._0024tTe(0);
			_0024jib._0024sTe(0);
			_0024jib._0024uTe(_1: false);
			_0024jib._0024oTe(0);
			m_config = null;
		}
		return true;
	}

	public void _0024mJD()
	{
		_0024jib._0024rTe(0);
		_0024gQB("BattlePass SetBattlePassWeeklyExp=0 date:{0}", m_compBasicCtxBase._0024NTd());
	}

	public bool _0024MJD(int _1, out long _1, out int _1)
	{
		_1 = 0L;
		if (_0024jib._0024NTe() <= 0)
		{
			_1 = 9406;
			return false;
		}
		if (!_0024BnB())
		{
			_1 = 9401;
			return false;
		}
		if (_1 <= _0024jib._0024OTe())
		{
			_1 = 9402;
			return false;
		}
		if (m_config.CanBuyMaxLevel < _1)
		{
			_1 = 9403;
			return false;
		}
		if (!_0024rJD(_0024jib._0024OTe(), _1, out _1))
		{
			_1 = 9405;
			return false;
		}
		if (!m_compBasicCtxBase._0024PjD(CurrencyType.CurrencyType_Crystal, _1))
		{
			_1 = 2008;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024nJD(out List<int> _1, out int _1)
	{
		_1 = new List<int>();
		if (_0024jib._0024NTe() <= 0)
		{
			_1 = 9406;
			return false;
		}
		if (!_0024BnB())
		{
			_1 = 9401;
			return false;
		}
		_1 = _0024RJD(_0024jib._0024RTe(), _0024jib._0024OTe(), _0024jib._0024TTe(), _0024jib._0024STe());
		if (_1 == null || _1.Count == 0)
		{
			_1 = 9404;
			return false;
		}
		if (m_compBagBase._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	public int _0024NJD()
	{
		return _0024jib._0024NTe();
	}

	public int _0024oJD()
	{
		return _0024jib._0024OTe();
	}

	public int _0024OJD()
	{
		return _0024jib._0024PTe();
	}

	public int _0024pJD()
	{
		return _0024jib._0024RTe();
	}

	public int _0024PJD()
	{
		return _0024jib._0024STe();
	}

	public bool _0024qJD()
	{
		return _0024jib._0024TTe();
	}

	public void _0024QJD(int _1, int _1, int _1, out int _1, out int _1)
	{
		_1 = _1;
		_1 = _1;
		if (_1 >= int.MaxValue || _1 < 0 || _1 <= 0 || _1 + _1 <= 0)
		{
			return;
		}
		int num = _0024jib._0024NTe();
		if (num == 0)
		{
			return;
		}
		_1 += _1;
		int exp;
		if (_1 < m_config.LevelMax)
		{
			ConfigDataBattlePassLevelInfo battlePassLevelInfo = ConfigDataBattlePassLevelInfo.GetBattlePassLevelInfo(num, _1);
			if (battlePassLevelInfo == null)
			{
				_0024HQB("GamePlayerCompBattlePassBase::CalBattlePassLevel config error. battlePassId={0} level={1} userId={2}", _0024jib._0024NTe(), _1, m_compBasicCtxBase._0024ojD());
				return;
			}
			exp = battlePassLevelInfo.Exp;
			while (_1 < m_config.LevelMax)
			{
				if (_1 < exp)
				{
					return;
				}
				_1 -= exp;
				_1++;
				if (_1 >= int.MaxValue)
				{
					return;
				}
				battlePassLevelInfo = ConfigDataBattlePassLevelInfo.GetBattlePassLevelInfo(num, _1);
				if (battlePassLevelInfo == null)
				{
					_0024HQB("GamePlayerCompBattlePassBase::CalBattlePassLevel config error. battlePassId={0} level={1} userId={2}", _0024jib._0024NTe(), _1, m_compBasicCtxBase._0024ojD());
					return;
				}
				exp = battlePassLevelInfo.Exp;
			}
		}
		exp = m_config.ExtraExp;
		while (_1 >= exp)
		{
			_1 -= exp;
			_1++;
			if (_1 >= int.MaxValue)
			{
				break;
			}
		}
	}

	public bool _0024rJD(int _1, int _1, out long _1)
	{
		_1 = 0L;
		if (_1 < 0 || _1 <= _1)
		{
			return false;
		}
		int num = _0024jib._0024NTe();
		if (num == 0)
		{
			return false;
		}
		int num2 = Math.Min(_1, m_config.CanBuyMaxLevel);
		for (int i = _1; i < num2; i++)
		{
			ConfigDataBattlePassLevelInfo battlePassLevelInfo = ConfigDataBattlePassLevelInfo.GetBattlePassLevelInfo(num, i);
			if (battlePassLevelInfo == null)
			{
				_0024gQB("GamePlayerCompBattlePassBase::CalCostForBuyBattlePassLevel config error. userId={0} level={1} battlePassId={2}", m_compBasicCtxBase._0024ojD(), i, _0024jib._0024NTe());
				return false;
			}
			_1 += battlePassLevelInfo.Price;
		}
		return true;
	}

	public List<int> _0024RJD(int _1, int _1, bool _1 = false, int _1 = 0)
	{
		List<int> list = new List<int>();
		if (_1 < 0 || _1 < 0 || (_1 && _1 < 0))
		{
			return list;
		}
		int num = _0024jib._0024NTe();
		if (num == 0)
		{
			return list;
		}
		int num2 = _1 + 1;
		while (num2 <= _1)
		{
			if (num2 <= m_config.LevelMax)
			{
				ConfigDataBattlePassLevelInfo battlePassLevelInfo = ConfigDataBattlePassLevelInfo.GetBattlePassLevelInfo(num, num2);
				if (battlePassLevelInfo == null)
				{
					continue;
				}
				list.Add(battlePassLevelInfo.NormalReward);
			}
			else
			{
				list.Add(m_config.ExtraNormalReward);
			}
			num2++;
		}
		if (!_1)
		{
			list.RemoveAll((int num3) => num3 == 0);
			return list;
		}
		num2 = _1 + 1;
		while (num2 <= _1)
		{
			if (num2 <= m_config.LevelMax)
			{
				ConfigDataBattlePassLevelInfo battlePassLevelInfo = ConfigDataBattlePassLevelInfo.GetBattlePassLevelInfo(num, num2);
				if (battlePassLevelInfo == null)
				{
					continue;
				}
				list.Add(battlePassLevelInfo.AdvanceReward);
			}
			else
			{
				list.Add(m_config.ExtraAdvanceReward);
			}
			num2++;
		}
		list.RemoveAll((int num3) => num3 == 0);
		return list;
	}

	protected void _0024AnB(int _1)
	{
		if (_1 > 0)
		{
			if (!_0024BnB())
			{
				_0024HQB("GamePlayerCompBattlePassBase::CheckBattlePassLevelUp Battle Pass Not Start. battlePassId={0} addExp={1} userId={2}", _0024jib._0024NTe(), _1, m_compBasicCtxBase._0024ojD());
			}
			else
			{
				_0024QJD(_0024jib._0024OTe(), _0024jib._0024PTe(), _1, out var _2, out var _3);
				_0024jib._0024pTe(_2);
				_0024jib._0024qTe(_3);
			}
		}
	}

	public void _0024sJD(int _1, bool _1 = true)
	{
		if (_1 <= 0)
		{
			return;
		}
		if (!_0024BnB())
		{
			_0024HQB("GamePlayerCompBattlePassBase::AddBattlePassExp Battle Pass Not Start. battlePassId={0} addExp={1} userId={2}", _0024jib._0024NTe(), _1, m_compBasicCtxBase._0024ojD());
			return;
		}
		int num = _0024jib._0024QTe();
		if (!_1 && m_config.WeekExpLimit > 0)
		{
			if (num >= m_config.WeekExpLimit)
			{
				return;
			}
			if (m_config.WeekExpLimit - num < _1)
			{
				_1 = m_config.WeekExpLimit - num;
			}
		}
		if (!_1)
		{
			num += _1;
			_0024jib._0024rTe(num);
		}
		_0024QJD(_0024jib._0024OTe(), _0024jib._0024PTe(), _1, out var _2, out var _3);
		_0024jib._0024pTe(_2);
		_0024jib._0024qTe(_3);
	}

	protected bool _0024bnB()
	{
		if (m_config == null)
		{
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(m_config.ActivityId);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024tIe(dateTime))
		{
			return false;
		}
		return true;
	}

	protected bool _0024BnB()
	{
		if (m_config == null)
		{
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(m_config.ActivityId);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024VIe(dateTime) || iLBOperationalActivityBase._0024UIe(dateTime))
		{
			return false;
		}
		return true;
	}

	protected virtual void _0024SJD()
	{
		if (_0024jib._0024NTe() > 0)
		{
			_0024gQB("GamePlayerCompBattlePassBase::OnCurrBattlePassEnd battlePassId={0} userId={1}", _0024jib._0024NTe(), m_compBasicCtxBase._0024ojD());
			_0024jib._0024pTe(0);
			_0024jib._0024qTe(0);
			_0024jib._0024rTe(0);
			_0024jib._0024tTe(0);
			_0024jib._0024sTe(0);
			_0024jib._0024uTe(_1: false);
			_0024jib._0024oTe(0);
			m_config = null;
		}
	}

	protected virtual void _0024tJD(int _1)
	{
		if (_1 > 0)
		{
			_0024jib._0024oTe(_1);
			m_config = ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(_1);
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.BattlePassStart, _1));
			_0024gQB("GamePlayerCompBattlePassBase::OnBattlePassStart battlePassId={0} userId={1}", _1, m_compBasicCtxBase._0024ojD());
		}
	}

	private void _0024cnB(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_BattlePass && ConfigDataBattlePassInfo.OperationalActivityId2BattlePassIdDic.TryGetValue(_1._0024pIe(), out var value) && value != _0024jib._0024NTe())
		{
			_0024SJD();
			_0024tJD(value);
		}
	}

	private void _0024CnB(ILBOperationalActivityBase _1)
	{
		if (ConfigDataBattlePassInfo.OperationalActivityId2BattlePassIdDic.TryGetValue(_1._0024pIe(), out var value) && value == _0024jib._0024NTe())
		{
			_0024SJD();
		}
	}
}
