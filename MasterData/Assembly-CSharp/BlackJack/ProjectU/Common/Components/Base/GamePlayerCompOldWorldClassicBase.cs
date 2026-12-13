using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompOldWorldClassicBase : GamePlayerCompBase, IGamePlayerCompOldWorldClassicBase, IGamePlayerComp, IGamePlayerOldWorldClassicBase
{
	private IOldWorldClassicDataContainerBase _0024Znb;

	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	[CompilerGenerated]
	private Action<GameFunctionType> _0024aNb;

	public event Action<GameFunctionType> EventOnWeeklyTreasureBoxGet
	{
		[CompilerGenerated]
		add
		{
			Action<GameFunctionType> action = _0024aNb;
			Action<GameFunctionType> action2;
			do
			{
				action2 = action;
				Action<GameFunctionType> value2 = (Action<GameFunctionType>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024aNb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GameFunctionType> action = _0024aNb;
			Action<GameFunctionType> action2;
			do
			{
				action2 = action;
				Action<GameFunctionType> value2 = (Action<GameFunctionType>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024aNb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected GamePlayerCompOldWorldClassicBase(IGamePlayerCompOwner _1)
		: base(_1)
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
		_0024Znb = _0024fQB()._0024TQd();
		m_compBasicBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBasicBase.EventOnWeekRefresh += () =>
		{
			if (_0024jCe())
			{
				_0024Znb._0024fdE();
			}
		};
		m_compBasicBase.EventOnDailyRefresh += () =>
		{
			if (_0024jCe())
			{
				DateTime dateTime = _0024Znb._0024HdE();
				if (dateTime == DateTime.MinValue)
				{
					dateTime = _0024ldc();
				}
				DateTime dateTime2 = m_compBasicBase._0024zID(dateTime);
				DateTime dateTime3 = m_compBasicBase._0024NTd();
				int num = 0;
				while (dateTime3.CompareTo(dateTime2) >= 0 && num++ < 7)
				{
					_0024Kdc(_1: false);
					dateTime2 = m_compBasicBase._0024zID(dateTime2);
				}
			}
			_0024Znb._0024DdE(_1: false);
			_0024Znb._0024hdE(m_compBasicBase._0024NTd());
		};
		m_compFuncOpenBase.EventGameFuncOpen += (GameFunctionType gameFunctionType) =>
		{
			if (gameFunctionType == GameFunctionType.GameFunctionType_OldWorldClassicTruly)
			{
				_0024Kdc(_1: true);
			}
		};
		return true;
	}

	private void _0024idc(GameFunctionType _1)
	{
		if (_1 == GameFunctionType.GameFunctionType_OldWorldClassicTruly)
		{
			_0024Kdc(_1: true);
		}
	}

	public bool _0024jCe()
	{
		return m_compFuncOpenBase._0024BUD(GameFunctionType.GameFunctionType_OldWorldClassicTruly);
	}

	public bool _0024JCe()
	{
		return _0024Znb._0024ddE();
	}

	public void _0024kCe(out List<ItemInfo> _1, out int _1, out int _1)
	{
		_1 = new List<ItemInfo>();
		_1 = 0;
		_1 = 0;
		foreach (List<GameFunctionType> item in _0024Znb._0024FdE())
		{
			foreach (GameFunctionType item2 in item)
			{
				ConfigDataOldWorldClassicWeeklyRewardInfo configDataOldWorldClassicWeeklyRewardInfo = ConfigDataLoader.Instance.GetConfigDataOldWorldClassicWeeklyRewardInfo((int)item2);
				if (configDataOldWorldClassicWeeklyRewardInfo != null)
				{
					_1.AddRange(configDataOldWorldClassicWeeklyRewardInfo.CurrencyList);
					_1 += configDataOldWorldClassicWeeklyRewardInfo.ConsumeEnergy;
					_1 += configDataOldWorldClassicWeeklyRewardInfo.PlayerExp;
				}
			}
		}
		_1 = BagItemHelper._0024pLB(_1);
	}

	public bool _0024KCe(GameFunctionType _1, out int _1)
	{
		if (!_0024jCe())
		{
			_1 = 3101;
			return false;
		}
		if (!m_compFuncOpenBase._0024BUD(_1))
		{
			_1 = 2019;
			return false;
		}
		ConfigDataOldWorldClassicWeeklyRewardInfo configDataOldWorldClassicWeeklyRewardInfo = ConfigDataLoader.Instance.GetConfigDataOldWorldClassicWeeklyRewardInfo((int)_1);
		if (configDataOldWorldClassicWeeklyRewardInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (configDataOldWorldClassicWeeklyRewardInfo.TreasureBox.Count <= 0)
		{
			_1 = 3101;
			return false;
		}
		if (_0024AIe(_1))
		{
			_1 = 3101;
			return false;
		}
		if (configDataOldWorldClassicWeeklyRewardInfo.TreasureBoxEnergyCost > 0 && !m_compBasicBase._0024ZiD(configDataOldWorldClassicWeeklyRewardInfo.TreasureBoxEnergyCost))
		{
			_1 = 2005;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024lCe(out int _1)
	{
		if (!_0024jCe())
		{
			_1 = 3101;
			return false;
		}
		int _2 = 0;
		int _3 = 0;
		_0024kCe(out var _4, out _2, out _3);
		if (_4 == null || _4.Count == 0)
		{
			_1 = 3101;
			return false;
		}
		if (_0024Znb._0024ddE())
		{
			_1 = 3101;
			return false;
		}
		if (!m_compBasicBase._0024ZiD(_2))
		{
			_1 = 2005;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024AIe(GameFunctionType _1)
	{
		if (!_0024jCe())
		{
			return false;
		}
		return _0024Znb._0024edE().Contains(_1);
	}

	public void _0024bIe(GameFunctionType _1)
	{
		if (_0024jCe())
		{
			_0024Znb._0024EdE(_1);
		}
	}

	protected void _0024Idc(GameFunctionType _1)
	{
		_0024Znb._0024EdE(_1);
		ConfigDataOldWorldClassicWeeklyRewardInfo configDataOldWorldClassicWeeklyRewardInfo = ConfigDataLoader.Instance.GetConfigDataOldWorldClassicWeeklyRewardInfo((int)_1);
		if (configDataOldWorldClassicWeeklyRewardInfo.TreasureBoxEnergyCost > 0)
		{
			m_compBasicBase._0024BjD(-configDataOldWorldClassicWeeklyRewardInfo.TreasureBoxEnergyCost, GameFunctionType.GameFunctionType_OldWorldClassicTruly);
		}
		if (configDataOldWorldClassicWeeklyRewardInfo.TreasureBoxPlayerExp > 0)
		{
			m_compBasicBase._0024bjD(configDataOldWorldClassicWeeklyRewardInfo.TreasureBoxPlayerExp, GameFunctionType.GameFunctionType_OldWorldClassicTruly);
		}
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.OldWorldClassisTreasureBoxGet, (int)_1);
		m_compEventPipeBase._0024QsD(gameEventDefault);
		if (_0024aNb != null)
		{
			_0024aNb(_1);
		}
	}

	protected void _0024jdc(int _1, int _1)
	{
		_0024Znb._0024DdE(_1: true);
		_0024Znb._0024GdE();
		if (_1 > 0)
		{
			m_compBasicBase._0024BjD(-_1, GameFunctionType.GameFunctionType_OldWorldClassicTruly);
		}
		if (_1 > 0)
		{
			m_compBasicBase._0024bjD(_1, GameFunctionType.GameFunctionType_OldWorldClassicTruly);
		}
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.OldWorldClassisWeeklyCurrencyGet, _1);
		m_compEventPipeBase._0024QsD(gameEventDefault);
	}

	private void _0024Jdc()
	{
		if (_0024jCe())
		{
			DateTime dateTime = _0024Znb._0024HdE();
			if (dateTime == DateTime.MinValue)
			{
				dateTime = _0024ldc();
			}
			DateTime dateTime2 = m_compBasicBase._0024zID(dateTime);
			DateTime dateTime3 = m_compBasicBase._0024NTd();
			int num = 0;
			while (dateTime3.CompareTo(dateTime2) >= 0 && num++ < 7)
			{
				_0024Kdc(_1: false);
				dateTime2 = m_compBasicBase._0024zID(dateTime2);
			}
		}
		_0024Znb._0024DdE(_1: false);
		_0024Znb._0024hdE(m_compBasicBase._0024NTd());
	}

	private void _0024kdc()
	{
		if (_0024jCe())
		{
			_0024Znb._0024fdE();
		}
	}

	private void _0024Kdc(bool _1)
	{
		_0024gQB("RefreshOpenFunctionType start. isFuncOpen={0}", _1);
		List<GameFunctionType> list = new List<GameFunctionType>();
		foreach (KeyValuePair<int, ConfigDataOldWorldClassicWeeklyRewardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataOldWorldClassicWeeklyRewardInfo())
		{
			GameFunctionType iD = (GameFunctionType)item.Value.ID;
			if (m_compFuncOpenBase._0024BUD(iD))
			{
				list.Add(iD);
			}
		}
		_0024Znb._0024gdE(list);
		_0024gQB("RefreshOpenFunctionType end. count={0}", list.Count);
	}

	private DateTime _0024ldc()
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
