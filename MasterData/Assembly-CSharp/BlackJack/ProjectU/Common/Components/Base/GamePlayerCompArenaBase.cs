using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompArenaBase : GamePlayerCompBase, IGamePlayerCompArenaBase, IGamePlayerComp, IGamePlayerArenaBase, ICustomizedProviderForBattle
{
	protected IArenaDataContainerBase m_dcBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompRiftBase m_compRiftBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompEventPipeBase m_compPipeBase;

	protected IGamePlayerCompGuildBase m_compGuildBase;

	protected IGamePlayerCompMissionBase m_compMission;

	protected bool m_isArenaOpened;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	public GamePlayerCompArenaBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "Arena";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024fQB()._0024bqd();
		m_compBasicBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compRiftBase = _0024fQB()._0024ypD<IGamePlayerCompRiftBase>("Rift");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compGuildBase = _0024fQB()._0024ypD<IGamePlayerCompGuildBase>("Guild");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compMission = _0024fQB()._0024ypD<IGamePlayerCompMissionBase>("Mission");
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compBasicBase.EventOnDailyRefresh += () =>
		{
			if (_0024IGD())
			{
				m_dcBase._0024Sse();
				m_dcBase._0024NSe(0);
				ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_ArenaOneTimeGiveTicketsNums;
				int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
				if (m_dcBase._0024LSe() < configDataConfigableConstInt)
				{
					_0024PGD(configDataConfigableConstInt, GameFunctionType.GameFunctionType_ArenaDailyRefresh);
				}
				m_dcBase._0024PSe(0);
				m_dcBase._0024Cte(0);
				m_dcBase._0024DSe(0);
			}
		};
		m_compBasicBase.EventOnWeekRefresh += () =>
		{
		};
		m_compBattleBase._0024Ikd(this);
		m_isArenaOpened = m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_Arena, out var _);
		if (!m_isArenaOpened)
		{
			m_compFuncOpenBase.EventGameFuncOpen += (GameFunctionType gameFunctionType) =>
			{
				// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
				if (gameFunctionType == GameFunctionType.GameFunctionType_Arena)
				{
					m_isArenaOpened = true;
					m_compFuncOpenBase.EventGameFuncOpen -= _0024mlB;
				}
			};
		}
		return true;
	}

	protected void _0024mlB(GameFunctionType _1)
	{
		// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
		if (_1 == GameFunctionType.GameFunctionType_Arena)
		{
			m_isArenaOpened = true;
			m_compFuncOpenBase.EventGameFuncOpen -= _0024mlB;
		}
	}

	public override void _0024DUd(uint _1)
	{
	}

	protected void _0024MlB()
	{
		BattleType battleType = m_compBattleBase._0024iJd();
		if (battleType == BattleType.BattleType_ArenaAttack)
		{
			ArenaBattleInfo arenaBattleInfo = m_dcBase._0024wse();
			if (arenaBattleInfo != null && !(m_compBasicBase._0024NTd() < arenaBattleInfo.ExpiredTime))
			{
				_0024LGD();
			}
		}
	}

	public bool _0024bGD(ArenaDefensiveInfo _1, out int _1)
	{
		if (!_0024IGD())
		{
			_1 = 4501;
			return false;
		}
		if (_1 == null)
		{
			_1 = 4522;
			return false;
		}
		if (!_0024NlB(_1.ArenaBattleId, out _1))
		{
			return false;
		}
		ConfigDataArenaBattleInfo configDataArenaBattleInfo = ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(_1.ArenaBattleId);
		if (!_0024olB(configDataArenaBattleInfo, _1.CharActionInfos, out _1))
		{
			return false;
		}
		if (_1.BattleAssistId > 0)
		{
			List<CharAssistUint> list = new List<CharAssistUint>();
			foreach (ArenaPlayerCharActionInfo charActionInfo in _1.CharActionInfos)
			{
				list.Add(new CharAssistUint
				{
					m_charId = charActionInfo.CharId
				});
			}
			if (!BattleAssistHelper._0024XDb(_1.BattleAssistId, list, out var _))
			{
				_0024hQB("CanSetArenaDefensive failed to active battle assist:{0}", _1.BattleAssistId);
				_1.BattleAssistId = 0;
			}
		}
		_1 = 0;
		return true;
	}

	public List<ArenaBattleReportInfo> _0024BGD()
	{
		return m_dcBase._0024HSe();
	}

	public int _0024cGD()
	{
		return m_dcBase.NextBattleReportIndex;
	}

	public DateTime _0024CGD()
	{
		return m_dcBase._0024dSe();
	}

	public bool _0024nlB(ArenaDefensiveInfo _1, out int _1)
	{
		if (!_0024bGD(_1, out _1))
		{
			return false;
		}
		_0024mGD(_1);
		_1 = 0;
		return true;
	}

	public DateTime _0024dGD()
	{
		return _0024DGD(m_dcBase._0024RSe(), m_dcBase._0024SSe(), m_dcBase._0024tSe());
	}

	public DateTime _0024DGD(int _1, bool _1, int _1)
	{
		if (_1)
		{
			DateTime arenaCirculationStartTime = ConfigDataLoader.Instance.GetArenaCirculationStartTime();
			ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_ArenaCirculationDurationTime;
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
			int num = (_1 + 1) * configDataConfigableConstInt;
			return arenaCirculationStartTime.AddDays(num);
		}
		ConfigDataArenaSeasonInfo configDataArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataArenaSeasonInfo(_1);
		if (configDataArenaSeasonInfo == null)
		{
			_0024HQB("CalcSeasonEndTime find season data failed seasonId:{0}", _1);
			return UnnaturalTimeCalculator._0024vMb(m_compBasicBase._0024NTd().AddDays(60.0));
		}
		DateTime dateTime = m_compBasicBase._0024mID();
		if (dateTime == DateTime.MinValue)
		{
			return UnnaturalTimeCalculator._0024vMb(m_compBasicBase._0024NTd().AddDays(configDataArenaSeasonInfo.EndTimeFromServerCreate));
		}
		return UnnaturalTimeCalculator._0024vMb(dateTime.AddDays(configDataArenaSeasonInfo.EndTimeFromServerCreate));
	}

	private bool _0024NlB(int _1, out int _1)
	{
		if (!m_dcBase._0024qSe().Contains(_1))
		{
			_1 = 4521;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(_1) == null)
		{
			_1 = 1035;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024olB(ConfigDataArenaBattleInfo _1, List<ArenaPlayerCharActionInfo> _1, out int _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1.BattleSceneId);
		if (_1.Count < configDataBattleSceneInfo.DefendTeamFormationMin || _1.Count > configDataBattleSceneInfo.DefendTeamFormationMax)
		{
			_1 = 1036;
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (ArenaPlayerCharActionInfo item in _1)
		{
			IStaticActor staticActor = m_compCharacterBase._0024qmD(item.CharId);
			if (staticActor == null)
			{
				_1 = 3200;
				return false;
			}
			if (item.ActionPositionIndex >= configDataBattleSceneInfo.DefendTeamFormationGrids.Count || item.ActionPositionIndex < 0)
			{
				_1 = 4516;
				return false;
			}
			if (hashSet.Contains(item.CharId))
			{
				_1 = 1088;
				return false;
			}
			if (!staticActor.CanSelectSkills(item.SelectActiveSkills, item.SelectPassiveSkills, _1: true, out _1))
			{
				return false;
			}
			hashSet.Add(item.CharId);
		}
		_1 = 0;
		return true;
	}

	protected void _0024OlB(bool _1, bool _1, ArenaOpponentDifficulty _1, bool _1, List<int> _1, BattleRecord _1, BattleStatisticsInfo _1)
	{
		_0024pGD(-1, GameFunctionType.GameFunctionType_ArenaBattle);
		if (!_1)
		{
			m_dcBase._0024ASe();
		}
		int num = ArenaHelper._0024eDb(_1, _1);
		_0024WGD(num);
		if (_1)
		{
			_0024PlB(_1, _1, _1, _1);
		}
		else
		{
			m_dcBase._0024zse();
		}
		m_compPipeBase._0024QsD(new EnumableGameEvent(GameEventIdDefine.ArenaBattle, _1 ? 1 : 0, _1 ? 1 : 0, 0, 0, 0, 0, _1));
		_0024xlB();
		if ((_1 != null) & _1)
		{
			m_compBattleBase._0024Ckd(BattleType.BattleType_ArenaAttack, _1, _1);
		}
	}

	public void _0024eGD(int _1)
	{
		m_dcBase._0024Wse(_1);
		int num = Enumerable.Count(ConfigDataLoader.Instance.GetAllConfigDataArenaVictoryPointsRewardInfo());
		if (m_dcBase._0024cSe() == num)
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaVictoryPointsRewardMaxVictionaryPoints);
			m_dcBase._0024Rse(-configDataConfigableConstInt);
			m_dcBase._0024tse();
		}
	}

	protected void _0024plB()
	{
		if (_0024IGD())
		{
			m_dcBase._0024Sse();
			m_dcBase._0024NSe(0);
			ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_ArenaOneTimeGiveTicketsNums;
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
			if (m_dcBase._0024LSe() < configDataConfigableConstInt)
			{
				_0024PGD(configDataConfigableConstInt, GameFunctionType.GameFunctionType_ArenaDailyRefresh);
			}
			m_dcBase._0024PSe(0);
			m_dcBase._0024Cte(0);
			m_dcBase._0024DSe(0);
		}
	}

	protected virtual void _0024EGD()
	{
	}

	public ArenaBattleInfo _0024fGD()
	{
		return m_dcBase._0024wse();
	}

	protected void _0024PlB(bool _1, ArenaOpponentDifficulty _1, bool _1, List<int> _1)
	{
		int num = ArenaHelper._0024DDb(_1, _1);
		m_dcBase._0024Rse(num);
		if (_1)
		{
			return;
		}
		m_dcBase._0024bSe();
		m_dcBase._0024Zse();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaAddPlayerExp);
		m_compBasicBase._0024bjD(configDataConfigableConstInt, GameFunctionType.GameFunctionType_ArenaBattle);
		if (_1 != null)
		{
			int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaAddCharacterExp);
			foreach (int item in _1)
			{
				m_compCharacterBase._0024smD(item, configDataConfigableConstInt2, GameFunctionType.GameFunctionType_ArenaBattle);
			}
		}
		ArenaBattleInfo arenaBattleInfo = m_dcBase._0024wse();
		if (arenaBattleInfo != null && arenaBattleInfo.Snapshot.PlayerInfo.UserId == ArenaHelper.FirstRobotUserId)
		{
			m_dcBase._0024qse(_1: true);
		}
	}

	public void _0024qlB(ArenaBattleReportInfo _1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaBattleReportMaxNums);
		byte nextBattleReportIndex = _0024rlB(m_dcBase.NextBattleReportIndex, configDataConfigableConstInt);
		if (m_dcBase._0024ESe() == configDataConfigableConstInt)
		{
			m_dcBase._0024gSe(m_dcBase.NextBattleReportIndex, _1);
		}
		else
		{
			m_dcBase._0024GSe(_1);
		}
		m_dcBase.NextBattleReportIndex = nextBattleReportIndex;
	}

	public void _0024QlB(int _1, ushort _1)
	{
		m_dcBase._0024Xse(_1);
		m_dcBase._0024yse(_1);
	}

	public static byte _0024rlB(byte _1, int _1)
	{
		if (_1 == (byte)(_1 - 1))
		{
			return 0;
		}
		return (byte)(_1 + 1);
	}

	public bool _0024RlB(int _1, out int _1)
	{
		if (!_0024IGD())
		{
			_1 = 4501;
			return false;
		}
		ConfigDataArenaVictoryPointsRewardInfo configDataArenaVictoryPointsRewardInfo = ConfigDataLoader.Instance.GetConfigDataArenaVictoryPointsRewardInfo(_1);
		if (configDataArenaVictoryPointsRewardInfo == null)
		{
			_1 = 4502;
			return false;
		}
		if (m_dcBase._0024Tse(_1))
		{
			_1 = 4503;
			return false;
		}
		if (m_dcBase._0024sse() < configDataArenaVictoryPointsRewardInfo.VictoryPoints)
		{
			_1 = 4504;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected bool _0024slB(out int _1)
	{
		if (!_0024tlB(out _1))
		{
			return false;
		}
		if (m_dcBase._0024wse() == null)
		{
			_1 = 4508;
			return false;
		}
		if (m_dcBase._0024JSe() != 0L)
		{
			_1 = 4509;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected virtual void _0024FGD(bool _1, bool _1)
	{
		m_dcBase._0024use(_1);
		_0024XlB();
		if (!_1)
		{
			ArenaBattleInfo arenaBattleInfo = m_dcBase._0024wse();
			if (arenaBattleInfo != null && _0024SlB(arenaBattleInfo.Snapshot.PlayerInfo.UserId))
			{
				m_compPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.ArenaMysteryBattle, 1));
			}
		}
	}

	private bool _0024SlB(string _1)
	{
		ArenaPlayerSimpleInfo arenaPlayerSimpleInfo = m_dcBase._0024oSe(0);
		if (arenaPlayerSimpleInfo != null)
		{
			return arenaPlayerSimpleInfo.UserId == _1;
		}
		return false;
	}

	public bool _0024tlB(out int _1)
	{
		if (!_0024IGD())
		{
			_1 = 4501;
			return false;
		}
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_ArenaOneTimeAttackUseTicketsNums;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		if (m_dcBase._0024LSe() < configDataConfigableConstInt)
		{
			_1 = 4510;
			return false;
		}
		if (m_compBattleBase._0024ckd())
		{
			_1 = 4505;
			return false;
		}
		if (_0024gGD())
		{
			_1 = 4506;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024TlB(ulong _1, out int _1)
	{
		ArenaBattleReportInfo arenaBattleReportInfo = m_dcBase._0024fSe(_1);
		if (arenaBattleReportInfo == null)
		{
			_1 = 4511;
			return false;
		}
		if (arenaBattleReportInfo.Status == ArenaBattleReportStatus.Attack)
		{
			_1 = 4512;
			return false;
		}
		if (arenaBattleReportInfo.Status == ArenaBattleReportStatus.Revenged || arenaBattleReportInfo.Status == ArenaBattleReportStatus.RevengeDefend)
		{
			_1 = 4513;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaOneTimeAttackUseTicketsNums);
		if (m_dcBase._0024LSe() < configDataConfigableConstInt)
		{
			_1 = 4510;
			return false;
		}
		if (m_compBattleBase._0024ckd())
		{
			_1 = 4505;
			return false;
		}
		if (_0024gGD())
		{
			_1 = 4506;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024ulB(bool _1, bool _1, out int _1)
	{
		if (!_0024IGD())
		{
			_1 = 4501;
			return false;
		}
		if (m_compBattleBase._0024iJd() == BattleType.BattleType_ArenaAttack)
		{
			_1 = 4505;
			return false;
		}
		if (_0024gGD())
		{
			_1 = 4506;
			return false;
		}
		if (!_1)
		{
			ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_ArenaOpponentManualFlushMaxNums;
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
			if (m_dcBase._0024nSe() >= configDataConfigableConstInt)
			{
				_1 = 4518;
				return false;
			}
		}
		if (_1)
		{
			if (_1 && m_compBasicBase._0024NTd() < m_dcBase._0024dSe())
			{
				_1 = 4517;
				return false;
			}
		}
		else
		{
			ConfigableConstId configableConstId2 = ConfigableConstId.ConfigableConstId_ArenaFlushOpponentPrice;
			int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId2);
			if (!m_compBasicBase._0024PjD(CurrencyType.CurrencyType_Crystal, configDataConfigableConstInt2))
			{
				_1 = 6153;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	protected void _0024UlB()
	{
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_ArenaFlushOpponentPrice;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		m_compBasicBase._0024eID(CurrencyType.CurrencyType_Crystal, -configDataConfigableConstInt, GameFunctionType.GameFunctionType_Arena, m_dcBase._0024nSe().ToString());
		int num = m_dcBase._0024nSe();
		m_dcBase._0024NSe(num + 1);
	}

	public bool _0024gGD()
	{
		return _0024VlB(0, m_compBasicBase._0024NTd());
	}

	public void _0024GGD(int _1)
	{
		m_dcBase._0024ate(_1);
	}

	public ArenaBattleReportInfo _0024hGD(ulong _1)
	{
		return m_dcBase._0024fSe(_1);
	}

	protected bool _0024vlB()
	{
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_ArenaRealWeekSettleDeltaTime;
		return _0024VlB(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId), m_compBasicBase._0024NTd());
	}

	public bool _0024HGD()
	{
		DateTime dateTime = m_compBasicBase._0024NTd();
		DateTime dateTime2 = _0024dGD();
		if (dateTime < dateTime2 && dateTime > dateTime2.AddHours(-1.0))
		{
			return true;
		}
		if (!m_dcBase._0024SSe() && m_dcBase._0024RSe() <= 1)
		{
			return false;
		}
		DateTime dateTime3 = _0024iGD();
		if (dateTime >= dateTime3)
		{
			return dateTime < dateTime3.AddHours(1.0);
		}
		return false;
	}

	public DateTime _0024iGD()
	{
		if (m_dcBase._0024SSe())
		{
			DateTime arenaCirculationStartTime = ConfigDataLoader.Instance.GetArenaCirculationStartTime();
			ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_ArenaCirculationDurationTime;
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
			int num = m_dcBase._0024tSe() * configDataConfigableConstInt;
			return arenaCirculationStartTime.AddDays(num);
		}
		int num2 = m_dcBase._0024RSe();
		if (num2 <= 1)
		{
			return m_compBasicBase._0024mID();
		}
		return _0024DGD(num2 - 1, _1: false, 0);
	}

	public static bool _0024VlB(int _1, DateTime _1)
	{
		if (_1.DayOfWeek != DayOfWeek.Sunday)
		{
			return false;
		}
		ConfigDataArenaSettleTimeInfo configDataArenaSettleTimeInfo = ConfigDataLoader.Instance.GetConfigDataArenaSettleTimeInfo(1);
		int relativeSecondsInOneDay = TimeCaculate.GetRelativeSecondsInOneDay(_1);
		if (relativeSecondsInOneDay >= configDataArenaSettleTimeInfo.SettleStartTime + _1)
		{
			return relativeSecondsInOneDay < configDataArenaSettleTimeInfo.SettleEndTime;
		}
		return false;
	}

	public static bool _0024wlB(DateTime _1, DateTime _1, int _1)
	{
		return _1 >= _0024WlB(_1, _1);
	}

	private static DateTime _0024WlB(DateTime _1, int _1)
	{
		int num = 0 - _1.DayOfWeek + 7;
		return TimeCaculate.GetNextFlushTimeFromSpecificTime(_1, _1, num);
	}

	public bool _0024IGD()
	{
		if (m_isArenaOpened)
		{
			return m_dcBase._0024pse();
		}
		return false;
	}

	public void _0024xlB()
	{
		m_dcBase._0024Vse(null);
		m_dcBase._0024kSe(null);
		m_dcBase._0024jSe(0uL);
		m_compBattleBase._0024pJd();
	}

	public ArenaPlayerInfo _0024jGD()
	{
		return m_dcBase._0024ose();
	}

	public bool _0024JGD(out int _1)
	{
		if (!_0024IGD())
		{
			_1 = 4501;
			return false;
		}
		if (_0024vlB())
		{
			_1 = 4506;
			return false;
		}
		if (_0024HGD())
		{
			_1 = 4551;
			return false;
		}
		_1 = 0;
		return true;
	}

	public int _0024kGD()
	{
		return m_dcBase._0024ISe();
	}

	public void _0024KGD(int _1)
	{
		m_dcBase._0024iSe(_1);
	}

	public bool _0024lGD(out int _1)
	{
		if (!m_isArenaOpened)
		{
			_1 = 4501;
			return false;
		}
		if (_0024vlB())
		{
			_1 = 4506;
			return false;
		}
		if (_0024HGD())
		{
			_1 = 4551;
			return false;
		}
		_1 = 0;
		return true;
	}

	public virtual void _0024LGD()
	{
		_0024OlB(_1: false, _1: false, ArenaOpponentDifficulty.Low, _1: false, null, null, null);
	}

	protected void _0024XlB()
	{
		int arenaBattleId = m_dcBase._0024wse().Snapshot.ArenaBattleId;
		int num = (m_dcBase._0024Use() ? 1 : 0);
		int battleSceneId = ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(arenaBattleId).BattleSceneId;
		m_compBattleBase._0024JJd(BattleType.BattleType_ArenaAttack, arenaBattleId, num, battleSceneId);
	}

	public virtual void _0024mGD(ArenaDefensiveInfo _1)
	{
		m_dcBase._0024rse(_1);
	}

	public int _0024MGD()
	{
		return m_dcBase._0024LSe();
	}

	public int _0024nGD()
	{
		return m_dcBase._0024eSe();
	}

	public bool _0024NGD(ulong _1, out int _1)
	{
		if (m_compBattleBase._0024ckd())
		{
			_1 = 4505;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024NTd();
		if (_0024VlB(0, dateTime))
		{
			_1 = 4506;
			return false;
		}
		if (_0024HGD())
		{
			_1 = 4551;
			return false;
		}
		ArenaBattleReportInfo arenaBattleReportInfo = _0024hGD(_1);
		if (arenaBattleReportInfo == null)
		{
			_1 = 4511;
			return false;
		}
		DateTime dateTime2 = UnnaturalTimeCalculator._0024vMb(dateTime);
		if (arenaBattleReportInfo.CreateTime < dateTime2.Ticks)
		{
			_1 = 4555;
			return false;
		}
		if (arenaBattleReportInfo.AttackerInfo.UserId != m_compBasicBase._0024ojD())
		{
			_1 = 4556;
			return false;
		}
		if (arenaBattleReportInfo.DefenderInfo.UserId == ArenaHelper.FirstRobotUserId)
		{
			_1 = 4556;
			return false;
		}
		if (arenaBattleReportInfo.AttackerInfo.GotArenaPoints <= 0)
		{
			_1 = 4557;
			return false;
		}
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_ArenaOneTimeAttackUseTicketsNums;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		if (_0024MGD() < configDataConfigableConstInt)
		{
			_1 = 4510;
			return false;
		}
		configableConstId = ConfigableConstId.ConfigableConstId_ArenaSweepDailyMaxCount;
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		if (_0024nGD() >= configDataConfigableConstInt2)
		{
			_1 = 4558;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(arenaBattleReportInfo.ArenaBattleId) == null)
		{
			_1 = 1035;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024oGD(ulong _1)
	{
		ArenaBattleReportInfo arenaBattleReportInfo = _0024hGD(_1);
		if (arenaBattleReportInfo != null)
		{
			_0024OlB(_1: true, arenaBattleReportInfo.IsAutoBattle, arenaBattleReportInfo.Difficulty, _1: true, null, null, null);
			if (arenaBattleReportInfo.Difficulty == ArenaOpponentDifficulty.Mystical)
			{
				m_compPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.ArenaMysteryBattle, 1));
			}
			int num = _0024nGD();
			m_dcBase._0024DSe(num + 1);
			int num2 = ArenaHelper._0024DDb(arenaBattleReportInfo.IsAutoBattle, arenaBattleReportInfo.Difficulty);
			_0024fQB()._0024zpD().GetOperateLog().OutputArenaFightAttackOperateLog(_1: true, _1, BattleControlType.BattleControlType_Raid, arenaBattleReportInfo.ArenaBattleId, num2, arenaBattleReportInfo.IsAutoBattle, null);
		}
	}

	public bool _0024OGD()
	{
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_ArenaGivenTicketMaxNums;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		return m_dcBase._0024LSe() >= configDataConfigableConstInt;
	}

	public void _0024pGD(int _1, GameFunctionType _1)
	{
		_0024gQB("AddArenaTicket count:{0} causeId:{1}", _1, _1);
		m_dcBase._0024mSe(_1);
		int num = m_dcBase._0024LSe();
		_0024fQB()._0024zpD().GetOperateLog().OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_ArenaTicket, _1, num, _1, null);
	}

	public void _0024PGD(int _1, GameFunctionType _1)
	{
		int num = m_dcBase._0024LSe();
		m_dcBase._0024MSe(_1);
		int num2 = _1 - num;
		_0024fQB()._0024zpD().GetOperateLog().OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_ArenaTicket, num2, _1, _1, null);
	}

	public ArenaBattleInfo _0024qGD()
	{
		return m_dcBase._0024wse();
	}

	public bool _0024QGD()
	{
		return m_dcBase._0024Pse();
	}

	public int _0024rGD()
	{
		return m_dcBase._0024Yse();
	}

	public int _0024RGD()
	{
		return m_dcBase._0024sse();
	}

	public bool _0024sGD(out int _1)
	{
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_ArenaTicketBuyNums;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		int num = m_dcBase._0024pSe();
		if (num >= configDataConfigableConstInt)
		{
			_1 = 4519;
			return false;
		}
		ConfigDataArenaTicketPriceInfo configDataArenaTicketPriceInfo = _0024TGD();
		if (!m_compBasicBase._0024PjD(CurrencyType.CurrencyType_Crystal, configDataArenaTicketPriceInfo.Price))
		{
			_1 = 2008;
			return false;
		}
		m_compBasicBase._0024eID(CurrencyType.CurrencyType_Crystal, -configDataArenaTicketPriceInfo.Price, GameFunctionType.GameFunctionType_BuyArenaTicket, num.ToString());
		_0024pGD(configDataArenaTicketPriceInfo.Count, GameFunctionType.GameFunctionType_BuyArenaTicket);
		m_dcBase._0024PSe(num + 1);
		_1 = 0;
		return true;
	}

	public virtual void _0024SGD(ushort _1)
	{
		m_dcBase._0024yse(_1);
	}

	public ArenaDefensiveInfo _0024tGD()
	{
		throw new NotImplementedException();
	}

	public ConfigDataArenaTicketPriceInfo _0024TGD()
	{
		int num = m_dcBase._0024pSe();
		ConfigDataArenaTicketPriceInfo configDataArenaTicketPriceInfo = ConfigDataLoader.Instance.GetConfigDataArenaTicketPriceInfo(++num);
		if (configDataArenaTicketPriceInfo == null)
		{
			foreach (KeyValuePair<int, ConfigDataArenaTicketPriceInfo> item in ConfigDataLoader.Instance.GetAllConfigDataArenaTicketPriceInfo())
			{
				if (configDataArenaTicketPriceInfo == null || configDataArenaTicketPriceInfo.ID < item.Key)
				{
					configDataArenaTicketPriceInfo = item.Value;
				}
			}
		}
		return configDataArenaTicketPriceInfo;
	}

	public void _0024uGD(int _1, int _1, List<int> _1)
	{
		_0024YlB(_1);
		m_dcBase._0024wSe(_1);
		m_dcBase._0024xSe(_1);
	}

	public void _0024UGD()
	{
		_0024WGD(_0024vGD());
		m_dcBase._0024Dte(0);
	}

	public int _0024vGD()
	{
		return m_dcBase._0024dte();
	}

	public void _0024VGD(int _1)
	{
	}

	public virtual void _0024wGD(int _1)
	{
		m_dcBase._0024bte(_1);
	}

	public bool _0024ylB(int _1, out int _1)
	{
		if (m_dcBase._0024ZSe(_1))
		{
			_1 = 4527;
			return false;
		}
		ConfigDataArenaDefendAchievementInfo configDataArenaDefendAchievementInfo = ConfigDataLoader.Instance.GetConfigDataArenaDefendAchievementInfo(_1);
		if (configDataArenaDefendAchievementInfo == null)
		{
			_1 = 4528;
			return false;
		}
		if (m_dcBase._0024ySe(configDataArenaDefendAchievementInfo.BattleId) < configDataArenaDefendAchievementInfo.DefendSuccessTimes)
		{
			_1 = 4529;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024WGD(int _1)
	{
		int num = m_dcBase._0024TSe();
		int num2 = m_dcBase._0024USe() + _1;
		ConfigDataArenaSeasonInfo configDataArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataArenaSeasonInfo(m_dcBase._0024RSe());
		int num3 = 1000;
		while (num3 > 0)
		{
			num3--;
			ConfigDataArenaSeasonLevelInfo configDataArenaSeasonLevelInfo = configDataArenaSeasonInfo.Level2Infos.get_Item(num);
			if (configDataArenaSeasonLevelInfo.Exp > num2)
			{
				break;
			}
			if (configDataArenaSeasonInfo.Level2Infos.ContainsKey(num + 1))
			{
				num2 -= configDataArenaSeasonLevelInfo.Exp;
				num++;
				continue;
			}
			num2 = configDataArenaSeasonLevelInfo.Exp;
			break;
		}
		m_dcBase._0024uSe(num);
		m_dcBase._0024vSe(num2);
		if (num3 <= 0)
		{
			_0024HQB("GamePlayerCompArenaBase.AddExp loop times overflow");
		}
	}

	protected void _0024YlB(int _1)
	{
		ArenaDefensiveInfo arenaDefensiveInfo = _0024zlB(_1);
		if (arenaDefensiveInfo != null)
		{
			m_dcBase._0024QSe(_1);
			m_dcBase._0024rse(arenaDefensiveInfo);
		}
	}

	protected virtual void _0024xGD(int _1, bool _1, int _1, ArenaSeasonHistoryInfo _1)
	{
		m_dcBase._0024rSe();
		if (m_compBattleBase._0024iJd() == BattleType.BattleType_ArenaAttack)
		{
			_0024xlB();
		}
		m_dcBase._0024sSe(_1, _1, _1);
		ConfigDataArenaSeasonInfo configDataArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataArenaSeasonInfo(_1);
		if (configDataArenaSeasonInfo == null)
		{
			return;
		}
		foreach (int defaultOwnMapId in configDataArenaSeasonInfo.DefaultOwnMapIds)
		{
			m_dcBase._0024QSe(defaultOwnMapId);
			m_dcBase._0024rse(_0024zlB(defaultOwnMapId));
		}
		if (!configDataArenaSeasonInfo.DefaultOwnMapIds.Contains(configDataArenaSeasonInfo.CurMapId))
		{
			m_dcBase._0024QSe(configDataArenaSeasonInfo.CurMapId);
			m_dcBase._0024rse(_0024zlB(configDataArenaSeasonInfo.CurMapId));
		}
		_0024wGD(configDataArenaSeasonInfo.CurMapId);
	}

	public bool _0024XGD(int _1, int _1, out int _1)
	{
		if (!m_dcBase._0024qSe().Contains(_1))
		{
			_1 = 4521;
			return false;
		}
		m_dcBase._0024YSe(_1, _1);
		_1 = 0;
		return true;
	}

	public void _0024yGD(int _1)
	{
		m_dcBase._0024NSe(_1);
	}

	public int _0024YGD()
	{
		return m_dcBase._0024RSe();
	}

	public int _0024zGD()
	{
		return m_dcBase._0024tSe();
	}

	public void _0024ZGD(ArenaBattleReportInfo _1, int _1, ushort _1)
	{
		if (!m_dcBase._0024pse())
		{
			return;
		}
		_0024qlB(_1);
		_0024QlB(_1, _1);
		if (_1.DefenderInfo.UserId == m_compBasicBase._0024ojD())
		{
			int num = m_dcBase._0024dte();
			if (_1.DefenderInfo.GotArenaPoints > 0)
			{
				int num2 = m_dcBase._0024ySe(_1.ArenaBattleId);
				m_dcBase._0024YSe(_1.ArenaBattleId, num2 + 1);
				num += ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaBattleDefendWinExp);
			}
			else
			{
				num += ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaBattleDefendDefeatExp);
			}
			m_dcBase._0024Dte(num);
		}
		m_compPipeBase._0024QsD(new EnumableGameEvent(GameEventIdDefine.ArenaBattlePointsChange));
	}

	public bool _0024ahD(ulong _1, out int _1)
	{
		if (m_dcBase._0024fSe(_1) == null)
		{
			_1 = 4511;
			return false;
		}
		if (!m_compGuildBase._0024qyD())
		{
			_1 = 6105;
			return false;
		}
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_ArenaShareBattleRecordTimesDaily;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		int num = m_dcBase._0024cte();
		if (configDataConfigableConstInt <= num)
		{
			_1 = 4534;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024AhD(ulong _1)
	{
		int num = m_dcBase._0024cte();
		m_dcBase._0024Cte(++num);
	}

	protected ArenaDefensiveInfo _0024zlB(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(_1) == null)
		{
			return null;
		}
		ArenaDefensiveInfo arenaDefensiveInfo = new ArenaDefensiveInfo();
		arenaDefensiveInfo.ArenaBattleId = _1;
		ConfigDataArenaBattleInfo configDataArenaBattleInfo = ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(_1);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataArenaBattleInfo.BattleSceneId);
		List<IStaticActor> list = m_compCharacterBase._0024IMD(configDataBattleSceneInfo.DefendTeamFormationMax);
		int actionPositionIndex = 0;
		foreach (IStaticActor item in list)
		{
			ArenaPlayerCharActionInfo arenaPlayerCharActionInfo = new ArenaPlayerCharActionInfo();
			arenaPlayerCharActionInfo.CharId = item._0024MIC();
			arenaPlayerCharActionInfo.ActionPositionIndex = actionPositionIndex;
			arenaPlayerCharActionInfo.ActionValue = actionPositionIndex++;
			arenaPlayerCharActionInfo.SelectActiveSkills.AddRange(item._0024khC());
			arenaPlayerCharActionInfo.SelectPassiveSkills.AddRange(item._0024NhC());
			arenaDefensiveInfo.CharActionInfos.Add(arenaPlayerCharActionInfo);
		}
		return arenaDefensiveInfo;
	}

	protected List<int> _0024ZlB(int _1)
	{
		List<int> list = new List<int>();
		ConfigDataArenaSeasonInfo configDataArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataArenaSeasonInfo(_1);
		if (configDataArenaSeasonInfo != null)
		{
			int num = m_dcBase._0024TSe();
			List<int> list2 = m_dcBase._0024VSe();
			Dictionary<int, ConfigDataArenaSeasonLevelInfo> level2Infos = configDataArenaSeasonInfo.Level2Infos;
			for (int i = 1; i <= num; i++)
			{
				if (!list2.Contains(i) && level2Infos.TryGetValue(i, out var value) && value.RewardDrop > 0)
				{
					list.Add(value.RewardDrop);
				}
			}
		}
		foreach (KeyValuePair<int, ConfigDataArenaDefendAchievementInfo> item in ConfigDataLoader.Instance.GetAllConfigDataArenaDefendAchievementInfo())
		{
			if (_0024ylB(item.Key, out var _))
			{
				list.Add(item.Value.Reward);
			}
		}
		foreach (ConfigDataMissionInfo item2 in m_compMission._0024Vhe())
		{
			list.Add(item2.DropReward);
		}
		return list;
	}

	private IEnumerable<BattleType> _0024bhD()
	{
		return new List<BattleType> { BattleType.BattleType_ArenaAttack };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Pkd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bhD
		return this._0024bhD();
	}

	private bool _0024BhD(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024qkd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BhD
		return this._0024BhD(_1, out _1);
	}

	private IEnumerable<int> _0024chD(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Qkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $chD
		return this._0024chD(_1);
	}

	private BattleBase _0024ChD(BattleType _1, IPropertiesCalculaterPool _1)
	{
		ArenaBattleInfo arenaBattleInfo = _0024fGD();
		return new Battle4PVEArena(arenaBattleInfo.Snapshot.ArenaBattleId, arenaBattleInfo.IsAutoBattle, _1);
	}

	BattleBase ICustomizedProviderForBattle._0024rkd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ChD
		return this._0024ChD(_1, _1);
	}

	private void _0024dhD(BattleType _1)
	{
		_0024LGD();
	}

	void ICustomizedProviderForBattle._0024Rkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dhD
		this._0024dhD(_1);
	}

	private void _0024DhD(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024skd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DhD
		this._0024DhD(_1, out _1);
	}

	private BattleCamp _0024ehD(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Skd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ehD
		return this._0024ehD(_1);
	}

	private bool _0024EhD(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024tkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $EhD
		return this._0024EhD(_1);
	}

	private bool _0024fhD(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fhD
		return this._0024fhD(_1, _1, out _1);
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024FhD(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FhD
		this._0024FhD(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024ghD(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ghD
		this._0024ghD(_1, ref _1, ref _1, _1);
	}

	private void _0024GhD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GhD
		this._0024GhD(_1, _1, ref _1, ref _1);
	}

	private void _0024hhD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		ArenaBattleInfo arenaBattleInfo = _0024fGD();
		if (arenaBattleInfo != null && arenaBattleInfo.Snapshot.BattleAssistId > 0)
		{
			_1.Add(arenaBattleInfo.Snapshot.BattleAssistId);
		}
	}

	void ICustomizedProviderForBattle._0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hhD
		this._0024hhD(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024HhD(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024wkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HhD
		return this._0024HhD(_1);
	}
}
