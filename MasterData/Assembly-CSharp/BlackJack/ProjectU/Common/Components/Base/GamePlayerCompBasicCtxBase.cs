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
	private long _0024agb;

	[CompilerGenerated]
	private Action<int> _0024Agb;

	[CompilerGenerated]
	private Action<int, int> _0024bgb;

	[CompilerGenerated]
	private Action<CurrencyType, long> _0024Bgb;

	[CompilerGenerated]
	private Action<CurrencyType, long> _0024cgb;

	[CompilerGenerated]
	private Action<int, int> _0024Cgb;

	[CompilerGenerated]
	private Action<int, int> _0024dgb;

	[CompilerGenerated]
	private Action _0024Dgb;

	[CompilerGenerated]
	private Action<int> _0024egb;

	[CompilerGenerated]
	private Action<int> _0024Egb;

	[CompilerGenerated]
	private Action<int> _0024fgb;

	[CompilerGenerated]
	private Action _0024Fgb;

	private Random _0024ggb;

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

	private static TimeSpan _0024Ggb = new TimeSpan(0, 5, 0, 0);

	protected IOperateLog m_operateLog;

	public event Action<int> EventOnPlayerLevelUp
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024Agb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Agb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024Agb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Agb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, int> EventOnPlayerLevelChange
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024bgb;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024bgb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024bgb;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024bgb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<CurrencyType, long> EventOnCurrencyChange
	{
		[CompilerGenerated]
		add
		{
			Action<CurrencyType, long> action = _0024Bgb;
			Action<CurrencyType, long> action2;
			do
			{
				action2 = action;
				Action<CurrencyType, long> value2 = (Action<CurrencyType, long>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Bgb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<CurrencyType, long> action = _0024Bgb;
			Action<CurrencyType, long> action2;
			do
			{
				action2 = action;
				Action<CurrencyType, long> value2 = (Action<CurrencyType, long>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Bgb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<CurrencyType, long> EventOnCurrencyGotOverDailyMax
	{
		[CompilerGenerated]
		add
		{
			Action<CurrencyType, long> action = _0024cgb;
			Action<CurrencyType, long> action2;
			do
			{
				action2 = action;
				Action<CurrencyType, long> value2 = (Action<CurrencyType, long>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024cgb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<CurrencyType, long> action = _0024cgb;
			Action<CurrencyType, long> action2;
			do
			{
				action2 = action;
				Action<CurrencyType, long> value2 = (Action<CurrencyType, long>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024cgb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, int> EventOnEnergyChange
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024Cgb;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Cgb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024Cgb;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Cgb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, int> EventOnBoxEnergyChange
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024dgb;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024dgb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024dgb;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024dgb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnDailyRefresh
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024Dgb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Dgb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024Dgb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Dgb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int> EventOnSetHeadPortrait
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024egb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024egb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024egb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024egb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int> EventOnSetHeadBattleShow
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024Egb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Egb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024Egb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Egb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int> EventOnSetHeadFrame
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024fgb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024fgb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024fgb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024fgb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnWeekRefresh
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024Fgb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Fgb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024Fgb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Fgb, value2, action2);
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

	public override void _0024Vrd()
	{
		base._0024Vrd();
		if (m_compResourceBase != null)
		{
			m_compResourceBase.MonthCardValidEvent -= (int num2, bool flag) =>
			{
				if (!flag)
				{
					int num = m_compResourceBase._0024AEe(MonthCardEffectType.MonthCardEffectType_OldWorldCoin1DailyGet, num2);
					if (num != 0)
					{
						_0024FDD(CurrencyType.CurrencyType_OldWorldCoin1, num, GameFunctionType.GameFunctionType_MonthCard);
					}
					int num3 = m_compResourceBase._0024AEe(MonthCardEffectType.MonthCardEffectType_OldWorldCoin2DailyGet, num2);
					if (num3 != 0)
					{
						_0024FDD(CurrencyType.CurrencyType_OldWorldCoin2, num3, GameFunctionType.GameFunctionType_MonthCard, null, true);
					}
				}
			};
		}
		if (_0024Dgb == null)
		{
			return;
		}
		EventOnDailyRefresh -= () =>
		{
			if (m_compFuncOpenBase._0024LpD(GameFunctionType.GameFunctionType_MonthCard))
			{
				int num = m_compResourceBase._0024JuD(MonthCardEffectType.MonthCardEffectType_OldWorldCoin1DailyGet);
				if (num != 0)
				{
					_0024FDD(CurrencyType.CurrencyType_OldWorldCoin1, num, GameFunctionType.GameFunctionType_MonthCard);
				}
				int num2 = m_compResourceBase._0024JuD(MonthCardEffectType.MonthCardEffectType_OldWorldCoin2DailyGet);
				if (num2 != 0)
				{
					_0024FDD(CurrencyType.CurrencyType_OldWorldCoin2, num2, GameFunctionType.GameFunctionType_MonthCard, null, true);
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
		_0024ggb = new Random((int)DateTime.Now.Ticks);
		m_basicDCBase = _0024kPB()._0024Rld();
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compEventPipeBase._0024ZMD(this);
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compDataStatisticsBase = _0024kPB()._0024ikD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compFuncLockBase = _0024kPB()._0024ikD<IGamePlayerCompFuncLockBase>("FuncLock");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compResourceBase = _0024kPB()._0024ikD<IGamePlayerCompResourceBase>("Resource");
		m_compResourceBase.MonthCardValidEvent += (int num2, bool flag) =>
		{
			if (!flag)
			{
				int num = m_compResourceBase._0024AEe(MonthCardEffectType.MonthCardEffectType_OldWorldCoin1DailyGet, num2);
				if (num != 0)
				{
					_0024FDD(CurrencyType.CurrencyType_OldWorldCoin1, num, GameFunctionType.GameFunctionType_MonthCard);
				}
				int num3 = m_compResourceBase._0024AEe(MonthCardEffectType.MonthCardEffectType_OldWorldCoin2DailyGet, num2);
				if (num3 != 0)
				{
					_0024FDD(CurrencyType.CurrencyType_OldWorldCoin2, num3, GameFunctionType.GameFunctionType_MonthCard, null, true);
				}
			}
		};
		EventOnDailyRefresh += () =>
		{
			if (m_compFuncOpenBase._0024LpD(GameFunctionType.GameFunctionType_MonthCard))
			{
				int num = m_compResourceBase._0024JuD(MonthCardEffectType.MonthCardEffectType_OldWorldCoin1DailyGet);
				if (num != 0)
				{
					_0024FDD(CurrencyType.CurrencyType_OldWorldCoin1, num, GameFunctionType.GameFunctionType_MonthCard);
				}
				int num2 = m_compResourceBase._0024JuD(MonthCardEffectType.MonthCardEffectType_OldWorldCoin2DailyGet);
				if (num2 != 0)
				{
					_0024FDD(CurrencyType.CurrencyType_OldWorldCoin2, num2, GameFunctionType.GameFunctionType_MonthCard, null, true);
				}
			}
		};
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		_0024hLB();
		return true;
	}

	public override bool _0024GQd()
	{
		if (!base._0024GQd())
		{
			return false;
		}
		_0024kLB();
		return true;
	}

	private void _0024hLB()
	{
		AppointInfo appointInfo = _0024kPB()._0024fmd()._0024OLe();
		if (appointInfo.State != AppointState.NotRunning)
		{
			m_operateLog.OutputAppointOperateLog(_0024aDD(), _0024vDD(), appointInfo);
		}
	}

	private bool _0024HLB()
	{
		if (m_basicDCBase._0024wnd())
		{
			return false;
		}
		m_basicDCBase._0024Wnd();
		DateTime dateTime = _0024Jpd();
		DateTime dateTime2 = _0024JLB();
		if (dateTime2 == DateTime.MinValue || dateTime <= dateTime2)
		{
			DateTime dateTime3 = m_basicDCBase._0024Tnd();
			int num = _0024BDD() - _0024aDD();
			if (num > 0)
			{
				int num2 = _0024iLB(dateTime3, dateTime);
				if (num2 == num)
				{
					_0024FeD(dateTime, _1: true);
				}
				else
				{
					int num3 = EnergyRetrivelTimeInterval * num2;
					_0024FeD(dateTime3.AddSeconds(num3), _1: false);
				}
			}
			else
			{
				_0024FeD(dateTime, _1: true);
			}
			m_lastFrameEnergyLessThanMax = _0024aDD() < _0024BDD() || _0024ADD() < _0024cDD();
			_0024lPB("After Init, Energy:{0} BoxEnergy:{1} lastFlushTime:{2} IsBoxEnergyFlush:{3} now <= EnergyStartTime", _0024aDD(), _0024ADD(), m_basicDCBase._0024Tnd(), m_basicDCBase._0024und());
			return true;
		}
		DateTime dateTime4 = m_basicDCBase._0024Tnd();
		_0024lPB("Before Init, Energy:{0} BoxEnergy:{1} lastFlushTime:{2} IsBoxEnergyFlush:{3}", _0024aDD(), _0024ADD(), dateTime4, m_basicDCBase._0024und());
		DateTime dateTime5 = dateTime4;
		if (_0024aDD() < _0024BDD())
		{
			int num4 = (_0024BDD() - _0024aDD()) * EnergyRetrivelTimeInterval;
			dateTime5 = dateTime5.AddSeconds(num4);
		}
		else if (dateTime4 == DateTime.MinValue)
		{
			dateTime4 = m_basicDCBase._0024LMd();
		}
		if (dateTime5 <= dateTime2)
		{
			_0024ILB();
			_0024jLB(dateTime2, dateTime);
		}
		else if (dateTime < dateTime5)
		{
			int num5 = _0024iLB(dateTime4, dateTime);
			int num6 = EnergyRetrivelTimeInterval * num5;
			_0024FeD(dateTime4.AddSeconds(num6), _1: false);
		}
		else
		{
			_0024ILB();
			_0024jLB(dateTime5, dateTime);
		}
		m_lastFrameEnergyLessThanMax = _0024aDD() < _0024BDD() || _0024ADD() < _0024cDD();
		_0024lPB("After Init, Energy:{0} BoxEnergy:{1} lastFlushTime:{2} IsBoxEnergyFlush:{3}", _0024aDD(), _0024ADD(), m_basicDCBase._0024Tnd(), m_basicDCBase._0024und());
		return true;
	}

	private int _0024iLB(DateTime _1, DateTime _1)
	{
		int num = (int)((_1 - _1).TotalSeconds / (double)EnergyRetrivelTimeInterval);
		if (num <= 0)
		{
			return 0;
		}
		int num2 = _0024BDD() - _0024aDD();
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
			_0024deD(num, GameFunctionType.GameFunctionType_SystemRecoveyEnergy, _1: false, "1");
		}
		return num;
	}

	private void _0024ILB()
	{
		int num = _0024BDD() - _0024aDD();
		if (num > 0)
		{
			_0024deD(num, GameFunctionType.GameFunctionType_SystemRecoveyEnergy, _1: false, "1");
		}
	}

	private int _0024jLB(DateTime _1, DateTime _1)
	{
		int num = (int)((_1 - _1).TotalSeconds / (double)BoxEnergyRetrivelTimeInterval);
		if (num <= 0)
		{
			_0024FeD(_1, _1: true);
			return 0;
		}
		int num2 = _0024cDD() - _0024ADD();
		if (num > num2)
		{
			num = num2;
		}
		if (num > 0)
		{
			_0024DeD(num, GameFunctionType.GameFunctionType_SystemRecoveyEnergy, _1: false, "2");
		}
		int num3 = BoxEnergyRetrivelTimeInterval * num;
		_0024FeD(_1.AddSeconds(num3), _1: true);
		return num;
	}

	public void _0024TdD()
	{
		if (_0024HLB())
		{
			return;
		}
		if (_0024aDD() >= _0024BDD() && _0024ADD() >= _0024cDD())
		{
			m_lastFrameEnergyLessThanMax = false;
			return;
		}
		DateTime dateTime = _0024Jpd();
		DateTime dateTime2 = m_basicDCBase._0024Tnd();
		if ((dateTime - dateTime2).TotalSeconds >= (double)EnergyRetrivelTimeInterval)
		{
			int num = _0024iLB(dateTime2, dateTime);
			int num2 = EnergyRetrivelTimeInterval * num;
			DateTime dateTime3 = dateTime2.AddSeconds(num2);
			if (_0024aDD() < _0024BDD())
			{
				_0024FeD(dateTime3, _1: false);
				m_lastFrameEnergyLessThanMax = true;
			}
			else
			{
				_0024jLB(dateTime3, dateTime);
				m_lastFrameEnergyLessThanMax = _0024ADD() < _0024cDD();
			}
		}
	}

	private DateTime _0024JLB()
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

	private void _0024kLB()
	{
		List<KeyValuePair<int, int>> list = null;
		Dictionary<int, ConfigDataHeadFramePeakArenaFixInfo> allConfigDataHeadFramePeakArenaFixInfo = ConfigDataLoader.Instance.GetAllConfigDataHeadFramePeakArenaFixInfo();
		if (allConfigDataHeadFramePeakArenaFixInfo == null)
		{
			return;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		foreach (KeyValuePair<int, ConfigDataHeadFramePeakArenaFixInfo> item in allConfigDataHeadFramePeakArenaFixInfo)
		{
			if (!m_basicDCBase._0024qMd(item.Value.ID))
			{
				continue;
			}
			int num = gamePlayerCompPeakArenaBase._0024nUD(item.Value.PeakArenaSeasonId)?.PlayOffRank ?? 0;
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
				m_basicDCBase._0024rMd(item2.Key);
			}
			if (item2.Value != 0)
			{
				_0024LDD(item2.Value, out );
			}
		}
		int num2 = m_basicDCBase._0024zMd();
		foreach (KeyValuePair<int, int> item3 in list)
		{
			if (item3.Key == num2)
			{
				if (item3.Value != 0)
				{
					m_basicDCBase._0024ZMd(item3.Value);
				}
				else
				{
					m_basicDCBase._0024ZMd(m_basicDCBase._0024PMd().FirstOrDefault());
				}
				break;
			}
		}
	}

	protected void _0024KLB(int _1, bool _1)
	{
		if (!_1)
		{
			int num = m_compResourceBase._0024AEe(MonthCardEffectType.MonthCardEffectType_OldWorldCoin1DailyGet, _1);
			if (num != 0)
			{
				_0024FDD(CurrencyType.CurrencyType_OldWorldCoin1, num, GameFunctionType.GameFunctionType_MonthCard);
			}
			int num2 = m_compResourceBase._0024AEe(MonthCardEffectType.MonthCardEffectType_OldWorldCoin2DailyGet, _1);
			if (num2 != 0)
			{
				_0024FDD(CurrencyType.CurrencyType_OldWorldCoin2, num2, GameFunctionType.GameFunctionType_MonthCard, null, true);
			}
		}
	}

	protected virtual void _0024udD()
	{
		if (m_compFuncOpenBase._0024LpD(GameFunctionType.GameFunctionType_MonthCard))
		{
			int num = m_compResourceBase._0024JuD(MonthCardEffectType.MonthCardEffectType_OldWorldCoin1DailyGet);
			if (num != 0)
			{
				_0024FDD(CurrencyType.CurrencyType_OldWorldCoin1, num, GameFunctionType.GameFunctionType_MonthCard);
			}
			int num2 = m_compResourceBase._0024JuD(MonthCardEffectType.MonthCardEffectType_OldWorldCoin2DailyGet);
			if (num2 != 0)
			{
				_0024FDD(CurrencyType.CurrencyType_OldWorldCoin2, num2, GameFunctionType.GameFunctionType_MonthCard, null, true);
			}
		}
	}

	public virtual string _0024jpd()
	{
		throw new NotImplementedException();
	}

	public string _0024UdD()
	{
		return m_basicDCBase._0024iMd();
	}

	public int _0024vdD()
	{
		return m_basicDCBase._0024IMd();
	}

	public int _0024VdD()
	{
		return m_basicDCBase._0024NMd();
	}

	public int _0024wdD()
	{
		return ConfigDataPlayerLevelInfo.GetPlayerLevelMax();
	}

	public int _0024WdD()
	{
		return m_basicDCBase._0024oMd();
	}

	public int _0024xdD()
	{
		return ConfigDataLoader.Instance.GetConfigDataPlayerLevelInfo(_0024VdD())?.Exp ?? 0;
	}

	public override void _0024ZPd(uint _1)
	{
		base._0024ZPd(_1);
		_0024LLB();
		_0024mLB();
		_0024PLB();
	}

	public long _0024XdD()
	{
		return m_basicDCBase._0024tMd();
	}

	public int _0024ydD()
	{
		return m_basicDCBase._0024TMd();
	}

	public int _0024YdD()
	{
		return m_basicDCBase._0024zMd();
	}

	public long _0024zdD()
	{
		return m_basicDCBase._0024WMd();
	}

	public int _0024ZdD()
	{
		return m_basicDCBase._0024vMd();
	}

	public int _0024aDD()
	{
		return m_basicDCBase._0024Jnd();
	}

	public int _0024ADD()
	{
		return m_basicDCBase._0024lnd();
	}

	public bool _0024bDD(int _1)
	{
		if (_1 == 0)
		{
			return true;
		}
		return _0024aDD() >= _1;
	}

	public int _0024BDD()
	{
		ConfigDataPlayerLevelInfo configDataPlayerLevelInfo = ConfigDataLoader.Instance.GetConfigDataPlayerLevelInfo(_0024VdD());
		int num = m_compResourceBase._0024JuD(MonthCardEffectType.MonthCardEffectType_EnergyMaxTimes);
		return configDataPlayerLevelInfo.EnergyLimited + num;
	}

	public int _0024cDD()
	{
		ConfigDataPlayerLevelInfo configDataPlayerLevelInfo = ConfigDataLoader.Instance.GetConfigDataPlayerLevelInfo(_0024VdD());
		int num = _0024kPB()._0024HkD(RectificationFunctionType.AddEnergyBoxLimit);
		return configDataPlayerLevelInfo.EnergyBoxLimited + num;
	}

	public DateTime _0024CDD()
	{
		return m_basicDCBase._0024Tnd();
	}

	public bool _0024dDD()
	{
		return m_basicDCBase._0024und();
	}

	public DateTime _0024DDD()
	{
		return m_basicDCBase._0024LMd();
	}

	public DateTime _0024eDD()
	{
		return m_basicDCBase._0024MMd();
	}

	public DayOfWeek _0024EDD()
	{
		return _0024Jpd().Add(-_0024Ggb).DayOfWeek;
	}

	public DateTime _0024fDD(DateTime _1)
	{
		return _1.Add(-_0024Ggb).Date.Add(_0024Ggb);
	}

	public long _0024FDD(CurrencyType _1, long _1, GameFunctionType _1, string _1 = null, bool _1 = false, string _1 = null)
	{
		if (!ConfigDataCurrencyInfo.Type2Data.ContainsKey(_1))
		{
			_0024MPB("AddCurrency failed CurrencyType:" + _1);
			return 0L;
		}
		_0024lPB("AddCurrency, type={0} count={1} causeId={2} location={3} custom={4} canExceedLimit={5}", _1, _1, _1, _1, _1, _1);
		ConfigDataCurrencyInfo configDataCurrencyInfo = ConfigDataCurrencyInfo.Type2Data.get_Item(_1);
		bool flag = configDataCurrencyInfo.GotMaxDaily >= 0 && _1 > 0 && !_1;
		if (flag)
		{
			long num = _0024lLB(_1) - m_basicDCBase._0024cNd(_1);
			if (_1 > num && _0024cgb != null)
			{
				_0024cgb(_1, _1 - num);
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
			_1 = Math.Min(_0024hDD(_1), _1);
			if (_1 <= 0)
			{
				return 0L;
			}
		}
		if (_1 > 0 && configDataCurrencyInfo.AccumulateGotMax >= 0)
		{
			long num2 = m_compDataStatisticsBase._0024WkD(StatisticalDataType.CurrencyGot, (int)_1);
			_1 = Math.Min(configDataCurrencyInfo.AccumulateGotMax - num2, _1);
			if (_1 <= 0)
			{
				return 0L;
			}
		}
		m_basicDCBase._0024Nnd(_1, _1, _1, flag, flag2);
		m_operateLog.OutputMoneyOperateLog(_1, _1, m_basicDCBase._0024pnd(_1), _1, _1, _1);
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
		_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new GameEventDefault(GameEventIdDefine.CurrencyChange, (int)_1, (int)_1));
		_0024vLB(_1);
		return _1;
	}

	private int _0024lLB(CurrencyType _1)
	{
		ConfigDataCurrencyInfo configDataCurrencyInfo = ConfigDataCurrencyInfo.Type2Data.get_Item(_1);
		if (configDataCurrencyInfo.GotMaxDaily <= 0)
		{
			return configDataCurrencyInfo.GotMaxDaily;
		}
		return configDataCurrencyInfo.GotMaxDaily + _0024kPB()._0024HkD(RectificationFunctionType.AddCurrencyDailyLimit, (int)_1);
	}

	public int _0024gDD(CurrencyType _1)
	{
		ConfigDataCurrencyInfo configDataCurrencyInfo = ConfigDataCurrencyInfo.Type2Data.get_Item(_1);
		_ = configDataCurrencyInfo.GotMaxWeekly;
		_ = 0;
		return configDataCurrencyInfo.GotMaxWeekly;
	}

	public long _0024GDD(CurrencyType _1)
	{
		if (!ConfigDataCurrencyInfo.Type2Data.ContainsKey(_1))
		{
			return 0L;
		}
		long num = _0024lLB(_1);
		if (num == -1)
		{
			return long.MaxValue;
		}
		long num2 = m_basicDCBase._0024cNd(_1);
		if (num2 <= num)
		{
			return num - num2;
		}
		return 0L;
	}

	public long _0024hDD(CurrencyType _1)
	{
		if (!ConfigDataCurrencyInfo.Type2Data.ContainsKey(_1))
		{
			return 0L;
		}
		long num = _0024gDD(_1);
		if (num <= 0)
		{
			return long.MaxValue;
		}
		long num2 = m_basicDCBase._0024DNd(_1);
		if (num2 < num)
		{
			return num - num2;
		}
		return 0L;
	}

	public void _0024HDD(int _1)
	{
		m_basicDCBase._0024bNd(_1);
		_0024TLB();
		_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new GameEventDefault(GameEventIdDefine.PlayerRecharge, _1, _0024HED()));
	}

	public long _0024iDD()
	{
		return m_basicDCBase._0024BNd();
	}

	public bool _0024IDD(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024rLB(_1))
		{
			_1 = 2024;
			return false;
		}
		if (!_0024QLB(_1))
		{
			_1 = -13;
			return false;
		}
		m_basicDCBase._0024uMd(_1);
		m_basicDCBase._0024ZMd(_1);
		ConfigDataCustomizedHeadInfo configDataCustomizedHeadInfo = ConfigDataLoader.Instance.GetConfigDataCustomizedHeadInfo(_1);
		if (configDataCustomizedHeadInfo == null)
		{
			IStaticActor staticActor = m_compCharacterBase._0024ahD(_1);
			if (staticActor != null)
			{
				ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(staticActor._0024ReC());
				if (configDataCharacterShowInfo != null)
				{
					m_basicDCBase._0024YMd(configDataCharacterShowInfo.SkinId);
				}
				m_basicDCBase._0024XMd((int)staticActor._0024IbC());
			}
		}
		else
		{
			m_basicDCBase._0024YMd(0);
			m_basicDCBase._0024XMd((int)configDataCustomizedHeadInfo.Rarity);
		}
		_0024lPB("HeadPortraitId={0},CharSkinId={1},CharRarity={2},HeadFrameId={3}", m_basicDCBase._0024TMd(), m_basicDCBase._0024xMd(), m_basicDCBase._0024yMd(), m_basicDCBase._0024zMd());
		if (_0024egb != null)
		{
			_0024egb(_1);
		}
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.HeadIconUpdate, 2);
		objectGameEvent._0024ZGb(0, _0024XdD());
		objectGameEvent._0024ZGb(1, m_basicDCBase._0024WMd());
		m_compEventPipeBase._0024AnD(objectGameEvent);
		return true;
	}

	public bool _0024jDD(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024rLB(_1))
		{
			_1 = 2024;
			return false;
		}
		m_basicDCBase._0024uMd(_1);
		if (_0024egb != null)
		{
			_0024egb(_1);
		}
		ConfigDataCustomizedHeadInfo configDataCustomizedHeadInfo = ConfigDataLoader.Instance.GetConfigDataCustomizedHeadInfo(_1);
		if (configDataCustomizedHeadInfo == null)
		{
			IStaticActor staticActor = m_compCharacterBase._0024ahD(_1);
			if (staticActor != null)
			{
				ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(staticActor._0024ReC());
				if (configDataCharacterShowInfo != null)
				{
					m_basicDCBase._0024YMd(configDataCharacterShowInfo.SkinId);
				}
				m_basicDCBase._0024XMd((int)staticActor._0024IbC());
			}
		}
		else
		{
			m_basicDCBase._0024YMd(0);
			m_basicDCBase._0024XMd((int)configDataCustomizedHeadInfo.Rarity);
		}
		_0024lPB("HeadPortraitId={0},CharSkinId={1},CharRarity={2},HeadFrameId={3}", m_basicDCBase._0024TMd(), m_basicDCBase._0024xMd(), m_basicDCBase._0024yMd(), m_basicDCBase._0024zMd());
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.HeadIconUpdate, 2);
		objectGameEvent._0024ZGb(0, _0024XdD());
		objectGameEvent._0024ZGb(1, m_basicDCBase._0024WMd());
		m_compEventPipeBase._0024AnD(objectGameEvent);
		return true;
	}

	public bool _0024JDD(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024rLB(_1, _1: true))
		{
			_1 = 2024;
			return false;
		}
		m_basicDCBase._0024UMd(_1);
		IStaticActor staticActor = m_compCharacterBase._0024ahD(_1);
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(staticActor._0024ReC());
		if (configDataCharacterShowInfo != null)
		{
			m_basicDCBase._0024VMd(configDataCharacterShowInfo.SkinId);
		}
		else
		{
			_0024MPB("SetHeadBattleShow headIconId:{0} skinid:{1} not have CharacterShowInfo", _1, staticActor._0024ReC());
		}
		if (_0024Egb != null)
		{
			_0024Egb(_1);
		}
		_0024lPB("HeadPortraitId={0},CharSkinId={1},CharRarity={2},HeadFrameId={3},BattleShowId={4}", m_basicDCBase._0024TMd(), m_basicDCBase._0024xMd(), m_basicDCBase._0024yMd(), m_basicDCBase._0024zMd(), m_basicDCBase._0024WMd());
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.HeadIconUpdate, 2);
		objectGameEvent._0024ZGb(0, _0024XdD());
		objectGameEvent._0024ZGb(1, m_basicDCBase._0024WMd());
		m_compEventPipeBase._0024AnD(objectGameEvent);
		return true;
	}

	public bool _0024kDD(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024QLB(_1))
		{
			_1 = -13;
			return false;
		}
		m_basicDCBase._0024ZMd(_1);
		if (_0024fgb != null)
		{
			_0024fgb(_1);
		}
		_0024lPB("HeadPortraitId={0},CharSkinId={1},CharRarity={2},HeadFrameId={3}", m_basicDCBase._0024TMd(), m_basicDCBase._0024xMd(), m_basicDCBase._0024yMd(), m_basicDCBase._0024zMd());
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.HeadIconUpdate, 2);
		objectGameEvent._0024ZGb(0, _0024XdD());
		objectGameEvent._0024ZGb(1, m_basicDCBase._0024WMd());
		m_compEventPipeBase._0024AnD(objectGameEvent);
		return true;
	}

	public bool _0024KDD(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024RLB(_1))
		{
			_1 = -28;
			return false;
		}
		m_basicDCBase._0024Cnd(_1);
		return true;
	}

	public int _0024lDD()
	{
		return m_basicDCBase._0024dnd();
	}

	public bool _0024LDD(int _1, out int _1)
	{
		if (!_0024mDD(_1, out _1))
		{
			return false;
		}
		_1 = 0;
		m_basicDCBase._0024QMd(_1);
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.AddHeadFrame, _1));
		return true;
	}

	public bool _0024mDD(int _1, out int _1)
	{
		if (_0024QLB(_1))
		{
			_1 = -18;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024MDD(int _1, out int _1)
	{
		if (_0024RLB(_1))
		{
			_1 = -29;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024nDD(int _1, out int _1)
	{
		if (!_0024MDD(_1, out _1))
		{
			return false;
		}
		m_basicDCBase._0024Dnd(_1);
		_1 = 0;
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.AddPet, _1));
		return false;
	}

	public DateTime _0024NDD()
	{
		return m_basicDCBase._0024fNd();
	}

	public void _0024oDD(CurrencyType _1)
	{
		m_basicDCBase._0024Ond(_1);
	}

	public long _0024ODD(CurrencyType _1, long _1)
	{
		if (_1 <= 0)
		{
			return _1;
		}
		return Math.Min(_0024GDD(_1), _1);
	}

	public long _0024pDD(CurrencyType _1, long _1)
	{
		if (_1 <= 0)
		{
			return _1;
		}
		return Math.Min(_0024hDD(_1), _1);
	}

	public void _0024PDD(CurrencyType _1)
	{
		if (_1 == CurrencyType.CurrencyType_SBSectReputation)
		{
			m_basicDCBase._0024qnd(_1, 0L);
			m_basicDCBase._0024Ond(_1);
			m_basicDCBase._0024dNd(_1);
		}
	}

	public virtual void _0024qDD(DateTime _1)
	{
		m_basicDCBase._0024znd(_1);
	}

	public DateTime _0024QDD()
	{
		return m_basicDCBase._0024Znd();
	}

	public virtual void _0024rDD(DateTime _1)
	{
		m_basicDCBase._0024aNd(_1);
	}

	public DateTime _0024RDD()
	{
		return m_basicDCBase._0024ANd();
	}

	public IEnumerable<int> _0024sDD()
	{
		return m_basicDCBase._0024End();
	}

	public bool _0024SDD(List<int> _1, out int _1)
	{
		_1 = 0;
		m_basicDCBase._0024fnd(_1);
		return true;
	}

	public bool _0024tDD(GameFunctionType _1)
	{
		return m_basicDCBase._0024Fnd(_1);
	}

	public IEnumerable<int> _0024TDD()
	{
		return m_basicDCBase._0024gnd();
	}

	public void _0024uDD(List<int> _1)
	{
		m_basicDCBase._0024Hnd(_1);
	}

	public void _0024UDD()
	{
		m_basicDCBase._0024ind();
	}

	public DateTime _0024vDD()
	{
		return m_basicDCBase._0024tnd();
	}

	public int _0024VDD()
	{
		return m_basicDCBase._0024mnd();
	}

	public bool _0024wDD(out int _1)
	{
		CurrencyType configDataConfigableConstInt = (CurrencyType)ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CurrencyBuyEnergyCurrencyType);
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CurrencyBuyEnergyMaxTimes);
		if (m_basicDCBase._0024mnd() >= configDataConfigableConstInt2)
		{
			_1 = 2010;
			return false;
		}
		if (!_0024reD(configDataConfigableConstInt, _0024xDD()))
		{
			_1 = 2008;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024WDD(out int _1)
	{
		if (!_0024wDD(out _1))
		{
			return false;
		}
		CurrencyType configDataConfigableConstInt = (CurrencyType)ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CurrencyBuyEnergyCurrencyType);
		_0024FDD(configDataConfigableConstInt, -_0024xDD(), GameFunctionType.GameFunctionType_BuyEnergy, m_basicDCBase._0024mnd().ToString());
		m_basicDCBase._0024Mnd(1);
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CurrencyBuyEnergyCount);
		_0024deD(configDataConfigableConstInt2, GameFunctionType.GameFunctionType_BuyEnergy, true);
		m_operateLog.OutputWebActivityBuyEnergy();
		return true;
	}

	public int _0024xDD()
	{
		int num = m_basicDCBase._0024mnd() + 1;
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
			_0024MPB("Cant find buy energy price!");
			return 0;
		}
		return configDataEnergyPriceInfo.Price;
	}

	public bool _0024XDD(int _1)
	{
		return m_basicDCBase._0024end(_1);
	}

	public Random _0024yDD()
	{
		return _0024ggb;
	}

	public bool _0024YDD()
	{
		return _0024Jpd().CompareTo(m_basicDCBase._0024rnd()) >= 0;
	}

	public DateTime _0024zDD()
	{
		return _0024AeD(_0024Jpd());
	}

	public DateTime _0024ZDD()
	{
		return m_basicDCBase._0024Tnd().AddSeconds(EnergyRetrivelTimeInterval);
	}

	public DateTime _0024aeD()
	{
		if (_0024aDD() >= _0024BDD())
		{
			return DateTime.MinValue;
		}
		int num = (_0024BDD() - _0024aDD() - 1) * EnergyRetrivelTimeInterval;
		return _0024ZDD().AddSeconds(num);
	}

	public DateTime _0024AeD(DateTime _1)
	{
		if (_1.Hour >= 5)
		{
			return _1.Date.AddDays(1.0).AddHours(5.0);
		}
		return _1.Date.AddHours(5.0);
	}

	public void _0024beD(DateTime _1)
	{
		m_basicDCBase._0024Rnd(_1);
	}

	public long _0024BeD(CurrencyType _1)
	{
		return m_basicDCBase._0024pnd(_1);
	}

	public Dictionary<CurrencyType, long> _0024ceD()
	{
		return m_basicDCBase._0024Pnd();
	}

	public virtual DateTime _0024Jpd()
	{
		if (m_timeOffset != 0)
		{
			return DateTime.Now.AddSeconds(m_timeOffset);
		}
		return DateTime.Now;
	}

	public void _0024CeD(int _1, GameFunctionType _1, string _1 = null)
	{
		if (_0024VdD() >= _0024wdD())
		{
			return;
		}
		int num = _0024VdD();
		int num2 = _0024WdD();
		int num3 = _1 + _0024WdD();
		while (num3 > 0)
		{
			ConfigDataPlayerLevelInfo configDataPlayerLevelInfo = ConfigDataLoader.Instance.GetConfigDataPlayerLevelInfo(_0024VdD());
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
				m_basicDCBase._0024OMd(_0024VdD() + 1);
				_0024fED(_0024VdD(), _0024VdD() - 1);
				if (_0024VdD() == _0024wdD())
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
		m_basicDCBase._0024pMd(num3);
		if (num != _0024VdD() || num2 != _0024WdD())
		{
			_0024sLB(_0024VdD(), _0024WdD());
		}
		m_operateLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_TeamExp, _1, _0024WdD(), _1, _1);
	}

	public void _0024deD(int _1, GameFunctionType _1, bool _1 = false, string _1 = null)
	{
		int addEnergy = _1;
		int num = _0024BDD();
		if (addEnergy > 0 && !_1)
		{
			int num2 = m_basicDCBase._0024Jnd();
			if (num2 >= num)
			{
				return;
			}
			if (num2 + _1 >= num)
			{
				addEnergy = num - num2;
			}
		}
		else if (addEnergy < 0 && !_1 && addEnergy + m_basicDCBase._0024Jnd() < 0)
		{
			addEnergy = -m_basicDCBase._0024Jnd();
		}
		_0024lPB("player add energy userId:{0} causeId:{1} addEnergy:{2} curEnergy:{3} time:{4}", _0024PeD(), _1, addEnergy, m_basicDCBase._0024Jnd(), _0024Jpd().ToString("mm:ss"));
		m_basicDCBase._0024Ind(addEnergy);
		Action action = () =>
		{
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.EnergyChange, addEnergy, (int)_1));
			_0024VLB(addEnergy);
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
		m_operateLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_Energy, addEnergy, m_basicDCBase._0024Jnd(), _1, _1);
	}

	public void _0024DeD(int _1, GameFunctionType _1, bool _1 = false, string _1 = null)
	{
		int addEnergy = _1;
		int num = _0024cDD();
		if (addEnergy > 0 && !_1)
		{
			int num2 = m_basicDCBase._0024lnd();
			if (num2 >= num)
			{
				return;
			}
			if (num2 + _1 >= num)
			{
				addEnergy = num - num2;
			}
		}
		else if (addEnergy < 0 && !_1 && addEnergy + m_basicDCBase._0024lnd() < 0)
		{
			addEnergy = -m_basicDCBase._0024lnd();
		}
		_0024lPB("player add boxenergy userId:{0} causeId:{1} addBoxEnergy:{2} curBoxEnergy:{3} time:{4}", _0024PeD(), _1, addEnergy, m_basicDCBase._0024lnd(), _0024Jpd().ToString("mm:ss"));
		m_basicDCBase._0024Knd(addEnergy);
		Action action = () =>
		{
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.BoxEnergyChange, addEnergy, (int)_1));
			_0024wLB(addEnergy);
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
		m_operateLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_Energy, addEnergy, m_basicDCBase._0024lnd(), _1, _1);
	}

	public virtual void _0024eeD(List<KeyValuePair<CharacterShowSwitchType, bool>> _1)
	{
		foreach (KeyValuePair<CharacterShowSwitchType, bool> item in _1)
		{
			m_basicDCBase._0024sNd(item.Key, item.Value);
		}
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.SetCharacterShowSwitch));
	}

	public void _0024EeD()
	{
		if (m_basicDCBase._0024Jnd() != 0)
		{
			m_basicDCBase._0024jnd();
		}
	}

	public void _0024feD()
	{
		if (m_basicDCBase._0024lnd() != 0)
		{
			m_basicDCBase._0024Lnd(0);
		}
	}

	public void _0024FeD(DateTime _1, bool _1)
	{
		m_basicDCBase._0024Und(_1, _1);
	}

	public void _0024geD(bool _1)
	{
		m_basicDCBase._0024eNd(_1);
	}

	public bool _0024GeD()
	{
		return m_basicDCBase._0024ENd();
	}

	public int _0024heD()
	{
		return m_arenaBattleInviteSceneId;
	}

	public BattleType _0024HeD()
	{
		return m_arenaBattleInviteBattleType;
	}

	public int _0024ieD()
	{
		return m_arenaBattleInviteBattleMode;
	}

	public void _0024IeD(BattleType _1, int _1, int _1)
	{
		m_arenaBattleInviteSceneId = _1;
		m_arenaBattleInviteBattleType = _1;
		m_arenaBattleInviteBattleMode = _1;
	}

	public virtual void _0024jeD(DateTime _1)
	{
		m_basicDCBase._0024FNd(_1);
	}

	public void _0024JeD()
	{
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.Share));
	}

	protected void _0024LLB()
	{
		NoviceSpeedBuffInfo noviceSpeedBuffInfo = _0024OLB();
		if (noviceSpeedBuffInfo != null && _0024pLB(noviceSpeedBuffInfo))
		{
			int srcActivityId = noviceSpeedBuffInfo.SrcActivityId;
			_0024NLB();
			_0024oLB(srcActivityId);
		}
	}

	protected void _0024mLB()
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_NoviceSpeed, out var _))
		{
			return;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024FTD(OperationalActivityType.OperationalActivityType_NoviceSpeed);
		if (iLBOperationalActivityBase == null || m_basicDCBase._0024kNd(iLBOperationalActivityBase._0024dCe()))
		{
			return;
		}
		DateTime dateTime = _0024Jpd();
		if (!iLBOperationalActivityBase._0024hCe(dateTime))
		{
			return;
		}
		DateTime dateTime2 = UnnaturalTimeCalculator._0024RMb(dateTime);
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024ECe();
		int num = _0024VdD();
		int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
		int p2 = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P2;
		NoviceSpeedBuffInfo noviceSpeedBuffInfo = _0024OLB();
		DateTime dateTime3 = dateTime2.AddDays(p2);
		if (noviceSpeedBuffInfo == null)
		{
			if (num < p)
			{
				_0024MLB(iLBOperationalActivityBase._0024dCe(), dateTime2, dateTime3);
			}
		}
		else if (noviceSpeedBuffInfo.SrcActivityId != iLBOperationalActivityBase._0024dCe())
		{
			_0024nLB(iLBOperationalActivityBase._0024dCe(), dateTime2, dateTime3);
		}
	}

	public void _0024MLB(int _1, DateTime _1, DateTime _1)
	{
		NoviceSpeedBuffInfo noviceSpeedBuffInfo = new NoviceSpeedBuffInfo
		{
			SrcActivityId = _1,
			StartTime = _1,
			EndTime = _1
		};
		m_basicDCBase._0024INd(noviceSpeedBuffInfo);
		_0024lPB("AddNoviceSpeedBuff, activityId={0} startTime={1} endTime={2}", _1, _1, _1);
	}

	public void _0024nLB(int _1, DateTime _1, DateTime _1)
	{
		NoviceSpeedBuffInfo noviceSpeedBuffInfo = _0024OLB();
		if (noviceSpeedBuffInfo == null)
		{
			_0024MPB("ReplaceNoviceSpeedBuff failed, not existed old");
			return;
		}
		_0024lPB("ReplaceNoviceSpeedBuff novicespeed activity, activityId={0} playerAcitivityId={1} startTime={2} endTime={3}", _1, noviceSpeedBuffInfo.SrcActivityId, _1, _1);
		DateTime dateTime = UnnaturalTimeCalculator._0024RMb(_0024Jpd());
		int num = (int)(noviceSpeedBuffInfo.EndTime - dateTime).TotalDays;
		if (num > 0)
		{
			_0024lPB("old endtime={0}, remainDays={1}", noviceSpeedBuffInfo.EndTime, num);
			_1 = _1.AddDays(num);
		}
		_0024NLB();
		_0024oLB(noviceSpeedBuffInfo.SrcActivityId);
		_0024MLB(_1, _1, _1);
	}

	public void _0024NLB()
	{
		NoviceSpeedBuffInfo noviceSpeedBuffInfo = _0024OLB();
		if (noviceSpeedBuffInfo != null)
		{
			_0024lPB("IsNoviceSpeedOverdue, need reset, activityId={0}", noviceSpeedBuffInfo.SrcActivityId);
			m_basicDCBase._0024jNd();
		}
	}

	protected void _0024oLB(int _1)
	{
		m_basicDCBase._0024JNd(_1);
		_0024lPB("IAddNoviceSpeedBuffHistoryRecord, activityId={0}", _1);
	}

	public NoviceSpeedBuffInfo _0024keD()
	{
		NoviceSpeedBuffInfo noviceSpeedBuffInfo = _0024OLB();
		if (noviceSpeedBuffInfo != null && !_0024pLB(noviceSpeedBuffInfo))
		{
			if (m_compFuncLockBase._0024lsd(LockedGameFunction.LockedGameFunction_NoviceSpeed, noviceSpeedBuffInfo.SrcActivityId))
			{
				return null;
			}
			return noviceSpeedBuffInfo;
		}
		return null;
	}

	protected NoviceSpeedBuffInfo _0024OLB()
	{
		return m_basicDCBase._0024iNd();
	}

	public bool _0024KeD()
	{
		return _0024keD() != null;
	}

	protected bool _0024pLB(NoviceSpeedBuffInfo _1)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(_1.SrcActivityId);
		if (configDataOperationalActivityInfo == null || configDataOperationalActivityInfo.ActivityType != OperationalActivityType.OperationalActivityType_NoviceSpeed || configDataOperationalActivityInfo.OperationalActivityParms.Count == 0)
		{
			_0024MPB("NoviceSpeed Config Invalid, ActivityId={0}", _1.SrcActivityId);
			return true;
		}
		int num = _0024VdD();
		int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
		if (num >= p)
		{
			return true;
		}
		return false;
	}

	protected void _0024PLB()
	{
		if (_0024yLB() && _0024YLB())
		{
			_0024xeD(DateTime.MinValue, 0);
			_0024lPB("CheckLostRewardRetrieval remove info");
		}
	}

	public bool _0024leD(PeakArenaFlag _1, out int _1)
	{
		m_basicDCBase._0024and(_1);
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.PeakArenaFlagSet, (int)_1));
		_1 = 0;
		return true;
	}

	public bool _0024LeD(PeakArenaFlag _1, out int _1)
	{
		if (!m_basicDCBase._0024bnd(_1))
		{
			_1 = 8964;
			return false;
		}
		m_basicDCBase._0024And(_1);
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.PeakArenaFlagClear, (int)_1));
		_1 = 0;
		return true;
	}

	public bool _0024meD(PeakArenaFlag _1)
	{
		return m_basicDCBase._0024bnd(_1);
	}

	public IEnumerable<int> _0024MeD()
	{
		return m_basicDCBase._0024Bnd();
	}

	public void _0024neD(DateTime _1)
	{
		m_basicDCBase._0024mMd(_1);
	}

	public void _0024NeD(DateTime _1)
	{
		m_basicDCBase._0024nMd(_1);
	}

	public void _0024oeD(IEnumerable<GameFunctionType> _1)
	{
		m_basicDCBase._0024Gnd(_1);
	}

	public void _0024OeD(IEnumerable<GameFunctionType> _1)
	{
		m_basicDCBase._0024hnd(_1);
	}

	public void _0024peD(int _1)
	{
		int num = m_basicDCBase._0024NMd();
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
			m_basicDCBase._0024OMd(_1);
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.PlayerLevelUp, _1, num);
			m_compEventPipeBase._0024AnD(gameEventDefault);
		}
	}

	public string _0024PeD()
	{
		return m_basicDCBase._0024Qnd();
	}

	private long _0024qLB()
	{
		if (_0024agb == 0L)
		{
			_0024agb = long.Parse(_0024PeD());
		}
		return _0024agb;
	}

	public void _0024qeD()
	{
		DateTime dateTime = _0024Jpd();
		_0024tLB();
		_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new GameEventDefault(GameEventIdDefine.PlayerLoginDay));
		DateTime dateTime2 = _0024AeD(dateTime);
		_0024beD(dateTime2);
		m_basicDCBase._0024nnd();
		m_basicDCBase._0024ond();
	}

	public DateTime _0024QeD()
	{
		return m_basicDCBase._0024snd();
	}

	public bool _0024reD(CurrencyType _1, long _1)
	{
		if (_1 == 0L)
		{
			return true;
		}
		return _0024BeD(_1) >= _1;
	}

	public IList<int> _0024ReD()
	{
		return m_basicDCBase._0024lNd();
	}

	public IDictionary<int, DateTime> _0024seD()
	{
		return m_basicDCBase._0024MNd();
	}

	public void _0024SeD(int _1)
	{
		m_basicDCBase._0024KNd(_1);
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.AddTitleId, _1));
	}

	public void _0024teD(int _1, DateTime _1)
	{
		m_basicDCBase._0024nNd(_1, _1);
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.AddBadge, _1));
	}

	public void _0024TeD(Rarity _1, int _1)
	{
		m_basicDCBase._0024oNd(_1, _1);
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.TrophyAdd));
	}

	public int _0024ueD()
	{
		return m_basicDCBase._0024PNd();
	}

	public void _0024UeD(int _1)
	{
		m_basicDCBase._0024qNd(_1);
	}

	public void _0024veD(int _1)
	{
		m_basicDCBase._0024LNd(_1);
	}

	public HashSet<int> _0024VeD()
	{
		return m_basicDCBase._0024mNd();
	}

	public PlayerBasicRedPointInfo _0024weD()
	{
		return m_basicDCBase._0024hNd();
	}

	public void _0024WeD(List<int> _1, out int _1)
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
			m_basicDCBase._0024HNd(hashSet);
		}
	}

	public void _0024xeD(DateTime _1, int _1)
	{
		int value = ConfigDataLoader.Instance.GetConfigDataConfigableConst(557).Value;
		_1 = Math.Min(_1, value);
		m_basicDCBase._0024rNd(_1, _1);
		_0024lPB("TryTriggerLostRewardRetrieval lostDayCount={0} currTime={1}", _1, _1);
	}

	public void _0024XeD(bool _1)
	{
		m_basicDCBase._0024RNd(_1);
	}

	public bool _0024yeD(int _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataCustomizedHeadInfo(_1) == null)
		{
			_1 = 2023;
			return false;
		}
		return true;
	}

	public void _0024YeD(int _1, int _1)
	{
		if (m_basicDCBase._0024sMd(_1))
		{
			_0024lPB("UnlockHeadIcon id:{0} already unlocked", _1);
		}
		else
		{
			m_basicDCBase._0024SMd(_1);
			_0024lPB("UnlockHeadIcon id:{0} be unlocked", _1);
		}
	}

	public void _0024zeD()
	{
	}

	public bool _0024ZeD(CharacterShowSwitchType _1)
	{
		return m_basicDCBase._0024gNd(_1);
	}

	public IDictionary<Rarity, int> _0024aED()
	{
		return m_basicDCBase._0024ONd();
	}

	public IList<KeyValuePair<int, DateTime>> _0024AED()
	{
		return m_basicDCBase._0024pNd();
	}

	public bool _0024bED(bool _1, out int _1)
	{
		if (!_0024XLB())
		{
			_1 = 10563;
			return false;
		}
		PlayerLostRewardRetrievalInfo playerLostRewardRetrievalInfo = m_basicDCBase._0024QNd();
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
		if (_1 && _0024BeD(CurrencyType.CurrencyType_Crystal) < configDataLostRewardRetrievalInfo.PayCount)
		{
			_1 = 2008;
			return false;
		}
		_1 = 0;
		return true;
	}

	public PlayerLostRewardRetrievalInfo _0024BED()
	{
		return m_basicDCBase._0024QNd();
	}

	public void _0024cED(int _1, DateTime _1, int _1)
	{
		m_basicDCBase._0024NNd(_1, _1, _1);
	}

	public void _0024CED(int _1)
	{
		m_timeOffset = _1;
	}

	private bool _0024QLB(int _1)
	{
		return m_basicDCBase._0024PMd().Contains(_1);
	}

	private bool _0024rLB(int _1, bool _1 = false)
	{
		ConfigDataCustomizedHeadInfo configDataCustomizedHeadInfo = ConfigDataLoader.Instance.GetConfigDataCustomizedHeadInfo(_1);
		if (configDataCustomizedHeadInfo == null)
		{
			return m_compCharacterBase._0024ahD(_1) != null;
		}
		if (!_1 && configDataCustomizedHeadInfo.HeadType == HeadIconType.HeadIconType_Customized)
		{
			return m_basicDCBase._0024sMd(_1);
		}
		return false;
	}

	private bool _0024RLB(int _1)
	{
		return m_basicDCBase._0024cnd().Contains(_1);
	}

	public IEnumerable<int> _0024dED()
	{
		return from characterInfo in m_compCharacterBase._0024ChD()
			select characterInfo.CharId;
	}

	public IEnumerable<int> _0024DED()
	{
		return m_basicDCBase._0024PMd();
	}

	public IEnumerable<int> _0024eED()
	{
		foreach (IStaticActor item in m_compCharacterBase._0024AhD())
		{
			yield return item._0024QeC();
		}
		foreach (int item2 in m_basicDCBase._0024RMd())
		{
			yield return item2;
		}
	}

	public IEnumerable<int> _0024EED()
	{
		return m_basicDCBase._0024cnd();
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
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
				_0024WLB(gameEventDefault2.m_p1, gameEventDefault2.m_p2);
			}
			break;
		case GameEventIdDefine.CharacterStarUp:
			if (_1 is GameEventDefault gameEventDefault)
			{
				_0024xLB(gameEventDefault.m_p1);
			}
			break;
		case GameEventIdDefine.PeakArenaFlagSet:
		{
			PeakArenaFlag p2 = (PeakArenaFlag)(_1 as GameEventDefault).m_p1;
			m_basicDCBase._0024and(p2);
			break;
		}
		case GameEventIdDefine.PeakArenaFlagClear:
		{
			PeakArenaFlag p = (PeakArenaFlag)(_1 as GameEventDefault).m_p1;
			m_basicDCBase._0024And(p);
			break;
		}
		}
	}

	protected virtual void _0024fED(int _1, int _1)
	{
		ConfigDataPlayerLevelInfo configDataPlayerLevelInfo = ConfigDataLoader.Instance.GetConfigDataPlayerLevelInfo(_1);
		if (configDataPlayerLevelInfo != null)
		{
			_0024deD(configDataPlayerLevelInfo.Energy, GameFunctionType.GameFunctionType_PlayerLevelUp, true);
		}
		_0024LLB();
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.PlayerLevelUp, _1, _1);
		m_compEventPipeBase._0024AnD(gameEventDefault);
		if (_0024Agb != null)
		{
			_0024Agb(_1);
		}
	}

	protected void _0024sLB(int _1, int _1)
	{
		if (_0024bgb != null)
		{
			_0024bgb(_1, _1);
		}
	}

	protected void _0024SLB(string _1)
	{
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.ChangeName, 1);
		objectGameEvent._0024ZGb(0, _1);
		m_compEventPipeBase._0024AnD(objectGameEvent);
	}

	protected void _0024tLB()
	{
		if (_0024Dgb != null)
		{
			_0024Dgb();
		}
	}

	public virtual bool _0024FED(string _1, bool _1, out int _1)
	{
		_1 = 0;
		if (!m_basicDCBase._0024kMd(_0024Jpd()))
		{
			_1 = 2022;
			return false;
		}
		if (!PlayerNameCheck._0024Hdb(_0024jpd(), _1, out _1))
		{
			return false;
		}
		if (_0024UdD() == _1)
		{
			_1 = 2004;
			return false;
		}
		if (_1)
		{
			if (m_basicDCBase._0024lMd() && _0024VdD() > 5)
			{
				_1 = 3312;
				return false;
			}
		}
		else if (!_0024uLB())
		{
			_1 = 2002;
			return false;
		}
		return true;
	}

	public bool _0024gED()
	{
		return m_basicDCBase._0024lMd();
	}

	public bool _0024GED()
	{
		return _0024Jpd() >= m_basicDCBase._0024vnd();
	}

	public void _0024hED()
	{
		DateTime dateTime = UnnaturalTimeCalculator._0024TMb(_0024Jpd());
		m_basicDCBase._0024Vnd(dateTime);
		m_basicDCBase._0024CNd();
		if (_0024Fgb != null)
		{
			_0024Fgb();
		}
	}

	public int _0024HED()
	{
		return m_basicDCBase._0024xnd();
	}

	public long _0024iED(CurrencyType _1)
	{
		return m_basicDCBase._0024cNd(_1);
	}

	public long _0024IED(CurrencyType _1)
	{
		return m_basicDCBase._0024DNd(_1);
	}

	private void _0024TLB()
	{
		double num = MoneyCaculate.FenToYuan(_0024iDD());
		int maxVIPLevel = ConfigDataVIPLevel.MaxVIPLevel;
		for (int i = _0024HED() + 1; i <= maxVIPLevel; i++)
		{
			ConfigDataVIPLevel configDataVIPLevel = ConfigDataLoader.Instance.GetConfigDataVIPLevel(i);
			if (configDataVIPLevel != null && !(num < (double)configDataVIPLevel.RechargeAmount))
			{
				m_basicDCBase._0024Xnd(i);
				continue;
			}
			break;
		}
	}

	private bool _0024uLB()
	{
		int value = ConfigDataLoader.Instance.GetConfigDataConfigableConst(46).Value;
		return _0024reD(CurrencyType.CurrencyType_Crystal, value);
	}

	protected void _0024ULB()
	{
		int value = ConfigDataLoader.Instance.GetConfigDataConfigableConst(46).Value;
		_0024FDD(CurrencyType.CurrencyType_Crystal, value * -1, GameFunctionType.GameFunctionType_ChangeName);
		_0024vLB(CurrencyType.CurrencyType_Crystal);
	}

	protected void _0024vLB(CurrencyType _1)
	{
		if (_0024Bgb != null)
		{
			_0024Bgb(_1, _0024BeD(_1));
		}
	}

	protected void _0024VLB(int _1)
	{
		if (_0024Cgb != null)
		{
			_0024Cgb(_1, _0024aDD());
		}
	}

	protected void _0024wLB(int _1)
	{
		if (_0024dgb != null)
		{
			_0024dgb(_1, _0024ADD());
		}
	}

	private void _0024WLB(int _1, int _1)
	{
		bool flag = false;
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(_1);
		if (m_basicDCBase._0024TMd() == _1 && configDataCharacterShowInfo != null)
		{
			m_basicDCBase._0024YMd(configDataCharacterShowInfo.SkinId);
			flag = true;
		}
		if (m_basicDCBase._0024vMd() == _1 && configDataCharacterShowInfo != null)
		{
			m_basicDCBase._0024VMd(configDataCharacterShowInfo.SkinId);
			flag = true;
		}
		if (flag)
		{
			ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.HeadIconUpdate, 2);
			objectGameEvent._0024ZGb(0, _0024XdD());
			objectGameEvent._0024ZGb(1, m_basicDCBase._0024WMd());
			m_compEventPipeBase._0024AnD(objectGameEvent);
			_0024lPB("HeadPortraitId={0},CharSkinId={1},CharRarity={2},HeadFrameId={3}", m_basicDCBase._0024TMd(), m_basicDCBase._0024xMd(), m_basicDCBase._0024yMd(), m_basicDCBase._0024zMd());
		}
	}

	private void _0024xLB(int _1)
	{
		if (m_basicDCBase._0024TMd() == _1)
		{
			IStaticActor staticActor = m_compCharacterBase._0024ahD(_1);
			if (staticActor != null)
			{
				m_basicDCBase._0024XMd((int)staticActor._0024IbC());
				ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.HeadIconUpdate, 2);
				objectGameEvent._0024ZGb(0, _0024XdD());
				objectGameEvent._0024ZGb(1, m_basicDCBase._0024WMd());
				m_compEventPipeBase._0024AnD(objectGameEvent);
				_0024lPB("HeadPortraitId={0},CharSkinId={1},CharRarity={2},HeadFrameId={3}", m_basicDCBase._0024TMd(), m_basicDCBase._0024xMd(), m_basicDCBase._0024yMd(), m_basicDCBase._0024zMd());
			}
		}
	}

	protected bool _0024XLB()
	{
		if (_0024yLB())
		{
			return !_0024YLB();
		}
		return false;
	}

	protected bool _0024yLB()
	{
		PlayerLostRewardRetrievalInfo playerLostRewardRetrievalInfo = m_basicDCBase._0024QNd();
		if (playerLostRewardRetrievalInfo == null || playerLostRewardRetrievalInfo.TriggerTime == DateTime.MinValue)
		{
			return false;
		}
		return true;
	}

	protected bool _0024YLB()
	{
		PlayerLostRewardRetrievalInfo playerLostRewardRetrievalInfo = m_basicDCBase._0024QNd();
		DateTime dateTime = _0024Jpd();
		int value = ConfigDataLoader.Instance.GetConfigDataConfigableConst(558).Value;
		if (playerLostRewardRetrievalInfo.TriggerTime.AddHours(value) < dateTime)
		{
			return true;
		}
		return false;
	}

	public void _0024jED(string _1)
	{
		m_platformIdOfGM = _1;
	}

	public int _0024JED()
	{
		return m_basicDCBase._0024SNd();
	}

	public void _0024kED(int _1)
	{
		m_basicDCBase._0024tNd(_1);
	}
}
