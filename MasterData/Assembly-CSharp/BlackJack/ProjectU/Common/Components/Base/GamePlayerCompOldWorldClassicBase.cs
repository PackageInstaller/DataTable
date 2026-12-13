using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompOldWorldClassicBase : GamePlayerCompBase, IGamePlayerCompOldWorldClassicBase, IGamePlayerComp, IGamePlayerOldWorldClassicBase
{
	private IOldWorldClassicDataContainerBase _0024zKb;

	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	[CompilerGenerated]
	private Action<GameFunctionType> _0024ZKb;

	public event Action<GameFunctionType> EventOnWeeklyTreasureBoxGet
	{
		[CompilerGenerated]
		add
		{
			Action<GameFunctionType> action = _0024ZKb;
			Action<GameFunctionType> action2;
			do
			{
				action2 = action;
				Action<GameFunctionType> value2 = (Action<GameFunctionType>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024ZKb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GameFunctionType> action = _0024ZKb;
			Action<GameFunctionType> action2;
			do
			{
				action2 = action;
				Action<GameFunctionType> value2 = (Action<GameFunctionType>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024ZKb, value2, action2);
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
		_0024zKb = _0024kPB()._0024Qmd();
		m_compBasicBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBasicBase.EventOnWeekRefresh += () =>
		{
			if (_0024lxD())
			{
				_0024zKb._0024Wwe();
			}
		};
		m_compBasicBase.EventOnDailyRefresh += () =>
		{
			if (_0024lxD())
			{
				DateTime dateTime = _0024zKb._0024zwe();
				if (dateTime == DateTime.MinValue)
				{
					dateTime = _0024LAc();
				}
				DateTime dateTime2 = m_compBasicBase._0024AeD(dateTime);
				DateTime dateTime3 = m_compBasicBase._0024Jpd();
				int num = 0;
				while (dateTime3.CompareTo(dateTime2) >= 0 && num++ < 7)
				{
					_0024lAc(_1: false);
					dateTime2 = m_compBasicBase._0024AeD(dateTime2);
				}
			}
			_0024zKb._0024vwe(_1: false);
			_0024zKb._0024Ywe(m_compBasicBase._0024Jpd());
		};
		m_compFuncOpenBase.EventGameFuncOpen += (GameFunctionType gameFunctionType) =>
		{
			if (gameFunctionType == GameFunctionType.GameFunctionType_OldWorldClassicTruly)
			{
				_0024lAc(_1: true);
			}
		};
		return true;
	}

	private void _0024IAc(GameFunctionType _1)
	{
		if (_1 == GameFunctionType.GameFunctionType_OldWorldClassicTruly)
		{
			_0024lAc(_1: true);
		}
	}

	public bool _0024lxD()
	{
		return m_compFuncOpenBase._0024LpD(GameFunctionType.GameFunctionType_OldWorldClassicTruly);
	}

	public bool _0024LxD()
	{
		return _0024zKb._0024Uwe();
	}

	public void _0024mxD(out List<ItemInfo> _1, out int _1, out int _1)
	{
		_1 = new List<ItemInfo>();
		_1 = 0;
		_1 = 0;
		foreach (List<GameFunctionType> item in _0024zKb._0024xwe())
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
		_1 = BagItemHelper._0024qKB(_1);
	}

	public bool _0024MxD(GameFunctionType _1, out int _1)
	{
		if (!_0024lxD())
		{
			_1 = 3101;
			return false;
		}
		if (!m_compFuncOpenBase._0024LpD(_1))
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
		if (_0024Oce(_1))
		{
			_1 = 3101;
			return false;
		}
		if (configDataOldWorldClassicWeeklyRewardInfo.TreasureBoxEnergyCost > 0 && !m_compBasicBase._0024bDD(configDataOldWorldClassicWeeklyRewardInfo.TreasureBoxEnergyCost))
		{
			_1 = 2005;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024nxD(out int _1)
	{
		if (!_0024lxD())
		{
			_1 = 3101;
			return false;
		}
		int _2 = 0;
		int _3 = 0;
		_0024mxD(out var _4, out _2, out _3);
		if (_4 == null || _4.Count == 0)
		{
			_1 = 3101;
			return false;
		}
		if (_0024zKb._0024Uwe())
		{
			_1 = 3101;
			return false;
		}
		if (!m_compBasicBase._0024bDD(_2))
		{
			_1 = 2005;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024Oce(GameFunctionType _1)
	{
		if (!_0024lxD())
		{
			return false;
		}
		return _0024zKb._0024Vwe().Contains(_1);
	}

	public void _0024pce(GameFunctionType _1)
	{
		if (_0024lxD())
		{
			_0024zKb._0024wwe(_1);
		}
	}

	protected void _0024jAc(GameFunctionType _1)
	{
		_0024zKb._0024wwe(_1);
		ConfigDataOldWorldClassicWeeklyRewardInfo configDataOldWorldClassicWeeklyRewardInfo = ConfigDataLoader.Instance.GetConfigDataOldWorldClassicWeeklyRewardInfo((int)_1);
		if (configDataOldWorldClassicWeeklyRewardInfo.TreasureBoxEnergyCost > 0)
		{
			m_compBasicBase._0024deD(-configDataOldWorldClassicWeeklyRewardInfo.TreasureBoxEnergyCost, GameFunctionType.GameFunctionType_OldWorldClassicTruly);
		}
		if (configDataOldWorldClassicWeeklyRewardInfo.TreasureBoxPlayerExp > 0)
		{
			m_compBasicBase._0024CeD(configDataOldWorldClassicWeeklyRewardInfo.TreasureBoxPlayerExp, GameFunctionType.GameFunctionType_OldWorldClassicTruly);
		}
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.OldWorldClassisTreasureBoxGet, (int)_1);
		m_compEventPipeBase._0024AnD(gameEventDefault);
		if (_0024ZKb != null)
		{
			_0024ZKb(_1);
		}
	}

	protected void _0024JAc(int _1, int _1)
	{
		_0024zKb._0024vwe(_1: true);
		_0024zKb._0024ywe();
		if (_1 > 0)
		{
			m_compBasicBase._0024deD(-_1, GameFunctionType.GameFunctionType_OldWorldClassicTruly);
		}
		if (_1 > 0)
		{
			m_compBasicBase._0024CeD(_1, GameFunctionType.GameFunctionType_OldWorldClassicTruly);
		}
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.OldWorldClassisWeeklyCurrencyGet, _1);
		m_compEventPipeBase._0024AnD(gameEventDefault);
	}

	private void _0024kAc()
	{
		if (_0024lxD())
		{
			DateTime dateTime = _0024zKb._0024zwe();
			if (dateTime == DateTime.MinValue)
			{
				dateTime = _0024LAc();
			}
			DateTime dateTime2 = m_compBasicBase._0024AeD(dateTime);
			DateTime dateTime3 = m_compBasicBase._0024Jpd();
			int num = 0;
			while (dateTime3.CompareTo(dateTime2) >= 0 && num++ < 7)
			{
				_0024lAc(_1: false);
				dateTime2 = m_compBasicBase._0024AeD(dateTime2);
			}
		}
		_0024zKb._0024vwe(_1: false);
		_0024zKb._0024Ywe(m_compBasicBase._0024Jpd());
	}

	private void _0024KAc()
	{
		if (_0024lxD())
		{
			_0024zKb._0024Wwe();
		}
	}

	private void _0024lAc(bool _1)
	{
		_0024lPB("RefreshOpenFunctionType start. isFuncOpen={0}", _1);
		List<GameFunctionType> list = new List<GameFunctionType>();
		foreach (KeyValuePair<int, ConfigDataOldWorldClassicWeeklyRewardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataOldWorldClassicWeeklyRewardInfo())
		{
			GameFunctionType iD = (GameFunctionType)item.Value.ID;
			if (m_compFuncOpenBase._0024LpD(iD))
			{
				list.Add(iD);
			}
		}
		_0024zKb._0024Xwe(list);
		_0024lPB("RefreshOpenFunctionType end. count={0}", list.Count);
	}

	private DateTime _0024LAc()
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
