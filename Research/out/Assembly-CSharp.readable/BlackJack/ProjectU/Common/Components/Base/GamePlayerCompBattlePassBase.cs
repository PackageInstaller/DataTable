using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompBattlePassBase : GamePlayerCompBase, IGamePlayerCompBattlePassBase, IGamePlayerComp, IGamePlayerBattlePassBase
{
	protected ConfigDataBattlePassInfo m_config;

	private IBattlePassDataContainerBase _0024GIb;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected GamePlayerCompBattlePassBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "BattlePass";
	}

	public override void _0024Bxd()
	{
		base._0024Bxd();
		if (m_compOperationalActivityBase == null)
		{
			return;
		}
		m_compOperationalActivityBase.EventOnAddNewOperationActivity -= (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_BattlePass && ConfigDataBattlePassInfo.OperationalActivityId2BattlePassIdDic.TryGetValue(p1._0024eke(), out var value) && value != _0024GIb._0024Cve())
			{
				_0024UKD();
				_0024vKD(value);
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase p1) =>
		{
			if (ConfigDataBattlePassInfo.OperationalActivityId2BattlePassIdDic.TryGetValue(p1._0024eke(), out var value) && value == _0024GIb._0024Cve())
			{
				_0024UKD();
			}
		};
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024GIb = _0024NrB()._0024Wrd();
		m_config = ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(_0024GIb._0024Cve());
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_BattlePass && ConfigDataBattlePassInfo.OperationalActivityId2BattlePassIdDic.TryGetValue(p1._0024eke(), out var value) && value != _0024GIb._0024Cve())
			{
				_0024UKD();
				_0024vKD(value);
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (ConfigDataBattlePassInfo.OperationalActivityId2BattlePassIdDic.TryGetValue(p1._0024eke(), out var value) && value == _0024GIb._0024Cve())
			{
				_0024UKD();
			}
		};
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		int num = _0024GIb._0024Cve();
		if (num > 0 && ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(num) == null)
		{
			_0024qrB("GamePlayerCompBattlePassBase::PostInit config error. reset data. userId={0} battlePassId={1} level={2} exp={3} levelOfNormalRewardInvalid={4}  levelOfAdvanceRewardInvalid={5} isActivated={6}", m_compBasicCtxBase._0024qkD(), _0024GIb._0024Cve(), _0024GIb._0024Dve(), _0024GIb._0024Eve(), _0024GIb._0024Gve(), _0024GIb._0024Hve(), _0024GIb._0024Ive());
			_0024GIb._0024eve(0);
			_0024GIb._0024fve(0);
			_0024GIb._0024gve(0);
			_0024GIb._0024ive(0);
			_0024GIb._0024hve(0);
			_0024GIb._0024jve(p1: false);
			_0024GIb._0024dve(0);
			m_config = null;
		}
		return true;
	}

	public void _0024oKD()
	{
		_0024GIb._0024gve(0);
		_0024OrB("BattlePass SetBattlePassWeeklyExp=0 date:{0}", m_compBasicCtxBase._0024PUd());
	}

	public bool _0024OKD(int p1, out long p2, out int p3)
	{
		p2 = 0L;
		if (_0024GIb._0024Cve() <= 0)
		{
			p3 = 9406;
			return false;
		}
		if (!_0024kNB())
		{
			p3 = 9401;
			return false;
		}
		if (p1 <= _0024GIb._0024Dve())
		{
			p3 = 9402;
			return false;
		}
		if (m_config.CanBuyMaxLevel < p1)
		{
			p3 = 9403;
			return false;
		}
		if (!_0024tKD(_0024GIb._0024Dve(), p1, out p2))
		{
			p3 = 9405;
			return false;
		}
		if (!m_compBasicCtxBase._0024RkD(CurrencyType.CurrencyType_Crystal, p2))
		{
			p3 = 2008;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024pKD(out List<int> p1, out int p2)
	{
		p1 = new List<int>();
		if (_0024GIb._0024Cve() <= 0)
		{
			p2 = 9406;
			return false;
		}
		if (!_0024kNB())
		{
			p2 = 9401;
			return false;
		}
		p1 = _0024TKD(_0024GIb._0024Gve(), _0024GIb._0024Dve(), _0024GIb._0024Ive(), _0024GIb._0024Hve());
		if (p1 == null || p1.Count == 0)
		{
			p2 = 9404;
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p2 = 3001;
			return false;
		}
		p2 = 0;
		return true;
	}

	public int _0024PKD()
	{
		return _0024GIb._0024Cve();
	}

	public int _0024qKD()
	{
		return _0024GIb._0024Dve();
	}

	public int _0024QKD()
	{
		return _0024GIb._0024Eve();
	}

	public int _0024rKD()
	{
		return _0024GIb._0024Gve();
	}

	public int _0024RKD()
	{
		return _0024GIb._0024Hve();
	}

	public bool _0024sKD()
	{
		return _0024GIb._0024Ive();
	}

	public void _0024SKD(int p1, int p2, int p3, out int p4, out int p5)
	{
		p4 = p1;
		p5 = p2;
		if (p4 >= int.MaxValue || p1 < 0 || p3 <= 0 || p2 + p3 <= 0)
		{
			return;
		}
		int num = _0024GIb._0024Cve();
		if (num == 0)
		{
			return;
		}
		p5 = p2 + p3;
		int exp;
		if (p4 < m_config.LevelMax)
		{
			ConfigDataBattlePassLevelInfo battlePassLevelInfo = ConfigDataBattlePassLevelInfo.GetBattlePassLevelInfo(num, p4);
			if (battlePassLevelInfo == null)
			{
				_0024qrB("GamePlayerCompBattlePassBase::CalBattlePassLevel config error. battlePassId={0} level={1} userId={2}", _0024GIb._0024Cve(), p4, m_compBasicCtxBase._0024qkD());
				return;
			}
			exp = battlePassLevelInfo.Exp;
			while (p4 < m_config.LevelMax)
			{
				if (p5 < exp)
				{
					return;
				}
				p5 -= exp;
				p4++;
				if (p4 >= int.MaxValue)
				{
					return;
				}
				battlePassLevelInfo = ConfigDataBattlePassLevelInfo.GetBattlePassLevelInfo(num, p4);
				if (battlePassLevelInfo == null)
				{
					_0024qrB("GamePlayerCompBattlePassBase::CalBattlePassLevel config error. battlePassId={0} level={1} userId={2}", _0024GIb._0024Cve(), p4, m_compBasicCtxBase._0024qkD());
					return;
				}
				exp = battlePassLevelInfo.Exp;
			}
		}
		exp = m_config.ExtraExp;
		while (p5 >= exp)
		{
			p5 -= exp;
			p4++;
			if (p4 >= int.MaxValue)
			{
				break;
			}
		}
	}

	public bool _0024tKD(int p1, int p2, out long p3)
	{
		p3 = 0L;
		if (p1 < 0 || p2 <= p1)
		{
			return false;
		}
		int num = _0024GIb._0024Cve();
		if (num == 0)
		{
			return false;
		}
		int num2 = Math.Min(p2, m_config.CanBuyMaxLevel);
		for (int i = p1; i < num2; i++)
		{
			ConfigDataBattlePassLevelInfo battlePassLevelInfo = ConfigDataBattlePassLevelInfo.GetBattlePassLevelInfo(num, i);
			if (battlePassLevelInfo == null)
			{
				_0024OrB("GamePlayerCompBattlePassBase::CalCostForBuyBattlePassLevel config error. userId={0} level={1} battlePassId={2}", m_compBasicCtxBase._0024qkD(), i, _0024GIb._0024Cve());
				return false;
			}
			p3 += battlePassLevelInfo.Price;
		}
		return true;
	}

	public List<int> _0024TKD(int p1, int p2, bool p3 = false, int p4 = 0)
	{
		List<int> list = new List<int>();
		if (p1 < 0 || p2 < 0 || (p3 && p1 < 0))
		{
			return list;
		}
		int num = _0024GIb._0024Cve();
		if (num == 0)
		{
			return list;
		}
		int num2 = p1 + 1;
		while (num2 <= p2)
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
		if (!p3)
		{
			list.RemoveAll((int num3) => num3 == 0);
			return list;
		}
		num2 = p4 + 1;
		while (num2 <= p2)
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

	protected void _0024jNB(int p1)
	{
		if (p1 > 0)
		{
			if (!_0024kNB())
			{
				_0024qrB("GamePlayerCompBattlePassBase::CheckBattlePassLevelUp Battle Pass Not Start. battlePassId={0} addExp={1} userId={2}", _0024GIb._0024Cve(), p1, m_compBasicCtxBase._0024qkD());
			}
			else
			{
				_0024SKD(_0024GIb._0024Dve(), _0024GIb._0024Eve(), p1, out var p2, out var p3);
				_0024GIb._0024eve(p2);
				_0024GIb._0024fve(p3);
			}
		}
	}

	public void _0024uKD(int p1, bool p2 = true)
	{
		if (p1 <= 0)
		{
			return;
		}
		if (!_0024kNB())
		{
			_0024qrB("GamePlayerCompBattlePassBase::AddBattlePassExp Battle Pass Not Start. battlePassId={0} addExp={1} userId={2}", _0024GIb._0024Cve(), p1, m_compBasicCtxBase._0024qkD());
			return;
		}
		int num = _0024GIb._0024Fve();
		if (!p2 && m_config.WeekExpLimit > 0)
		{
			if (num >= m_config.WeekExpLimit)
			{
				return;
			}
			if (m_config.WeekExpLimit - num < p1)
			{
				p1 = m_config.WeekExpLimit - num;
			}
		}
		if (!p2)
		{
			num += p1;
			_0024GIb._0024gve(num);
		}
		_0024SKD(_0024GIb._0024Dve(), _0024GIb._0024Eve(), p1, out var p3, out var p4);
		_0024GIb._0024eve(p3);
		_0024GIb._0024fve(p4);
	}

	protected bool _0024JNB()
	{
		if (m_config == null)
		{
			return false;
		}
		DateTime p = m_compBasicCtxBase._0024PUd();
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(m_config.ActivityId);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(p))
		{
			return false;
		}
		return true;
	}

	protected bool _0024kNB()
	{
		if (m_config == null)
		{
			return false;
		}
		DateTime p = m_compBasicCtxBase._0024PUd();
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(m_config.ActivityId);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024Kke(p) || iLBOperationalActivityBase._0024Jke(p))
		{
			return false;
		}
		return true;
	}

	protected virtual void _0024UKD()
	{
		if (_0024GIb._0024Cve() > 0)
		{
			_0024OrB("GamePlayerCompBattlePassBase::OnCurrBattlePassEnd battlePassId={0} userId={1}", _0024GIb._0024Cve(), m_compBasicCtxBase._0024qkD());
			_0024GIb._0024eve(0);
			_0024GIb._0024fve(0);
			_0024GIb._0024gve(0);
			_0024GIb._0024ive(0);
			_0024GIb._0024hve(0);
			_0024GIb._0024jve(p1: false);
			_0024GIb._0024dve(0);
			m_config = null;
		}
	}

	protected virtual void _0024vKD(int p1)
	{
		if (p1 > 0)
		{
			_0024GIb._0024dve(p1);
			m_config = ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(p1);
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.BattlePassStart, p1));
			_0024OrB("GamePlayerCompBattlePassBase::OnBattlePassStart battlePassId={0} userId={1}", p1, m_compBasicCtxBase._0024qkD());
		}
	}

	private void _0024KNB(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_BattlePass && ConfigDataBattlePassInfo.OperationalActivityId2BattlePassIdDic.TryGetValue(p1._0024eke(), out var value) && value != _0024GIb._0024Cve())
		{
			_0024UKD();
			_0024vKD(value);
		}
	}

	private void _0024lNB(ILBOperationalActivityBase p1)
	{
		if (ConfigDataBattlePassInfo.OperationalActivityId2BattlePassIdDic.TryGetValue(p1._0024eke(), out var value) && value == _0024GIb._0024Cve())
		{
			_0024UKD();
		}
	}
}
