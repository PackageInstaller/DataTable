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
		m_dcBase = _0024kPB()._0024yld();
		m_compBasicBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compRiftBase = _0024kPB()._0024ikD<IGamePlayerCompRiftBase>("Rift");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compGuildBase = _0024kPB()._0024ikD<IGamePlayerCompGuildBase>("Guild");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compMission = _0024kPB()._0024ikD<IGamePlayerCompMissionBase>("Mission");
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compBasicBase.EventOnDailyRefresh += () =>
		{
			if (_0024kBD())
			{
				m_dcBase._0024YLe();
				m_dcBase._0024Tme(0);
				ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_ArenaOneTimeGiveTicketsNums;
				int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
				if (m_dcBase._0024Rme() < configDataConfigableConstInt)
				{
					_0024rBD(configDataConfigableConstInt, GameFunctionType.GameFunctionType_ArenaDailyRefresh);
				}
				m_dcBase._0024Vme(0);
				m_dcBase._0024IMe(0);
				m_dcBase._0024Jme(0);
			}
		};
		m_compBasicBase.EventOnWeekRefresh += () =>
		{
		};
		m_compBattleBase._0024gFd(this);
		m_isArenaOpened = m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_Arena, out var _);
		if (!m_isArenaOpened)
		{
			m_compFuncOpenBase.EventGameFuncOpen += (GameFunctionType gameFunctionType) =>
			{
				// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
				if (gameFunctionType == GameFunctionType.GameFunctionType_Arena)
				{
					m_isArenaOpened = true;
					m_compFuncOpenBase.EventGameFuncOpen -= _0024nkB;
				}
			};
		}
		return true;
	}

	protected void _0024nkB(GameFunctionType _1)
	{
		// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
		if (_1 == GameFunctionType.GameFunctionType_Arena)
		{
			m_isArenaOpened = true;
			m_compFuncOpenBase.EventGameFuncOpen -= _0024nkB;
		}
	}

	public override void _0024ZPd(uint _1)
	{
	}

	protected void _0024NkB()
	{
		BattleType battleType = m_compBattleBase._0024gfd();
		if (battleType == BattleType.BattleType_ArenaAttack)
		{
			ArenaBattleInfo arenaBattleInfo = m_dcBase._0024cme();
			if (arenaBattleInfo != null && !(m_compBasicBase._0024Jpd() < arenaBattleInfo.ExpiredTime))
			{
				_0024nBD();
			}
		}
	}

	public bool _0024CBD(ArenaDefensiveInfo _1, out int _1)
	{
		if (!_0024kBD())
		{
			_1 = 4501;
			return false;
		}
		if (_1 == null)
		{
			_1 = 4522;
			return false;
		}
		if (!_0024OkB(_1.ArenaBattleId, out _1))
		{
			return false;
		}
		ConfigDataArenaBattleInfo configDataArenaBattleInfo = ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(_1.ArenaBattleId);
		if (!_0024pkB(configDataArenaBattleInfo, _1.CharActionInfos, out _1))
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
			if (!BattleAssistHelper._0024wDb(_1.BattleAssistId, list, out var _))
			{
				_0024mPB("CanSetArenaDefensive failed to active battle assist:{0}", _1.BattleAssistId);
				_1.BattleAssistId = 0;
			}
		}
		_1 = 0;
		return true;
	}

	public List<ArenaBattleReportInfo> _0024dBD()
	{
		return m_dcBase._0024Nme();
	}

	public int _0024DBD()
	{
		return m_dcBase.NextBattleReportIndex;
	}

	public DateTime _0024eBD()
	{
		return m_dcBase._0024jme();
	}

	public bool _0024okB(ArenaDefensiveInfo _1, out int _1)
	{
		if (!_0024CBD(_1, out _1))
		{
			return false;
		}
		_0024NBD(_1);
		_1 = 0;
		return true;
	}

	public DateTime _0024EBD()
	{
		return _0024fBD(m_dcBase._0024Xme(), m_dcBase._0024Yme(), m_dcBase._0024zme());
	}

	public DateTime _0024fBD(int _1, bool _1, int _1)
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
			_0024MPB("CalcSeasonEndTime find season data failed seasonId:{0}", _1);
			return UnnaturalTimeCalculator._0024RMb(m_compBasicBase._0024Jpd().AddDays(60.0));
		}
		DateTime dateTime = m_compBasicBase._0024NDD();
		if (dateTime == DateTime.MinValue)
		{
			return UnnaturalTimeCalculator._0024RMb(m_compBasicBase._0024Jpd().AddDays(configDataArenaSeasonInfo.EndTimeFromServerCreate));
		}
		return UnnaturalTimeCalculator._0024RMb(dateTime.AddDays(configDataArenaSeasonInfo.EndTimeFromServerCreate));
	}

	private bool _0024OkB(int _1, out int _1)
	{
		if (!m_dcBase._0024wme().Contains(_1))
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

	private bool _0024pkB(ConfigDataArenaBattleInfo _1, List<ArenaPlayerCharActionInfo> _1, out int _1)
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
			IStaticActor staticActor = m_compCharacterBase._0024ahD(item.CharId);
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

	protected void _0024PkB(bool _1, bool _1, ArenaOpponentDifficulty _1, bool _1, List<int> _1, BattleRecord _1, BattleStatisticsInfo _1)
	{
		_0024QBD(-1, GameFunctionType.GameFunctionType_ArenaBattle);
		if (!_1)
		{
			m_dcBase._0024Gme();
		}
		int num = ArenaHelper._0024CDb(_1, _1);
		_0024yBD(num);
		if (_1)
		{
			_0024QkB(_1, _1, _1, _1);
		}
		else
		{
			m_dcBase._0024fme();
		}
		m_compPipeBase._0024AnD(new EnumableGameEvent(GameEventIdDefine.ArenaBattle, _1 ? 1 : 0, _1 ? 1 : 0, 0, 0, 0, 0, _1));
		_0024ykB();
		if ((_1 != null) & _1)
		{
			m_compBattleBase._0024aFd(BattleType.BattleType_ArenaAttack, _1, _1);
		}
	}

	public void _0024FBD(int _1)
	{
		m_dcBase._0024Cme(_1);
		int num = Enumerable.Count(ConfigDataLoader.Instance.GetAllConfigDataArenaVictoryPointsRewardInfo());
		if (m_dcBase._0024ime() == num)
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaVictoryPointsRewardMaxVictionaryPoints);
			m_dcBase._0024XLe(-configDataConfigableConstInt);
			m_dcBase._0024zLe();
		}
	}

	protected void _0024qkB()
	{
		if (_0024kBD())
		{
			m_dcBase._0024YLe();
			m_dcBase._0024Tme(0);
			ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_ArenaOneTimeGiveTicketsNums;
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
			if (m_dcBase._0024Rme() < configDataConfigableConstInt)
			{
				_0024rBD(configDataConfigableConstInt, GameFunctionType.GameFunctionType_ArenaDailyRefresh);
			}
			m_dcBase._0024Vme(0);
			m_dcBase._0024IMe(0);
			m_dcBase._0024Jme(0);
		}
	}

	protected virtual void _0024gBD()
	{
	}

	public ArenaBattleInfo _0024GBD()
	{
		return m_dcBase._0024cme();
	}

	protected void _0024QkB(bool _1, ArenaOpponentDifficulty _1, bool _1, List<int> _1)
	{
		int num = ArenaHelper._0024cDb(_1, _1);
		m_dcBase._0024XLe(num);
		if (_1)
		{
			return;
		}
		m_dcBase._0024hme();
		m_dcBase._0024Fme();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaAddPlayerExp);
		m_compBasicBase._0024CeD(configDataConfigableConstInt, GameFunctionType.GameFunctionType_ArenaBattle);
		if (_1 != null)
		{
			int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaAddCharacterExp);
			foreach (int item in _1)
			{
				m_compCharacterBase._0024chD(item, configDataConfigableConstInt2, GameFunctionType.GameFunctionType_ArenaBattle);
			}
		}
		ArenaBattleInfo arenaBattleInfo = m_dcBase._0024cme();
		if (arenaBattleInfo != null && arenaBattleInfo.Snapshot.PlayerInfo.UserId == ArenaHelper.FirstRobotUserId)
		{
			m_dcBase._0024wLe(_1: true);
		}
	}

	public void _0024rkB(ArenaBattleReportInfo _1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaBattleReportMaxNums);
		byte nextBattleReportIndex = _0024skB(m_dcBase.NextBattleReportIndex, configDataConfigableConstInt);
		if (m_dcBase._0024Kme() == configDataConfigableConstInt)
		{
			m_dcBase._0024mme(m_dcBase.NextBattleReportIndex, _1);
		}
		else
		{
			m_dcBase._0024Mme(_1);
		}
		m_dcBase.NextBattleReportIndex = nextBattleReportIndex;
	}

	public void _0024RkB(int _1, ushort _1)
	{
		m_dcBase._0024Dme(_1);
		m_dcBase._0024eme(_1);
	}

	public static byte _0024skB(byte _1, int _1)
	{
		if (_1 == (byte)(_1 - 1))
		{
			return 0;
		}
		return (byte)(_1 + 1);
	}

	public bool _0024SkB(int _1, out int _1)
	{
		if (!_0024kBD())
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
		if (m_dcBase._0024ZLe(_1))
		{
			_1 = 4503;
			return false;
		}
		if (m_dcBase._0024yLe() < configDataArenaVictoryPointsRewardInfo.VictoryPoints)
		{
			_1 = 4504;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected bool _0024tkB(out int _1)
	{
		if (!_0024ukB(out _1))
		{
			return false;
		}
		if (m_dcBase._0024cme() == null)
		{
			_1 = 4508;
			return false;
		}
		if (m_dcBase._0024Pme() != 0L)
		{
			_1 = 4509;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected virtual void _0024hBD(bool _1, bool _1)
	{
		m_dcBase._0024ame(_1);
		_0024YkB();
		if (!_1)
		{
			ArenaBattleInfo arenaBattleInfo = m_dcBase._0024cme();
			if (arenaBattleInfo != null && _0024TkB(arenaBattleInfo.Snapshot.PlayerInfo.UserId))
			{
				m_compPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.ArenaMysteryBattle, 1));
			}
		}
	}

	private bool _0024TkB(string _1)
	{
		ArenaPlayerSimpleInfo arenaPlayerSimpleInfo = m_dcBase._0024ume(0);
		if (arenaPlayerSimpleInfo != null)
		{
			return arenaPlayerSimpleInfo.UserId == _1;
		}
		return false;
	}

	public bool _0024ukB(out int _1)
	{
		if (!_0024kBD())
		{
			_1 = 4501;
			return false;
		}
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_ArenaOneTimeAttackUseTicketsNums;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		if (m_dcBase._0024Rme() < configDataConfigableConstInt)
		{
			_1 = 4510;
			return false;
		}
		if (m_compBattleBase._0024Zfd())
		{
			_1 = 4505;
			return false;
		}
		if (_0024HBD())
		{
			_1 = 4506;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024UkB(ulong _1, out int _1)
	{
		ArenaBattleReportInfo arenaBattleReportInfo = m_dcBase._0024lme(_1);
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
		if (m_dcBase._0024Rme() < configDataConfigableConstInt)
		{
			_1 = 4510;
			return false;
		}
		if (m_compBattleBase._0024Zfd())
		{
			_1 = 4505;
			return false;
		}
		if (_0024HBD())
		{
			_1 = 4506;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024vkB(bool _1, bool _1, out int _1)
	{
		if (!_0024kBD())
		{
			_1 = 4501;
			return false;
		}
		if (m_compBattleBase._0024gfd() == BattleType.BattleType_ArenaAttack)
		{
			_1 = 4505;
			return false;
		}
		if (_0024HBD())
		{
			_1 = 4506;
			return false;
		}
		if (!_1)
		{
			ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_ArenaOpponentManualFlushMaxNums;
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
			if (m_dcBase._0024tme() >= configDataConfigableConstInt)
			{
				_1 = 4518;
				return false;
			}
		}
		if (_1)
		{
			if (_1 && m_compBasicBase._0024Jpd() < m_dcBase._0024jme())
			{
				_1 = 4517;
				return false;
			}
		}
		else
		{
			ConfigableConstId configableConstId2 = ConfigableConstId.ConfigableConstId_ArenaFlushOpponentPrice;
			int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId2);
			if (!m_compBasicBase._0024reD(CurrencyType.CurrencyType_Crystal, configDataConfigableConstInt2))
			{
				_1 = 6153;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	protected void _0024VkB()
	{
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_ArenaFlushOpponentPrice;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		m_compBasicBase._0024FDD(CurrencyType.CurrencyType_Crystal, -configDataConfigableConstInt, GameFunctionType.GameFunctionType_Arena, m_dcBase._0024tme().ToString());
		int num = m_dcBase._0024tme();
		m_dcBase._0024Tme(num + 1);
	}

	public bool _0024HBD()
	{
		return _0024WkB(0, m_compBasicBase._0024Jpd());
	}

	public void _0024iBD(int _1)
	{
		m_dcBase._0024gMe(_1);
	}

	public ArenaBattleReportInfo _0024IBD(ulong _1)
	{
		return m_dcBase._0024lme(_1);
	}

	protected bool _0024wkB()
	{
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_ArenaRealWeekSettleDeltaTime;
		return _0024WkB(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId), m_compBasicBase._0024Jpd());
	}

	public bool _0024jBD()
	{
		DateTime dateTime = m_compBasicBase._0024Jpd();
		DateTime dateTime2 = _0024EBD();
		if (dateTime < dateTime2 && dateTime > dateTime2.AddHours(-1.0))
		{
			return true;
		}
		if (!m_dcBase._0024Yme() && m_dcBase._0024Xme() <= 1)
		{
			return false;
		}
		DateTime dateTime3 = _0024JBD();
		if (dateTime >= dateTime3)
		{
			return dateTime < dateTime3.AddHours(1.0);
		}
		return false;
	}

	public DateTime _0024JBD()
	{
		if (m_dcBase._0024Yme())
		{
			DateTime arenaCirculationStartTime = ConfigDataLoader.Instance.GetArenaCirculationStartTime();
			ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_ArenaCirculationDurationTime;
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
			int num = m_dcBase._0024zme() * configDataConfigableConstInt;
			return arenaCirculationStartTime.AddDays(num);
		}
		int num2 = m_dcBase._0024Xme();
		if (num2 <= 1)
		{
			return m_compBasicBase._0024NDD();
		}
		return _0024fBD(num2 - 1, _1: false, 0);
	}

	public static bool _0024WkB(int _1, DateTime _1)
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

	public static bool _0024xkB(DateTime _1, DateTime _1, int _1)
	{
		return _1 >= _0024XkB(_1, _1);
	}

	private static DateTime _0024XkB(DateTime _1, int _1)
	{
		int num = 0 - _1.DayOfWeek + 7;
		return TimeCaculate.GetNextFlushTimeFromSpecificTime(_1, _1, num);
	}

	public bool _0024kBD()
	{
		if (m_isArenaOpened)
		{
			return m_dcBase._0024vLe();
		}
		return false;
	}

	public void _0024ykB()
	{
		m_dcBase._0024Bme(null);
		m_dcBase._0024qme(null);
		m_dcBase._0024pme(0uL);
		m_compBattleBase._0024nfd();
	}

	public ArenaPlayerInfo _0024KBD()
	{
		return m_dcBase._0024uLe();
	}

	public bool _0024lBD(out int _1)
	{
		if (!_0024kBD())
		{
			_1 = 4501;
			return false;
		}
		if (_0024wkB())
		{
			_1 = 4506;
			return false;
		}
		if (_0024jBD())
		{
			_1 = 4551;
			return false;
		}
		_1 = 0;
		return true;
	}

	public int _0024LBD()
	{
		return m_dcBase._0024Ome();
	}

	public void _0024mBD(int _1)
	{
		m_dcBase._0024ome(_1);
	}

	public bool _0024MBD(out int _1)
	{
		if (!m_isArenaOpened)
		{
			_1 = 4501;
			return false;
		}
		if (_0024wkB())
		{
			_1 = 4506;
			return false;
		}
		if (_0024jBD())
		{
			_1 = 4551;
			return false;
		}
		_1 = 0;
		return true;
	}

	public virtual void _0024nBD()
	{
		_0024PkB(_1: false, _1: false, ArenaOpponentDifficulty.Low, _1: false, null, null, null);
	}

	protected void _0024YkB()
	{
		int arenaBattleId = m_dcBase._0024cme().Snapshot.ArenaBattleId;
		int num = (m_dcBase._0024Ame() ? 1 : 0);
		int battleSceneId = ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(arenaBattleId).BattleSceneId;
		m_compBattleBase._0024Hfd(BattleType.BattleType_ArenaAttack, arenaBattleId, num, battleSceneId);
	}

	public virtual void _0024NBD(ArenaDefensiveInfo _1)
	{
		m_dcBase._0024xLe(_1);
	}

	public int _0024oBD()
	{
		return m_dcBase._0024Rme();
	}

	public int _0024OBD()
	{
		return m_dcBase._0024kme();
	}

	public bool _0024pBD(ulong _1, out int _1)
	{
		if (m_compBattleBase._0024Zfd())
		{
			_1 = 4505;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024Jpd();
		if (_0024WkB(0, dateTime))
		{
			_1 = 4506;
			return false;
		}
		if (_0024jBD())
		{
			_1 = 4551;
			return false;
		}
		ArenaBattleReportInfo arenaBattleReportInfo = _0024IBD(_1);
		if (arenaBattleReportInfo == null)
		{
			_1 = 4511;
			return false;
		}
		DateTime dateTime2 = UnnaturalTimeCalculator._0024RMb(dateTime);
		if (arenaBattleReportInfo.CreateTime < dateTime2.Ticks)
		{
			_1 = 4555;
			return false;
		}
		if (arenaBattleReportInfo.AttackerInfo.UserId != m_compBasicBase._0024PeD())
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
		if (_0024oBD() < configDataConfigableConstInt)
		{
			_1 = 4510;
			return false;
		}
		configableConstId = ConfigableConstId.ConfigableConstId_ArenaSweepDailyMaxCount;
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		if (_0024OBD() >= configDataConfigableConstInt2)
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

	public void _0024PBD(ulong _1)
	{
		ArenaBattleReportInfo arenaBattleReportInfo = _0024IBD(_1);
		if (arenaBattleReportInfo != null)
		{
			_0024PkB(_1: true, arenaBattleReportInfo.IsAutoBattle, arenaBattleReportInfo.Difficulty, _1: true, null, null, null);
			if (arenaBattleReportInfo.Difficulty == ArenaOpponentDifficulty.Mystical)
			{
				m_compPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.ArenaMysteryBattle, 1));
			}
			int num = _0024OBD();
			m_dcBase._0024Jme(num + 1);
			int num2 = ArenaHelper._0024cDb(arenaBattleReportInfo.IsAutoBattle, arenaBattleReportInfo.Difficulty);
			_0024kPB()._0024jkD().GetOperateLog().OutputArenaFightAttackOperateLog(_1: true, _1, BattleControlType.BattleControlType_Raid, arenaBattleReportInfo.ArenaBattleId, num2, arenaBattleReportInfo.IsAutoBattle, null);
		}
	}

	public bool _0024qBD()
	{
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_ArenaGivenTicketMaxNums;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		return m_dcBase._0024Rme() >= configDataConfigableConstInt;
	}

	public void _0024QBD(int _1, GameFunctionType _1)
	{
		_0024lPB("AddArenaTicket count:{0} causeId:{1}", _1, _1);
		m_dcBase._0024sme(_1);
		int num = m_dcBase._0024Rme();
		_0024kPB()._0024jkD().GetOperateLog().OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_ArenaTicket, _1, num, _1, null);
	}

	public void _0024rBD(int _1, GameFunctionType _1)
	{
		int num = m_dcBase._0024Rme();
		m_dcBase._0024Sme(_1);
		int num2 = _1 - num;
		_0024kPB()._0024jkD().GetOperateLog().OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_ArenaTicket, num2, _1, _1, null);
	}

	public ArenaBattleInfo _0024RBD()
	{
		return m_dcBase._0024cme();
	}

	public bool _0024sBD()
	{
		return m_dcBase._0024VLe();
	}

	public int _0024SBD()
	{
		return m_dcBase._0024Eme();
	}

	public int _0024tBD()
	{
		return m_dcBase._0024yLe();
	}

	public bool _0024TBD(out int _1)
	{
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_ArenaTicketBuyNums;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		int num = m_dcBase._0024vme();
		if (num >= configDataConfigableConstInt)
		{
			_1 = 4519;
			return false;
		}
		ConfigDataArenaTicketPriceInfo configDataArenaTicketPriceInfo = _0024vBD();
		if (!m_compBasicBase._0024reD(CurrencyType.CurrencyType_Crystal, configDataArenaTicketPriceInfo.Price))
		{
			_1 = 2008;
			return false;
		}
		m_compBasicBase._0024FDD(CurrencyType.CurrencyType_Crystal, -configDataArenaTicketPriceInfo.Price, GameFunctionType.GameFunctionType_BuyArenaTicket, num.ToString());
		_0024QBD(configDataArenaTicketPriceInfo.Count, GameFunctionType.GameFunctionType_BuyArenaTicket);
		m_dcBase._0024Vme(num + 1);
		_1 = 0;
		return true;
	}

	public virtual void _0024uBD(ushort _1)
	{
		m_dcBase._0024eme(_1);
	}

	public ArenaDefensiveInfo _0024UBD()
	{
		throw new NotImplementedException();
	}

	public ConfigDataArenaTicketPriceInfo _0024vBD()
	{
		int num = m_dcBase._0024vme();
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

	public void _0024VBD(int _1, int _1, List<int> _1)
	{
		_0024ZkB(_1);
		m_dcBase._0024cMe(_1);
		m_dcBase._0024dMe(_1);
	}

	public void _0024wBD()
	{
		_0024yBD(_0024WBD());
		m_dcBase._0024JMe(0);
	}

	public int _0024WBD()
	{
		return m_dcBase._0024jMe();
	}

	public void _0024xBD(int _1)
	{
	}

	public virtual void _0024XBD(int _1)
	{
		m_dcBase._0024hMe(_1);
	}

	public bool _0024zkB(int _1, out int _1)
	{
		if (m_dcBase._0024FMe(_1))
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
		if (m_dcBase._0024eMe(configDataArenaDefendAchievementInfo.BattleId) < configDataArenaDefendAchievementInfo.DefendSuccessTimes)
		{
			_1 = 4529;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024yBD(int _1)
	{
		int num = m_dcBase._0024Zme();
		int num2 = m_dcBase._0024AMe() + _1;
		ConfigDataArenaSeasonInfo configDataArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataArenaSeasonInfo(m_dcBase._0024Xme());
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
		m_dcBase._0024aMe(num);
		m_dcBase._0024bMe(num2);
		if (num3 <= 0)
		{
			_0024MPB("GamePlayerCompArenaBase.AddExp loop times overflow");
		}
	}

	protected void _0024ZkB(int _1)
	{
		ArenaDefensiveInfo arenaDefensiveInfo = _0024aKB(_1);
		if (arenaDefensiveInfo != null)
		{
			m_dcBase._0024Wme(_1);
			m_dcBase._0024xLe(arenaDefensiveInfo);
		}
	}

	protected virtual void _0024YBD(int _1, bool _1, int _1, ArenaSeasonHistoryInfo _1)
	{
		m_dcBase._0024xme();
		if (m_compBattleBase._0024gfd() == BattleType.BattleType_ArenaAttack)
		{
			_0024ykB();
		}
		m_dcBase._0024yme(_1, _1, _1);
		ConfigDataArenaSeasonInfo configDataArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataArenaSeasonInfo(_1);
		if (configDataArenaSeasonInfo == null)
		{
			return;
		}
		foreach (int defaultOwnMapId in configDataArenaSeasonInfo.DefaultOwnMapIds)
		{
			m_dcBase._0024Wme(defaultOwnMapId);
			m_dcBase._0024xLe(_0024aKB(defaultOwnMapId));
		}
		if (!configDataArenaSeasonInfo.DefaultOwnMapIds.Contains(configDataArenaSeasonInfo.CurMapId))
		{
			m_dcBase._0024Wme(configDataArenaSeasonInfo.CurMapId);
			m_dcBase._0024xLe(_0024aKB(configDataArenaSeasonInfo.CurMapId));
		}
		_0024XBD(configDataArenaSeasonInfo.CurMapId);
	}

	public bool _0024zBD(int _1, int _1, out int _1)
	{
		if (!m_dcBase._0024wme().Contains(_1))
		{
			_1 = 4521;
			return false;
		}
		m_dcBase._0024EMe(_1, _1);
		_1 = 0;
		return true;
	}

	public void _0024ZBD(int _1)
	{
		m_dcBase._0024Tme(_1);
	}

	public int _0024acD()
	{
		return m_dcBase._0024Xme();
	}

	public int _0024AcD()
	{
		return m_dcBase._0024zme();
	}

	public void _0024bcD(ArenaBattleReportInfo _1, int _1, ushort _1)
	{
		if (!m_dcBase._0024vLe())
		{
			return;
		}
		_0024rkB(_1);
		_0024RkB(_1, _1);
		if (_1.DefenderInfo.UserId == m_compBasicBase._0024PeD())
		{
			int num = m_dcBase._0024jMe();
			if (_1.DefenderInfo.GotArenaPoints > 0)
			{
				int num2 = m_dcBase._0024eMe(_1.ArenaBattleId);
				m_dcBase._0024EMe(_1.ArenaBattleId, num2 + 1);
				num += ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaBattleDefendWinExp);
			}
			else
			{
				num += ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaBattleDefendDefeatExp);
			}
			m_dcBase._0024JMe(num);
		}
		m_compPipeBase._0024AnD(new EnumableGameEvent(GameEventIdDefine.ArenaBattlePointsChange));
	}

	public bool _0024BcD(ulong _1, out int _1)
	{
		if (m_dcBase._0024lme(_1) == null)
		{
			_1 = 4511;
			return false;
		}
		if (!m_compGuildBase._0024YSD())
		{
			_1 = 6105;
			return false;
		}
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_ArenaShareBattleRecordTimesDaily;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		int num = m_dcBase._0024iMe();
		if (configDataConfigableConstInt <= num)
		{
			_1 = 4534;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024ccD(ulong _1)
	{
		int num = m_dcBase._0024iMe();
		m_dcBase._0024IMe(++num);
	}

	protected ArenaDefensiveInfo _0024aKB(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(_1) == null)
		{
			return null;
		}
		ArenaDefensiveInfo arenaDefensiveInfo = new ArenaDefensiveInfo();
		arenaDefensiveInfo.ArenaBattleId = _1;
		ConfigDataArenaBattleInfo configDataArenaBattleInfo = ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(_1);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataArenaBattleInfo.BattleSceneId);
		List<IStaticActor> list = m_compCharacterBase._0024ShD(configDataBattleSceneInfo.DefendTeamFormationMax);
		int actionPositionIndex = 0;
		foreach (IStaticActor item in list)
		{
			ArenaPlayerCharActionInfo arenaPlayerCharActionInfo = new ArenaPlayerCharActionInfo();
			arenaPlayerCharActionInfo.CharId = item._0024QeC();
			arenaPlayerCharActionInfo.ActionPositionIndex = actionPositionIndex;
			arenaPlayerCharActionInfo.ActionValue = actionPositionIndex++;
			arenaPlayerCharActionInfo.SelectActiveSkills.AddRange(item._0024OCC());
			arenaPlayerCharActionInfo.SelectPassiveSkills.AddRange(item._0024sCC());
			arenaDefensiveInfo.CharActionInfos.Add(arenaPlayerCharActionInfo);
		}
		return arenaDefensiveInfo;
	}

	protected List<int> _0024AKB(int _1)
	{
		List<int> list = new List<int>();
		ConfigDataArenaSeasonInfo configDataArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataArenaSeasonInfo(_1);
		if (configDataArenaSeasonInfo != null)
		{
			int num = m_dcBase._0024Zme();
			List<int> list2 = m_dcBase._0024BMe();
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
			if (_0024zkB(item.Key, out var _))
			{
				list.Add(item.Value.Reward);
			}
		}
		foreach (ConfigDataMissionInfo item2 in m_compMission._0024Jbe())
		{
			list.Add(item2.DropReward);
		}
		return list;
	}

	private IEnumerable<BattleType> _0024CcD()
	{
		return new List<BattleType> { BattleType.BattleType_ArenaAttack };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024nFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CcD
		return this._0024CcD();
	}

	private bool _0024dcD(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dcD
		return this._0024dcD(_1, out _1);
	}

	private IEnumerable<int> _0024DcD(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DcD
		return this._0024DcD(_1);
	}

	private BattleBase _0024ecD(BattleType _1, IPropertiesCalculaterPool _1)
	{
		ArenaBattleInfo arenaBattleInfo = _0024GBD();
		return new Battle4PVEArena(arenaBattleInfo.Snapshot.ArenaBattleId, arenaBattleInfo.IsAutoBattle, _1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ecD
		return this._0024ecD(_1, _1);
	}

	private void _0024EcD(BattleType _1)
	{
		_0024nBD();
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $EcD
		this._0024EcD(_1);
	}

	private void _0024fcD(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fcD
		this._0024fcD(_1, out _1);
	}

	private BattleCamp _0024FcD(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FcD
		return this._0024FcD(_1);
	}

	private bool _0024gcD(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gcD
		return this._0024gcD(_1);
	}

	private bool _0024GcD(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GcD
		return this._0024GcD(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024hcD(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hcD
		this._0024hcD(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024HcD(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HcD
		this._0024HcD(_1, ref _1, ref _1, _1);
	}

	private void _0024icD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $icD
		this._0024icD(_1, _1, ref _1, ref _1);
	}

	private void _0024IcD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		ArenaBattleInfo arenaBattleInfo = _0024GBD();
		if (arenaBattleInfo != null && arenaBattleInfo.Snapshot.BattleAssistId > 0)
		{
			_1.Add(arenaBattleInfo.Snapshot.BattleAssistId);
		}
	}

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IcD
		this._0024IcD(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024jcD(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jcD
		return this._0024jcD(_1);
	}
}
