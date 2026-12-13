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
	private long _0024ZHb;

	[CompilerGenerated]
	private Action<int> _0024aib;

	[CompilerGenerated]
	private Action<int, int> _0024Aib;

	[CompilerGenerated]
	private Action<CurrencyType, long> _0024bib;

	[CompilerGenerated]
	private Action<CurrencyType, long> _0024Bib;

	[CompilerGenerated]
	private Action<int, int> _0024cib;

	[CompilerGenerated]
	private Action<int, int> _0024Cib;

	[CompilerGenerated]
	private Action _0024dib;

	[CompilerGenerated]
	private Action<int> _0024Dib;

	[CompilerGenerated]
	private Action<int> _0024eib;

	[CompilerGenerated]
	private Action<int> _0024Eib;

	[CompilerGenerated]
	private Action _0024fib;

	private Random _0024Fib;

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

	private static TimeSpan _0024gib = new TimeSpan(0, 5, 0, 0);

	protected IOperateLog m_operateLog;

	public event Action<int> EventOnPlayerLevelUp
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024aib;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024aib, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024aib;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024aib, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, int> EventOnPlayerLevelChange
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024Aib;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Aib, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024Aib;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Aib, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<CurrencyType, long> EventOnCurrencyChange
	{
		[CompilerGenerated]
		add
		{
			Action<CurrencyType, long> action = _0024bib;
			Action<CurrencyType, long> action2;
			do
			{
				action2 = action;
				Action<CurrencyType, long> value2 = (Action<CurrencyType, long>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024bib, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<CurrencyType, long> action = _0024bib;
			Action<CurrencyType, long> action2;
			do
			{
				action2 = action;
				Action<CurrencyType, long> value2 = (Action<CurrencyType, long>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024bib, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<CurrencyType, long> EventOnCurrencyGotOverDailyMax
	{
		[CompilerGenerated]
		add
		{
			Action<CurrencyType, long> action = _0024Bib;
			Action<CurrencyType, long> action2;
			do
			{
				action2 = action;
				Action<CurrencyType, long> value2 = (Action<CurrencyType, long>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Bib, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<CurrencyType, long> action = _0024Bib;
			Action<CurrencyType, long> action2;
			do
			{
				action2 = action;
				Action<CurrencyType, long> value2 = (Action<CurrencyType, long>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Bib, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, int> EventOnEnergyChange
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024cib;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024cib, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024cib;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024cib, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, int> EventOnBoxEnergyChange
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024Cib;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Cib, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024Cib;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Cib, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnDailyRefresh
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024dib;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024dib, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024dib;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024dib, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int> EventOnSetHeadPortrait
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024Dib;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Dib, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024Dib;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Dib, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int> EventOnSetHeadBattleShow
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024eib;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024eib, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024eib;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024eib, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int> EventOnSetHeadFrame
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024Eib;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Eib, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024Eib;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Eib, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnWeekRefresh
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024fib;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024fib, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024fib;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024fib, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected GamePlayerCompBasicCtxBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
		EnergyRetrivelTimeInterval = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_EnergyRegainTimeInterval);
		BoxEnergyRetrivelTimeInterval = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_EnergyBoxRegainTimeInterval);
	}

	public sealed override string GetName()
	{
		return "BasicCtx";
	}

	public override void _0024ZVd()
	{
		base._0024ZVd();
		if (m_compResourceBase != null)
		{
			m_compResourceBase.MonthCardValidEvent -= (int num2, bool flag) =>
			{
				if (!flag)
				{
					int num = m_compResourceBase._0024MKe(MonthCardEffectType.MonthCardEffectType_OldWorldCoin1DailyGet, num2);
					if (num != 0)
					{
						_0024eID(CurrencyType.CurrencyType_OldWorldCoin1, num, GameFunctionType.GameFunctionType_MonthCard);
					}
					int num3 = m_compResourceBase._0024MKe(MonthCardEffectType.MonthCardEffectType_OldWorldCoin2DailyGet, num2);
					if (num3 != 0)
					{
						_0024eID(CurrencyType.CurrencyType_OldWorldCoin2, num3, GameFunctionType.GameFunctionType_MonthCard, null, true);
					}
				}
			};
		}
		if (_0024dib == null)
		{
			return;
		}
		EventOnDailyRefresh -= () =>
		{
			if (m_compFuncOpenBase._0024BUD(GameFunctionType.GameFunctionType_MonthCard))
			{
				int num = m_compResourceBase._0024bZD(MonthCardEffectType.MonthCardEffectType_OldWorldCoin1DailyGet);
				if (num != 0)
				{
					_0024eID(CurrencyType.CurrencyType_OldWorldCoin1, num, GameFunctionType.GameFunctionType_MonthCard);
				}
				int num2 = m_compResourceBase._0024bZD(MonthCardEffectType.MonthCardEffectType_OldWorldCoin2DailyGet);
				if (num2 != 0)
				{
					_0024eID(CurrencyType.CurrencyType_OldWorldCoin2, num2, GameFunctionType.GameFunctionType_MonthCard, null, true);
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
		_0024Fib = new Random((int)DateTime.Now.Ticks);
		m_basicDCBase = _0024fQB()._0024UPd();
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compEventPipeBase._0024PsD(this);
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compDataStatisticsBase = _0024fQB()._0024ypD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compFuncLockBase = _0024fQB()._0024ypD<IGamePlayerCompFuncLockBase>("FuncLock");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compResourceBase = _0024fQB()._0024ypD<IGamePlayerCompResourceBase>("Resource");
		m_compResourceBase.MonthCardValidEvent += (int num2, bool flag) =>
		{
			if (!flag)
			{
				int num = m_compResourceBase._0024MKe(MonthCardEffectType.MonthCardEffectType_OldWorldCoin1DailyGet, num2);
				if (num != 0)
				{
					_0024eID(CurrencyType.CurrencyType_OldWorldCoin1, num, GameFunctionType.GameFunctionType_MonthCard);
				}
				int num3 = m_compResourceBase._0024MKe(MonthCardEffectType.MonthCardEffectType_OldWorldCoin2DailyGet, num2);
				if (num3 != 0)
				{
					_0024eID(CurrencyType.CurrencyType_OldWorldCoin2, num3, GameFunctionType.GameFunctionType_MonthCard, null, true);
				}
			}
		};
		EventOnDailyRefresh += () =>
		{
			if (m_compFuncOpenBase._0024BUD(GameFunctionType.GameFunctionType_MonthCard))
			{
				int num = m_compResourceBase._0024bZD(MonthCardEffectType.MonthCardEffectType_OldWorldCoin1DailyGet);
				if (num != 0)
				{
					_0024eID(CurrencyType.CurrencyType_OldWorldCoin1, num, GameFunctionType.GameFunctionType_MonthCard);
				}
				int num2 = m_compResourceBase._0024bZD(MonthCardEffectType.MonthCardEffectType_OldWorldCoin2DailyGet);
				if (num2 != 0)
				{
					_0024eID(CurrencyType.CurrencyType_OldWorldCoin2, num2, GameFunctionType.GameFunctionType_MonthCard, null, true);
				}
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
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		_0024gMB();
		return true;
	}

	public override bool _0024Kvd()
	{
		if (!base._0024Kvd())
		{
			return false;
		}
		_0024jMB();
		return true;
	}

	private void _0024gMB()
	{
		AppointInfo appointInfo = _0024fQB()._0024iQd()._0024Ise();
		if (appointInfo.State != AppointState.NotRunning)
		{
			m_operateLog.OutputAppointOperateLog(_0024YiD(), _0024TID(), appointInfo);
		}
	}

	private bool _0024GMB()
	{
		if (m_basicDCBase._0024asd())
		{
			return false;
		}
		m_basicDCBase._0024Asd();
		DateTime dateTime = _0024NTd();
		DateTime dateTime2 = _0024IMB();
		if (dateTime2 == DateTime.MinValue || dateTime <= dateTime2)
		{
			DateTime dateTime3 = m_basicDCBase._0024XRd();
			int num = _0024aID() - _0024YiD();
			if (num > 0)
			{
				int num2 = _0024hMB(dateTime3, dateTime);
				if (num2 == num)
				{
					_0024ejD(dateTime, _1: true);
				}
				else
				{
					int num3 = EnergyRetrivelTimeInterval * num2;
					_0024ejD(dateTime3.AddSeconds(num3), _1: false);
				}
			}
			else
			{
				_0024ejD(dateTime, _1: true);
			}
			m_lastFrameEnergyLessThanMax = _0024YiD() < _0024aID() || _0024ziD() < _0024AID();
			_0024gQB("After Init, Energy:{0} BoxEnergy:{1} lastFlushTime:{2} IsBoxEnergyFlush:{3} now <= EnergyStartTime", _0024YiD(), _0024ziD(), m_basicDCBase._0024XRd(), m_basicDCBase._0024yRd());
			return true;
		}
		DateTime dateTime4 = m_basicDCBase._0024XRd();
		_0024gQB("Before Init, Energy:{0} BoxEnergy:{1} lastFlushTime:{2} IsBoxEnergyFlush:{3}", _0024YiD(), _0024ziD(), dateTime4, m_basicDCBase._0024yRd());
		DateTime dateTime5 = dateTime4;
		if (_0024YiD() < _0024aID())
		{
			int num4 = (_0024aID() - _0024YiD()) * EnergyRetrivelTimeInterval;
			dateTime5 = dateTime5.AddSeconds(num4);
		}
		else if (dateTime4 == DateTime.MinValue)
		{
			dateTime4 = m_basicDCBase._0024Prd();
		}
		if (dateTime5 <= dateTime2)
		{
			_0024HMB();
			_0024iMB(dateTime2, dateTime);
		}
		else if (dateTime < dateTime5)
		{
			int num5 = _0024hMB(dateTime4, dateTime);
			int num6 = EnergyRetrivelTimeInterval * num5;
			_0024ejD(dateTime4.AddSeconds(num6), _1: false);
		}
		else
		{
			_0024HMB();
			_0024iMB(dateTime5, dateTime);
		}
		m_lastFrameEnergyLessThanMax = _0024YiD() < _0024aID() || _0024ziD() < _0024AID();
		_0024gQB("After Init, Energy:{0} BoxEnergy:{1} lastFlushTime:{2} IsBoxEnergyFlush:{3}", _0024YiD(), _0024ziD(), m_basicDCBase._0024XRd(), m_basicDCBase._0024yRd());
		return true;
	}

	private int _0024hMB(DateTime _1, DateTime _1)
	{
		int num = (int)((_1 - _1).TotalSeconds / (double)EnergyRetrivelTimeInterval);
		if (num <= 0)
		{
			return 0;
		}
		int num2 = _0024aID() - _0024YiD();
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
			_0024BjD(num, GameFunctionType.GameFunctionType_SystemRecoveyEnergy, _1: false, "1");
		}
		return num;
	}

	private void _0024HMB()
	{
		int num = _0024aID() - _0024YiD();
		if (num > 0)
		{
			_0024BjD(num, GameFunctionType.GameFunctionType_SystemRecoveyEnergy, _1: false, "1");
		}
	}

	private int _0024iMB(DateTime _1, DateTime _1)
	{
		int num = (int)((_1 - _1).TotalSeconds / (double)BoxEnergyRetrivelTimeInterval);
		if (num <= 0)
		{
			_0024ejD(_1, _1: true);
			return 0;
		}
		int num2 = _0024AID() - _0024ziD();
		if (num > num2)
		{
			num = num2;
		}
		if (num > 0)
		{
			_0024cjD(num, GameFunctionType.GameFunctionType_SystemRecoveyEnergy, _1: false, "2");
		}
		int num3 = BoxEnergyRetrivelTimeInterval * num;
		_0024ejD(_1.AddSeconds(num3), _1: true);
		return num;
	}

	public void _0024siD()
	{
		if (_0024GMB())
		{
			return;
		}
		if (_0024YiD() >= _0024aID() && _0024ziD() >= _0024AID())
		{
			m_lastFrameEnergyLessThanMax = false;
			return;
		}
		DateTime dateTime = _0024NTd();
		DateTime dateTime2 = m_basicDCBase._0024XRd();
		if ((dateTime - dateTime2).TotalSeconds >= (double)EnergyRetrivelTimeInterval)
		{
			int num = _0024hMB(dateTime2, dateTime);
			int num2 = EnergyRetrivelTimeInterval * num;
			DateTime dateTime3 = dateTime2.AddSeconds(num2);
			if (_0024YiD() < _0024aID())
			{
				_0024ejD(dateTime3, _1: false);
				m_lastFrameEnergyLessThanMax = true;
			}
			else
			{
				_0024iMB(dateTime3, dateTime);
				m_lastFrameEnergyLessThanMax = _0024ziD() < _0024AID();
			}
		}
	}

	private DateTime _0024IMB()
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

	private void _0024jMB()
	{
		List<KeyValuePair<int, int>> list = null;
		Dictionary<int, ConfigDataHeadFramePeakArenaFixInfo> allConfigDataHeadFramePeakArenaFixInfo = ConfigDataLoader.Instance.GetAllConfigDataHeadFramePeakArenaFixInfo();
		if (allConfigDataHeadFramePeakArenaFixInfo == null)
		{
			return;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		foreach (KeyValuePair<int, ConfigDataHeadFramePeakArenaFixInfo> item in allConfigDataHeadFramePeakArenaFixInfo)
		{
			if (!m_basicDCBase._0024urd(item.Value.ID))
			{
				continue;
			}
			int num = gamePlayerCompPeakArenaBase._0024Eae(item.Value.PeakArenaSeasonId)?.PlayOffRank ?? 0;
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
		int  = 0;
		foreach (KeyValuePair<int, int> item2 in list)
		{
			if (item2.Key != 0)
			{
				m_basicDCBase._0024vrd(item2.Key);
			}
			if (item2.Value != 0)
			{
				_0024kID(item2.Value, out );
			}
		}
		int num2 = m_basicDCBase._0024dRd();
		foreach (KeyValuePair<int, int> item3 in list)
		{
			if (item3.Key == num2)
			{
				if (item3.Value != 0)
				{
					m_basicDCBase._0024DRd(item3.Value);
				}
				else
				{
					m_basicDCBase._0024DRd(m_basicDCBase._0024Trd().FirstOrDefault());
				}
				break;
			}
		}
	}

	protected void _0024JMB(int _1, bool _1)
	{
		if (!_1)
		{
			int num = m_compResourceBase._0024MKe(MonthCardEffectType.MonthCardEffectType_OldWorldCoin1DailyGet, _1);
			if (num != 0)
			{
				_0024eID(CurrencyType.CurrencyType_OldWorldCoin1, num, GameFunctionType.GameFunctionType_MonthCard);
			}
			int num2 = m_compResourceBase._0024MKe(MonthCardEffectType.MonthCardEffectType_OldWorldCoin2DailyGet, _1);
			if (num2 != 0)
			{
				_0024eID(CurrencyType.CurrencyType_OldWorldCoin2, num2, GameFunctionType.GameFunctionType_MonthCard, null, true);
			}
		}
	}

	protected virtual void _0024SiD()
	{
		if (m_compFuncOpenBase._0024BUD(GameFunctionType.GameFunctionType_MonthCard))
		{
			int num = m_compResourceBase._0024bZD(MonthCardEffectType.MonthCardEffectType_OldWorldCoin1DailyGet);
			if (num != 0)
			{
				_0024eID(CurrencyType.CurrencyType_OldWorldCoin1, num, GameFunctionType.GameFunctionType_MonthCard);
			}
			int num2 = m_compResourceBase._0024bZD(MonthCardEffectType.MonthCardEffectType_OldWorldCoin2DailyGet);
			if (num2 != 0)
			{
				_0024eID(CurrencyType.CurrencyType_OldWorldCoin2, num2, GameFunctionType.GameFunctionType_MonthCard, null, true);
			}
		}
	}

	public virtual string _0024nTd()
	{
		throw new NotImplementedException();
	}

	public string _0024tiD()
	{
		return m_basicDCBase._0024mrd();
	}

	public int _0024TiD()
	{
		return m_basicDCBase._0024Mrd();
	}

	public int _0024uiD()
	{
		return m_basicDCBase._0024Rrd();
	}

	public int _0024UiD()
	{
		return ConfigDataPlayerLevelInfo.GetPlayerLevelMax();
	}

	public int _0024viD()
	{
		return m_basicDCBase._0024srd();
	}

	public int _0024ViD()
	{
		return ConfigDataLoader.Instance.GetConfigDataPlayerLevelInfo(_0024uiD())?.Exp ?? 0;
	}

	public override void _0024DUd(uint _1)
	{
		base._0024DUd(_1);
		_0024KMB();
		_0024lMB();
		_0024OMB();
	}

	public long _0024wiD()
	{
		return m_basicDCBase._0024xrd();
	}

	public int _0024WiD()
	{
		return m_basicDCBase._0024Xrd();
	}

	public int _0024xiD()
	{
		return m_basicDCBase._0024dRd();
	}

	public long _0024XiD()
	{
		return m_basicDCBase._0024ARd();
	}

	public int _0024yiD()
	{
		return m_basicDCBase._0024zrd();
	}

	public int _0024YiD()
	{
		return m_basicDCBase._0024NRd();
	}

	public int _0024ziD()
	{
		return m_basicDCBase._0024pRd();
	}

	public bool _0024ZiD(int _1)
	{
		if (_1 == 0)
		{
			return true;
		}
		return _0024YiD() >= _1;
	}

	public int _0024aID()
	{
		ConfigDataPlayerLevelInfo configDataPlayerLevelInfo = ConfigDataLoader.Instance.GetConfigDataPlayerLevelInfo(_0024uiD());
		int num = m_compResourceBase._0024bZD(MonthCardEffectType.MonthCardEffectType_EnergyMaxTimes);
		return configDataPlayerLevelInfo.EnergyLimited + num;
	}

	public int _0024AID()
	{
		ConfigDataPlayerLevelInfo configDataPlayerLevelInfo = ConfigDataLoader.Instance.GetConfigDataPlayerLevelInfo(_0024uiD());
		int num = _0024fQB()._0024XpD(RectificationFunctionType.AddEnergyBoxLimit);
		return configDataPlayerLevelInfo.EnergyBoxLimited + num;
	}

	public DateTime _0024bID()
	{
		return m_basicDCBase._0024XRd();
	}

	public bool _0024BID()
	{
		return m_basicDCBase._0024yRd();
	}

	public DateTime _0024cID()
	{
		return m_basicDCBase._0024Prd();
	}

	public DateTime _0024CID()
	{
		return m_basicDCBase._0024Qrd();
	}

	public DayOfWeek _0024dID()
	{
		return _0024NTd().Add(-_0024gib).DayOfWeek;
	}

	public DateTime _0024DID(DateTime _1)
	{
		return _1.Add(-_0024gib).Date.Add(_0024gib);
	}

	public long _0024eID(CurrencyType _1, long _1, GameFunctionType _1, string _1 = null, bool _1 = false, string _1 = null)
	{
		if (!ConfigDataCurrencyInfo.Type2Data.ContainsKey(_1))
		{
			_0024HQB("AddCurrency failed CurrencyType:" + _1);
			return 0L;
		}
		_0024gQB("AddCurrency, type={0} count={1} causeId={2} location={3} custom={4} canExceedLimit={5}", _1, _1, _1, _1, _1, _1);
		ConfigDataCurrencyInfo configDataCurrencyInfo = ConfigDataCurrencyInfo.Type2Data.get_Item(_1);
		bool flag = configDataCurrencyInfo.GotMaxDaily >= 0 && _1 > 0 && !_1;
		if (flag)
		{
			long num = _0024kMB(_1) - m_basicDCBase._0024gsd(_1);
			if (_1 > num && _0024Bib != null)
			{
				_0024Bib(_1, _1 - num);
			}
			_1 = Math.Min(num, _1);
			if (_1 <= 0)
			{
				return 0L;
			}
		}
		bool flag2 = configDataCurrencyInfo.GotMaxWeekly > 0 && _1 > 0 && !_1;
		if (flag2)
		{
			_1 = Math.Min(_0024FID(_1), _1);
			if (_1 <= 0)
			{
				return 0L;
			}
		}
		if (_1 > 0 && configDataCurrencyInfo.AccumulateGotMax >= 0)
		{
			long num2 = m_compDataStatisticsBase._0024MPD(StatisticalDataType.CurrencyGot, (int)_1);
			_1 = Math.Min(configDataCurrencyInfo.AccumulateGotMax - num2, _1);
			if (_1 <= 0)
			{
				return 0L;
			}
		}
		m_basicDCBase._0024RRd(_1, _1, _1, flag, flag2);
		m_operateLog.OutputMoneyOperateLog(_1, _1, m_basicDCBase._0024tRd(_1), _1, _1, _1);
		if (_1 < 0)
		{
			IOperateLog operateLog = m_operateLog;
			CurrencyType currencyType = _1;
			string text = Math.Abs(_1).ToString();
			int num3 = (int)_1;
			operateLog.OutputWebActivityConsumeCurrency(currencyType, text, num3.ToString(), _1);
		}
		else if (_1 > 0)
		{
			m_operateLog.OutputWebActivityGetCurrency(_1, _1.ToString());
		}
		_0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe")._0024QsD(new GameEventDefault(GameEventIdDefine.CurrencyChange, (int)_1, (int)_1));
		_0024uMB(_1);
		return _1;
	}

	private int _0024kMB(CurrencyType _1)
	{
		ConfigDataCurrencyInfo configDataCurrencyInfo = ConfigDataCurrencyInfo.Type2Data.get_Item(_1);
		if (configDataCurrencyInfo.GotMaxDaily <= 0)
		{
			return configDataCurrencyInfo.GotMaxDaily;
		}
		return configDataCurrencyInfo.GotMaxDaily + _0024fQB()._0024XpD(RectificationFunctionType.AddCurrencyDailyLimit, (int)_1);
	}

	public int _0024EID(CurrencyType _1)
	{
		ConfigDataCurrencyInfo configDataCurrencyInfo = ConfigDataCurrencyInfo.Type2Data.get_Item(_1);
		_ = configDataCurrencyInfo.GotMaxWeekly;
		_ = 0;
		return configDataCurrencyInfo.GotMaxWeekly;
	}

	public long _0024fID(CurrencyType _1)
	{
		if (!ConfigDataCurrencyInfo.Type2Data.ContainsKey(_1))
		{
			return 0L;
		}
		long num = _0024kMB(_1);
		if (num == -1)
		{
			return long.MaxValue;
		}
		long num2 = m_basicDCBase._0024gsd(_1);
		if (num2 <= num)
		{
			return num - num2;
		}
		return 0L;
	}

	public long _0024FID(CurrencyType _1)
	{
		if (!ConfigDataCurrencyInfo.Type2Data.ContainsKey(_1))
		{
			return 0L;
		}
		long num = _0024EID(_1);
		if (num <= 0)
		{
			return long.MaxValue;
		}
		long num2 = m_basicDCBase._0024Hsd(_1);
		if (num2 < num)
		{
			return num - num2;
		}
		return 0L;
	}

	public void _0024gID(int _1)
	{
		m_basicDCBase._0024fsd(_1);
		_0024SMB();
		_0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe")._0024QsD(new GameEventDefault(GameEventIdDefine.PlayerRecharge, _1, _0024gJD()));
	}

	public long _0024GID()
	{
		return m_basicDCBase._0024Fsd();
	}

	public bool _0024hID(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024qMB(_1))
		{
			_1 = 2024;
			return false;
		}
		if (!_0024PMB(_1))
		{
			_1 = -13;
			return false;
		}
		m_basicDCBase._0024yrd(_1);
		m_basicDCBase._0024DRd(_1);
		ConfigDataCustomizedHeadInfo configDataCustomizedHeadInfo = ConfigDataLoader.Instance.GetConfigDataCustomizedHeadInfo(_1);
		if (configDataCustomizedHeadInfo == null)
		{
			IStaticActor staticActor = m_compCharacterBase._0024qmD(_1);
			if (staticActor != null)
			{
				ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(staticActor._0024NIC());
				if (configDataCharacterShowInfo != null)
				{
					m_basicDCBase._0024CRd(configDataCharacterShowInfo.SkinId);
				}
				m_basicDCBase._0024BRd((int)staticActor._0024EFC());
			}
		}
		else
		{
			m_basicDCBase._0024CRd(0);
			m_basicDCBase._0024BRd((int)configDataCustomizedHeadInfo.Rarity);
		}
		_0024gQB("HeadPortraitId={0},CharSkinId={1},CharRarity={2},HeadFrameId={3}", m_basicDCBase._0024Xrd(), m_basicDCBase._0024bRd(), m_basicDCBase._0024cRd(), m_basicDCBase._0024dRd());
		if (_0024Dib != null)
		{
			_0024Dib(_1);
		}
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.HeadIconUpdate, 2);
		objectGameEvent._0024chb(0, _0024wiD());
		objectGameEvent._0024chb(1, m_basicDCBase._0024ARd());
		m_compEventPipeBase._0024QsD(objectGameEvent);
		return true;
	}

	public bool _0024HID(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024qMB(_1))
		{
			_1 = 2024;
			return false;
		}
		m_basicDCBase._0024yrd(_1);
		if (_0024Dib != null)
		{
			_0024Dib(_1);
		}
		ConfigDataCustomizedHeadInfo configDataCustomizedHeadInfo = ConfigDataLoader.Instance.GetConfigDataCustomizedHeadInfo(_1);
		if (configDataCustomizedHeadInfo == null)
		{
			IStaticActor staticActor = m_compCharacterBase._0024qmD(_1);
			if (staticActor != null)
			{
				ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(staticActor._0024NIC());
				if (configDataCharacterShowInfo != null)
				{
					m_basicDCBase._0024CRd(configDataCharacterShowInfo.SkinId);
				}
				m_basicDCBase._0024BRd((int)staticActor._0024EFC());
			}
		}
		else
		{
			m_basicDCBase._0024CRd(0);
			m_basicDCBase._0024BRd((int)configDataCustomizedHeadInfo.Rarity);
		}
		_0024gQB("HeadPortraitId={0},CharSkinId={1},CharRarity={2},HeadFrameId={3}", m_basicDCBase._0024Xrd(), m_basicDCBase._0024bRd(), m_basicDCBase._0024cRd(), m_basicDCBase._0024dRd());
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.HeadIconUpdate, 2);
		objectGameEvent._0024chb(0, _0024wiD());
		objectGameEvent._0024chb(1, m_basicDCBase._0024ARd());
		m_compEventPipeBase._0024QsD(objectGameEvent);
		return true;
	}

	public bool _0024iID(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024qMB(_1, _1: true))
		{
			_1 = 2024;
			return false;
		}
		m_basicDCBase._0024Yrd(_1);
		IStaticActor staticActor = m_compCharacterBase._0024qmD(_1);
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(staticActor._0024NIC());
		if (configDataCharacterShowInfo != null)
		{
			m_basicDCBase._0024Zrd(configDataCharacterShowInfo.SkinId);
		}
		else
		{
			_0024HQB("SetHeadBattleShow headIconId:{0} skinid:{1} not have CharacterShowInfo", _1, staticActor._0024NIC());
		}
		if (_0024eib != null)
		{
			_0024eib(_1);
		}
		_0024gQB("HeadPortraitId={0},CharSkinId={1},CharRarity={2},HeadFrameId={3},BattleShowId={4}", m_basicDCBase._0024Xrd(), m_basicDCBase._0024bRd(), m_basicDCBase._0024cRd(), m_basicDCBase._0024dRd(), m_basicDCBase._0024ARd());
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.HeadIconUpdate, 2);
		objectGameEvent._0024chb(0, _0024wiD());
		objectGameEvent._0024chb(1, m_basicDCBase._0024ARd());
		m_compEventPipeBase._0024QsD(objectGameEvent);
		return true;
	}

	public bool _0024IID(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024PMB(_1))
		{
			_1 = -13;
			return false;
		}
		m_basicDCBase._0024DRd(_1);
		if (_0024Eib != null)
		{
			_0024Eib(_1);
		}
		_0024gQB("HeadPortraitId={0},CharSkinId={1},CharRarity={2},HeadFrameId={3}", m_basicDCBase._0024Xrd(), m_basicDCBase._0024bRd(), m_basicDCBase._0024cRd(), m_basicDCBase._0024dRd());
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.HeadIconUpdate, 2);
		objectGameEvent._0024chb(0, _0024wiD());
		objectGameEvent._0024chb(1, m_basicDCBase._0024ARd());
		m_compEventPipeBase._0024QsD(objectGameEvent);
		return true;
	}

	public bool _0024jID(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024QMB(_1))
		{
			_1 = -28;
			return false;
		}
		m_basicDCBase._0024GRd(_1);
		return true;
	}

	public int _0024JID()
	{
		return m_basicDCBase._0024hRd();
	}

	public bool _0024kID(int _1, out int _1)
	{
		if (!_0024KID(_1, out _1))
		{
			return false;
		}
		_1 = 0;
		m_basicDCBase._0024Urd(_1);
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.AddHeadFrame, _1));
		return true;
	}

	public bool _0024KID(int _1, out int _1)
	{
		if (_0024PMB(_1))
		{
			_1 = -18;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024lID(int _1, out int _1)
	{
		if (_0024QMB(_1))
		{
			_1 = -29;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024LID(int _1, out int _1)
	{
		if (!_0024lID(_1, out _1))
		{
			return false;
		}
		m_basicDCBase._0024HRd(_1);
		_1 = 0;
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.AddPet, _1));
		return false;
	}

	public DateTime _0024mID()
	{
		return m_basicDCBase._0024jsd();
	}

	public void _0024MID(CurrencyType _1)
	{
		m_basicDCBase._0024SRd(_1);
	}

	public long _0024nID(CurrencyType _1, long _1)
	{
		if (_1 <= 0)
		{
			return _1;
		}
		return Math.Min(_0024fID(_1), _1);
	}

	public long _0024NID(CurrencyType _1, long _1)
	{
		if (_1 <= 0)
		{
			return _1;
		}
		return Math.Min(_0024FID(_1), _1);
	}

	public void _0024oID(CurrencyType _1)
	{
		if (_1 == CurrencyType.CurrencyType_SBSectReputation)
		{
			m_basicDCBase._0024uRd(_1, 0L);
			m_basicDCBase._0024SRd(_1);
			m_basicDCBase._0024hsd(_1);
		}
	}

	public virtual void _0024OID(DateTime _1)
	{
		m_basicDCBase._0024dsd(_1);
	}

	public DateTime _0024pID()
	{
		return m_basicDCBase._0024Dsd();
	}

	public virtual void _0024PID(DateTime _1)
	{
		m_basicDCBase._0024esd(_1);
	}

	public DateTime _0024qID()
	{
		return m_basicDCBase._0024Esd();
	}

	public IEnumerable<int> _0024QID()
	{
		return m_basicDCBase._0024IRd();
	}

	public bool _0024rID(List<int> _1, out int _1)
	{
		_1 = 0;
		m_basicDCBase._0024jRd(_1);
		return true;
	}

	public bool _0024RID(GameFunctionType _1)
	{
		return m_basicDCBase._0024JRd(_1);
	}

	public IEnumerable<int> _0024sID()
	{
		return m_basicDCBase._0024kRd();
	}

	public void _0024SID(List<int> _1)
	{
		m_basicDCBase._0024LRd(_1);
	}

	public void _0024tID()
	{
		m_basicDCBase._0024mRd();
	}

	public DateTime _0024TID()
	{
		return m_basicDCBase._0024xRd();
	}

	public int _0024uID()
	{
		return m_basicDCBase._0024qRd();
	}

	public bool _0024UID(out int _1)
	{
		CurrencyType configDataConfigableConstInt = (CurrencyType)ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CurrencyBuyEnergyCurrencyType);
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CurrencyBuyEnergyMaxTimes);
		if (m_basicDCBase._0024qRd() >= configDataConfigableConstInt2)
		{
			_1 = 2010;
			return false;
		}
		if (!_0024PjD(configDataConfigableConstInt, _0024VID()))
		{
			_1 = 2008;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024vID(out int _1)
	{
		if (!_0024UID(out _1))
		{
			return false;
		}
		CurrencyType configDataConfigableConstInt = (CurrencyType)ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CurrencyBuyEnergyCurrencyType);
		_0024eID(configDataConfigableConstInt, -_0024VID(), GameFunctionType.GameFunctionType_BuyEnergy, m_basicDCBase._0024qRd().ToString());
		m_basicDCBase._0024QRd(1);
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CurrencyBuyEnergyCount);
		_0024BjD(configDataConfigableConstInt2, GameFunctionType.GameFunctionType_BuyEnergy, true);
		m_operateLog.OutputWebActivityBuyEnergy();
		return true;
	}

	public int _0024VID()
	{
		int num = m_basicDCBase._0024qRd() + 1;
		ConfigDataEnergyPriceInfo configDataEnergyPriceInfo = ConfigDataLoader.Instance.GetConfigDataEnergyPriceInfo(num);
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
			_0024HQB("Cant find buy energy price!");
			return 0;
		}
		return configDataEnergyPriceInfo.Price;
	}

	public bool _0024wID(int _1)
	{
		return m_basicDCBase._0024iRd(_1);
	}

	public Random _0024WID()
	{
		return _0024Fib;
	}

	public bool _0024xID()
	{
		return _0024NTd().CompareTo(m_basicDCBase._0024vRd()) >= 0;
	}

	public DateTime _0024XID()
	{
		return _0024zID(_0024NTd());
	}

	public DateTime _0024yID()
	{
		return m_basicDCBase._0024XRd().AddSeconds(EnergyRetrivelTimeInterval);
	}

	public DateTime _0024YID()
	{
		if (_0024YiD() >= _0024aID())
		{
			return DateTime.MinValue;
		}
		int num = (_0024aID() - _0024YiD() - 1) * EnergyRetrivelTimeInterval;
		return _0024yID().AddSeconds(num);
	}

	public DateTime _0024zID(DateTime _1)
	{
		if (_1.Hour >= 5)
		{
			return _1.Date.AddDays(1.0).AddHours(5.0);
		}
		return _1.Date.AddHours(5.0);
	}

	public void _0024ZID(DateTime _1)
	{
		m_basicDCBase._0024VRd(_1);
	}

	public long _0024ajD(CurrencyType _1)
	{
		return m_basicDCBase._0024tRd(_1);
	}

	public Dictionary<CurrencyType, long> _0024AjD()
	{
		return m_basicDCBase._0024TRd();
	}

	public virtual DateTime _0024NTd()
	{
		if (m_timeOffset != 0)
		{
			return DateTime.Now.AddSeconds(m_timeOffset);
		}
		return DateTime.Now;
	}

	public void _0024bjD(int _1, GameFunctionType _1, string _1 = null)
	{
		if (_0024uiD() >= _0024UiD())
		{
			return;
		}
		int num = _0024uiD();
		int num2 = _0024viD();
		int num3 = _1 + _0024viD();
		while (num3 > 0)
		{
			ConfigDataPlayerLevelInfo configDataPlayerLevelInfo = ConfigDataLoader.Instance.GetConfigDataPlayerLevelInfo(_0024uiD());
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
				m_basicDCBase._0024Srd(_0024uiD() + 1);
				_0024DJD(_0024uiD(), _0024uiD() - 1);
				if (_0024uiD() == _0024UiD())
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
		m_basicDCBase._0024trd(num3);
		if (num != _0024uiD() || num2 != _0024viD())
		{
			_0024rMB(_0024uiD(), _0024viD());
		}
		m_operateLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_TeamExp, _1, _0024viD(), _1, _1);
	}

	public void _0024BjD(int _1, GameFunctionType _1, bool _1 = false, string _1 = null)
	{
		int addEnergy = _1;
		int num = _0024aID();
		if (addEnergy > 0 && !_1)
		{
			int num2 = m_basicDCBase._0024NRd();
			if (num2 >= num)
			{
				return;
			}
			if (num2 + _1 >= num)
			{
				addEnergy = num - num2;
			}
		}
		else if (addEnergy < 0 && !_1 && addEnergy + m_basicDCBase._0024NRd() < 0)
		{
			addEnergy = -m_basicDCBase._0024NRd();
		}
		_0024gQB("player add energy userId:{0} causeId:{1} addEnergy:{2} curEnergy:{3} time:{4}", _0024ojD(), _1, addEnergy, m_basicDCBase._0024NRd(), _0024NTd().ToString("mm:ss"));
		m_basicDCBase._0024MRd(addEnergy);
		Action action = () =>
		{
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.EnergyChange, addEnergy, (int)_1));
			_0024UMB(addEnergy);
			if (addEnergy < 0)
			{
				IOperateLog operateLog = m_operateLog;
				string text = Math.Abs(addEnergy).ToString();
				int num3 = (int)_1;
				operateLog.OutputWebActivityConsumeMockCurrency(MockCurrencyType.MockCurrencyType_Energy, text, num3.ToString(), _1);
			}
		};
		if (_1 != GameFunctionType.GameFunctionType_GM)
		{
			action();
		}
		m_operateLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_Energy, addEnergy, m_basicDCBase._0024NRd(), _1, _1);
	}

	public void _0024cjD(int _1, GameFunctionType _1, bool _1 = false, string _1 = null)
	{
		int addEnergy = _1;
		int num = _0024AID();
		if (addEnergy > 0 && !_1)
		{
			int num2 = m_basicDCBase._0024pRd();
			if (num2 >= num)
			{
				return;
			}
			if (num2 + _1 >= num)
			{
				addEnergy = num - num2;
			}
		}
		else if (addEnergy < 0 && !_1 && addEnergy + m_basicDCBase._0024pRd() < 0)
		{
			addEnergy = -m_basicDCBase._0024pRd();
		}
		_0024gQB("player add boxenergy userId:{0} causeId:{1} addBoxEnergy:{2} curBoxEnergy:{3} time:{4}", _0024ojD(), _1, addEnergy, m_basicDCBase._0024pRd(), _0024NTd().ToString("mm:ss"));
		m_basicDCBase._0024ORd(addEnergy);
		Action action = () =>
		{
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.BoxEnergyChange, addEnergy, (int)_1));
			_0024vMB(addEnergy);
			if (addEnergy < 0)
			{
				IOperateLog operateLog = m_operateLog;
				string text = Math.Abs(addEnergy).ToString();
				int num3 = (int)_1;
				operateLog.OutputWebActivityConsumeMockCurrency(MockCurrencyType.MockCurrencyType_Energy, text, num3.ToString(), _1);
			}
		};
		if (_1 != GameFunctionType.GameFunctionType_GM)
		{
			action();
		}
		m_operateLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_Energy, addEnergy, m_basicDCBase._0024pRd(), _1, _1);
	}

	public virtual void _0024CjD(List<KeyValuePair<CharacterShowSwitchType, bool>> _1)
	{
		foreach (KeyValuePair<CharacterShowSwitchType, bool> item in _1)
		{
			m_basicDCBase._0024wsd(item.Key, item.Value);
		}
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.SetCharacterShowSwitch));
	}

	public void _0024djD()
	{
		if (m_basicDCBase._0024NRd() != 0)
		{
			m_basicDCBase._0024nRd();
		}
	}

	public void _0024DjD()
	{
		if (m_basicDCBase._0024pRd() != 0)
		{
			m_basicDCBase._0024PRd(0);
		}
	}

	public void _0024ejD(DateTime _1, bool _1)
	{
		m_basicDCBase._0024YRd(_1, _1);
	}

	public void _0024EjD(bool _1)
	{
		m_basicDCBase._0024isd(_1);
	}

	public bool _0024fjD()
	{
		return m_basicDCBase._0024Isd();
	}

	public int _0024FjD()
	{
		return m_arenaBattleInviteSceneId;
	}

	public BattleType _0024gjD()
	{
		return m_arenaBattleInviteBattleType;
	}

	public int _0024GjD()
	{
		return m_arenaBattleInviteBattleMode;
	}

	public void _0024hjD(BattleType _1, int _1, int _1)
	{
		m_arenaBattleInviteSceneId = _1;
		m_arenaBattleInviteBattleType = _1;
		m_arenaBattleInviteBattleMode = _1;
	}

	public virtual void _0024HjD(DateTime _1)
	{
		m_basicDCBase._0024Jsd(_1);
	}

	public void _0024ijD()
	{
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.Share));
	}

	protected void _0024KMB()
	{
		NoviceSpeedBuffInfo noviceSpeedBuffInfo = _0024NMB();
		if (noviceSpeedBuffInfo != null && _0024oMB(noviceSpeedBuffInfo))
		{
			int srcActivityId = noviceSpeedBuffInfo.SrcActivityId;
			_0024MMB();
			_0024nMB(srcActivityId);
		}
	}

	protected void _0024lMB()
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_NoviceSpeed, out var _))
		{
			return;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024xYD(OperationalActivityType.OperationalActivityType_NoviceSpeed);
		if (iLBOperationalActivityBase == null || m_basicDCBase._0024osd(iLBOperationalActivityBase._0024pIe()))
		{
			return;
		}
		DateTime dateTime = _0024NTd();
		if (!iLBOperationalActivityBase._0024tIe(dateTime))
		{
			return;
		}
		DateTime dateTime2 = UnnaturalTimeCalculator._0024vMb(dateTime);
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024QIe();
		int num = _0024uiD();
		int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
		int p2 = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P2;
		NoviceSpeedBuffInfo noviceSpeedBuffInfo = _0024NMB();
		DateTime dateTime3 = dateTime2.AddDays(p2);
		if (noviceSpeedBuffInfo == null)
		{
			if (num < p)
			{
				_0024LMB(iLBOperationalActivityBase._0024pIe(), dateTime2, dateTime3);
			}
		}
		else if (noviceSpeedBuffInfo.SrcActivityId != iLBOperationalActivityBase._0024pIe())
		{
			_0024mMB(iLBOperationalActivityBase._0024pIe(), dateTime2, dateTime3);
		}
	}

	public void _0024LMB(int _1, DateTime _1, DateTime _1)
	{
		NoviceSpeedBuffInfo noviceSpeedBuffInfo = new NoviceSpeedBuffInfo
		{
			SrcActivityId = _1,
			StartTime = _1,
			EndTime = _1
		};
		m_basicDCBase._0024Msd(noviceSpeedBuffInfo);
		_0024gQB("AddNoviceSpeedBuff, activityId={0} startTime={1} endTime={2}", _1, _1, _1);
	}

	public void _0024mMB(int _1, DateTime _1, DateTime _1)
	{
		NoviceSpeedBuffInfo noviceSpeedBuffInfo = _0024NMB();
		if (noviceSpeedBuffInfo == null)
		{
			_0024HQB("ReplaceNoviceSpeedBuff failed, not existed old");
			return;
		}
		_0024gQB("ReplaceNoviceSpeedBuff novicespeed activity, activityId={0} playerAcitivityId={1} startTime={2} endTime={3}", _1, noviceSpeedBuffInfo.SrcActivityId, _1, _1);
		DateTime dateTime = UnnaturalTimeCalculator._0024vMb(_0024NTd());
		int num = (int)(noviceSpeedBuffInfo.EndTime - dateTime).TotalDays;
		if (num > 0)
		{
			_0024gQB("old endtime={0}, remainDays={1}", noviceSpeedBuffInfo.EndTime, num);
			_1 = _1.AddDays(num);
		}
		_0024MMB();
		_0024nMB(noviceSpeedBuffInfo.SrcActivityId);
		_0024LMB(_1, _1, _1);
	}

	public void _0024MMB()
	{
		NoviceSpeedBuffInfo noviceSpeedBuffInfo = _0024NMB();
		if (noviceSpeedBuffInfo != null)
		{
			_0024gQB("IsNoviceSpeedOverdue, need reset, activityId={0}", noviceSpeedBuffInfo.SrcActivityId);
			m_basicDCBase._0024nsd();
		}
	}

	protected void _0024nMB(int _1)
	{
		m_basicDCBase._0024Nsd(_1);
		_0024gQB("IAddNoviceSpeedBuffHistoryRecord, activityId={0}", _1);
	}

	public NoviceSpeedBuffInfo _0024IjD()
	{
		NoviceSpeedBuffInfo noviceSpeedBuffInfo = _0024NMB();
		if (noviceSpeedBuffInfo != null && !_0024oMB(noviceSpeedBuffInfo))
		{
			if (m_compFuncLockBase._0024pWd(LockedGameFunction.LockedGameFunction_NoviceSpeed, noviceSpeedBuffInfo.SrcActivityId))
			{
				return null;
			}
			return noviceSpeedBuffInfo;
		}
		return null;
	}

	protected NoviceSpeedBuffInfo _0024NMB()
	{
		return m_basicDCBase._0024msd();
	}

	public bool _0024jjD()
	{
		return _0024IjD() != null;
	}

	protected bool _0024oMB(NoviceSpeedBuffInfo _1)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(_1.SrcActivityId);
		if (configDataOperationalActivityInfo == null || configDataOperationalActivityInfo.ActivityType != OperationalActivityType.OperationalActivityType_NoviceSpeed || configDataOperationalActivityInfo.OperationalActivityParms.Count == 0)
		{
			_0024HQB("NoviceSpeed Config Invalid, ActivityId={0}", _1.SrcActivityId);
			return true;
		}
		int num = _0024uiD();
		int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
		if (num >= p)
		{
			return true;
		}
		return false;
	}

	protected void _0024OMB()
	{
		if (_0024xMB() && _0024XMB())
		{
			_0024VjD(DateTime.MinValue, 0);
			_0024gQB("CheckLostRewardRetrieval remove info");
		}
	}

	public bool _0024JjD(PeakArenaFlag _1, out int _1)
	{
		m_basicDCBase._0024eRd(_1);
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.PeakArenaFlagSet, (int)_1));
		_1 = 0;
		return true;
	}

	public bool _0024kjD(PeakArenaFlag _1, out int _1)
	{
		if (!m_basicDCBase._0024fRd(_1))
		{
			_1 = 8964;
			return false;
		}
		m_basicDCBase._0024ERd(_1);
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.PeakArenaFlagClear, (int)_1));
		_1 = 0;
		return true;
	}

	public bool _0024KjD(PeakArenaFlag _1)
	{
		return m_basicDCBase._0024fRd(_1);
	}

	public IEnumerable<int> _0024ljD()
	{
		return m_basicDCBase._0024FRd();
	}

	public void _0024LjD(DateTime _1)
	{
		m_basicDCBase._0024qrd(_1);
	}

	public void _0024mjD(DateTime _1)
	{
		m_basicDCBase._0024rrd(_1);
	}

	public void _0024MjD(IEnumerable<GameFunctionType> _1)
	{
		m_basicDCBase._0024KRd(_1);
	}

	public void _0024njD(IEnumerable<GameFunctionType> _1)
	{
		m_basicDCBase._0024lRd(_1);
	}

	public void _0024NjD(int _1)
	{
		int num = m_basicDCBase._0024Rrd();
		while (true)
		{
			if (_1 < 1)
			{
				_1 = 1;
				break;
			}
			if (ConfigDataLoader.Instance.GetConfigDataPlayerLevelInfo(_1) != null)
			{
				break;
			}
			_1--;
		}
		if (_1 != num)
		{
			m_basicDCBase._0024Srd(_1);
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.PlayerLevelUp, _1, num);
			m_compEventPipeBase._0024QsD(gameEventDefault);
		}
	}

	public string _0024ojD()
	{
		return m_basicDCBase._0024URd();
	}

	private long _0024pMB()
	{
		if (_0024ZHb == 0L)
		{
			_0024ZHb = long.Parse(_0024ojD());
		}
		return _0024ZHb;
	}

	public void _0024OjD()
	{
		DateTime dateTime = _0024NTd();
		_0024sMB();
		_0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe")._0024QsD(new GameEventDefault(GameEventIdDefine.PlayerLoginDay));
		DateTime dateTime2 = _0024zID(dateTime);
		_0024ZID(dateTime2);
		m_basicDCBase._0024rRd();
		m_basicDCBase._0024sRd();
	}

	public DateTime _0024pjD()
	{
		return m_basicDCBase._0024wRd();
	}

	public bool _0024PjD(CurrencyType _1, long _1)
	{
		if (_1 == 0L)
		{
			return true;
		}
		return _0024ajD(_1) >= _1;
	}

	public IList<int> _0024qjD()
	{
		return m_basicDCBase._0024psd();
	}

	public IDictionary<int, DateTime> _0024QjD()
	{
		return m_basicDCBase._0024Qsd();
	}

	public void _0024rjD(int _1)
	{
		m_basicDCBase._0024Osd(_1);
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.AddTitleId, _1));
	}

	public void _0024RjD(int _1, DateTime _1)
	{
		m_basicDCBase._0024rsd(_1, _1);
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.AddBadge, _1));
	}

	public void _0024sjD(Rarity _1, int _1)
	{
		m_basicDCBase._0024ssd(_1, _1);
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.TrophyAdd));
	}

	public int _0024SjD()
	{
		return m_basicDCBase._0024Tsd();
	}

	public void _0024tjD(int _1)
	{
		m_basicDCBase._0024usd(_1);
	}

	public void _0024TjD(int _1)
	{
		m_basicDCBase._0024Psd(_1);
	}

	public HashSet<int> _0024ujD()
	{
		return m_basicDCBase._0024qsd();
	}

	public PlayerBasicRedPointInfo _0024UjD()
	{
		return m_basicDCBase._0024lsd();
	}

	public void _0024vjD(List<int> _1, out int _1)
	{
		_1 = 0;
		if (_1 == null)
		{
			_1 = -33;
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in _1)
		{
			hashSet.Add(item);
			if (ConfigDataLoader.Instance.GetConfigDataRedPointItemInfo(item) == null)
			{
				_1 = -33;
				return;
			}
		}
		if (hashSet.Count != _1.Count)
		{
			_1 = -33;
		}
		else
		{
			m_basicDCBase._0024Lsd(hashSet);
		}
	}

	public void _0024VjD(DateTime _1, int _1)
	{
		int value = ConfigDataLoader.Instance.GetConfigDataConfigableConst(557).Value;
		_1 = Math.Min(_1, value);
		m_basicDCBase._0024vsd(_1, _1);
		_0024gQB("TryTriggerLostRewardRetrieval lostDayCount={0} currTime={1}", _1, _1);
	}

	public void _0024wjD(bool _1)
	{
		m_basicDCBase._0024Vsd(_1);
	}

	public bool _0024WjD(int _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataCustomizedHeadInfo(_1) == null)
		{
			_1 = 2023;
			return false;
		}
		return true;
	}

	public void _0024xjD(int _1, int _1)
	{
		if (m_basicDCBase._0024wrd(_1))
		{
			_0024gQB("UnlockHeadIcon id:{0} already unlocked", _1);
		}
		else
		{
			m_basicDCBase._0024Wrd(_1);
			_0024gQB("UnlockHeadIcon id:{0} be unlocked", _1);
		}
	}

	public void _0024XjD()
	{
	}

	public bool _0024yjD(CharacterShowSwitchType _1)
	{
		return m_basicDCBase._0024ksd(_1);
	}

	public IDictionary<Rarity, int> _0024YjD()
	{
		return m_basicDCBase._0024Ssd();
	}

	public IList<KeyValuePair<int, DateTime>> _0024zjD()
	{
		return m_basicDCBase._0024tsd();
	}

	public bool _0024ZjD(bool _1, out int _1)
	{
		if (!_0024WMB())
		{
			_1 = 10563;
			return false;
		}
		PlayerLostRewardRetrievalInfo playerLostRewardRetrievalInfo = m_basicDCBase._0024Usd();
		if (_1 && playerLostRewardRetrievalInfo.PaidRetrieval)
		{
			_1 = 10564;
			return false;
		}
		if (!_1 && playerLostRewardRetrievalInfo.CommonRetrieval)
		{
			_1 = 10564;
			return false;
		}
		ConfigDataLostRewardRetrievalInfo configDataLostRewardRetrievalInfo = ConfigDataLoader.Instance.GetConfigDataLostRewardRetrievalInfo(playerLostRewardRetrievalInfo.LostDayCount);
		if (configDataLostRewardRetrievalInfo == null)
		{
			_1 = int.MinValue;
			return false;
		}
		if (_1 && _0024ajD(CurrencyType.CurrencyType_Crystal) < configDataLostRewardRetrievalInfo.PayCount)
		{
			_1 = 2008;
			return false;
		}
		_1 = 0;
		return true;
	}

	public PlayerLostRewardRetrievalInfo _0024aJD()
	{
		return m_basicDCBase._0024Usd();
	}

	public void _0024AJD(int _1, DateTime _1, int _1)
	{
		m_basicDCBase._0024Rsd(_1, _1, _1);
	}

	public void _0024bJD(int _1)
	{
		m_timeOffset = _1;
	}

	private bool _0024PMB(int _1)
	{
		return m_basicDCBase._0024Trd().Contains(_1);
	}

	private bool _0024qMB(int _1, bool _1 = false)
	{
		ConfigDataCustomizedHeadInfo configDataCustomizedHeadInfo = ConfigDataLoader.Instance.GetConfigDataCustomizedHeadInfo(_1);
		if (configDataCustomizedHeadInfo == null)
		{
			return m_compCharacterBase._0024qmD(_1) != null;
		}
		if (!_1 && configDataCustomizedHeadInfo.HeadType == HeadIconType.HeadIconType_Customized)
		{
			return m_basicDCBase._0024wrd(_1);
		}
		return false;
	}

	private bool _0024QMB(int _1)
	{
		return m_basicDCBase._0024gRd().Contains(_1);
	}

	public IEnumerable<int> _0024BJD()
	{
		return from characterInfo in m_compCharacterBase._0024SmD()
			select characterInfo.CharId;
	}

	public IEnumerable<int> _0024cJD()
	{
		return m_basicDCBase._0024Trd();
	}

	public IEnumerable<int> _0024CJD()
	{
		foreach (IStaticActor item in m_compCharacterBase._0024QmD())
		{
			yield return item._0024MIC();
		}
		foreach (int item2 in m_basicDCBase._0024Vrd())
		{
			yield return item2;
		}
	}

	public IEnumerable<int> _0024dJD()
	{
		return m_basicDCBase._0024gRd();
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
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

	public void OnEvent(GameEvent _1)
	{
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.CharSkinChange:
			if (_1 is GameEventDefault gameEventDefault2)
			{
				_0024VMB(gameEventDefault2.m_p1, gameEventDefault2.m_p2);
			}
			break;
		case GameEventIdDefine.CharacterStarUp:
			if (_1 is GameEventDefault gameEventDefault)
			{
				_0024wMB(gameEventDefault.m_p1);
			}
			break;
		case GameEventIdDefine.PeakArenaFlagSet:
		{
			PeakArenaFlag p2 = (PeakArenaFlag)(_1 as GameEventDefault).m_p1;
			m_basicDCBase._0024eRd(p2);
			break;
		}
		case GameEventIdDefine.PeakArenaFlagClear:
		{
			PeakArenaFlag p = (PeakArenaFlag)(_1 as GameEventDefault).m_p1;
			m_basicDCBase._0024ERd(p);
			break;
		}
		}
	}

	protected virtual void _0024DJD(int _1, int _1)
	{
		ConfigDataPlayerLevelInfo configDataPlayerLevelInfo = ConfigDataLoader.Instance.GetConfigDataPlayerLevelInfo(_1);
		if (configDataPlayerLevelInfo != null)
		{
			_0024BjD(configDataPlayerLevelInfo.Energy, GameFunctionType.GameFunctionType_PlayerLevelUp, true);
		}
		_0024KMB();
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.PlayerLevelUp, _1, _1);
		m_compEventPipeBase._0024QsD(gameEventDefault);
		if (_0024aib != null)
		{
			_0024aib(_1);
		}
	}

	protected void _0024rMB(int _1, int _1)
	{
		if (_0024Aib != null)
		{
			_0024Aib(_1, _1);
		}
	}

	protected void _0024RMB(string _1)
	{
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.ChangeName, 1);
		objectGameEvent._0024chb(0, _1);
		m_compEventPipeBase._0024QsD(objectGameEvent);
	}

	protected void _0024sMB()
	{
		if (_0024dib != null)
		{
			_0024dib();
		}
	}

	public virtual bool _0024eJD(string _1, bool _1, out int _1)
	{
		_1 = 0;
		if (!m_basicDCBase._0024ord(_0024NTd()))
		{
			_1 = 2022;
			return false;
		}
		if (!PlayerNameCheck._0024jdb(_0024nTd(), _1, out _1))
		{
			return false;
		}
		if (_0024tiD() == _1)
		{
			_1 = 2004;
			return false;
		}
		if (_1)
		{
			if (m_basicDCBase._0024prd() && _0024uiD() > 5)
			{
				_1 = 3312;
				return false;
			}
		}
		else if (!_0024tMB())
		{
			_1 = 2002;
			return false;
		}
		return true;
	}

	public bool _0024EJD()
	{
		return m_basicDCBase._0024prd();
	}

	public bool _0024fJD()
	{
		return _0024NTd() >= m_basicDCBase._0024zRd();
	}

	public void _0024FJD()
	{
		DateTime dateTime = UnnaturalTimeCalculator._0024xMb(_0024NTd());
		m_basicDCBase._0024ZRd(dateTime);
		m_basicDCBase._0024Gsd();
		if (_0024fib != null)
		{
			_0024fib();
		}
	}

	public int _0024gJD()
	{
		return m_basicDCBase._0024bsd();
	}

	public long _0024GJD(CurrencyType _1)
	{
		return m_basicDCBase._0024gsd(_1);
	}

	public long _0024hJD(CurrencyType _1)
	{
		return m_basicDCBase._0024Hsd(_1);
	}

	private void _0024SMB()
	{
		double num = MoneyCaculate.FenToYuan(_0024GID());
		int maxVIPLevel = ConfigDataVIPLevel.MaxVIPLevel;
		for (int i = _0024gJD() + 1; i <= maxVIPLevel; i++)
		{
			ConfigDataVIPLevel configDataVIPLevel = ConfigDataLoader.Instance.GetConfigDataVIPLevel(i);
			if (configDataVIPLevel != null && !(num < (double)configDataVIPLevel.RechargeAmount))
			{
				m_basicDCBase._0024Bsd(i);
				continue;
			}
			break;
		}
	}

	private bool _0024tMB()
	{
		int value = ConfigDataLoader.Instance.GetConfigDataConfigableConst(46).Value;
		return _0024PjD(CurrencyType.CurrencyType_Crystal, value);
	}

	protected void _0024TMB()
	{
		int value = ConfigDataLoader.Instance.GetConfigDataConfigableConst(46).Value;
		_0024eID(CurrencyType.CurrencyType_Crystal, value * -1, GameFunctionType.GameFunctionType_ChangeName);
		_0024uMB(CurrencyType.CurrencyType_Crystal);
	}

	protected void _0024uMB(CurrencyType _1)
	{
		if (_0024bib != null)
		{
			_0024bib(_1, _0024ajD(_1));
		}
	}

	protected void _0024UMB(int _1)
	{
		if (_0024cib != null)
		{
			_0024cib(_1, _0024YiD());
		}
	}

	protected void _0024vMB(int _1)
	{
		if (_0024Cib != null)
		{
			_0024Cib(_1, _0024ziD());
		}
	}

	private void _0024VMB(int _1, int _1)
	{
		bool flag = false;
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(_1);
		if (m_basicDCBase._0024Xrd() == _1 && configDataCharacterShowInfo != null)
		{
			m_basicDCBase._0024CRd(configDataCharacterShowInfo.SkinId);
			flag = true;
		}
		if (m_basicDCBase._0024zrd() == _1 && configDataCharacterShowInfo != null)
		{
			m_basicDCBase._0024Zrd(configDataCharacterShowInfo.SkinId);
			flag = true;
		}
		if (flag)
		{
			ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.HeadIconUpdate, 2);
			objectGameEvent._0024chb(0, _0024wiD());
			objectGameEvent._0024chb(1, m_basicDCBase._0024ARd());
			m_compEventPipeBase._0024QsD(objectGameEvent);
			_0024gQB("HeadPortraitId={0},CharSkinId={1},CharRarity={2},HeadFrameId={3}", m_basicDCBase._0024Xrd(), m_basicDCBase._0024bRd(), m_basicDCBase._0024cRd(), m_basicDCBase._0024dRd());
		}
	}

	private void _0024wMB(int _1)
	{
		if (m_basicDCBase._0024Xrd() == _1)
		{
			IStaticActor staticActor = m_compCharacterBase._0024qmD(_1);
			if (staticActor != null)
			{
				m_basicDCBase._0024BRd((int)staticActor._0024EFC());
				ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.HeadIconUpdate, 2);
				objectGameEvent._0024chb(0, _0024wiD());
				objectGameEvent._0024chb(1, m_basicDCBase._0024ARd());
				m_compEventPipeBase._0024QsD(objectGameEvent);
				_0024gQB("HeadPortraitId={0},CharSkinId={1},CharRarity={2},HeadFrameId={3}", m_basicDCBase._0024Xrd(), m_basicDCBase._0024bRd(), m_basicDCBase._0024cRd(), m_basicDCBase._0024dRd());
			}
		}
	}

	protected bool _0024WMB()
	{
		if (_0024xMB())
		{
			return !_0024XMB();
		}
		return false;
	}

	protected bool _0024xMB()
	{
		PlayerLostRewardRetrievalInfo playerLostRewardRetrievalInfo = m_basicDCBase._0024Usd();
		if (playerLostRewardRetrievalInfo == null || playerLostRewardRetrievalInfo.TriggerTime == DateTime.MinValue)
		{
			return false;
		}
		return true;
	}

	protected bool _0024XMB()
	{
		PlayerLostRewardRetrievalInfo playerLostRewardRetrievalInfo = m_basicDCBase._0024Usd();
		DateTime dateTime = _0024NTd();
		int value = ConfigDataLoader.Instance.GetConfigDataConfigableConst(558).Value;
		if (playerLostRewardRetrievalInfo.TriggerTime.AddHours(value) < dateTime)
		{
			return true;
		}
		return false;
	}

	public void _0024HJD(string _1)
	{
		m_platformIdOfGM = _1;
	}

	public int _0024iJD()
	{
		return m_basicDCBase._0024Wsd();
	}

	public void _0024IJD(int _1)
	{
		m_basicDCBase._0024xsd(_1);
	}
}
