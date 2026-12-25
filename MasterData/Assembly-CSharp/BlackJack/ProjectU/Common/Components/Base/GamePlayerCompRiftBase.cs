using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using BlackJack.UtilityTools;
using ProjectU.LogicComp.DC.Base;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompRiftBase : GamePlayerCompBase, IGamePlayerCompRiftBase, IGamePlayerComp, IGamePlayerRiftBase, IGameEventPipeListener, ICustomizedProviderForBattle
{
	protected IRiftDataContainerBase m_dcBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompWorldMapBase m_compWorldMapBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	private IGamePlayerCompConditionBase _0024gOb;

	private IGamePlayerCompOperationalActivityBase _0024GOb;

	private IGamePlayerCompFuncOpenBase _0024hOb;

	private IOperateLog _0024HOb;

	private readonly HashSet<ConfigDataRiftChapterInfo> _0024iOb = new HashSet<ConfigDataRiftChapterInfo>();

	public GamePlayerCompRiftBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "Rift";
	}

	public override void _0024Bxd()
	{
		base._0024Bxd();
		if (m_compBasicBase != null)
		{
			m_compBasicBase.EventOnDailyRefresh -= () =>
			{
				m_dcBase.ResetBattleLeveChallengeNums();
			};
		}
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024NrB()._0024YQd();
		m_compBagBase = _0024NrB()._0024aQD<GamePlayerCompBagBase>("Bag");
		m_compBasicBase = _0024NrB()._0024aQD<GamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = _0024NrB()._0024aQD<GamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024NrB()._0024aQD<GamePlayerCompCharacterBase>("Character");
		m_compWorldMapBase = _0024NrB()._0024aQD<GamePlayerCompWorldMapBase>("WorldMap");
		m_compEventPipeBase = _0024NrB()._0024aQD<GamePlayerCompEventPipeBase>("EventPipe");
		m_compMissionBase = _0024NrB()._0024aQD<GamePlayerCompMissionBase>("Mission");
		_0024gOb = _0024NrB()._0024aQD<GamePlayerCompConditionBase>("Condition");
		_0024hOb = _0024NrB()._0024aQD<GamePlayerCompFuncOpenBase>("FuncOpen");
		_0024HOb = _0024NrB()._0024bQD().GetOperateLog();
		_0024GOb = _0024NrB()._0024aQD<GamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBasicBase.EventOnDailyRefresh += () =>
		{
			m_dcBase.ResetBattleLeveChallengeNums();
		};
		m_compEventPipeBase._0024RtD(this);
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compBattleBase._0024Kld(this);
		foreach (KeyValuePair<int, ConfigDataRiftChapterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataRiftChapterInfo())
		{
			if (!_0024RXD(item.Key, out var _))
			{
				_0024iOb.Add(item.Value);
			}
		}
		int num = _0024Zfc();
		if (m_dcBase.GetTotalAchievementCount() != num)
		{
			m_dcBase.SetTotalAchievementCount(num);
			GameEventDefault p2 = new GameEventDefault(GameEventIdDefine.RiftTotalAchievementCountUp);
			m_compEventPipeBase._0024StD(p2);
		}
		_0024aFc();
		return true;
	}

	private int _0024Zfc()
	{
		int num = 0;
		foreach (int completeSectionId in m_dcBase.GetCompleteSectionIds())
		{
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(completeSectionId);
			if (configDataRiftSectionInfo == null || configDataRiftSectionInfo.RiftLevelInfo == null || configDataRiftSectionInfo.RiftLevelInfo.BattleSceneInfo == null)
			{
				continue;
			}
			foreach (int battleAchievementId in configDataRiftSectionInfo.RiftLevelInfo.BattleSceneInfo.BattleAchievementIds)
			{
				if (m_compBattleBase._0024yKd(battleAchievementId))
				{
					num++;
				}
			}
		}
		return num;
	}

	private void _0024aFc()
	{
		foreach (KeyValuePair<int, List<int>> item in _0024hFc(-1, p2: false))
		{
			foreach (int item2 in item.Value)
			{
				if (_0024OXD(item2) == null)
				{
					m_dcBase.AddLevelInfo(new RiftBattleLevelInfo(item2));
					_0024OrB("GetCompletedRiftStarNumByHardType inert sectionId={0}", item2);
				}
			}
		}
	}

	public RiftBattleLevelInfo _0024OXD(int p1)
	{
		return m_dcBase.GetLevelInfoBySectionId(p1);
	}

	public bool _0024pXD(int p1, out int p2)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p1);
		if (configDataRiftSectionInfo == null)
		{
			p2 = 3101;
			return false;
		}
		if (_0024WXD(p1))
		{
			if (!_0024xXD(p1, out p2))
			{
				return false;
			}
		}
		else
		{
			if (!_0024hOb._0024dVD(GameFunctionType.GameFunctionType_Rift, out p2))
			{
				return false;
			}
			if (!_0024rXD(p1, out p2))
			{
				return false;
			}
			if (configDataRiftSectionInfo.SectionContentType == RiftSectionContentType.RiftSectionContentType_Battle)
			{
				ConfigDataRiftLevelInfo configDataRiftLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftLevelInfo(configDataRiftSectionInfo.RiftLevelId);
				int p3 = configDataRiftLevelInfo.FirstEnergySuccess;
				if (_0024TXD(p1))
				{
					p3 = Math.Max(configDataRiftLevelInfo.EnergySuccess, configDataRiftLevelInfo.EnergyFail);
				}
				if (!m_compBasicBase._0024BJD(p3))
				{
					p2 = 2005;
					return false;
				}
			}
		}
		if (m_compBagBase._0024TiD())
		{
			p2 = 3001;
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

	public bool _0024PXD(int p1, int p2, out int p3)
	{
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(p1);
		if (configDataRiftChapterInfo == null)
		{
			p3 = 3101;
			return false;
		}
		if (configDataRiftChapterInfo.Rewards.Count <= p2 || configDataRiftChapterInfo.RewardNeedStarCounts.Count <= p2)
		{
			p3 = 3301;
			return false;
		}
		RiftChapterInfo chapterInfo = m_dcBase.GetChapterInfo(p1);
		if (chapterInfo != null && chapterInfo.m_gainedRewardIndexes.Contains(p2))
		{
			p3 = 3305;
			return false;
		}
		int num = _0024SXD(p1);
		int num2 = configDataRiftChapterInfo.RewardNeedStarCounts.get_Item(p2);
		if (num < num2)
		{
			p3 = 3302;
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p3 = 3001;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024qXD(int p1, int p2)
	{
		return m_dcBase.GetChapterInfo(p1)?.m_gainedRewardIndexes.Contains(p2) ?? false;
	}

	public bool _0024QXD(int p1, int p2, out int p3)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p1);
		if (configDataRiftSectionInfo == null || configDataRiftSectionInfo.RiftLevelInfo == null)
		{
			p3 = 3101;
			return false;
		}
		if (!_0024rXD(p1, out p3))
		{
			return false;
		}
		if (!m_dcBase.IsSectionCompleted(p1))
		{
			p3 = 3306;
			return false;
		}
		if (configDataRiftSectionInfo.SectionContentType != RiftSectionContentType.RiftSectionContentType_Battle)
		{
			p3 = 3310;
			return false;
		}
		RiftBattleLevelInfo levelInfoBySectionId = m_dcBase.GetLevelInfoBySectionId(p1);
		if (levelInfoBySectionId == null)
		{
			p3 = 3304;
			return false;
		}
		if (levelInfoBySectionId.m_grade < RiftSectionGradeType.RiftSectionGradeType_S)
		{
			p3 = 3307;
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p3 = 3001;
			return false;
		}
		if (!m_compBasicBase._0024BJD(configDataRiftSectionInfo.RiftLevelInfo.EnergySuccess * p2))
		{
			p3 = 2005;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024sXD(int p1)
	{
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(p1);
		if (configDataRiftChapterInfo == null)
		{
			return false;
		}
		foreach (int riftSectionId in configDataRiftChapterInfo.RiftSectionIds)
		{
			if (!_0024TXD(riftSectionId))
			{
				return false;
			}
		}
		return true;
	}

	public int _0024SXD(int p1)
	{
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(p1);
		if (configDataRiftChapterInfo == null)
		{
			return 0;
		}
		int num = 0;
		foreach (int riftSectionId in configDataRiftChapterInfo.RiftSectionIds)
		{
			RiftBattleLevelInfo levelInfoBySectionId = m_dcBase.GetLevelInfoBySectionId(riftSectionId);
			if (levelInfoBySectionId != null)
			{
				num += levelInfoBySectionId.m_grade.GetStarCount();
			}
		}
		return num;
	}

	public bool _0024rXD(int p1, out int p2)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p1);
		if (configDataRiftSectionInfo == null)
		{
			p2 = 3101;
			return false;
		}
		if (configDataRiftSectionInfo.ChapterInfo != null && !_0024RXD(configDataRiftSectionInfo.ChapterInfo.ID, out p2))
		{
			return false;
		}
		if (configDataRiftSectionInfo.PreSectionId != 0 && !m_dcBase.IsSectionCompleted(configDataRiftSectionInfo.PreSectionId))
		{
			p2 = 3311;
			return false;
		}
		if (_0024TXD(p1))
		{
			p2 = 0;
			return true;
		}
		return _0024gOb._0024cQD(configDataRiftSectionInfo.UnlockConditions, out p2);
	}

	public bool _0024AFc(int p1, out int p2)
	{
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(p1);
		if (configDataRiftChapterInfo == null)
		{
			p2 = 3101;
			return false;
		}
		if (configDataRiftChapterInfo.ProgressOpenPoint != DateTime.MinValue && configDataRiftChapterInfo.ProgressOpenPoint > m_compBasicBase._0024rJD())
		{
			p2 = 3313;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024RXD(int p1, out int p2)
	{
		if (!_0024AFc(p1, out p2))
		{
			return false;
		}
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(p1);
		if (configDataRiftChapterInfo == null)
		{
			p2 = 3101;
			return false;
		}
		return _0024gOb._0024cQD(configDataRiftChapterInfo.UnlockConditions, out p2);
	}

	public bool _0024Cme(int p1, RiftSectionGradeType p2, out int p3)
	{
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(p1);
		if (configDataRiftChapterInfo == null)
		{
			p3 = 3101;
			return false;
		}
		foreach (ConfigDataRiftSectionInfo riftSectionInfo in configDataRiftChapterInfo.RiftSectionInfos)
		{
			if (!m_dcBase.IsSectionCompleted(riftSectionInfo.ID))
			{
				m_dcBase.AddCompletedSection(riftSectionInfo.ID);
				if (riftSectionInfo.SectionContentType == RiftSectionContentType.RiftSectionContentType_Battle)
				{
					RiftSectionGradeType riftSectionGradeType = RiftSectionGradeType.RiftSectionGradeType_None;
					if (riftSectionInfo.RiftLevelInfo != null && riftSectionInfo.RiftLevelInfo.BattleSceneInfo != null && riftSectionInfo.RiftLevelInfo.BattleSceneInfo.IsNeedStarStat)
					{
						riftSectionGradeType = p2;
					}
					RiftBattleLevelInfo levelInfoBySectionId = m_dcBase.GetLevelInfoBySectionId(riftSectionInfo.ID);
					if (levelInfoBySectionId == null)
					{
						levelInfoBySectionId = new RiftBattleLevelInfo(riftSectionInfo.ID);
						levelInfoBySectionId.m_grade = riftSectionGradeType;
						m_dcBase.AddLevelInfo(levelInfoBySectionId);
					}
					else
					{
						m_dcBase.UpdateBattleLevelGrade(riftSectionInfo.ID, riftSectionGradeType);
					}
					GameEventDefault p4 = new GameEventDefault(GameEventIdDefine.RiftTotalStarCountUp);
					m_compEventPipeBase._0024StD(p4);
				}
			}
			m_compEventPipeBase._0024StD(new EnumableGameEvent(GameEventIdDefine.RiftSectionPass, riftSectionInfo.ID));
		}
		RiftChapterInfo chapterInfo = m_dcBase.GetChapterInfo(p1);
		if (chapterInfo == null)
		{
			chapterInfo = new RiftChapterInfo();
			chapterInfo.m_id = p1;
			m_dcBase.AddChapterInfo(chapterInfo);
		}
		p3 = 0;
		return true;
	}

	public bool _0024TXD(int p1)
	{
		return m_dcBase.IsSectionCompleted(p1);
	}

	public int _0024uXD()
	{
		return m_dcBase.GetTotalStarCount();
	}

	public int _0024UXD()
	{
		return m_dcBase.GetLastTotalStarCountRank();
	}

	public int _0024vXD()
	{
		return m_dcBase.GetTotalAchievementCount();
	}

	public int _0024VXD()
	{
		return m_dcBase.GetLastTotalAchievementCountRank();
	}

	public ConfigDataRiftUnrealSeaInfo _0024wXD()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024GOb._0024zZD(OperationalActivityType.OperationalActivityType_RiftNewChapter);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(m_compBasicBase._0024PUd()))
		{
			return null;
		}
		return ConfigDataRiftUnrealSeaInfo.GetEntryConfigByActivityId(iLBOperationalActivityBase._0024eke());
	}

	public bool _0024WXD(int p1)
	{
		ConfigDataRiftUnrealSeaInfo configDataRiftUnrealSeaInfo = _0024wXD();
		if (configDataRiftUnrealSeaInfo == null)
		{
			return false;
		}
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p1);
		if (configDataRiftSectionInfo == null || configDataRiftSectionInfo.ChapterInfo == null)
		{
			return false;
		}
		if (!configDataRiftUnrealSeaInfo.Chapters.Contains(configDataRiftSectionInfo.ChapterInfo.ID) && !configDataRiftUnrealSeaInfo.HardChapters.Contains(configDataRiftSectionInfo.ChapterInfo.ID) && !configDataRiftUnrealSeaInfo.RealChapters.Contains(configDataRiftSectionInfo.ChapterInfo.ID))
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataRiftSectionExtInfo(p1) == null)
		{
			return false;
		}
		return true;
	}

	public bool _0024xXD(int p1, out int p2)
	{
		p2 = 0;
		if (!_0024hOb._0024dVD(GameFunctionType.GameFunctionType_UnrealSea, out p2))
		{
			return false;
		}
		ConfigDataRiftSectionExtInfo configDataRiftSectionExtInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionExtInfo(p1);
		if (configDataRiftSectionExtInfo.PreSection > 0 && !_0024TXD(configDataRiftSectionExtInfo.PreSection))
		{
			p2 = 3311;
			return false;
		}
		if (!_0024gOb._0024cQD(configDataRiftSectionExtInfo.UnlockCond, out p2))
		{
			return false;
		}
		if (configDataRiftSectionExtInfo.DaysSinceActivity > 0)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = _0024GOb._0024zZD(OperationalActivityType.OperationalActivityType_RiftNewChapter);
			if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024Gke().AddDays(configDataRiftSectionExtInfo.DaysSinceActivity) > m_compBasicBase._0024PUd())
			{
				p2 = 3318;
				return false;
			}
		}
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p1);
		if (configDataRiftSectionInfo.SectionContentType == RiftSectionContentType.RiftSectionContentType_Battle)
		{
			ConfigDataRiftLevelInfo configDataRiftLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftLevelInfo(configDataRiftSectionInfo.RiftLevelId);
			if (!_0024TXD(p1) && !m_compBasicBase._0024BJD(configDataRiftLevelInfo.FirstEnergySuccess))
			{
				p2 = 2005;
				return false;
			}
		}
		return true;
	}

	protected virtual void _0024dme()
	{
		m_dcBase.ResetBattleLeveChallengeNums();
	}

	protected int _0024bFc(int p1, RiftSectionGradeType p2)
	{
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(p1);
		if (configDataRiftChapterInfo == null)
		{
			return 0;
		}
		int num = 0;
		foreach (int riftSectionId in configDataRiftChapterInfo.RiftSectionIds)
		{
			RiftBattleLevelInfo levelInfoBySectionId = m_dcBase.GetLevelInfoBySectionId(riftSectionId);
			if (levelInfoBySectionId != null && levelInfoBySectionId.m_grade >= p2)
			{
				num++;
			}
		}
		return num;
	}

	public bool _0024tXD(int p1, List<BagItem> p2, out int p3)
	{
		if (!_0024pXD(p1, out p3))
		{
			return false;
		}
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p1);
		switch (configDataRiftSectionInfo.SectionContentType)
		{
		case RiftSectionContentType.RiftSectionContentType_Dialog:
			if (!m_dcBase.IsSectionCompleted(p1))
			{
				if (!_0024eFc(configDataRiftSectionInfo, null, p2, out p3, p1))
				{
					return false;
				}
				_0024HOb.OutputFightOperateLog(p1, BattleType.BattleType_Rift, BattleControlType.BattleControlType_Mone, BattleResult.Win);
			}
			break;
		case RiftSectionContentType.RiftSectionContentType_Battle:
			m_compBattleBase._0024LKd(BattleType.BattleType_Rift, p1, configDataRiftSectionInfo.RiftLevelInfo.BattleSceneId, configDataRiftSectionInfo.RiftLevelId);
			_0024HOb.OutputFightOperateLog(p1, BattleType.BattleType_Rift, BattleControlType.BattleControlType_Mone, BattleResult.Start);
			break;
		}
		return true;
	}

	public bool _0024Dme(int p1, RiftSectionGradeType p2, List<int> p3, List<int> p4, List<BagItem> p5, int p6, out int p7)
	{
		return _0024DFc(p1, (int)p2, p3: true, p3, p4, null, p5, p5, p5, p5, p6, out p7);
	}

	public bool _0024eme(int p1, out int p2)
	{
		_0024BFc(p1, out p2);
		m_dcBase.RemoveCompletedSection(p1);
		p2 = 0;
		return true;
	}

	private bool _0024BFc(int p1, out int p2)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p1);
		if (configDataRiftSectionInfo == null)
		{
			p2 = 3101;
			return false;
		}
		if (configDataRiftSectionInfo.RiftLevelInfo == null)
		{
			p2 = 0;
			return true;
		}
		m_compBattleBase._0024ZKd(configDataRiftSectionInfo.RiftLevelInfo.BattleSceneId, p2: true);
		p2 = 0;
		return true;
	}

	public bool _0024Eme(int p1, out int p2)
	{
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(p1);
		if (configDataRiftChapterInfo == null)
		{
			p2 = 3101;
			return false;
		}
		foreach (int riftSectionId in configDataRiftChapterInfo.RiftSectionIds)
		{
			_0024eme(riftSectionId, out p2);
		}
		m_dcBase.RemoveCompleteChapter(p1);
		p2 = 0;
		return true;
	}

	public bool _0024cFc(List<int> p1)
	{
		if (p1 == null || p1.Count == 0)
		{
			return true;
		}
		foreach (int item in p1)
		{
			if (!_0024TXD(item))
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024fme(out int p1)
	{
		foreach (int completeSectionId in m_dcBase.GetCompleteSectionIds())
		{
			_0024BFc(completeSectionId, out p1);
		}
		m_dcBase.ClearCompleteSections();
		m_dcBase.ClearChapters();
		p1 = 0;
		return true;
	}

	public void _0024Fme()
	{
		m_dcBase.ResetBattleLeveChallengeNums();
	}

	public int _0024gme(int p1)
	{
		return _0024hFc(p1, p2: true).Keys.Count;
	}

	public int _0024Gme(int p1)
	{
		return _0024hFc(p1, p2: false).SelectMany((KeyValuePair<int, List<int>> keyValuePair) => keyValuePair.Value).Sum((int p2) => _0024OXD(p2)?.m_grade.GetStarCount() ?? 0);
	}

	public int _0024hme()
	{
		return m_dcBase.GetTotalAchievementCount();
	}

	public void _0024CFc(int p1, int p2)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p1);
		m_dcBase.CostBattleLevelChallengeNums(p1, p2);
		m_compBasicBase._0024DkD(-configDataRiftSectionInfo.RiftLevelInfo.EnergySuccess * p2, GameFunctionType.GameFunctionType_RiftRaid, p3: true, p1.ToString());
		m_compBasicBase._0024dkD(configDataRiftSectionInfo.PlayerExpReward * p2, GameFunctionType.GameFunctionType_RiftRaid, p1.ToString());
		m_compEventPipeBase._0024StD(new EnumableGameEvent(GameEventIdDefine.RiftSectionPass, p1));
	}

	protected void _0024dFc(int p1, int p2)
	{
		ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(p1);
		RiftChapterInfo chapterInfo = m_dcBase.GetChapterInfo(p1);
		if (chapterInfo == null)
		{
			chapterInfo = new RiftChapterInfo();
			chapterInfo.m_id = p1;
			m_dcBase.AddChapterInfo(chapterInfo);
		}
		m_dcBase.AddGainedRewardIndex(p1, p2);
	}

	protected bool _0024DFc(int p1, int p2, bool p3, List<int> p4, List<int> p5, List<int> p6, List<BagItem> p7, List<BagItem> p8, List<BagItem> p9, List<BagItem> p10, int p11, out int p12)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p1);
		if (configDataRiftSectionInfo == null)
		{
			p12 = 3101;
			return false;
		}
		bool flag = _0024WXD(p1);
		RiftBattleLevelInfo riftBattleLevelInfo = m_dcBase.GetLevelInfoBySectionId(p1);
		if (p6 == null)
		{
			p6 = new List<int>();
		}
		if (p3)
		{
			if (riftBattleLevelInfo == null)
			{
				riftBattleLevelInfo = new RiftBattleLevelInfo(p1);
				m_dcBase.AddLevelInfo(riftBattleLevelInfo);
			}
			if (!flag)
			{
				m_dcBase.CostBattleLevelChallengeNums(p1, 1);
			}
			if (configDataRiftSectionInfo.RiftLevelInfo != null && configDataRiftSectionInfo.RiftLevelInfo.BattleSceneInfo != null && configDataRiftSectionInfo.RiftLevelInfo.BattleSceneInfo.IsNeedStarStat && p2 > (int)riftBattleLevelInfo.m_grade)
			{
				m_dcBase.UpdateBattleLevelGrade(p1, (RiftSectionGradeType)p2);
				GameEventDefault p13 = new GameEventDefault(GameEventIdDefine.RiftTotalStarCountUp);
				m_compEventPipeBase._0024StD(p13);
			}
			if (p4 != null)
			{
				foreach (int item in p4)
				{
					if (!m_compBattleBase._0024yKd(item) && !_0024gFc(item, p9, out p12))
					{
						return false;
					}
				}
			}
			if (p5 != null)
			{
				foreach (int item2 in p5)
				{
					if (!m_compBattleBase._0024Ald(item2) && !_0024GFc(item2, p8, out p12))
					{
						return false;
					}
				}
			}
			if (flag)
			{
				if (!m_dcBase.IsSectionCompleted(configDataRiftSectionInfo.ID))
				{
					if (!_0024eFc(configDataRiftSectionInfo, p6, p7, out p12, p1))
					{
						return false;
					}
				}
				else
				{
					m_compEventPipeBase._0024StD(new EnumableGameEvent(GameEventIdDefine.RiftSectionPass, p1, 0, 0, 0, 0, 0, p6));
				}
			}
			else
			{
				if (p10 != null && configDataRiftSectionInfo.RiftLevelInfo != null && configDataRiftSectionInfo.RiftLevelInfo.NoviceSpeedReward > 0 && m_compBasicBase._0024lkD())
				{
					_0024qAD(configDataRiftSectionInfo.RiftLevelInfo.NoviceSpeedReward, p10, out p12, GameFunctionType.GameFunctionType_Rift, configDataRiftSectionInfo.ID);
				}
				if (m_dcBase.IsSectionCompleted(configDataRiftSectionInfo.ID))
				{
					if (!_0024FFc(configDataRiftSectionInfo, p6, p7, out p12))
					{
						return false;
					}
				}
				else if (!_0024eFc(configDataRiftSectionInfo, p6, p7, out p12, p1))
				{
					return false;
				}
			}
		}
		else if (!flag && configDataRiftSectionInfo.RiftLevelInfo != null)
		{
			m_compBasicBase._0024DkD(-configDataRiftSectionInfo.RiftLevelInfo.EnergyFail, GameFunctionType.GameFunctionType_Rift, p3: true, p1.ToString());
		}
		m_compBattleBase._0024rKd();
		p12 = 0;
		return true;
	}

	protected bool _0024eFc(ConfigDataRiftSectionInfo p1, List<int> p2, List<BagItem> p3, out int p4, int p5)
	{
		if (p2 != null && p2.Count > 0)
		{
			foreach (int item in p2)
			{
				m_compCharacterBase._0024unD(item, p1.RiftLevelInfo.FirstCharacterExpReward, GameFunctionType.GameFunctionType_Rift);
			}
		}
		if (p1.RiftLevelInfo != null)
		{
			m_compBasicBase._0024DkD(-p1.RiftLevelInfo.FirstEnergySuccess, GameFunctionType.GameFunctionType_Rift, p3: true, p5.ToString());
		}
		if (!_0024qAD(p1.FirstRewardDropId, p3, out p4, GameFunctionType.GameFunctionType_Rift, p1.ID))
		{
			return false;
		}
		m_dcBase.AddCompletedSection(p1.ID);
		m_compBasicBase._0024dkD(p1.FirstPlayerExpReward, GameFunctionType.GameFunctionType_Rift, p5.ToString());
		m_compEventPipeBase._0024StD(new EnumableGameEvent(GameEventIdDefine.RiftSectionPass, p5, 0, 0, 0, 0, 0, p2));
		Dictionary<string, string> p6 = new Dictionary<string, string> { 
		{
			"stagetypeid",
			p5.ToString()
		} };
		_0024HOb.OutputWebActivityOperateLog("fight", WebActivityEventId.WebActivityEventId_FinishRiftSection, p6);
		p4 = 0;
		return true;
	}

	private MultiDropFuncType _0024EFc(ConfigDataRiftSectionInfo p1)
	{
		return p1.ChapterInfo.Hard switch
		{
			RiftChapterDifficult.RiftChapterDifficult_Normal => MultiDropFuncType.MultiDropFuncType_RiftNormal, 
			RiftChapterDifficult.RiftChapterDifficult_Hard => MultiDropFuncType.MultiDropFuncType_RiftHard, 
			_ => MultiDropFuncType.MultiDropFuncType_None, 
		};
	}

	protected int _0024fFc(ConfigDataRiftSectionInfo p1)
	{
		UTuple<bool, int> uTuple = new UTuple<bool, int>(p1: false, 0);
		MultiDropFuncType p2 = _0024EFc(p1);
		uTuple = _0024GOb._0024pBe(p2);
		if (!uTuple.Item1)
		{
			return 1;
		}
		return uTuple.Item2;
	}

	protected bool _0024FFc(ConfigDataRiftSectionInfo p1, List<int> p2, List<BagItem> p3, out int p4)
	{
		int iD = p1.ID;
		m_compBasicBase._0024dkD(p1.PlayerExpReward, GameFunctionType.GameFunctionType_Rift, iD.ToString());
		if (p2 != null && p2.Count > 0)
		{
			foreach (int item in p2)
			{
				m_compCharacterBase._0024unD(item, p1.RiftLevelInfo.CharacterExpReward, GameFunctionType.GameFunctionType_Rift);
			}
		}
		if (p1.RiftLevelInfo != null)
		{
			m_compBasicBase._0024DkD(-p1.RiftLevelInfo.EnergySuccess, GameFunctionType.GameFunctionType_Rift, p3: true, iD.ToString());
			if (!_0024qAD(p1.RiftLevelInfo.DropId, p3, out p4, GameFunctionType.GameFunctionType_Rift, p1.ID))
			{
				return false;
			}
			int multiRate = _0024fFc(p1);
			if (multiRate > 1 && p3 != null)
			{
				for (int i = 1; i < multiRate; i++)
				{
					p3.ForEach((BagItem p5) =>
					{
						m_compBagBase._0024PiD(p5, GameFunctionType.GameFunctionType_RiftRaid);
					});
				}
				p3.ForEach((BagItem bagItem) =>
				{
					bagItem.m_count *= multiRate;
				});
			}
		}
		m_compEventPipeBase._0024StD(new EnumableGameEvent(GameEventIdDefine.RiftSectionPass, iD, 0, 0, 0, 0, 0, p2));
		p4 = 0;
		return true;
	}

	protected bool _0024gFc(int p1, List<BagItem> p2, out int p3)
	{
		m_compBattleBase._0024YKd(p1);
		if (ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(p1) != null)
		{
			m_dcBase.AddTotalAchievementCount(1);
		}
		GameEventDefault p4 = new GameEventDefault(GameEventIdDefine.RiftTotalAchievementCountUp);
		m_compEventPipeBase._0024StD(p4);
		_0024HOb.OutputAchievementOperateLog(AchievementType.AchievementType_Rift, p1);
		ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(p1);
		if (!_0024qAD(configDataBattleAchievementInfo.Reward, p2, out p3, GameFunctionType.GameFunctionType_BattleAchievement, p1))
		{
			return false;
		}
		Dictionary<string, string> p5 = new Dictionary<string, string> { 
		{
			"achievementid",
			p1.ToString()
		} };
		_0024HOb.OutputWebActivityOperateLog("finishtask", WebActivityEventId.WebActivityEventId_CompleteRiftAchievement, p5);
		return true;
	}

	protected bool _0024GFc(int p1, List<BagItem> p2, out int p3)
	{
		m_compBattleBase._0024bld(p1);
		ConfigDataBattleTreasureBoxInfo configDataBattleTreasureBoxInfo = ConfigDataLoader.Instance.GetConfigDataBattleTreasureBoxInfo(p1);
		if (!_0024qAD(configDataBattleTreasureBoxInfo.DropId, p2, out p3, GameFunctionType.GameFunctionType_TreasureBox, p1))
		{
			return false;
		}
		return true;
	}

	protected abstract bool _0024qAD(int p1, List<BagItem> p2, out int p3, GameFunctionType p4, int p5);

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine>
		{
			GameEventIdDefine.CompleteWayPointEvent,
			GameEventIdDefine.PlayerLevelUp,
			GameEventIdDefine.RiftSectionPass,
			GameEventIdDefine.CompleteMission,
			GameEventIdDefine.CampDialogComplete
		};
	}

	public void OnEvent(GameEvent p1)
	{
		switch (p1.m_eventId)
		{
		case GameEventIdDefine.PlayerLevelUp:
		case GameEventIdDefine.RiftSectionPass:
		case GameEventIdDefine.CompleteMission:
		case GameEventIdDefine.CompleteWayPointEvent:
		case GameEventIdDefine.CampDialogComplete:
		{
			ConfigDataRiftChapterInfo configDataRiftChapterInfo = null;
			foreach (ConfigDataRiftChapterInfo item in _0024iOb)
			{
				if (_0024RXD(item.ID, out var _))
				{
					configDataRiftChapterInfo = item;
					break;
				}
			}
			if (configDataRiftChapterInfo != null)
			{
				_0024iOb.Remove(configDataRiftChapterInfo);
				m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.RiftChapterUnlock, configDataRiftChapterInfo.ID));
			}
			break;
		}
		}
	}

	private IDictionary<int, List<int>> _0024hFc(int p1, bool p2)
	{
		List<int> completedSectionIds = m_dcBase.GetCompleteSectionIds();
		IList<int> list = _0024HFc();
		Dictionary<int, List<int>> chapterIdAndCompletedSections = new Dictionary<int, List<int>>();
		if (p2)
		{
			foreach (int chapterId in list)
			{
				ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(chapterId);
				if (configDataRiftChapterInfo.RiftSectionIds.Intersect(completedSectionIds).Count() != Enumerable.Count(configDataRiftChapterInfo.RiftSectionIds))
				{
					continue;
				}
				if (p1 == -1)
				{
					chapterIdAndCompletedSections.Add(chapterId, new List<int>());
					configDataRiftChapterInfo.RiftSectionIds.ForEach((int num) =>
					{
						ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(num);
						if (configDataRiftSectionInfo != null && configDataRiftSectionInfo.SectionContentType == RiftSectionContentType.RiftSectionContentType_Battle)
						{
							chapterIdAndCompletedSections.get_Item(chapterId).Add(num);
						}
					});
				}
				else
				{
					if (configDataRiftChapterInfo.Hard != (RiftChapterDifficult)p1)
					{
						continue;
					}
					chapterIdAndCompletedSections.Add(chapterId, new List<int>());
					configDataRiftChapterInfo.RiftSectionIds.ForEach((int num) =>
					{
						ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(num);
						if (configDataRiftSectionInfo != null && configDataRiftSectionInfo.SectionContentType == RiftSectionContentType.RiftSectionContentType_Battle)
						{
							chapterIdAndCompletedSections.get_Item(chapterId).Add(num);
						}
					});
				}
			}
		}
		else if (p1 == -1)
		{
			completedSectionIds.ForEach((int num) =>
			{
				ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(num);
				if (configDataRiftSectionInfo != null && configDataRiftSectionInfo.SectionContentType == RiftSectionContentType.RiftSectionContentType_Battle && completedSectionIds.Contains(num) && configDataRiftSectionInfo.ChapterInfo != null)
				{
					int iD = configDataRiftSectionInfo.ChapterInfo.ID;
					if (chapterIdAndCompletedSections.ContainsKey(configDataRiftSectionInfo.ChapterInfo.ID))
					{
						chapterIdAndCompletedSections.get_Item(iD).Add(num);
					}
					else
					{
						chapterIdAndCompletedSections.Add(iD, new List<int> { num });
					}
				}
			});
		}
		else
		{
			completedSectionIds.ForEach((int num) =>
			{
				ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(num);
				if (configDataRiftSectionInfo != null && configDataRiftSectionInfo.SectionContentType == RiftSectionContentType.RiftSectionContentType_Battle && completedSectionIds.Contains(num) && configDataRiftSectionInfo.ChapterInfo != null)
				{
					int iD = configDataRiftSectionInfo.ChapterInfo.ID;
					if (configDataRiftSectionInfo.ChapterInfo.Hard == (RiftChapterDifficult)p1)
					{
						if (chapterIdAndCompletedSections.ContainsKey(configDataRiftSectionInfo.ChapterInfo.ID))
						{
							chapterIdAndCompletedSections.get_Item(iD).Add(num);
						}
						else
						{
							chapterIdAndCompletedSections.Add(iD, new List<int> { num });
						}
					}
				}
			});
		}
		return chapterIdAndCompletedSections;
	}

	private IList<int> _0024HFc()
	{
		List<int> list = new List<int>();
		foreach (int completeSectionId in m_dcBase.GetCompleteSectionIds())
		{
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(completeSectionId);
			if (configDataRiftSectionInfo != null && configDataRiftSectionInfo.ChapterInfo != null && !list.Contains(configDataRiftSectionInfo.ChapterInfo.ID))
			{
				list.Add(configDataRiftSectionInfo.ChapterInfo.ID);
			}
		}
		return list;
	}

	protected void _0024iFc(int p1, bool p2, out List<int> p3, out List<int> p4, out int p5)
	{
		p3 = new List<int>();
		p4 = new List<int>();
		p5 = 0;
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1);
		if (configDataBattleSceneInfo == null)
		{
			return;
		}
		if (configDataBattleSceneInfo.BattleAchievementIds != null)
		{
			if (p2)
			{
				p3.AddRange(configDataBattleSceneInfo.BattleAchievementIds);
			}
			else
			{
				foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
				{
					if (!m_compBattleBase._0024yKd(battleAchievementId))
					{
						p3.Add(battleAchievementId);
					}
				}
			}
		}
		if (configDataBattleSceneInfo.BattleTreasureBoxIds != null)
		{
			if (p2)
			{
				p4.AddRange(configDataBattleSceneInfo.BattleTreasureBoxIds);
			}
			else
			{
				foreach (int battleTreasureBoxId in configDataBattleSceneInfo.BattleTreasureBoxIds)
				{
					if (!m_compBattleBase._0024Ald(battleTreasureBoxId))
					{
						p4.Add(battleTreasureBoxId);
					}
				}
			}
		}
		if (configDataBattleSceneInfo.IsNeedStarStat)
		{
			p5 = 3;
		}
	}

	private IEnumerable<BattleType> _0024Hme()
	{
		return new List<BattleType> { BattleType.BattleType_Rift };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Rld()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Hme
		return this._0024Hme();
	}

	private bool _0024ime(BattleType p1, out int p2)
	{
		int p3 = m_compBattleBase._0024KKd(0);
		if (_0024WXD(p3))
		{
			p2 = 4181;
			return false;
		}
		int p4 = m_compBattleBase._0024KKd(1);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p4);
		if (configDataBattleSceneInfo != null && m_compCharacterBase._0024hND(configDataBattleSceneInfo.AttackStaticActorPoolId))
		{
			p2 = 4181;
			return false;
		}
		p2 = 0;
		return true;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ime
		return this._0024ime(p1, out p2);
	}

	private IEnumerable<int> _0024Ime(BattleType p1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ime
		return this._0024Ime(p1);
	}

	private BattleBase _0024jme(BattleType p1, IPropertiesCalculaterPool p2)
	{
		return new Battle4SinglePlayer(p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jme
		return this._0024jme(p1, p2);
	}

	private void _0024Jme(BattleType p1)
	{
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Jme
		this._0024Jme(p1);
	}

	private void _0024kme(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kme
		this._0024kme(p1, out p2);
	}

	private BattleCamp _0024Kme(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Kme
		return this._0024Kme(p1);
	}

	private bool _0024lme(BattleType p1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lme
		return this._0024lme(p1);
	}

	private bool _0024Lme(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Lme
		return this._0024Lme(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024mme(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mme
		this._0024mme(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024Mme(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		int[] array = m_compBattleBase._0024lKd();
		if (array.Length < 2)
		{
			_0024PrB("BattleType_Rift param count invalid");
		}
		else
		{
			p3 = array[1];
		}
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Mme
		this._0024Mme(p1, ref p2, ref p3, p4);
	}

	private void _0024nme(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nme
		this._0024nme(p1, p2, ref p3, ref p4);
	}

	private void _0024Nme(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Nme
		this._0024Nme(p1, p2, ref p3, ref p4);
	}

	private IEnumerable<int> _0024ome(BattleType p1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ome
		return this._0024ome(p1);
	}
}
