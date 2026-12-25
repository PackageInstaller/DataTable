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

	public GamePlayerCompArenaBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		m_dcBase = _0024NrB()._0024drd();
		m_compBasicBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compRiftBase = _0024NrB()._0024aQD<IGamePlayerCompRiftBase>("Rift");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compGuildBase = _0024NrB()._0024aQD<IGamePlayerCompGuildBase>("Guild");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compMission = _0024NrB()._0024aQD<IGamePlayerCompMissionBase>("Mission");
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compBasicBase.EventOnDailyRefresh += () =>
		{
			if (_0024KHD())
			{
				m_dcBase._0024HTe();
				m_dcBase._0024Cue(0);
				ConfigableConstId p2 = ConfigableConstId.ConfigableConstId_ArenaOneTimeGiveTicketsNums;
				int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p2);
				if (m_dcBase._0024Aue() < configDataConfigableConstInt)
				{
					_0024RHD(configDataConfigableConstInt, GameFunctionType.GameFunctionType_ArenaDailyRefresh);
				}
				m_dcBase._0024Eue(0);
				m_dcBase._0024Rue(0);
				m_dcBase._0024STe(0);
			}
		};
		m_compBasicBase.EventOnWeekRefresh += () =>
		{
		};
		m_compBattleBase._0024Kld(this);
		m_isArenaOpened = m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_Arena, out var _);
		if (!m_isArenaOpened)
		{
			m_compFuncOpenBase.EventGameFuncOpen += (GameFunctionType gameFunctionType) =>
			{
				// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
				if (gameFunctionType == GameFunctionType.GameFunctionType_Arena)
				{
					m_isArenaOpened = true;
					m_compFuncOpenBase.EventGameFuncOpen -= _0024ULB;
				}
			};
		}
		return true;
	}

	protected void _0024ULB(GameFunctionType p1)
	{
		// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
		if (p1 == GameFunctionType.GameFunctionType_Arena)
		{
			m_isArenaOpened = true;
			m_compFuncOpenBase.EventGameFuncOpen -= _0024ULB;
		}
	}

	public override void _0024FVd(uint p1)
	{
	}

	protected void _0024vLB()
	{
		BattleType battleType = m_compBattleBase._0024kKd();
		if (battleType == BattleType.BattleType_ArenaAttack)
		{
			ArenaBattleInfo arenaBattleInfo = m_dcBase._0024lTe();
			if (arenaBattleInfo != null && !(m_compBasicBase._0024PUd() < arenaBattleInfo.ExpiredTime))
			{
				_0024NHD();
			}
		}
	}

	public bool _0024dHD(ArenaDefensiveInfo p1, out int p2)
	{
		if (!_0024KHD())
		{
			p2 = 4501;
			return false;
		}
		if (p1 == null)
		{
			p2 = 4522;
			return false;
		}
		if (!_0024wLB(p1.ArenaBattleId, out p2))
		{
			return false;
		}
		ConfigDataArenaBattleInfo configDataArenaBattleInfo = ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(p1.ArenaBattleId);
		if (!_0024WLB(configDataArenaBattleInfo, p1.CharActionInfos, out p2))
		{
			return false;
		}
		if (p1.BattleAssistId > 0)
		{
			List<CharAssistUint> list = new List<CharAssistUint>();
			foreach (ArenaPlayerCharActionInfo charActionInfo in p1.CharActionInfos)
			{
				list.Add(new CharAssistUint
				{
					m_charId = charActionInfo.CharId
				});
			}
			if (!BattleAssistHelper._0024dEb(p1.BattleAssistId, list, out var _))
			{
				_0024PrB("CanSetArenaDefensive failed to active battle assist:{0}", p1.BattleAssistId);
				p1.BattleAssistId = 0;
			}
		}
		p2 = 0;
		return true;
	}

	public List<ArenaBattleReportInfo> _0024DHD()
	{
		return m_dcBase._0024WTe();
	}

	public int _0024eHD()
	{
		return m_dcBase.NextBattleReportIndex;
	}

	public DateTime _0024EHD()
	{
		return m_dcBase._0024sTe();
	}

	public bool _0024VLB(ArenaDefensiveInfo p1, out int p2)
	{
		if (!_0024dHD(p1, out p2))
		{
			return false;
		}
		_0024oHD(p1);
		p2 = 0;
		return true;
	}

	public DateTime _0024fHD()
	{
		return _0024FHD(m_dcBase._0024Gue(), m_dcBase._0024Hue(), m_dcBase._0024iue());
	}

	public DateTime _0024FHD(int p1, bool p2, int p3)
	{
		if (p2)
		{
			DateTime arenaCirculationStartTime = ConfigDataLoader.Instance.GetArenaCirculationStartTime();
			ConfigableConstId p4 = ConfigableConstId.ConfigableConstId_ArenaCirculationDurationTime;
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p4);
			int num = (p3 + 1) * configDataConfigableConstInt;
			return arenaCirculationStartTime.AddDays(num);
		}
		ConfigDataArenaSeasonInfo configDataArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataArenaSeasonInfo(p1);
		if (configDataArenaSeasonInfo == null)
		{
			_0024qrB("CalcSeasonEndTime find season data failed seasonId:{0}", p1);
			return UnnaturalTimeCalculator._0024bNb(m_compBasicBase._0024PUd().AddDays(60.0));
		}
		DateTime dateTime = m_compBasicBase._0024oJD();
		if (dateTime == DateTime.MinValue)
		{
			return UnnaturalTimeCalculator._0024bNb(m_compBasicBase._0024PUd().AddDays(configDataArenaSeasonInfo.EndTimeFromServerCreate));
		}
		return UnnaturalTimeCalculator._0024bNb(dateTime.AddDays(configDataArenaSeasonInfo.EndTimeFromServerCreate));
	}

	private bool _0024wLB(int p1, out int p2)
	{
		if (!m_dcBase._0024fue().Contains(p1))
		{
			p2 = 4521;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(p1) == null)
		{
			p2 = 1035;
			return false;
		}
		p2 = 0;
		return true;
	}

	private bool _0024WLB(ConfigDataArenaBattleInfo p1, List<ArenaPlayerCharActionInfo> p2, out int p3)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1.BattleSceneId);
		if (p2.Count < configDataBattleSceneInfo.DefendTeamFormationMin || p2.Count > configDataBattleSceneInfo.DefendTeamFormationMax)
		{
			p3 = 1036;
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (ArenaPlayerCharActionInfo item in p2)
		{
			IStaticActor staticActor = m_compCharacterBase._0024snD(item.CharId);
			if (staticActor == null)
			{
				p3 = 3200;
				return false;
			}
			if (item.ActionPositionIndex >= configDataBattleSceneInfo.DefendTeamFormationGrids.Count || item.ActionPositionIndex < 0)
			{
				p3 = 4516;
				return false;
			}
			if (hashSet.Contains(item.CharId))
			{
				p3 = 1088;
				return false;
			}
			if (!staticActor.CanSelectSkills(item.SelectActiveSkills, item.SelectPassiveSkills, p4: true, out p3))
			{
				return false;
			}
			hashSet.Add(item.CharId);
		}
		p3 = 0;
		return true;
	}

	protected void _0024xLB(bool p1, bool p2, ArenaOpponentDifficulty p3, bool p4, List<int> p5, BattleRecord p6, BattleStatisticsInfo p7)
	{
		_0024rHD(-1, GameFunctionType.GameFunctionType_ArenaBattle);
		if (!p4)
		{
			m_dcBase._0024PTe();
		}
		int p8 = ArenaHelper._0024Jeb(p1, p3);
		_0024YHD(p8);
		if (p1)
		{
			_0024yLB(p2, p3, p4, p5);
		}
		else
		{
			m_dcBase._0024oTe();
		}
		m_compPipeBase._0024StD(new EnumableGameEvent(GameEventIdDefine.ArenaBattle, p1 ? 1 : 0, p4 ? 1 : 0, 0, 0, 0, 0, p5));
		_0024FmB();
		if ((p6 != null) & p1)
		{
			m_compBattleBase._0024Eld(BattleType.BattleType_ArenaAttack, p6, p7);
		}
	}

	public void _0024gHD(int p1)
	{
		m_dcBase._0024LTe(p1);
		int num = Enumerable.Count(ConfigDataLoader.Instance.GetAllConfigDataArenaVictoryPointsRewardInfo());
		if (m_dcBase._0024rTe() == num)
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaVictoryPointsRewardMaxVictionaryPoints);
			m_dcBase._0024GTe(-configDataConfigableConstInt);
			m_dcBase._0024iTe();
		}
	}

	protected void _0024XLB()
	{
		if (_0024KHD())
		{
			m_dcBase._0024HTe();
			m_dcBase._0024Cue(0);
			ConfigableConstId p = ConfigableConstId.ConfigableConstId_ArenaOneTimeGiveTicketsNums;
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p);
			if (m_dcBase._0024Aue() < configDataConfigableConstInt)
			{
				_0024RHD(configDataConfigableConstInt, GameFunctionType.GameFunctionType_ArenaDailyRefresh);
			}
			m_dcBase._0024Eue(0);
			m_dcBase._0024Rue(0);
			m_dcBase._0024STe(0);
		}
	}

	protected virtual void _0024GHD()
	{
	}

	public ArenaBattleInfo _0024hHD()
	{
		return m_dcBase._0024lTe();
	}

	protected void _0024yLB(bool p1, ArenaOpponentDifficulty p2, bool p3, List<int> p4)
	{
		int p5 = ArenaHelper._0024jeb(p1, p2);
		m_dcBase._0024GTe(p5);
		if (p3)
		{
			return;
		}
		m_dcBase._0024qTe();
		m_dcBase._0024OTe();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaAddPlayerExp);
		m_compBasicBase._0024dkD(configDataConfigableConstInt, GameFunctionType.GameFunctionType_ArenaBattle);
		if (p4 != null)
		{
			int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaAddCharacterExp);
			foreach (int item in p4)
			{
				m_compCharacterBase._0024unD(item, configDataConfigableConstInt2, GameFunctionType.GameFunctionType_ArenaBattle);
			}
		}
		ArenaBattleInfo arenaBattleInfo = m_dcBase._0024lTe();
		if (arenaBattleInfo != null && arenaBattleInfo.Snapshot.PlayerInfo.UserId == ArenaHelper.FirstRobotUserId)
		{
			m_dcBase._0024fTe(p1: true);
		}
	}

	public void _0024YLB(ArenaBattleReportInfo p1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaBattleReportMaxNums);
		byte nextBattleReportIndex = _0024ZLB(m_dcBase.NextBattleReportIndex, configDataConfigableConstInt);
		if (m_dcBase._0024TTe() == configDataConfigableConstInt)
		{
			m_dcBase._0024vTe(m_dcBase.NextBattleReportIndex, p1);
		}
		else
		{
			m_dcBase._0024VTe(p1);
		}
		m_dcBase.NextBattleReportIndex = nextBattleReportIndex;
	}

	public void _0024zLB(int p1, ushort p2)
	{
		m_dcBase._0024MTe(p1);
		m_dcBase._0024nTe(p2);
	}

	public static byte _0024ZLB(byte p1, int p2)
	{
		if (p1 == (byte)(p2 - 1))
		{
			return 0;
		}
		return (byte)(p1 + 1);
	}

	public bool _0024amB(int p1, out int p2)
	{
		if (!_0024KHD())
		{
			p2 = 4501;
			return false;
		}
		ConfigDataArenaVictoryPointsRewardInfo configDataArenaVictoryPointsRewardInfo = ConfigDataLoader.Instance.GetConfigDataArenaVictoryPointsRewardInfo(p1);
		if (configDataArenaVictoryPointsRewardInfo == null)
		{
			p2 = 4502;
			return false;
		}
		if (m_dcBase._0024ITe(p1))
		{
			p2 = 4503;
			return false;
		}
		if (m_dcBase._0024hTe() < configDataArenaVictoryPointsRewardInfo.VictoryPoints)
		{
			p2 = 4504;
			return false;
		}
		p2 = 0;
		return true;
	}

	protected bool _0024AmB(out int p1)
	{
		if (!_0024BmB(out p1))
		{
			return false;
		}
		if (m_dcBase._0024lTe() == null)
		{
			p1 = 4508;
			return false;
		}
		if (m_dcBase._0024YTe() != 0L)
		{
			p1 = 4509;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p1 = 8946;
			return false;
		}
		p1 = 0;
		return true;
	}

	protected virtual void _0024HHD(bool p1, bool p2)
	{
		m_dcBase._0024jTe(p1);
		_0024gmB();
		if (!p2)
		{
			ArenaBattleInfo arenaBattleInfo = m_dcBase._0024lTe();
			if (arenaBattleInfo != null && _0024bmB(arenaBattleInfo.Snapshot.PlayerInfo.UserId))
			{
				m_compPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.ArenaMysteryBattle, 1));
			}
		}
	}

	private bool _0024bmB(string p1)
	{
		ArenaPlayerSimpleInfo arenaPlayerSimpleInfo = m_dcBase._0024due(0);
		if (arenaPlayerSimpleInfo != null)
		{
			return arenaPlayerSimpleInfo.UserId == p1;
		}
		return false;
	}

	public bool _0024BmB(out int p1)
	{
		if (!_0024KHD())
		{
			p1 = 4501;
			return false;
		}
		ConfigableConstId p2 = ConfigableConstId.ConfigableConstId_ArenaOneTimeAttackUseTicketsNums;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p2);
		if (m_dcBase._0024Aue() < configDataConfigableConstInt)
		{
			p1 = 4510;
			return false;
		}
		if (m_compBattleBase._0024eld())
		{
			p1 = 4505;
			return false;
		}
		if (_0024iHD())
		{
			p1 = 4506;
			return false;
		}
		p1 = 0;
		return true;
	}

	public bool _0024cmB(ulong p1, out int p2)
	{
		ArenaBattleReportInfo arenaBattleReportInfo = m_dcBase._0024uTe(p1);
		if (arenaBattleReportInfo == null)
		{
			p2 = 4511;
			return false;
		}
		if (arenaBattleReportInfo.Status == ArenaBattleReportStatus.Attack)
		{
			p2 = 4512;
			return false;
		}
		if (arenaBattleReportInfo.Status == ArenaBattleReportStatus.Revenged || arenaBattleReportInfo.Status == ArenaBattleReportStatus.RevengeDefend)
		{
			p2 = 4513;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaOneTimeAttackUseTicketsNums);
		if (m_dcBase._0024Aue() < configDataConfigableConstInt)
		{
			p2 = 4510;
			return false;
		}
		if (m_compBattleBase._0024eld())
		{
			p2 = 4505;
			return false;
		}
		if (_0024iHD())
		{
			p2 = 4506;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p2 = 8946;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024CmB(bool p1, bool p2, out int p3)
	{
		if (!_0024KHD())
		{
			p3 = 4501;
			return false;
		}
		if (m_compBattleBase._0024kKd() == BattleType.BattleType_ArenaAttack)
		{
			p3 = 4505;
			return false;
		}
		if (_0024iHD())
		{
			p3 = 4506;
			return false;
		}
		if (!p1)
		{
			ConfigableConstId p4 = ConfigableConstId.ConfigableConstId_ArenaOpponentManualFlushMaxNums;
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p4);
			if (m_dcBase._0024cue() >= configDataConfigableConstInt)
			{
				p3 = 4518;
				return false;
			}
		}
		if (p1)
		{
			if (p2 && m_compBasicBase._0024PUd() < m_dcBase._0024sTe())
			{
				p3 = 4517;
				return false;
			}
		}
		else
		{
			ConfigableConstId p5 = ConfigableConstId.ConfigableConstId_ArenaFlushOpponentPrice;
			int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p5);
			if (!m_compBasicBase._0024RkD(CurrencyType.CurrencyType_Crystal, configDataConfigableConstInt2))
			{
				p3 = 6153;
				return false;
			}
		}
		p3 = 0;
		return true;
	}

	protected void _0024dmB()
	{
		ConfigableConstId p = ConfigableConstId.ConfigableConstId_ArenaFlushOpponentPrice;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p);
		m_compBasicBase._0024gJD(CurrencyType.CurrencyType_Crystal, -configDataConfigableConstInt, GameFunctionType.GameFunctionType_Arena, m_dcBase._0024cue().ToString());
		int num = m_dcBase._0024cue();
		m_dcBase._0024Cue(num + 1);
	}

	public bool _0024iHD()
	{
		return _0024emB(0, m_compBasicBase._0024PUd());
	}

	public void _0024IHD(int p1)
	{
		m_dcBase._0024pue(p1);
	}

	public ArenaBattleReportInfo _0024jHD(ulong p1)
	{
		return m_dcBase._0024uTe(p1);
	}

	protected bool _0024DmB()
	{
		ConfigableConstId p = ConfigableConstId.ConfigableConstId_ArenaRealWeekSettleDeltaTime;
		return _0024emB(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p), m_compBasicBase._0024PUd());
	}

	public bool _0024JHD()
	{
		DateTime dateTime = m_compBasicBase._0024PUd();
		DateTime dateTime2 = _0024fHD();
		if (dateTime < dateTime2 && dateTime > dateTime2.AddHours(-1.0))
		{
			return true;
		}
		if (!m_dcBase._0024Hue() && m_dcBase._0024Gue() <= 1)
		{
			return false;
		}
		DateTime dateTime3 = _0024kHD();
		if (dateTime >= dateTime3)
		{
			return dateTime < dateTime3.AddHours(1.0);
		}
		return false;
	}

	public DateTime _0024kHD()
	{
		if (m_dcBase._0024Hue())
		{
			DateTime arenaCirculationStartTime = ConfigDataLoader.Instance.GetArenaCirculationStartTime();
			ConfigableConstId p = ConfigableConstId.ConfigableConstId_ArenaCirculationDurationTime;
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p);
			int num = m_dcBase._0024iue() * configDataConfigableConstInt;
			return arenaCirculationStartTime.AddDays(num);
		}
		int num2 = m_dcBase._0024Gue();
		if (num2 <= 1)
		{
			return m_compBasicBase._0024oJD();
		}
		return _0024FHD(num2 - 1, p2: false, 0);
	}

	public static bool _0024emB(int p1, DateTime p2)
	{
		if (p2.DayOfWeek != DayOfWeek.Sunday)
		{
			return false;
		}
		ConfigDataArenaSettleTimeInfo configDataArenaSettleTimeInfo = ConfigDataLoader.Instance.GetConfigDataArenaSettleTimeInfo(1);
		int relativeSecondsInOneDay = TimeCaculate.GetRelativeSecondsInOneDay(p2);
		if (relativeSecondsInOneDay >= configDataArenaSettleTimeInfo.SettleStartTime + p1)
		{
			return relativeSecondsInOneDay < configDataArenaSettleTimeInfo.SettleEndTime;
		}
		return false;
	}

	public static bool _0024EmB(DateTime p1, DateTime p2, int p3)
	{
		return p1 >= _0024fmB(p2, p3);
	}

	private static DateTime _0024fmB(DateTime p1, int p2)
	{
		int p3 = 0 - p1.DayOfWeek + 7;
		return TimeCaculate.GetNextFlushTimeFromSpecificTime(p1, p2, p3);
	}

	public bool _0024KHD()
	{
		if (m_isArenaOpened)
		{
			return m_dcBase._0024eTe();
		}
		return false;
	}

	public void _0024FmB()
	{
		m_dcBase._0024KTe(null);
		m_dcBase._0024zTe(null);
		m_dcBase._0024yTe(0uL);
		m_compBattleBase._0024rKd();
	}

	public ArenaPlayerInfo _0024lHD()
	{
		return m_dcBase._0024dTe();
	}

	public bool _0024LHD(out int p1)
	{
		if (!_0024KHD())
		{
			p1 = 4501;
			return false;
		}
		if (_0024DmB())
		{
			p1 = 4506;
			return false;
		}
		if (_0024JHD())
		{
			p1 = 4551;
			return false;
		}
		p1 = 0;
		return true;
	}

	public int _0024mHD()
	{
		return m_dcBase._0024XTe();
	}

	public void _0024MHD(int p1)
	{
		m_dcBase._0024xTe(p1);
	}

	public bool _0024nHD(out int p1)
	{
		if (!m_isArenaOpened)
		{
			p1 = 4501;
			return false;
		}
		if (_0024DmB())
		{
			p1 = 4506;
			return false;
		}
		if (_0024JHD())
		{
			p1 = 4551;
			return false;
		}
		p1 = 0;
		return true;
	}

	public virtual void _0024NHD()
	{
		_0024xLB(p1: false, p2: false, ArenaOpponentDifficulty.Low, p4: false, null, null, null);
	}

	protected void _0024gmB()
	{
		int arenaBattleId = m_dcBase._0024lTe().Snapshot.ArenaBattleId;
		int num = (m_dcBase._0024JTe() ? 1 : 0);
		int battleSceneId = ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(arenaBattleId).BattleSceneId;
		m_compBattleBase._0024LKd(BattleType.BattleType_ArenaAttack, arenaBattleId, num, battleSceneId);
	}

	public virtual void _0024oHD(ArenaDefensiveInfo p1)
	{
		m_dcBase._0024gTe(p1);
	}

	public int _0024OHD()
	{
		return m_dcBase._0024Aue();
	}

	public int _0024pHD()
	{
		return m_dcBase._0024tTe();
	}

	public bool _0024PHD(ulong p1, out int p2)
	{
		if (m_compBattleBase._0024eld())
		{
			p2 = 4505;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p2 = 8946;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024PUd();
		if (_0024emB(0, dateTime))
		{
			p2 = 4506;
			return false;
		}
		if (_0024JHD())
		{
			p2 = 4551;
			return false;
		}
		ArenaBattleReportInfo arenaBattleReportInfo = _0024jHD(p1);
		if (arenaBattleReportInfo == null)
		{
			p2 = 4511;
			return false;
		}
		DateTime dateTime2 = UnnaturalTimeCalculator._0024bNb(dateTime);
		if (arenaBattleReportInfo.CreateTime < dateTime2.Ticks)
		{
			p2 = 4555;
			return false;
		}
		if (arenaBattleReportInfo.AttackerInfo.UserId != m_compBasicBase._0024qkD())
		{
			p2 = 4556;
			return false;
		}
		if (arenaBattleReportInfo.DefenderInfo.UserId == ArenaHelper.FirstRobotUserId)
		{
			p2 = 4556;
			return false;
		}
		if (arenaBattleReportInfo.AttackerInfo.GotArenaPoints <= 0)
		{
			p2 = 4557;
			return false;
		}
		ConfigableConstId p3 = ConfigableConstId.ConfigableConstId_ArenaOneTimeAttackUseTicketsNums;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p3);
		if (_0024OHD() < configDataConfigableConstInt)
		{
			p2 = 4510;
			return false;
		}
		p3 = ConfigableConstId.ConfigableConstId_ArenaSweepDailyMaxCount;
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p3);
		if (_0024pHD() >= configDataConfigableConstInt2)
		{
			p2 = 4558;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(arenaBattleReportInfo.ArenaBattleId) == null)
		{
			p2 = 1035;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024qHD(ulong p1)
	{
		ArenaBattleReportInfo arenaBattleReportInfo = _0024jHD(p1);
		if (arenaBattleReportInfo != null)
		{
			_0024xLB(p1: true, arenaBattleReportInfo.IsAutoBattle, arenaBattleReportInfo.Difficulty, p4: true, null, null, null);
			if (arenaBattleReportInfo.Difficulty == ArenaOpponentDifficulty.Mystical)
			{
				m_compPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.ArenaMysteryBattle, 1));
			}
			int num = _0024pHD();
			m_dcBase._0024STe(num + 1);
			int p2 = ArenaHelper._0024jeb(arenaBattleReportInfo.IsAutoBattle, arenaBattleReportInfo.Difficulty);
			_0024NrB()._0024bQD().GetOperateLog().OutputArenaFightAttackOperateLog(p1: true, p1, BattleControlType.BattleControlType_Raid, arenaBattleReportInfo.ArenaBattleId, p2, arenaBattleReportInfo.IsAutoBattle, null);
		}
	}

	public bool _0024QHD()
	{
		ConfigableConstId p = ConfigableConstId.ConfigableConstId_ArenaGivenTicketMaxNums;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p);
		return m_dcBase._0024Aue() >= configDataConfigableConstInt;
	}

	public void _0024rHD(int p1, GameFunctionType p2)
	{
		_0024OrB("AddArenaTicket count:{0} causeId:{1}", p1, p2);
		m_dcBase._0024bue(p1);
		int num = m_dcBase._0024Aue();
		_0024NrB()._0024bQD().GetOperateLog().OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_ArenaTicket, p1, num, p2, null);
	}

	public void _0024RHD(int p1, GameFunctionType p2)
	{
		int num = m_dcBase._0024Aue();
		m_dcBase._0024Bue(p1);
		int num2 = p1 - num;
		_0024NrB()._0024bQD().GetOperateLog().OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_ArenaTicket, num2, p1, p2, null);
	}

	public ArenaBattleInfo _0024sHD()
	{
		return m_dcBase._0024lTe();
	}

	public bool _0024SHD()
	{
		return m_dcBase._0024ETe();
	}

	public int _0024tHD()
	{
		return m_dcBase._0024NTe();
	}

	public int _0024THD()
	{
		return m_dcBase._0024hTe();
	}

	public bool _0024uHD(out int p1)
	{
		ConfigableConstId p2 = ConfigableConstId.ConfigableConstId_ArenaTicketBuyNums;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p2);
		int num = m_dcBase._0024eue();
		if (num >= configDataConfigableConstInt)
		{
			p1 = 4519;
			return false;
		}
		ConfigDataArenaTicketPriceInfo configDataArenaTicketPriceInfo = _0024VHD();
		if (!m_compBasicBase._0024RkD(CurrencyType.CurrencyType_Crystal, configDataArenaTicketPriceInfo.Price))
		{
			p1 = 2008;
			return false;
		}
		m_compBasicBase._0024gJD(CurrencyType.CurrencyType_Crystal, -configDataArenaTicketPriceInfo.Price, GameFunctionType.GameFunctionType_BuyArenaTicket, num.ToString());
		_0024rHD(configDataArenaTicketPriceInfo.Count, GameFunctionType.GameFunctionType_BuyArenaTicket);
		m_dcBase._0024Eue(num + 1);
		p1 = 0;
		return true;
	}

	public virtual void _0024UHD(ushort p1)
	{
		m_dcBase._0024nTe(p1);
	}

	public ArenaDefensiveInfo _0024vHD()
	{
		throw new NotImplementedException();
	}

	public ConfigDataArenaTicketPriceInfo _0024VHD()
	{
		int num = m_dcBase._0024eue();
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

	public void _0024wHD(int p1, int p2, List<int> p3)
	{
		_0024hmB(p2);
		m_dcBase._0024lue(p1);
		m_dcBase._0024mue(p3);
	}

	public void _0024WHD()
	{
		_0024YHD(_0024xHD());
		m_dcBase._0024Sue(0);
	}

	public int _0024xHD()
	{
		return m_dcBase._0024sue();
	}

	public void _0024XHD(int p1)
	{
	}

	public virtual void _0024yHD(int p1)
	{
		m_dcBase._0024que(p1);
	}

	public bool _0024GmB(int p1, out int p2)
	{
		if (m_dcBase._0024Oue(p1))
		{
			p2 = 4527;
			return false;
		}
		ConfigDataArenaDefendAchievementInfo configDataArenaDefendAchievementInfo = ConfigDataLoader.Instance.GetConfigDataArenaDefendAchievementInfo(p1);
		if (configDataArenaDefendAchievementInfo == null)
		{
			p2 = 4528;
			return false;
		}
		if (m_dcBase._0024nue(configDataArenaDefendAchievementInfo.BattleId) < configDataArenaDefendAchievementInfo.DefendSuccessTimes)
		{
			p2 = 4529;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024YHD(int p1)
	{
		int num = m_dcBase._0024Iue();
		int num2 = m_dcBase._0024Jue() + p1;
		ConfigDataArenaSeasonInfo configDataArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataArenaSeasonInfo(m_dcBase._0024Gue());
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
		m_dcBase._0024jue(num);
		m_dcBase._0024kue(num2);
		if (num3 <= 0)
		{
			_0024qrB("GamePlayerCompArenaBase.AddExp loop times overflow");
		}
	}

	protected void _0024hmB(int p1)
	{
		ArenaDefensiveInfo arenaDefensiveInfo = _0024HmB(p1);
		if (arenaDefensiveInfo != null)
		{
			m_dcBase._0024Fue(p1);
			m_dcBase._0024gTe(arenaDefensiveInfo);
		}
	}

	protected virtual void _0024zHD(int p1, bool p2, int p3, ArenaSeasonHistoryInfo p4)
	{
		m_dcBase._0024gue();
		if (m_compBattleBase._0024kKd() == BattleType.BattleType_ArenaAttack)
		{
			_0024FmB();
		}
		m_dcBase._0024hue(p1, p2, p3);
		ConfigDataArenaSeasonInfo configDataArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataArenaSeasonInfo(p1);
		if (configDataArenaSeasonInfo == null)
		{
			return;
		}
		foreach (int defaultOwnMapId in configDataArenaSeasonInfo.DefaultOwnMapIds)
		{
			m_dcBase._0024Fue(defaultOwnMapId);
			m_dcBase._0024gTe(_0024HmB(defaultOwnMapId));
		}
		if (!configDataArenaSeasonInfo.DefaultOwnMapIds.Contains(configDataArenaSeasonInfo.CurMapId))
		{
			m_dcBase._0024Fue(configDataArenaSeasonInfo.CurMapId);
			m_dcBase._0024gTe(_0024HmB(configDataArenaSeasonInfo.CurMapId));
		}
		_0024yHD(configDataArenaSeasonInfo.CurMapId);
	}

	public bool _0024ZHD(int p1, int p2, out int p3)
	{
		if (!m_dcBase._0024fue().Contains(p1))
		{
			p3 = 4521;
			return false;
		}
		m_dcBase._0024Nue(p1, p2);
		p3 = 0;
		return true;
	}

	public void _0024aiD(int p1)
	{
		m_dcBase._0024Cue(p1);
	}

	public int _0024AiD()
	{
		return m_dcBase._0024Gue();
	}

	public int _0024biD()
	{
		return m_dcBase._0024iue();
	}

	public void _0024BiD(ArenaBattleReportInfo p1, int p2, ushort p3)
	{
		if (!m_dcBase._0024eTe())
		{
			return;
		}
		_0024YLB(p1);
		_0024zLB(p2, p3);
		if (p1.DefenderInfo.UserId == m_compBasicBase._0024qkD())
		{
			int num = m_dcBase._0024sue();
			if (p1.DefenderInfo.GotArenaPoints > 0)
			{
				int num2 = m_dcBase._0024nue(p1.ArenaBattleId);
				m_dcBase._0024Nue(p1.ArenaBattleId, num2 + 1);
				num += ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaBattleDefendWinExp);
			}
			else
			{
				num += ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaBattleDefendDefeatExp);
			}
			m_dcBase._0024Sue(num);
		}
		m_compPipeBase._0024StD(new EnumableGameEvent(GameEventIdDefine.ArenaBattlePointsChange));
	}

	public bool _0024ciD(ulong p1, out int p2)
	{
		if (m_dcBase._0024uTe(p1) == null)
		{
			p2 = 4511;
			return false;
		}
		if (!m_compGuildBase._0024szD())
		{
			p2 = 6105;
			return false;
		}
		ConfigableConstId p3 = ConfigableConstId.ConfigableConstId_ArenaShareBattleRecordTimesDaily;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p3);
		int num = m_dcBase._0024rue();
		if (configDataConfigableConstInt <= num)
		{
			p2 = 4534;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024CiD(ulong p1)
	{
		int num = m_dcBase._0024rue();
		m_dcBase._0024Rue(++num);
	}

	protected ArenaDefensiveInfo _0024HmB(int p1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(p1) == null)
		{
			return null;
		}
		ArenaDefensiveInfo arenaDefensiveInfo = new ArenaDefensiveInfo();
		arenaDefensiveInfo.ArenaBattleId = p1;
		ConfigDataArenaBattleInfo configDataArenaBattleInfo = ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(p1);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataArenaBattleInfo.BattleSceneId);
		List<IStaticActor> list = m_compCharacterBase._0024KND(configDataBattleSceneInfo.DefendTeamFormationMax);
		int actionPositionIndex = 0;
		foreach (IStaticActor item in list)
		{
			ArenaPlayerCharActionInfo arenaPlayerCharActionInfo = new ArenaPlayerCharActionInfo();
			arenaPlayerCharActionInfo.CharId = item._0024IJC();
			arenaPlayerCharActionInfo.ActionPositionIndex = actionPositionIndex;
			arenaPlayerCharActionInfo.ActionValue = actionPositionIndex++;
			arenaPlayerCharActionInfo.SelectActiveSkills.AddRange(item._0024giC());
			arenaPlayerCharActionInfo.SelectPassiveSkills.AddRange(item._0024JiC());
			arenaDefensiveInfo.CharActionInfos.Add(arenaPlayerCharActionInfo);
		}
		return arenaDefensiveInfo;
	}

	protected List<int> _0024imB(int p1)
	{
		List<int> list = new List<int>();
		ConfigDataArenaSeasonInfo configDataArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataArenaSeasonInfo(p1);
		if (configDataArenaSeasonInfo != null)
		{
			int num = m_dcBase._0024Iue();
			List<int> list2 = m_dcBase._0024Kue();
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
			if (_0024GmB(item.Key, out var _))
			{
				list.Add(item.Value.Reward);
			}
		}
		foreach (ConfigDataMissionInfo item2 in m_compMission._0024KIe())
		{
			list.Add(item2.DropReward);
		}
		return list;
	}

	private IEnumerable<BattleType> _0024diD()
	{
		return new List<BattleType> { BattleType.BattleType_ArenaAttack };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Rld()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $diD
		return this._0024diD();
	}

	private bool _0024DiD(BattleType p1, out int p2)
	{
		p2 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DiD
		return this._0024DiD(p1, out p2);
	}

	private IEnumerable<int> _0024eiD(BattleType p1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eiD
		return this._0024eiD(p1);
	}

	private BattleBase _0024EiD(BattleType p1, IPropertiesCalculaterPool p2)
	{
		ArenaBattleInfo arenaBattleInfo = _0024hHD();
		return new Battle4PVEArena(arenaBattleInfo.Snapshot.ArenaBattleId, arenaBattleInfo.IsAutoBattle, p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $EiD
		return this._0024EiD(p1, p2);
	}

	private void _0024fiD(BattleType p1)
	{
		_0024NHD();
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fiD
		this._0024fiD(p1);
	}

	private void _0024FiD(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FiD
		this._0024FiD(p1, out p2);
	}

	private BattleCamp _0024giD(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $giD
		return this._0024giD(p1);
	}

	private bool _0024GiD(BattleType p1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GiD
		return this._0024GiD(p1);
	}

	private bool _0024hiD(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hiD
		return this._0024hiD(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024HiD(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HiD
		this._0024HiD(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024iiD(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iiD
		this._0024iiD(p1, ref p2, ref p3, p4);
	}

	private void _0024IiD(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IiD
		this._0024IiD(p1, p2, ref p3, ref p4);
	}

	private void _0024jiD(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		ArenaBattleInfo arenaBattleInfo = _0024hHD();
		if (arenaBattleInfo != null && arenaBattleInfo.Snapshot.BattleAssistId > 0)
		{
			p4.Add(arenaBattleInfo.Snapshot.BattleAssistId);
		}
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jiD
		this._0024jiD(p1, p2, ref p3, ref p4);
	}

	private IEnumerable<int> _0024JiD(BattleType p1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JiD
		return this._0024JiD(p1);
	}
}
