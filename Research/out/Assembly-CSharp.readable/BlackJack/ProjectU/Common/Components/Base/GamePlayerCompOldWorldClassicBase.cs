using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompOldWorldClassicBase : GamePlayerCompBase, IGamePlayerCompOldWorldClassicBase, IGamePlayerComp, IGamePlayerOldWorldClassicBase
{
	private IOldWorldClassicDataContainerBase _0024xNb;

	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	[CompilerGenerated]
	private Action<GameFunctionType> _0024XNb;

	public event Action<GameFunctionType> EventOnWeeklyTreasureBoxGet
	{
		[CompilerGenerated]
		add
		{
			Action<GameFunctionType> action = _0024XNb;
			Action<GameFunctionType> action2;
			do
			{
				action2 = action;
				Action<GameFunctionType> value2 = (Action<GameFunctionType>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024XNb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GameFunctionType> action = _0024XNb;
			Action<GameFunctionType> action2;
			do
			{
				action2 = action;
				Action<GameFunctionType> value2 = (Action<GameFunctionType>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024XNb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected GamePlayerCompOldWorldClassicBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "OldWorldClassic";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024xNb = _0024NrB()._0024VRd();
		m_compBasicBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBasicBase.EventOnWeekRefresh += () =>
		{
			if (_0024RDe())
			{
				_0024xNb._0024VeE();
			}
		};
		m_compBasicBase.EventOnDailyRefresh += () =>
		{
			if (_0024RDe())
			{
				DateTime dateTime = _0024xNb._0024yeE();
				if (dateTime == DateTime.MinValue)
				{
					dateTime = _0024zDc();
				}
				DateTime dateTime2 = m_compBasicBase._0024bkD(dateTime);
				DateTime dateTime3 = m_compBasicBase._0024PUd();
				int num = 0;
				while (dateTime3.CompareTo(dateTime2) >= 0 && num++ < 7)
				{
					_0024YDc(p1: false);
					dateTime2 = m_compBasicBase._0024bkD(dateTime2);
				}
			}
			_0024xNb._0024ueE(p1: false);
			_0024xNb._0024XeE(m_compBasicBase._0024PUd());
		};
		m_compFuncOpenBase.EventGameFuncOpen += (GameFunctionType p1) =>
		{
			if (p1 == GameFunctionType.GameFunctionType_OldWorldClassicTruly)
			{
				_0024YDc(p1: true);
			}
		};
		return true;
	}

	private void _0024wDc(GameFunctionType p1)
	{
		if (p1 == GameFunctionType.GameFunctionType_OldWorldClassicTruly)
		{
			_0024YDc(p1: true);
		}
	}

	public bool _0024RDe()
	{
		return m_compFuncOpenBase._0024DVD(GameFunctionType.GameFunctionType_OldWorldClassicTruly);
	}

	public bool _0024sDe()
	{
		return _0024xNb._0024TeE();
	}

	public void _0024SDe(out List<ItemInfo> p1, out int p2, out int p3)
	{
		p1 = new List<ItemInfo>();
		p2 = 0;
		p3 = 0;
		foreach (List<GameFunctionType> item in _0024xNb._0024weE())
		{
			foreach (GameFunctionType item2 in item)
			{
				ConfigDataOldWorldClassicWeeklyRewardInfo configDataOldWorldClassicWeeklyRewardInfo = ConfigDataLoader.Instance.GetConfigDataOldWorldClassicWeeklyRewardInfo((int)item2);
				if (configDataOldWorldClassicWeeklyRewardInfo != null)
				{
					p1.AddRange(configDataOldWorldClassicWeeklyRewardInfo.CurrencyList);
					p2 += configDataOldWorldClassicWeeklyRewardInfo.ConsumeEnergy;
					p3 += configDataOldWorldClassicWeeklyRewardInfo.PlayerExp;
				}
			}
		}
		p1 = BagItemHelper._0024XmB(p1);
	}

	public bool _0024tDe(GameFunctionType p1, out int p2)
	{
		if (!_0024RDe())
		{
			p2 = 3101;
			return false;
		}
		if (!m_compFuncOpenBase._0024DVD(p1))
		{
			p2 = 2019;
			return false;
		}
		ConfigDataOldWorldClassicWeeklyRewardInfo configDataOldWorldClassicWeeklyRewardInfo = ConfigDataLoader.Instance.GetConfigDataOldWorldClassicWeeklyRewardInfo((int)p1);
		if (configDataOldWorldClassicWeeklyRewardInfo == null)
		{
			p2 = 3101;
			return false;
		}
		if (configDataOldWorldClassicWeeklyRewardInfo.TreasureBox.Count <= 0)
		{
			p2 = 3101;
			return false;
		}
		if (_0024PJe(p1))
		{
			p2 = 3101;
			return false;
		}
		if (configDataOldWorldClassicWeeklyRewardInfo.TreasureBoxEnergyCost > 0 && !m_compBasicBase._0024BJD(configDataOldWorldClassicWeeklyRewardInfo.TreasureBoxEnergyCost))
		{
			p2 = 2005;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024TDe(out int p1)
	{
		if (!_0024RDe())
		{
			p1 = 3101;
			return false;
		}
		int p2 = 0;
		int p3 = 0;
		_0024SDe(out var p4, out p2, out p3);
		if (p4 == null || p4.Count == 0)
		{
			p1 = 3101;
			return false;
		}
		if (_0024xNb._0024TeE())
		{
			p1 = 3101;
			return false;
		}
		if (!m_compBasicBase._0024BJD(p2))
		{
			p1 = 2005;
			return false;
		}
		p1 = 0;
		return true;
	}

	public bool _0024PJe(GameFunctionType p1)
	{
		if (!_0024RDe())
		{
			return false;
		}
		return _0024xNb._0024UeE().Contains(p1);
	}

	public void _0024qJe(GameFunctionType p1)
	{
		if (_0024RDe())
		{
			_0024xNb._0024veE(p1);
		}
	}

	protected void _0024WDc(GameFunctionType p1)
	{
		_0024xNb._0024veE(p1);
		ConfigDataOldWorldClassicWeeklyRewardInfo configDataOldWorldClassicWeeklyRewardInfo = ConfigDataLoader.Instance.GetConfigDataOldWorldClassicWeeklyRewardInfo((int)p1);
		if (configDataOldWorldClassicWeeklyRewardInfo.TreasureBoxEnergyCost > 0)
		{
			m_compBasicBase._0024DkD(-configDataOldWorldClassicWeeklyRewardInfo.TreasureBoxEnergyCost, GameFunctionType.GameFunctionType_OldWorldClassicTruly);
		}
		if (configDataOldWorldClassicWeeklyRewardInfo.TreasureBoxPlayerExp > 0)
		{
			m_compBasicBase._0024dkD(configDataOldWorldClassicWeeklyRewardInfo.TreasureBoxPlayerExp, GameFunctionType.GameFunctionType_OldWorldClassicTruly);
		}
		GameEventDefault p2 = new GameEventDefault(GameEventIdDefine.OldWorldClassisTreasureBoxGet, (int)p1);
		m_compEventPipeBase._0024StD(p2);
		if (_0024XNb != null)
		{
			_0024XNb(p1);
		}
	}

	protected void _0024xDc(int p1, int p2)
	{
		_0024xNb._0024ueE(p1: true);
		_0024xNb._0024xeE();
		if (p1 > 0)
		{
			m_compBasicBase._0024DkD(-p1, GameFunctionType.GameFunctionType_OldWorldClassicTruly);
		}
		if (p2 > 0)
		{
			m_compBasicBase._0024dkD(p2, GameFunctionType.GameFunctionType_OldWorldClassicTruly);
		}
		GameEventDefault p3 = new GameEventDefault(GameEventIdDefine.OldWorldClassisWeeklyCurrencyGet, p1);
		m_compEventPipeBase._0024StD(p3);
	}

	private void _0024XDc()
	{
		if (_0024RDe())
		{
			DateTime dateTime = _0024xNb._0024yeE();
			if (dateTime == DateTime.MinValue)
			{
				dateTime = _0024zDc();
			}
			DateTime dateTime2 = m_compBasicBase._0024bkD(dateTime);
			DateTime dateTime3 = m_compBasicBase._0024PUd();
			int num = 0;
			while (dateTime3.CompareTo(dateTime2) >= 0 && num++ < 7)
			{
				_0024YDc(p1: false);
				dateTime2 = m_compBasicBase._0024bkD(dateTime2);
			}
		}
		_0024xNb._0024ueE(p1: false);
		_0024xNb._0024XeE(m_compBasicBase._0024PUd());
	}

	private void _0024yDc()
	{
		if (_0024RDe())
		{
			_0024xNb._0024VeE();
		}
	}

	private void _0024YDc(bool p1)
	{
		_0024OrB("RefreshOpenFunctionType start. isFuncOpen={0}", p1);
		List<GameFunctionType> list = new List<GameFunctionType>();
		foreach (KeyValuePair<int, ConfigDataOldWorldClassicWeeklyRewardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataOldWorldClassicWeeklyRewardInfo())
		{
			GameFunctionType iD = (GameFunctionType)item.Value.ID;
			if (m_compFuncOpenBase._0024DVD(iD))
			{
				list.Add(iD);
			}
		}
		_0024xNb._0024WeE(list);
		_0024OrB("RefreshOpenFunctionType end. count={0}", list.Count);
	}

	private DateTime _0024zDc()
	{
		ConfigDataConfigableConst configDataConfigableConst = ConfigDataLoader.Instance.GetConfigDataConfigableConst(737);
		if (configDataConfigableConst == null || string.IsNullOrEmpty(configDataConfigableConst.StringValue))
		{
			return DateTime.MaxValue;
		}
		if (!DateTime.TryParse(configDataConfigableConst.StringValue, out var result))
		{
			return DateTime.MaxValue;
		}
		return result;
	}
}
