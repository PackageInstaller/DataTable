using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompBasicCtxBase : GamePlayerCompBase, IGamePlayerCompBasicCtxBase, IGamePlayerBasicCtxBase, IGamePlayerComp, IGameEventPipeListener
{
	private long _0024xib;

	[CompilerGenerated]
	private Action<int> _0024Xib;

	[CompilerGenerated]
	private Action<int, int> _0024yib;

	[CompilerGenerated]
	private Action<CurrencyType, long> _0024Yib;

	[CompilerGenerated]
	private Action<CurrencyType, long> _0024zib;

	[CompilerGenerated]
	private Action<int, int> _0024Zib;

	[CompilerGenerated]
	private Action<int, int> _0024aIb;

	[CompilerGenerated]
	private Action _0024AIb;

	[CompilerGenerated]
	private Action<int> _0024bIb;

	[CompilerGenerated]
	private Action<int> _0024BIb;

	[CompilerGenerated]
	private Action<int> _0024cIb;

	[CompilerGenerated]
	private Action _0024CIb;

	private Random _0024dIb;

	protected int m_timeOffset;

	protected readonly int EnergyRetrivelTimeInterval;

	protected readonly int BoxEnergyRetrivelTimeInterval;

	protected bool m_lastFrameEnergyLessThanMax = true;

	protected int m_arenaBattleInviteSceneId;

	protected BattleType m_arenaBattleInviteBattleType;

	protected int m_arenaBattleInviteBattleMode;

	protected string m_platformIdOfGM;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompDataStatisticsBase m_compDataStatisticsBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerFuncLockBase m_compFuncLockBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompResourceBase m_compResourceBase;

	protected IPlayerBasicInfoDataContainerBase m_basicDCBase;

	private static TimeSpan _0024DIb = new TimeSpan(0, 5, 0, 0);

	protected IOperateLog m_operateLog;

	public event Action<int> EventOnPlayerLevelUp
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024Xib;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Xib, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024Xib;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Xib, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, int> EventOnPlayerLevelChange
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024yib;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024yib, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024yib;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024yib, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<CurrencyType, long> EventOnCurrencyChange
	{
		[CompilerGenerated]
		add
		{
			Action<CurrencyType, long> action = _0024Yib;
			Action<CurrencyType, long> action2;
			do
			{
				action2 = action;
				Action<CurrencyType, long> value2 = (Action<CurrencyType, long>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Yib, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<CurrencyType, long> action = _0024Yib;
			Action<CurrencyType, long> action2;
			do
			{
				action2 = action;
				Action<CurrencyType, long> value2 = (Action<CurrencyType, long>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Yib, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<CurrencyType, long> EventOnCurrencyGotOverDailyMax
	{
		[CompilerGenerated]
		add
		{
			Action<CurrencyType, long> action = _0024zib;
			Action<CurrencyType, long> action2;
			do
			{
				action2 = action;
				Action<CurrencyType, long> value2 = (Action<CurrencyType, long>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024zib, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<CurrencyType, long> action = _0024zib;
			Action<CurrencyType, long> action2;
			do
			{
				action2 = action;
				Action<CurrencyType, long> value2 = (Action<CurrencyType, long>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024zib, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, int> EventOnEnergyChange
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024Zib;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Zib, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024Zib;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Zib, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, int> EventOnBoxEnergyChange
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024aIb;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024aIb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024aIb;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024aIb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnDailyRefresh
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024AIb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024AIb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024AIb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024AIb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int> EventOnSetHeadPortrait
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024bIb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024bIb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024bIb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024bIb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int> EventOnSetHeadBattleShow
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024BIb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024BIb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024BIb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024BIb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int> EventOnSetHeadFrame
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024cIb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024cIb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024cIb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024cIb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnWeekRefresh
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024CIb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024CIb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024CIb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024CIb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected GamePlayerCompBasicCtxBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
		EnergyRetrivelTimeInterval = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_EnergyRegainTimeInterval);
		BoxEnergyRetrivelTimeInterval = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_EnergyBoxRegainTimeInterval);
	}

	public sealed override string GetName()
	{
		return "BasicCtx";
	}

	public override void _0024Bxd()
	{
		base._0024Bxd();
		if (m_compResourceBase != null)
		{
			m_compResourceBase.MonthCardValidEvent -= (int p1, bool p2) =>
			{
				if (!p2)
				{
					int num = m_compResourceBase._0024Bme(MonthCardEffectType.MonthCardEffectType_OldWorldCoin1DailyGet, p1);
					if (num != 0)
					{
						_0024gJD(CurrencyType.CurrencyType_OldWorldCoin1, num, GameFunctionType.GameFunctionType_MonthCard);
					}
					int num2 = m_compResourceBase._0024Bme(MonthCardEffectType.MonthCardEffectType_OldWorldCoin2DailyGet, p1);
					if (num2 != 0)
					{
						_0024gJD(CurrencyType.CurrencyType_OldWorldCoin2, num2, GameFunctionType.GameFunctionType_MonthCard, null, p5: true);
					}
				}
			};
		}
		if (_0024AIb == null)
		{
			return;
		}
		EventOnDailyRefresh -= () =>
		{
			if (m_compFuncOpenBase._0024DVD(GameFunctionType.GameFunctionType_MonthCard))
			{
				int num = m_compResourceBase._0024dAe(MonthCardEffectType.MonthCardEffectType_OldWorldCoin1DailyGet);
				if (num != 0)
				{
					_0024gJD(CurrencyType.CurrencyType_OldWorldCoin1, num, GameFunctionType.GameFunctionType_MonthCard);
				}
				int num2 = m_compResourceBase._0024dAe(MonthCardEffectType.MonthCardEffectType_OldWorldCoin2DailyGet);
				if (num2 != 0)
				{
					_0024gJD(CurrencyType.CurrencyType_OldWorldCoin2, num2, GameFunctionType.GameFunctionType_MonthCard, null, p5: true);
				}
			}
		};
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024dIb = new Random((int)DateTime.Now.Ticks);
		m_basicDCBase = _0024NrB()._0024WQd();
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compEventPipeBase._0024RtD(this);
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compDataStatisticsBase = _0024NrB()._0024aQD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compFuncLockBase = _0024NrB()._0024aQD<IGamePlayerCompFuncLockBase>("FuncLock");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compResourceBase = _0024NrB()._0024aQD<IGamePlayerCompResourceBase>("Resource");
		m_compResourceBase.MonthCardValidEvent += (int p1, bool p2) =>
		{
			if (!p2)
			{
				int num = m_compResourceBase._0024Bme(MonthCardEffectType.MonthCardEffectType_OldWorldCoin1DailyGet, p1);
				if (num != 0)
				{
					_0024gJD(CurrencyType.CurrencyType_OldWorldCoin1, num, GameFunctionType.GameFunctionType_MonthCard);
				}
				int num2 = m_compResourceBase._0024Bme(MonthCardEffectType.MonthCardEffectType_OldWorldCoin2DailyGet, p1);
				if (num2 != 0)
				{
					_0024gJD(CurrencyType.CurrencyType_OldWorldCoin2, num2, GameFunctionType.GameFunctionType_MonthCard, null, p5: true);
				}
			}
		};
		EventOnDailyRefresh += () =>
		{
			if (m_compFuncOpenBase._0024DVD(GameFunctionType.GameFunctionType_MonthCard))
			{
				int num = m_compResourceBase._0024dAe(MonthCardEffectType.MonthCardEffectType_OldWorldCoin1DailyGet);
				if (num != 0)
				{
					_0024gJD(CurrencyType.CurrencyType_OldWorldCoin1, num, GameFunctionType.GameFunctionType_MonthCard);
				}
				int num2 = m_compResourceBase._0024dAe(MonthCardEffectType.MonthCardEffectType_OldWorldCoin2DailyGet);
				if (num2 != 0)
				{
					_0024gJD(CurrencyType.CurrencyType_OldWorldCoin2, num2, GameFunctionType.GameFunctionType_MonthCard, null, p5: true);
				}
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
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		_0024OnB();
		return true;
	}

	public override bool _0024Mwd()
	{
		if (!base._0024Mwd())
		{
			return false;
		}
		_0024RnB();
		return true;
	}

	private void _0024OnB()
	{
		AppointInfo appointInfo = _0024NrB()._0024kRd()._0024Xte();
		if (appointInfo.State != AppointState.NotRunning)
		{
			m_operateLog.OutputAppointOperateLog(_0024AJD(), _0024VJD(), appointInfo);
		}
	}

	private bool _0024pnB()
	{
		if (m_basicDCBase._0024ctd())
		{
			return false;
		}
		m_basicDCBase._0024Ctd();
		DateTime dateTime = _0024PUd();
		DateTime dateTime2 = _0024rnB();
		if (dateTime2 == DateTime.MinValue || dateTime <= dateTime2)
		{
			DateTime p = m_basicDCBase._0024ZSd();
			int num = _0024cJD() - _0024AJD();
			if (num > 0)
			{
				int num2 = _0024PnB(p, dateTime);
				if (num2 == num)
				{
					_0024gkD(dateTime, p2: true);
				}
				else
				{
					int num3 = EnergyRetrivelTimeInterval * num2;
					_0024gkD(p.AddSeconds(num3), p2: false);
				}
			}
			else
			{
				_0024gkD(dateTime, p2: true);
			}
			m_lastFrameEnergyLessThanMax = _0024AJD() < _0024cJD() || _0024bJD() < _0024CJD();
			_0024OrB("After Init, Energy:{0} BoxEnergy:{1} lastFlushTime:{2} IsBoxEnergyFlush:{3} now <= EnergyStartTime", _0024AJD(), _0024bJD(), m_basicDCBase._0024ZSd(), m_basicDCBase._0024atd());
			return true;
		}
		DateTime dateTime3 = m_basicDCBase._0024ZSd();
		_0024OrB("Before Init, Energy:{0} BoxEnergy:{1} lastFlushTime:{2} IsBoxEnergyFlush:{3}", _0024AJD(), _0024bJD(), dateTime3, m_basicDCBase._0024atd());
		DateTime dateTime4 = dateTime3;
		if (_0024AJD() < _0024cJD())
		{
			int num4 = (_0024cJD() - _0024AJD()) * EnergyRetrivelTimeInterval;
			dateTime4 = dateTime4.AddSeconds(num4);
		}
		else if (dateTime3 == DateTime.MinValue)
		{
			dateTime3 = m_basicDCBase._0024Rsd();
		}
		if (dateTime4 <= dateTime2)
		{
			_0024qnB();
			_0024QnB(dateTime2, dateTime);
		}
		else if (dateTime < dateTime4)
		{
			int num5 = _0024PnB(dateTime3, dateTime);
			int num6 = EnergyRetrivelTimeInterval * num5;
			_0024gkD(dateTime3.AddSeconds(num6), p2: false);
		}
		else
		{
			_0024qnB();
			_0024QnB(dateTime4, dateTime);
		}
		m_lastFrameEnergyLessThanMax = _0024AJD() < _0024cJD() || _0024bJD() < _0024CJD();
		_0024OrB("After Init, Energy:{0} BoxEnergy:{1} lastFlushTime:{2} IsBoxEnergyFlush:{3}", _0024AJD(), _0024bJD(), m_basicDCBase._0024ZSd(), m_basicDCBase._0024atd());
		return true;
	}

	private int _0024PnB(DateTime p1, DateTime p2)
	{
		int num = (int)((p2 - p1).TotalSeconds / (double)EnergyRetrivelTimeInterval);
		if (num <= 0)
		{
			return 0;
		}
		int num2 = _0024cJD() - _0024AJD();
		if (num2 < 0)
		{
			return 0;
		}
		if (num > num2)
		{
			num = num2;
		}
		if (num > 0)
		{
			_0024DkD(num, GameFunctionType.GameFunctionType_SystemRecoveyEnergy, p3: false, "1");
		}
		return num;
	}

	private void _0024qnB()
	{
		int num = _0024cJD() - _0024AJD();
		if (num > 0)
		{
			_0024DkD(num, GameFunctionType.GameFunctionType_SystemRecoveyEnergy, p3: false, "1");
		}
	}

	private int _0024QnB(DateTime p1, DateTime p2)
	{
		int num = (int)((p2 - p1).TotalSeconds / (double)BoxEnergyRetrivelTimeInterval);
		if (num <= 0)
		{
			_0024gkD(p1, p2: true);
			return 0;
		}
		int num2 = _0024CJD() - _0024bJD();
		if (num > num2)
		{
			num = num2;
		}
		if (num > 0)
		{
			_0024ekD(num, GameFunctionType.GameFunctionType_SystemRecoveyEnergy, p3: false, "2");
		}
		int num3 = BoxEnergyRetrivelTimeInterval * num;
		_0024gkD(p1.AddSeconds(num3), p2: true);
		return num;
	}

	public void _0024ujD()
	{
		if (_0024pnB())
		{
			return;
		}
		if (_0024AJD() >= _0024cJD() && _0024bJD() >= _0024CJD())
		{
			m_lastFrameEnergyLessThanMax = false;
			return;
		}
		DateTime dateTime = _0024PUd();
		DateTime dateTime2 = m_basicDCBase._0024ZSd();
		if ((dateTime - dateTime2).TotalSeconds >= (double)EnergyRetrivelTimeInterval)
		{
			int num = _0024PnB(dateTime2, dateTime);
			int num2 = EnergyRetrivelTimeInterval * num;
			DateTime p = dateTime2.AddSeconds(num2);
			if (_0024AJD() < _0024cJD())
			{
				_0024gkD(p, p2: false);
				m_lastFrameEnergyLessThanMax = true;
			}
			else
			{
				_0024QnB(p, dateTime);
				m_lastFrameEnergyLessThanMax = _0024bJD() < _0024CJD();
			}
		}
	}

	private DateTime _0024rnB()
	{
		ConfigDataConfigableConst configDataConfigableConst = ConfigDataLoader.Instance.GetConfigDataConfigableConst(727);
		if (configDataConfigableConst == null || string.IsNullOrEmpty(configDataConfigableConst.StringValue))
		{
			return DateTime.MinValue;
		}
		if (!DateTime.TryParse(configDataConfigableConst.StringValue, out var result))
		{
			return DateTime.MinValue;
		}
		return result;
	}

	private void _0024RnB()
	{
		List<KeyValuePair<int, int>> list = null;
		Dictionary<int, ConfigDataHeadFramePeakArenaFixInfo> allConfigDataHeadFramePeakArenaFixInfo = ConfigDataLoader.Instance.GetAllConfigDataHeadFramePeakArenaFixInfo();
		if (allConfigDataHeadFramePeakArenaFixInfo == null)
		{
			return;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		foreach (KeyValuePair<int, ConfigDataHeadFramePeakArenaFixInfo> item in allConfigDataHeadFramePeakArenaFixInfo)
		{
			if (!m_basicDCBase._0024wsd(item.Value.ID))
			{
				continue;
			}
			int num = gamePlayerCompPeakArenaBase._0024Gbe(item.Value.PeakArenaSeasonId)?.PlayOffRank ?? 0;
			if (list == null)
			{
				list = new List<KeyValuePair<int, int>>();
			}
			int value = 0;
			if (num > 0)
			{
				for (int i = 0; i < item.Value.Rank2HeadFrameId.Count; i++)
				{
					if (num <= item.Value.Rank2HeadFrameId.get_Item(i).Rank)
					{
						value = item.Value.Rank2HeadFrameId.get_Item(i).HeadFrameId;
						break;
					}
				}
			}
			else if (item.Value.Rank2HeadFrameId.Count > 0)
			{
				value = item.Value.Rank2HeadFrameId.get_Item(item.Value.Rank2HeadFrameId.Count - 1).HeadFrameId;
			}
			list.Add(new KeyValuePair<int, int>(item.Value.ID, value));
		}
		if (list == null || list.Count == 0)
		{
			return;
		}
		int p = 0;
		foreach (KeyValuePair<int, int> item2 in list)
		{
			if (item2.Key != 0)
			{
				m_basicDCBase._0024xsd(item2.Key);
			}
			if (item2.Value != 0)
			{
				_0024mJD(item2.Value, out p);
			}
		}
		int num2 = m_basicDCBase._0024fSd();
		foreach (KeyValuePair<int, int> item3 in list)
		{
			if (item3.Key == num2)
			{
				if (item3.Value != 0)
				{
					m_basicDCBase._0024FSd(item3.Value);
				}
				else
				{
					m_basicDCBase._0024FSd(m_basicDCBase._0024Vsd().FirstOrDefault());
				}
				break;
			}
		}
	}

	protected void _0024snB(int p1, bool p2)
	{
		if (!p2)
		{
			int num = m_compResourceBase._0024Bme(MonthCardEffectType.MonthCardEffectType_OldWorldCoin1DailyGet, p1);
			if (num != 0)
			{
				_0024gJD(CurrencyType.CurrencyType_OldWorldCoin1, num, GameFunctionType.GameFunctionType_MonthCard);
			}
			int num2 = m_compResourceBase._0024Bme(MonthCardEffectType.MonthCardEffectType_OldWorldCoin2DailyGet, p1);
			if (num2 != 0)
			{
				_0024gJD(CurrencyType.CurrencyType_OldWorldCoin2, num2, GameFunctionType.GameFunctionType_MonthCard, null, p5: true);
			}
		}
	}

	protected virtual void _0024UjD()
	{
		if (m_compFuncOpenBase._0024DVD(GameFunctionType.GameFunctionType_MonthCard))
		{
			int num = m_compResourceBase._0024dAe(MonthCardEffectType.MonthCardEffectType_OldWorldCoin1DailyGet);
			if (num != 0)
			{
				_0024gJD(CurrencyType.CurrencyType_OldWorldCoin1, num, GameFunctionType.GameFunctionType_MonthCard);
			}
			int num2 = m_compResourceBase._0024dAe(MonthCardEffectType.MonthCardEffectType_OldWorldCoin2DailyGet);
			if (num2 != 0)
			{
				_0024gJD(CurrencyType.CurrencyType_OldWorldCoin2, num2, GameFunctionType.GameFunctionType_MonthCard, null, p5: true);
			}
		}
	}

	public virtual string _0024pUd()
	{
		throw new NotImplementedException();
	}

	public string _0024vjD()
	{
		return m_basicDCBase._0024osd();
	}

	public int _0024VjD()
	{
		return m_basicDCBase._0024Osd();
	}

	public int _0024wjD()
	{
		return m_basicDCBase._0024Tsd();
	}

	public int _0024WjD()
	{
		return ConfigDataPlayerLevelInfo.GetPlayerLevelMax();
	}

	public int _0024xjD()
	{
		return m_basicDCBase._0024usd();
	}

	public int _0024XjD()
	{
		return ConfigDataLoader.Instance.GetConfigDataPlayerLevelInfo(_0024wjD())?.Exp ?? 0;
	}

	public override void _0024FVd(uint p1)
	{
		base._0024FVd(p1);
		_0024tnB();
		_0024TnB();
		_0024xnB();
	}

	public long _0024yjD()
	{
		return m_basicDCBase._0024zsd();
	}

	public int _0024YjD()
	{
		return m_basicDCBase._0024Zsd();
	}

	public int _0024zjD()
	{
		return m_basicDCBase._0024fSd();
	}

	public long _0024ZjD()
	{
		return m_basicDCBase._0024CSd();
	}

	public int _0024aJD()
	{
		return m_basicDCBase._0024bSd();
	}

	public int _0024AJD()
	{
		return m_basicDCBase._0024PSd();
	}

	public int _0024bJD()
	{
		return m_basicDCBase._0024rSd();
	}

	public bool _0024BJD(int p1)
	{
		if (p1 == 0)
		{
			return true;
		}
		return _0024AJD() >= p1;
	}

	public int _0024cJD()
	{
		ConfigDataPlayerLevelInfo configDataPlayerLevelInfo = ConfigDataLoader.Instance.GetConfigDataPlayerLevelInfo(_0024wjD());
		int num = m_compResourceBase._0024dAe(MonthCardEffectType.MonthCardEffectType_EnergyMaxTimes);
		return configDataPlayerLevelInfo.EnergyLimited + num;
	}

	public int _0024CJD()
	{
		ConfigDataPlayerLevelInfo configDataPlayerLevelInfo = ConfigDataLoader.Instance.GetConfigDataPlayerLevelInfo(_0024wjD());
		int num = _0024NrB()._0024ZqD(RectificationFunctionType.AddEnergyBoxLimit);
		return configDataPlayerLevelInfo.EnergyBoxLimited + num;
	}

	public DateTime _0024dJD()
	{
		return m_basicDCBase._0024ZSd();
	}

	public bool _0024DJD()
	{
		return m_basicDCBase._0024atd();
	}

	public DateTime _0024eJD()
	{
		return m_basicDCBase._0024Rsd();
	}

	public DateTime _0024EJD()
	{
		return m_basicDCBase._0024Ssd();
	}

	public DayOfWeek _0024fJD()
	{
		return _0024PUd().Add(-_0024DIb).DayOfWeek;
	}

	public DateTime _0024FJD(DateTime p1)
	{
		return p1.Add(-_0024DIb).Date.Add(_0024DIb);
	}

	public long _0024gJD(CurrencyType p1, long p2, GameFunctionType p3, string p4 = null, bool p5 = false, string p6 = null)
	{
		if (!ConfigDataCurrencyInfo.Type2Data.ContainsKey(p1))
		{
			_0024qrB("AddCurrency failed CurrencyType:" + p1);
			return 0L;
		}
		_0024OrB("AddCurrency, type={0} count={1} causeId={2} location={3} custom={4} canExceedLimit={5}", p1, p2, p3, p4, p6, p5);
		ConfigDataCurrencyInfo configDataCurrencyInfo = ConfigDataCurrencyInfo.Type2Data.get_Item(p1);
		bool flag = configDataCurrencyInfo.GotMaxDaily >= 0 && p2 > 0 && !p5;
		if (flag)
		{
			long num = _0024SnB(p1) - m_basicDCBase._0024itd(p1);
			if (p2 > num && _0024zib != null)
			{
				_0024zib(p1, p2 - num);
			}
			p2 = Math.Min(num, p2);
			if (p2 <= 0)
			{
				return 0L;
			}
		}
		bool flag2 = configDataCurrencyInfo.GotMaxWeekly > 0 && p2 > 0 && !p5;
		if (flag2)
		{
			p2 = Math.Min(_0024HJD(p1), p2);
			if (p2 <= 0)
			{
				return 0L;
			}
		}
		if (p2 > 0 && configDataCurrencyInfo.AccumulateGotMax >= 0)
		{
			long num2 = m_compDataStatisticsBase._0024OQD(StatisticalDataType.CurrencyGot, (int)p1);
			p2 = Math.Min(configDataCurrencyInfo.AccumulateGotMax - num2, p2);
			if (p2 <= 0)
			{
				return 0L;
			}
		}
		m_basicDCBase._0024TSd(p1, p2, p3, flag, flag2);
		m_operateLog.OutputMoneyOperateLog(p1, p2, m_basicDCBase._0024vSd(p1), p3, p4, p6);
		if (p2 < 0)
		{
			IOperateLog operateLog = m_operateLog;
			CurrencyType p7 = p1;
			string p8 = Math.Abs(p2).ToString();
			int num3 = (int)p3;
			operateLog.OutputWebActivityConsumeCurrency(p7, p8, num3.ToString(), p4);
		}
		else if (p2 > 0)
		{
			m_operateLog.OutputWebActivityGetCurrency(p1, p2.ToString());
		}
		_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new GameEventDefault(GameEventIdDefine.CurrencyChange, (int)p1, (int)p2));
		_0024CNB(p1);
		return p2;
	}

	private int _0024SnB(CurrencyType p1)
	{
		ConfigDataCurrencyInfo configDataCurrencyInfo = ConfigDataCurrencyInfo.Type2Data.get_Item(p1);
		if (configDataCurrencyInfo.GotMaxDaily <= 0)
		{
			return configDataCurrencyInfo.GotMaxDaily;
		}
		return configDataCurrencyInfo.GotMaxDaily + _0024NrB()._0024ZqD(RectificationFunctionType.AddCurrencyDailyLimit, (int)p1);
	}

	public int _0024GJD(CurrencyType p1)
	{
		ConfigDataCurrencyInfo configDataCurrencyInfo = ConfigDataCurrencyInfo.Type2Data.get_Item(p1);
		_ = configDataCurrencyInfo.GotMaxWeekly;
		_ = 0;
		return configDataCurrencyInfo.GotMaxWeekly;
	}

	public long _0024hJD(CurrencyType p1)
	{
		if (!ConfigDataCurrencyInfo.Type2Data.ContainsKey(p1))
		{
			return 0L;
		}
		long num = _0024SnB(p1);
		if (num == -1)
		{
			return long.MaxValue;
		}
		long num2 = m_basicDCBase._0024itd(p1);
		if (num2 <= num)
		{
			return num - num2;
		}
		return 0L;
	}

	public long _0024HJD(CurrencyType p1)
	{
		if (!ConfigDataCurrencyInfo.Type2Data.ContainsKey(p1))
		{
			return 0L;
		}
		long num = _0024GJD(p1);
		if (num <= 0)
		{
			return long.MaxValue;
		}
		long num2 = m_basicDCBase._0024Jtd(p1);
		if (num2 < num)
		{
			return num - num2;
		}
		return 0L;
	}

	public void _0024iJD(int p1)
	{
		m_basicDCBase._0024htd(p1);
		_0024bNB();
		_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new GameEventDefault(GameEventIdDefine.PlayerRecharge, p1, _0024iKD()));
	}

	public long _0024IJD()
	{
		return m_basicDCBase._0024Htd();
	}

	public bool _0024jJD(int p1, int p2, out int p3)
	{
		p3 = 0;
		if (!_0024YnB(p1))
		{
			p3 = 2024;
			return false;
		}
		if (!_0024ynB(p2))
		{
			p3 = -13;
			return false;
		}
		m_basicDCBase._0024aSd(p1);
		m_basicDCBase._0024FSd(p2);
		ConfigDataCustomizedHeadInfo configDataCustomizedHeadInfo = ConfigDataLoader.Instance.GetConfigDataCustomizedHeadInfo(p1);
		if (configDataCustomizedHeadInfo == null)
		{
			IStaticActor staticActor = m_compCharacterBase._0024snD(p1);
			if (staticActor != null)
			{
				ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(staticActor._0024JJC());
				if (configDataCharacterShowInfo != null)
				{
					m_basicDCBase._0024ESd(configDataCharacterShowInfo.SkinId);
				}
				m_basicDCBase._0024DSd((int)staticActor._0024aGC());
			}
		}
		else
		{
			m_basicDCBase._0024ESd(0);
			m_basicDCBase._0024DSd((int)configDataCustomizedHeadInfo.Rarity);
		}
		_0024OrB("HeadPortraitId={0},CharSkinId={1},CharRarity={2},HeadFrameId={3}", m_basicDCBase._0024Zsd(), m_basicDCBase._0024dSd(), m_basicDCBase._0024eSd(), m_basicDCBase._0024fSd());
		if (_0024bIb != null)
		{
			_0024bIb(p1);
		}
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.HeadIconUpdate, 2);
		objectGameEvent._0024iHb(0, _0024yjD());
		objectGameEvent._0024iHb(1, m_basicDCBase._0024CSd());
		m_compEventPipeBase._0024StD(objectGameEvent);
		return true;
	}

	public bool _0024JJD(int p1, out int p2)
	{
		p2 = 0;
		if (!_0024YnB(p1))
		{
			p2 = 2024;
			return false;
		}
		m_basicDCBase._0024aSd(p1);
		if (_0024bIb != null)
		{
			_0024bIb(p1);
		}
		ConfigDataCustomizedHeadInfo configDataCustomizedHeadInfo = ConfigDataLoader.Instance.GetConfigDataCustomizedHeadInfo(p1);
		if (configDataCustomizedHeadInfo == null)
		{
			IStaticActor staticActor = m_compCharacterBase._0024snD(p1);
			if (staticActor != null)
			{
				ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(staticActor._0024JJC());
				if (configDataCharacterShowInfo != null)
				{
					m_basicDCBase._0024ESd(configDataCharacterShowInfo.SkinId);
				}
				m_basicDCBase._0024DSd((int)staticActor._0024aGC());
			}
		}
		else
		{
			m_basicDCBase._0024ESd(0);
			m_basicDCBase._0024DSd((int)configDataCustomizedHeadInfo.Rarity);
		}
		_0024OrB("HeadPortraitId={0},CharSkinId={1},CharRarity={2},HeadFrameId={3}", m_basicDCBase._0024Zsd(), m_basicDCBase._0024dSd(), m_basicDCBase._0024eSd(), m_basicDCBase._0024fSd());
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.HeadIconUpdate, 2);
		objectGameEvent._0024iHb(0, _0024yjD());
		objectGameEvent._0024iHb(1, m_basicDCBase._0024CSd());
		m_compEventPipeBase._0024StD(objectGameEvent);
		return true;
	}

	public bool _0024kJD(int p1, out int p2)
	{
		p2 = 0;
		if (!_0024YnB(p1, p2: true))
		{
			p2 = 2024;
			return false;
		}
		m_basicDCBase._0024ASd(p1);
		IStaticActor staticActor = m_compCharacterBase._0024snD(p1);
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(staticActor._0024JJC());
		if (configDataCharacterShowInfo != null)
		{
			m_basicDCBase._0024BSd(configDataCharacterShowInfo.SkinId);
		}
		else
		{
			_0024qrB("SetHeadBattleShow headIconId:{0} skinid:{1} not have CharacterShowInfo", p1, staticActor._0024JJC());
		}
		if (_0024BIb != null)
		{
			_0024BIb(p1);
		}
		_0024OrB("HeadPortraitId={0},CharSkinId={1},CharRarity={2},HeadFrameId={3},BattleShowId={4}", m_basicDCBase._0024Zsd(), m_basicDCBase._0024dSd(), m_basicDCBase._0024eSd(), m_basicDCBase._0024fSd(), m_basicDCBase._0024CSd());
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.HeadIconUpdate, 2);
		objectGameEvent._0024iHb(0, _0024yjD());
		objectGameEvent._0024iHb(1, m_basicDCBase._0024CSd());
		m_compEventPipeBase._0024StD(objectGameEvent);
		return true;
	}

	public bool _0024KJD(int p1, out int p2)
	{
		p2 = 0;
		if (!_0024ynB(p1))
		{
			p2 = -13;
			return false;
		}
		m_basicDCBase._0024FSd(p1);
		if (_0024cIb != null)
		{
			_0024cIb(p1);
		}
		_0024OrB("HeadPortraitId={0},CharSkinId={1},CharRarity={2},HeadFrameId={3}", m_basicDCBase._0024Zsd(), m_basicDCBase._0024dSd(), m_basicDCBase._0024eSd(), m_basicDCBase._0024fSd());
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.HeadIconUpdate, 2);
		objectGameEvent._0024iHb(0, _0024yjD());
		objectGameEvent._0024iHb(1, m_basicDCBase._0024CSd());
		m_compEventPipeBase._0024StD(objectGameEvent);
		return true;
	}

	public bool _0024lJD(int p1, out int p2)
	{
		p2 = 0;
		if (!_0024znB(p1))
		{
			p2 = -28;
			return false;
		}
		m_basicDCBase._0024ISd(p1);
		return true;
	}

	public int _0024LJD()
	{
		return m_basicDCBase._0024jSd();
	}

	public bool _0024mJD(int p1, out int p2)
	{
		if (!_0024MJD(p1, out p2))
		{
			return false;
		}
		p2 = 0;
		m_basicDCBase._0024Wsd(p1);
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.AddHeadFrame, p1));
		return true;
	}

	public bool _0024MJD(int p1, out int p2)
	{
		if (_0024ynB(p1))
		{
			p2 = -18;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024nJD(int p1, out int p2)
	{
		if (_0024znB(p1))
		{
			p2 = -29;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024NJD(int p1, out int p2)
	{
		if (!_0024nJD(p1, out p2))
		{
			return false;
		}
		m_basicDCBase._0024JSd(p1);
		p2 = 0;
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.AddPet, p1));
		return false;
	}

	public DateTime _0024oJD()
	{
		return m_basicDCBase._0024ltd();
	}

	public void _0024OJD(CurrencyType p1)
	{
		m_basicDCBase._0024USd(p1);
	}

	public long _0024pJD(CurrencyType p1, long p2)
	{
		if (p2 <= 0)
		{
			return p2;
		}
		return Math.Min(_0024hJD(p1), p2);
	}

	public long _0024PJD(CurrencyType p1, long p2)
	{
		if (p2 <= 0)
		{
			return p2;
		}
		return Math.Min(_0024HJD(p1), p2);
	}

	public void _0024qJD(CurrencyType p1)
	{
		if (p1 == CurrencyType.CurrencyType_SBSectReputation)
		{
			m_basicDCBase._0024wSd(p1, 0L);
			m_basicDCBase._0024USd(p1);
			m_basicDCBase._0024jtd(p1);
		}
	}

	public virtual void _0024QJD(DateTime p1)
	{
		m_basicDCBase._0024ftd(p1);
	}

	public DateTime _0024rJD()
	{
		return m_basicDCBase._0024Ftd();
	}

	public virtual void _0024RJD(DateTime p1)
	{
		m_basicDCBase._0024gtd(p1);
	}

	public DateTime _0024sJD()
	{
		return m_basicDCBase._0024Gtd();
	}

	public IEnumerable<int> _0024SJD()
	{
		return m_basicDCBase._0024KSd();
	}

	public bool _0024tJD(List<int> p1, out int p2)
	{
		p2 = 0;
		m_basicDCBase._0024lSd(p1);
		return true;
	}

	public bool _0024TJD(GameFunctionType p1)
	{
		return m_basicDCBase._0024LSd(p1);
	}

	public IEnumerable<int> _0024uJD()
	{
		return m_basicDCBase._0024mSd();
	}

	public void _0024UJD(List<int> p1)
	{
		m_basicDCBase._0024NSd(p1);
	}

	public void _0024vJD()
	{
		m_basicDCBase._0024oSd();
	}

	public DateTime _0024VJD()
	{
		return m_basicDCBase._0024zSd();
	}

	public int _0024wJD()
	{
		return m_basicDCBase._0024sSd();
	}

	public bool _0024WJD(out int p1)
	{
		CurrencyType configDataConfigableConstInt = (CurrencyType)ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CurrencyBuyEnergyCurrencyType);
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CurrencyBuyEnergyMaxTimes);
		if (m_basicDCBase._0024sSd() >= configDataConfigableConstInt2)
		{
			p1 = 2010;
			return false;
		}
		if (!_0024RkD(configDataConfigableConstInt, _0024XJD()))
		{
			p1 = 2008;
			return false;
		}
		p1 = 0;
		return true;
	}

	public bool _0024xJD(out int p1)
	{
		if (!_0024WJD(out p1))
		{
			return false;
		}
		CurrencyType configDataConfigableConstInt = (CurrencyType)ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CurrencyBuyEnergyCurrencyType);
		_0024gJD(configDataConfigableConstInt, -_0024XJD(), GameFunctionType.GameFunctionType_BuyEnergy, m_basicDCBase._0024sSd().ToString());
		m_basicDCBase._0024SSd(1);
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CurrencyBuyEnergyCount);
		_0024DkD(configDataConfigableConstInt2, GameFunctionType.GameFunctionType_BuyEnergy, p3: true);
		m_operateLog.OutputWebActivityBuyEnergy();
		return true;
	}

	public int _0024XJD()
	{
		int p = m_basicDCBase._0024sSd() + 1;
		ConfigDataEnergyPriceInfo configDataEnergyPriceInfo = ConfigDataLoader.Instance.GetConfigDataEnergyPriceInfo(p);
		if (configDataEnergyPriceInfo == null)
		{
			foreach (KeyValuePair<int, ConfigDataEnergyPriceInfo> item in ConfigDataLoader.Instance.GetAllConfigDataEnergyPriceInfo())
			{
				if (configDataEnergyPriceInfo == null || configDataEnergyPriceInfo.ID < item.Key)
				{
					configDataEnergyPriceInfo = item.Value;
				}
			}
		}
		if (configDataEnergyPriceInfo == null)
		{
			_0024qrB("Cant find buy energy price!");
			return 0;
		}
		return configDataEnergyPriceInfo.Price;
	}

	public bool _0024yJD(int p1)
	{
		return m_basicDCBase._0024kSd(p1);
	}

	public Random _0024YJD()
	{
		return _0024dIb;
	}

	public bool _0024zJD()
	{
		return _0024PUd().CompareTo(m_basicDCBase._0024xSd()) >= 0;
	}

	public DateTime _0024ZJD()
	{
		return _0024bkD(_0024PUd());
	}

	public DateTime _0024akD()
	{
		return m_basicDCBase._0024ZSd().AddSeconds(EnergyRetrivelTimeInterval);
	}

	public DateTime _0024AkD()
	{
		if (_0024AJD() >= _0024cJD())
		{
			return DateTime.MinValue;
		}
		int num = (_0024cJD() - _0024AJD() - 1) * EnergyRetrivelTimeInterval;
		return _0024akD().AddSeconds(num);
	}

	public DateTime _0024bkD(DateTime p1)
	{
		if (p1.Hour >= 5)
		{
			return p1.Date.AddDays(1.0).AddHours(5.0);
		}
		return p1.Date.AddHours(5.0);
	}

	public void _0024BkD(DateTime p1)
	{
		m_basicDCBase._0024XSd(p1);
	}

	public long _0024ckD(CurrencyType p1)
	{
		return m_basicDCBase._0024vSd(p1);
	}

	public Dictionary<CurrencyType, long> _0024CkD()
	{
		return m_basicDCBase._0024VSd();
	}

	public virtual DateTime _0024PUd()
	{
		if (m_timeOffset != 0)
		{
			return DateTime.Now.AddSeconds(m_timeOffset);
		}
		return DateTime.Now;
	}

	public void _0024dkD(int p1, GameFunctionType p2, string p3 = null)
	{
		if (_0024wjD() >= _0024WjD())
		{
			return;
		}
		int num = _0024wjD();
		int num2 = _0024xjD();
		int num3 = p1 + _0024xjD();
		while (num3 > 0)
		{
			ConfigDataPlayerLevelInfo configDataPlayerLevelInfo = ConfigDataLoader.Instance.GetConfigDataPlayerLevelInfo(_0024wjD());
			if (configDataPlayerLevelInfo == null)
			{
				continue;
			}
			if (configDataPlayerLevelInfo.Exp > 0)
			{
				if (num3 < configDataPlayerLevelInfo.Exp)
				{
					break;
				}
				num3 -= configDataPlayerLevelInfo.Exp;
				m_basicDCBase._0024Usd(_0024wjD() + 1);
				_0024FKD(_0024wjD(), _0024wjD() - 1);
				if (_0024wjD() == _0024WjD())
				{
					num3 = 0;
					break;
				}
			}
			else
			{
				num3 = 0;
			}
		}
		m_basicDCBase._0024vsd(num3);
		if (num != _0024wjD() || num2 != _0024xjD())
		{
			_0024ZnB(_0024wjD(), _0024xjD());
		}
		m_operateLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_TeamExp, p1, _0024xjD(), p2, p3);
	}

	public void _0024DkD(int p1, GameFunctionType p2, bool p3 = false, string p4 = null)
	{
		int addEnergy = p1;
		int num = _0024cJD();
		if (addEnergy > 0 && !p3)
		{
			int num2 = m_basicDCBase._0024PSd();
			if (num2 >= num)
			{
				return;
			}
			if (num2 + p1 >= num)
			{
				addEnergy = num - num2;
			}
		}
		else if (addEnergy < 0 && !p3 && addEnergy + m_basicDCBase._0024PSd() < 0)
		{
			addEnergy = -m_basicDCBase._0024PSd();
		}
		_0024OrB("player add energy userId:{0} causeId:{1} addEnergy:{2} curEnergy:{3} time:{4}", _0024qkD(), p2, addEnergy, m_basicDCBase._0024PSd(), _0024PUd().ToString("mm:ss"));
		m_basicDCBase._0024OSd(addEnergy);
		Action action = () =>
		{
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.EnergyChange, addEnergy, (int)p2));
			_0024dNB(addEnergy);
			if (addEnergy < 0)
			{
				IOperateLog operateLog = m_operateLog;
				string p5 = Math.Abs(addEnergy).ToString();
				int num3 = (int)p2;
				operateLog.OutputWebActivityConsumeMockCurrency(MockCurrencyType.MockCurrencyType_Energy, p5, num3.ToString(), p4);
			}
		};
		if (p2 != GameFunctionType.GameFunctionType_GM)
		{
			action();
		}
		m_operateLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_Energy, addEnergy, m_basicDCBase._0024PSd(), p2, p4);
	}

	public void _0024ekD(int p1, GameFunctionType p2, bool p3 = false, string p4 = null)
	{
		int addEnergy = p1;
		int num = _0024CJD();
		if (addEnergy > 0 && !p3)
		{
			int num2 = m_basicDCBase._0024rSd();
			if (num2 >= num)
			{
				return;
			}
			if (num2 + p1 >= num)
			{
				addEnergy = num - num2;
			}
		}
		else if (addEnergy < 0 && !p3 && addEnergy + m_basicDCBase._0024rSd() < 0)
		{
			addEnergy = -m_basicDCBase._0024rSd();
		}
		_0024OrB("player add boxenergy userId:{0} causeId:{1} addBoxEnergy:{2} curBoxEnergy:{3} time:{4}", _0024qkD(), p2, addEnergy, m_basicDCBase._0024rSd(), _0024PUd().ToString("mm:ss"));
		m_basicDCBase._0024QSd(addEnergy);
		Action action = () =>
		{
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.BoxEnergyChange, addEnergy, (int)p2));
			_0024DNB(addEnergy);
			if (addEnergy < 0)
			{
				IOperateLog operateLog = m_operateLog;
				string p5 = Math.Abs(addEnergy).ToString();
				int num3 = (int)p2;
				operateLog.OutputWebActivityConsumeMockCurrency(MockCurrencyType.MockCurrencyType_Energy, p5, num3.ToString(), p4);
			}
		};
		if (p2 != GameFunctionType.GameFunctionType_GM)
		{
			action();
		}
		m_operateLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_Energy, addEnergy, m_basicDCBase._0024rSd(), p2, p4);
	}

	public virtual void _0024EkD(List<KeyValuePair<CharacterShowSwitchType, bool>> p1)
	{
		foreach (KeyValuePair<CharacterShowSwitchType, bool> item in p1)
		{
			m_basicDCBase._0024ytd(item.Key, item.Value);
		}
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.SetCharacterShowSwitch));
	}

	public void _0024fkD()
	{
		if (m_basicDCBase._0024PSd() != 0)
		{
			m_basicDCBase._0024pSd();
		}
	}

	public void _0024FkD()
	{
		if (m_basicDCBase._0024rSd() != 0)
		{
			m_basicDCBase._0024RSd(0);
		}
	}

	public void _0024gkD(DateTime p1, bool p2)
	{
		m_basicDCBase._0024Atd(p1, p2);
	}

	public void _0024GkD(bool p1)
	{
		m_basicDCBase._0024ktd(p1);
	}

	public bool _0024hkD()
	{
		return m_basicDCBase._0024Ktd();
	}

	public int _0024HkD()
	{
		return m_arenaBattleInviteSceneId;
	}

	public BattleType _0024ikD()
	{
		return m_arenaBattleInviteBattleType;
	}

	public int _0024IkD()
	{
		return m_arenaBattleInviteBattleMode;
	}

	public void _0024jkD(BattleType p1, int p2, int p3)
	{
		m_arenaBattleInviteSceneId = p3;
		m_arenaBattleInviteBattleType = p1;
		m_arenaBattleInviteBattleMode = p2;
	}

	public virtual void _0024JkD(DateTime p1)
	{
		m_basicDCBase._0024Ltd(p1);
	}

	public void _0024kkD()
	{
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.Share));
	}

	protected void _0024tnB()
	{
		NoviceSpeedBuffInfo noviceSpeedBuffInfo = _0024wnB();
		if (noviceSpeedBuffInfo != null && _0024WnB(noviceSpeedBuffInfo))
		{
			int srcActivityId = noviceSpeedBuffInfo.SrcActivityId;
			_0024vnB();
			_0024VnB(srcActivityId);
		}
	}

	protected void _0024TnB()
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_NoviceSpeed, out var _))
		{
			return;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024zZD(OperationalActivityType.OperationalActivityType_NoviceSpeed);
		if (iLBOperationalActivityBase == null || m_basicDCBase._0024qtd(iLBOperationalActivityBase._0024eke()))
		{
			return;
		}
		DateTime p2 = _0024PUd();
		if (!iLBOperationalActivityBase._0024ike(p2))
		{
			return;
		}
		DateTime p3 = UnnaturalTimeCalculator._0024bNb(p2);
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024Fke();
		int num = _0024wjD();
		int p4 = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
		int p5 = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P2;
		NoviceSpeedBuffInfo noviceSpeedBuffInfo = _0024wnB();
		DateTime p6 = p3.AddDays(p5);
		if (noviceSpeedBuffInfo == null)
		{
			if (num < p4)
			{
				_0024unB(iLBOperationalActivityBase._0024eke(), p3, p6);
			}
		}
		else if (noviceSpeedBuffInfo.SrcActivityId != iLBOperationalActivityBase._0024eke())
		{
			_0024UnB(iLBOperationalActivityBase._0024eke(), p3, p6);
		}
	}

	public void _0024unB(int p1, DateTime p2, DateTime p3)
	{
		NoviceSpeedBuffInfo p4 = new NoviceSpeedBuffInfo
		{
			SrcActivityId = p1,
			StartTime = p2,
			EndTime = p3
		};
		m_basicDCBase._0024Otd(p4);
		_0024OrB("AddNoviceSpeedBuff, activityId={0} startTime={1} endTime={2}", p1, p2, p3);
	}

	public void _0024UnB(int p1, DateTime p2, DateTime p3)
	{
		NoviceSpeedBuffInfo noviceSpeedBuffInfo = _0024wnB();
		if (noviceSpeedBuffInfo == null)
		{
			_0024qrB("ReplaceNoviceSpeedBuff failed, not existed old");
			return;
		}
		_0024OrB("ReplaceNoviceSpeedBuff novicespeed activity, activityId={0} playerAcitivityId={1} startTime={2} endTime={3}", p1, noviceSpeedBuffInfo.SrcActivityId, p2, p3);
		DateTime dateTime = UnnaturalTimeCalculator._0024bNb(_0024PUd());
		int num = (int)(noviceSpeedBuffInfo.EndTime - dateTime).TotalDays;
		if (num > 0)
		{
			_0024OrB("old endtime={0}, remainDays={1}", noviceSpeedBuffInfo.EndTime, num);
			p3 = p3.AddDays(num);
		}
		_0024vnB();
		_0024VnB(noviceSpeedBuffInfo.SrcActivityId);
		_0024unB(p1, p2, p3);
	}

	public void _0024vnB()
	{
		NoviceSpeedBuffInfo noviceSpeedBuffInfo = _0024wnB();
		if (noviceSpeedBuffInfo != null)
		{
			_0024OrB("IsNoviceSpeedOverdue, need reset, activityId={0}", noviceSpeedBuffInfo.SrcActivityId);
			m_basicDCBase._0024ptd();
		}
	}

	protected void _0024VnB(int p1)
	{
		m_basicDCBase._0024Ptd(p1);
		_0024OrB("IAddNoviceSpeedBuffHistoryRecord, activityId={0}", p1);
	}

	public NoviceSpeedBuffInfo _0024KkD()
	{
		NoviceSpeedBuffInfo noviceSpeedBuffInfo = _0024wnB();
		if (noviceSpeedBuffInfo != null && !_0024WnB(noviceSpeedBuffInfo))
		{
			if (m_compFuncLockBase._0024rXd(LockedGameFunction.LockedGameFunction_NoviceSpeed, noviceSpeedBuffInfo.SrcActivityId))
			{
				return null;
			}
			return noviceSpeedBuffInfo;
		}
		return null;
	}

	protected NoviceSpeedBuffInfo _0024wnB()
	{
		return m_basicDCBase._0024otd();
	}

	public bool _0024lkD()
	{
		return _0024KkD() != null;
	}

	protected bool _0024WnB(NoviceSpeedBuffInfo p1)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(p1.SrcActivityId);
		if (configDataOperationalActivityInfo == null || configDataOperationalActivityInfo.ActivityType != OperationalActivityType.OperationalActivityType_NoviceSpeed || configDataOperationalActivityInfo.OperationalActivityParms.Count == 0)
		{
			_0024qrB("NoviceSpeed Config Invalid, ActivityId={0}", p1.SrcActivityId);
			return true;
		}
		int num = _0024wjD();
		int p2 = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
		if (num >= p2)
		{
			return true;
		}
		return false;
	}

	protected void _0024xnB()
	{
		if (_0024FNB() && _0024gNB())
		{
			_0024XkD(DateTime.MinValue, 0);
			_0024OrB("CheckLostRewardRetrieval remove info");
		}
	}

	public bool _0024LkD(PeakArenaFlag p1, out int p2)
	{
		m_basicDCBase._0024gSd(p1);
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.PeakArenaFlagSet, (int)p1));
		p2 = 0;
		return true;
	}

	public bool _0024mkD(PeakArenaFlag p1, out int p2)
	{
		if (!m_basicDCBase._0024hSd(p1))
		{
			p2 = 8964;
			return false;
		}
		m_basicDCBase._0024GSd(p1);
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.PeakArenaFlagClear, (int)p1));
		p2 = 0;
		return true;
	}

	public bool _0024MkD(PeakArenaFlag p1)
	{
		return m_basicDCBase._0024hSd(p1);
	}

	public IEnumerable<int> _0024nkD()
	{
		return m_basicDCBase._0024HSd();
	}

	public void _0024NkD(DateTime p1)
	{
		m_basicDCBase._0024ssd(p1);
	}

	public void _0024okD(DateTime p1)
	{
		m_basicDCBase._0024tsd(p1);
	}

	public void _0024OkD(IEnumerable<GameFunctionType> p1)
	{
		m_basicDCBase._0024MSd(p1);
	}

	public void _0024pkD(IEnumerable<GameFunctionType> p1)
	{
		m_basicDCBase._0024nSd(p1);
	}

	public void _0024PkD(int p1)
	{
		int num = m_basicDCBase._0024Tsd();
		while (true)
		{
			if (p1 < 1)
			{
				p1 = 1;
				break;
			}
			if (ConfigDataLoader.Instance.GetConfigDataPlayerLevelInfo(p1) != null)
			{
				break;
			}
			p1--;
		}
		if (p1 != num)
		{
			m_basicDCBase._0024Usd(p1);
			GameEventDefault p2 = new GameEventDefault(GameEventIdDefine.PlayerLevelUp, p1, num);
			m_compEventPipeBase._0024StD(p2);
		}
	}

	public string _0024qkD()
	{
		return m_basicDCBase._0024WSd();
	}

	private long _0024XnB()
	{
		if (_0024xib == 0L)
		{
			_0024xib = long.Parse(_0024qkD());
		}
		return _0024xib;
	}

	public void _0024QkD()
	{
		DateTime p = _0024PUd();
		_0024ANB();
		_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new GameEventDefault(GameEventIdDefine.PlayerLoginDay));
		DateTime p2 = _0024bkD(p);
		_0024BkD(p2);
		m_basicDCBase._0024tSd();
		m_basicDCBase._0024uSd();
	}

	public DateTime _0024rkD()
	{
		return m_basicDCBase._0024ySd();
	}

	public bool _0024RkD(CurrencyType p1, long p2)
	{
		if (p2 == 0L)
		{
			return true;
		}
		return _0024ckD(p1) >= p2;
	}

	public IList<int> _0024skD()
	{
		return m_basicDCBase._0024rtd();
	}

	public IDictionary<int, DateTime> _0024SkD()
	{
		return m_basicDCBase._0024Std();
	}

	public void _0024tkD(int p1)
	{
		m_basicDCBase._0024Qtd(p1);
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.AddTitleId, p1));
	}

	public void _0024TkD(int p1, DateTime p2)
	{
		m_basicDCBase._0024ttd(p1, p2);
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.AddBadge, p1));
	}

	public void _0024ukD(Rarity p1, int p2)
	{
		m_basicDCBase._0024utd(p1, p2);
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.TrophyAdd));
	}

	public int _0024UkD()
	{
		return m_basicDCBase._0024Vtd();
	}

	public void _0024vkD(int p1)
	{
		m_basicDCBase._0024wtd(p1);
	}

	public void _0024VkD(int p1)
	{
		m_basicDCBase._0024Rtd(p1);
	}

	public HashSet<int> _0024wkD()
	{
		return m_basicDCBase._0024std();
	}

	public PlayerBasicRedPointInfo _0024WkD()
	{
		return m_basicDCBase._0024ntd();
	}

	public void _0024xkD(List<int> p1, out int p2)
	{
		p2 = 0;
		if (p1 == null)
		{
			p2 = -33;
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in p1)
		{
			hashSet.Add(item);
			if (ConfigDataLoader.Instance.GetConfigDataRedPointItemInfo(item) == null)
			{
				p2 = -33;
				return;
			}
		}
		if (hashSet.Count != p1.Count)
		{
			p2 = -33;
		}
		else
		{
			m_basicDCBase._0024Ntd(hashSet);
		}
	}

	public void _0024XkD(DateTime p1, int p2)
	{
		int value = ConfigDataLoader.Instance.GetConfigDataConfigableConst(557).Value;
		p2 = Math.Min(p2, value);
		m_basicDCBase._0024xtd(p1, p2);
		_0024OrB("TryTriggerLostRewardRetrieval lostDayCount={0} currTime={1}", p2, p1);
	}

	public void _0024ykD(bool p1)
	{
		m_basicDCBase._0024Xtd(p1);
	}

	public bool _0024YkD(int p1, out int p2)
	{
		p2 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataCustomizedHeadInfo(p1) == null)
		{
			p2 = 2023;
			return false;
		}
		return true;
	}

	public void _0024zkD(int p1, int p2)
	{
		if (m_basicDCBase._0024ysd(p1))
		{
			_0024OrB("UnlockHeadIcon id:{0} already unlocked", p1);
		}
		else
		{
			m_basicDCBase._0024Ysd(p1);
			_0024OrB("UnlockHeadIcon id:{0} be unlocked", p1);
		}
	}

	public void _0024ZkD()
	{
	}

	public bool _0024aKD(CharacterShowSwitchType p1)
	{
		return m_basicDCBase._0024mtd(p1);
	}

	public IDictionary<Rarity, int> _0024AKD()
	{
		return m_basicDCBase._0024Utd();
	}

	public IList<KeyValuePair<int, DateTime>> _0024bKD()
	{
		return m_basicDCBase._0024vtd();
	}

	public bool _0024BKD(bool p1, out int p2)
	{
		if (!_0024fNB())
		{
			p2 = 10563;
			return false;
		}
		PlayerLostRewardRetrievalInfo playerLostRewardRetrievalInfo = m_basicDCBase._0024Wtd();
		if (p1 && playerLostRewardRetrievalInfo.PaidRetrieval)
		{
			p2 = 10564;
			return false;
		}
		if (!p1 && playerLostRewardRetrievalInfo.CommonRetrieval)
		{
			p2 = 10564;
			return false;
		}
		ConfigDataLostRewardRetrievalInfo configDataLostRewardRetrievalInfo = ConfigDataLoader.Instance.GetConfigDataLostRewardRetrievalInfo(playerLostRewardRetrievalInfo.LostDayCount);
		if (configDataLostRewardRetrievalInfo == null)
		{
			p2 = int.MinValue;
			return false;
		}
		if (p1 && _0024ckD(CurrencyType.CurrencyType_Crystal) < configDataLostRewardRetrievalInfo.PayCount)
		{
			p2 = 2008;
			return false;
		}
		p2 = 0;
		return true;
	}

	public PlayerLostRewardRetrievalInfo _0024cKD()
	{
		return m_basicDCBase._0024Wtd();
	}

	public void _0024CKD(int p1, DateTime p2, int p3)
	{
		m_basicDCBase._0024Ttd(p1, p2, p3);
	}

	public void _0024dKD(int p1)
	{
		m_timeOffset = p1;
	}

	private bool _0024ynB(int p1)
	{
		return m_basicDCBase._0024Vsd().Contains(p1);
	}

	private bool _0024YnB(int p1, bool p2 = false)
	{
		ConfigDataCustomizedHeadInfo configDataCustomizedHeadInfo = ConfigDataLoader.Instance.GetConfigDataCustomizedHeadInfo(p1);
		if (configDataCustomizedHeadInfo == null)
		{
			return m_compCharacterBase._0024snD(p1) != null;
		}
		if (!p2 && configDataCustomizedHeadInfo.HeadType == HeadIconType.HeadIconType_Customized)
		{
			return m_basicDCBase._0024ysd(p1);
		}
		return false;
	}

	private bool _0024znB(int p1)
	{
		return m_basicDCBase._0024iSd().Contains(p1);
	}

	public IEnumerable<int> _0024DKD()
	{
		return from p1 in m_compCharacterBase._0024UnD()
			select p1.CharId;
	}

	public IEnumerable<int> _0024eKD()
	{
		return m_basicDCBase._0024Vsd();
	}

	public IEnumerable<int> _0024EKD()
	{
		foreach (IStaticActor item in m_compCharacterBase._0024SnD())
		{
			yield return item._0024IJC();
		}
		foreach (int item2 in m_basicDCBase._0024Xsd())
		{
			yield return item2;
		}
	}

	public IEnumerable<int> _0024fKD()
	{
		return m_basicDCBase._0024iSd();
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine>
		{
			GameEventIdDefine.CharSkinChange,
			GameEventIdDefine.CharacterStarUp,
			GameEventIdDefine.PeakArenaFlagSet,
			GameEventIdDefine.PeakArenaFlagClear
		};
	}

	public void OnEvent(GameEvent p1)
	{
		switch (p1.m_eventId)
		{
		case GameEventIdDefine.CharSkinChange:
			if (p1 is GameEventDefault gameEventDefault2)
			{
				_0024eNB(gameEventDefault2.m_p1, gameEventDefault2.m_p2);
			}
			break;
		case GameEventIdDefine.CharacterStarUp:
			if (p1 is GameEventDefault gameEventDefault)
			{
				_0024ENB(gameEventDefault.m_p1);
			}
			break;
		case GameEventIdDefine.PeakArenaFlagSet:
		{
			PeakArenaFlag p3 = (PeakArenaFlag)(p1 as GameEventDefault).m_p1;
			m_basicDCBase._0024gSd(p3);
			break;
		}
		case GameEventIdDefine.PeakArenaFlagClear:
		{
			PeakArenaFlag p2 = (PeakArenaFlag)(p1 as GameEventDefault).m_p1;
			m_basicDCBase._0024GSd(p2);
			break;
		}
		}
	}

	protected virtual void _0024FKD(int p1, int p2)
	{
		ConfigDataPlayerLevelInfo configDataPlayerLevelInfo = ConfigDataLoader.Instance.GetConfigDataPlayerLevelInfo(p1);
		if (configDataPlayerLevelInfo != null)
		{
			_0024DkD(configDataPlayerLevelInfo.Energy, GameFunctionType.GameFunctionType_PlayerLevelUp, p3: true);
		}
		_0024tnB();
		GameEventDefault p3 = new GameEventDefault(GameEventIdDefine.PlayerLevelUp, p1, p2);
		m_compEventPipeBase._0024StD(p3);
		if (_0024Xib != null)
		{
			_0024Xib(p1);
		}
	}

	protected void _0024ZnB(int p1, int p2)
	{
		if (_0024yib != null)
		{
			_0024yib(p1, p2);
		}
	}

	protected void _0024aNB(string p1)
	{
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.ChangeName, 1);
		objectGameEvent._0024iHb(0, p1);
		m_compEventPipeBase._0024StD(objectGameEvent);
	}

	protected void _0024ANB()
	{
		if (_0024AIb != null)
		{
			_0024AIb();
		}
	}

	public virtual bool _0024gKD(string p1, bool p2, out int p3)
	{
		p3 = 0;
		if (!m_basicDCBase._0024qsd(_0024PUd()))
		{
			p3 = 2022;
			return false;
		}
		if (!PlayerNameCheck._0024ODb(_0024pUd(), p1, out p3))
		{
			return false;
		}
		if (_0024vjD() == p1)
		{
			p3 = 2004;
			return false;
		}
		if (p2)
		{
			if (m_basicDCBase._0024rsd() && _0024wjD() > 5)
			{
				p3 = 3312;
				return false;
			}
		}
		else if (!_0024BNB())
		{
			p3 = 2002;
			return false;
		}
		return true;
	}

	public bool _0024GKD()
	{
		return m_basicDCBase._0024rsd();
	}

	public bool _0024hKD()
	{
		return _0024PUd() >= m_basicDCBase._0024btd();
	}

	public void _0024HKD()
	{
		DateTime p = UnnaturalTimeCalculator._0024dNb(_0024PUd());
		m_basicDCBase._0024Btd(p);
		m_basicDCBase._0024Itd();
		if (_0024CIb != null)
		{
			_0024CIb();
		}
	}

	public int _0024iKD()
	{
		return m_basicDCBase._0024dtd();
	}

	public long _0024IKD(CurrencyType p1)
	{
		return m_basicDCBase._0024itd(p1);
	}

	public long _0024jKD(CurrencyType p1)
	{
		return m_basicDCBase._0024Jtd(p1);
	}

	private void _0024bNB()
	{
		double num = MoneyCaculate.FenToYuan(_0024IJD());
		int maxVIPLevel = ConfigDataVIPLevel.MaxVIPLevel;
		for (int i = _0024iKD() + 1; i <= maxVIPLevel; i++)
		{
			ConfigDataVIPLevel configDataVIPLevel = ConfigDataLoader.Instance.GetConfigDataVIPLevel(i);
			if (configDataVIPLevel != null && !(num < (double)configDataVIPLevel.RechargeAmount))
			{
				m_basicDCBase._0024Dtd(i);
				continue;
			}
			break;
		}
	}

	private bool _0024BNB()
	{
		int value = ConfigDataLoader.Instance.GetConfigDataConfigableConst(46).Value;
		return _0024RkD(CurrencyType.CurrencyType_Crystal, value);
	}

	protected void _0024cNB()
	{
		int value = ConfigDataLoader.Instance.GetConfigDataConfigableConst(46).Value;
		_0024gJD(CurrencyType.CurrencyType_Crystal, value * -1, GameFunctionType.GameFunctionType_ChangeName);
		_0024CNB(CurrencyType.CurrencyType_Crystal);
	}

	protected void _0024CNB(CurrencyType p1)
	{
		if (_0024Yib != null)
		{
			_0024Yib(p1, _0024ckD(p1));
		}
	}

	protected void _0024dNB(int p1)
	{
		if (_0024Zib != null)
		{
			_0024Zib(p1, _0024AJD());
		}
	}

	protected void _0024DNB(int p1)
	{
		if (_0024aIb != null)
		{
			_0024aIb(p1, _0024bJD());
		}
	}

	private void _0024eNB(int p1, int p2)
	{
		bool flag = false;
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(p2);
		if (m_basicDCBase._0024Zsd() == p1 && configDataCharacterShowInfo != null)
		{
			m_basicDCBase._0024ESd(configDataCharacterShowInfo.SkinId);
			flag = true;
		}
		if (m_basicDCBase._0024bSd() == p1 && configDataCharacterShowInfo != null)
		{
			m_basicDCBase._0024BSd(configDataCharacterShowInfo.SkinId);
			flag = true;
		}
		if (flag)
		{
			ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.HeadIconUpdate, 2);
			objectGameEvent._0024iHb(0, _0024yjD());
			objectGameEvent._0024iHb(1, m_basicDCBase._0024CSd());
			m_compEventPipeBase._0024StD(objectGameEvent);
			_0024OrB("HeadPortraitId={0},CharSkinId={1},CharRarity={2},HeadFrameId={3}", m_basicDCBase._0024Zsd(), m_basicDCBase._0024dSd(), m_basicDCBase._0024eSd(), m_basicDCBase._0024fSd());
		}
	}

	private void _0024ENB(int p1)
	{
		if (m_basicDCBase._0024Zsd() == p1)
		{
			IStaticActor staticActor = m_compCharacterBase._0024snD(p1);
			if (staticActor != null)
			{
				m_basicDCBase._0024DSd((int)staticActor._0024aGC());
				ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.HeadIconUpdate, 2);
				objectGameEvent._0024iHb(0, _0024yjD());
				objectGameEvent._0024iHb(1, m_basicDCBase._0024CSd());
				m_compEventPipeBase._0024StD(objectGameEvent);
				_0024OrB("HeadPortraitId={0},CharSkinId={1},CharRarity={2},HeadFrameId={3}", m_basicDCBase._0024Zsd(), m_basicDCBase._0024dSd(), m_basicDCBase._0024eSd(), m_basicDCBase._0024fSd());
			}
		}
	}

	protected bool _0024fNB()
	{
		if (_0024FNB())
		{
			return !_0024gNB();
		}
		return false;
	}

	protected bool _0024FNB()
	{
		PlayerLostRewardRetrievalInfo playerLostRewardRetrievalInfo = m_basicDCBase._0024Wtd();
		if (playerLostRewardRetrievalInfo == null || playerLostRewardRetrievalInfo.TriggerTime == DateTime.MinValue)
		{
			return false;
		}
		return true;
	}

	protected bool _0024gNB()
	{
		PlayerLostRewardRetrievalInfo playerLostRewardRetrievalInfo = m_basicDCBase._0024Wtd();
		DateTime dateTime = _0024PUd();
		int value = ConfigDataLoader.Instance.GetConfigDataConfigableConst(558).Value;
		if (playerLostRewardRetrievalInfo.TriggerTime.AddHours(value) < dateTime)
		{
			return true;
		}
		return false;
	}

	public void _0024JKD(string p1)
	{
		m_platformIdOfGM = p1;
	}

	public int _0024kKD()
	{
		return m_basicDCBase._0024Ytd();
	}

	public void _0024KKD(int p1)
	{
		m_basicDCBase._0024ztd(p1);
	}
}
