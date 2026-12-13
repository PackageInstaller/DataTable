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

	private IGamePlayerCompConditionBase _0024iLb;

	private IGamePlayerCompOperationalActivityBase _0024ILb;

	private IGamePlayerCompFuncOpenBase _0024jLb;

	private IOperateLog _0024JLb;

	private readonly HashSet<ConfigDataRiftChapterInfo> _0024kLb = new HashSet<ConfigDataRiftChapterInfo>();

	public GamePlayerCompRiftBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "Rift";
	}

	public override void _0024Vrd()
	{
		base._0024Vrd();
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
		m_dcBase = _0024kPB()._0024Tld();
		m_compBagBase = _0024kPB()._0024ikD<GamePlayerCompBagBase>("Bag");
		m_compBasicBase = _0024kPB()._0024ikD<GamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = _0024kPB()._0024ikD<GamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024kPB()._0024ikD<GamePlayerCompCharacterBase>("Character");
		m_compWorldMapBase = _0024kPB()._0024ikD<GamePlayerCompWorldMapBase>("WorldMap");
		m_compEventPipeBase = _0024kPB()._0024ikD<GamePlayerCompEventPipeBase>("EventPipe");
		m_compMissionBase = _0024kPB()._0024ikD<GamePlayerCompMissionBase>("Mission");
		_0024iLb = _0024kPB()._0024ikD<GamePlayerCompConditionBase>("Condition");
		_0024jLb = _0024kPB()._0024ikD<GamePlayerCompFuncOpenBase>("FuncOpen");
		_0024JLb = _0024kPB()._0024jkD().GetOperateLog();
		_0024ILb = _0024kPB()._0024ikD<GamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBasicBase.EventOnDailyRefresh += () =>
		{
			m_dcBase.ResetBattleLeveChallengeNums();
		};
		m_compEventPipeBase._0024ZMD(this);
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compBattleBase._0024gFd(this);
		foreach (KeyValuePair<int, ConfigDataRiftChapterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataRiftChapterInfo())
		{
			if (!_0024yrD(item.Key, out var _))
			{
				_0024kLb.Add(item.Value);
			}
		}
		int num = _0024mcc();
		if (m_dcBase.GetTotalAchievementCount() != num)
		{
			m_dcBase.SetTotalAchievementCount(num);
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.RiftTotalAchievementCountUp);
			m_compEventPipeBase._0024AnD(gameEventDefault);
		}
		_0024Mcc();
		return true;
	}

	private int _0024mcc()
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
				if (m_compBattleBase._0024ufd(battleAchievementId))
				{
					num++;
				}
			}
		}
		return num;
	}

	private void _0024Mcc()
	{
		foreach (KeyValuePair<int, List<int>> item in _0024Tcc(-1, _1: false))
		{
			foreach (int item2 in item.Value)
			{
				if (_0024vrD(item2) == null)
				{
					m_dcBase.AddLevelInfo(new RiftBattleLevelInfo(item2));
					_0024lPB("GetCompletedRiftStarNumByHardType inert sectionId={0}", item2);
				}
			}
		}
	}

	public RiftBattleLevelInfo _0024vrD(int _1)
	{
		return m_dcBase.GetLevelInfoBySectionId(_1);
	}

	public bool _0024VrD(int _1, out int _1)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1);
		if (configDataRiftSectionInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (_0024dRD(_1))
		{
			if (!_0024DRD(_1, out _1))
			{
				return false;
			}
		}
		else
		{
			if (!_0024jLb._0024lpD(GameFunctionType.GameFunctionType_Rift, out _1))
			{
				return false;
			}
			if (!_0024XrD(_1, out _1))
			{
				return false;
			}
			if (configDataRiftSectionInfo.SectionContentType == RiftSectionContentType.RiftSectionContentType_Battle)
			{
				ConfigDataRiftLevelInfo configDataRiftLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftLevelInfo(configDataRiftSectionInfo.RiftLevelId);
				int num = configDataRiftLevelInfo.FirstEnergySuccess;
				if (_0024aRD(_1))
				{
					num = Math.Max(configDataRiftLevelInfo.EnergySuccess, configDataRiftLevelInfo.EnergyFail);
				}
				if (!m_compBasicBase._0024bDD(num))
				{
					_1 = 2005;
					return false;
				}
			}
		}
		if (m_compBagBase._0024tcD())
		{
			_1 = 3001;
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

	public bool _0024wrD(int _1, int _1, out int _1)
	{
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(_1);
		if (configDataRiftChapterInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (configDataRiftChapterInfo.Rewards.Count <= _1 || configDataRiftChapterInfo.RewardNeedStarCounts.Count <= _1)
		{
			_1 = 3301;
			return false;
		}
		RiftChapterInfo chapterInfo = m_dcBase.GetChapterInfo(_1);
		if (chapterInfo != null && chapterInfo.m_gainedRewardIndexes.Contains(_1))
		{
			_1 = 3305;
			return false;
		}
		int num = _0024zrD(_1);
		int num2 = configDataRiftChapterInfo.RewardNeedStarCounts.get_Item(_1);
		if (num < num2)
		{
			_1 = 3302;
			return false;
		}
		if (m_compBagBase._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024WrD(int _1, int _1)
	{
		return m_dcBase.GetChapterInfo(_1)?.m_gainedRewardIndexes.Contains(_1) ?? false;
	}

	public bool _0024xrD(int _1, int _1, out int _1)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1);
		if (configDataRiftSectionInfo == null || configDataRiftSectionInfo.RiftLevelInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!_0024XrD(_1, out _1))
		{
			return false;
		}
		if (!m_dcBase.IsSectionCompleted(_1))
		{
			_1 = 3306;
			return false;
		}
		if (configDataRiftSectionInfo.SectionContentType != RiftSectionContentType.RiftSectionContentType_Battle)
		{
			_1 = 3310;
			return false;
		}
		RiftBattleLevelInfo levelInfoBySectionId = m_dcBase.GetLevelInfoBySectionId(_1);
		if (levelInfoBySectionId == null)
		{
			_1 = 3304;
			return false;
		}
		if (levelInfoBySectionId.m_grade < RiftSectionGradeType.RiftSectionGradeType_S)
		{
			_1 = 3307;
			return false;
		}
		if (m_compBagBase._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		if (!m_compBasicBase._0024bDD(configDataRiftSectionInfo.RiftLevelInfo.EnergySuccess * _1))
		{
			_1 = 2005;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024YrD(int _1)
	{
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(_1);
		if (configDataRiftChapterInfo == null)
		{
			return false;
		}
		foreach (int riftSectionId in configDataRiftChapterInfo.RiftSectionIds)
		{
			if (!_0024aRD(riftSectionId))
			{
				return false;
			}
		}
		return true;
	}

	public int _0024zrD(int _1)
	{
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(_1);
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

	public bool _0024XrD(int _1, out int _1)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1);
		if (configDataRiftSectionInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (configDataRiftSectionInfo.ChapterInfo != null && !_0024yrD(configDataRiftSectionInfo.ChapterInfo.ID, out _1))
		{
			return false;
		}
		if (configDataRiftSectionInfo.PreSectionId != 0 && !m_dcBase.IsSectionCompleted(configDataRiftSectionInfo.PreSectionId))
		{
			_1 = 3311;
			return false;
		}
		if (_0024aRD(_1))
		{
			_1 = 0;
			return true;
		}
		return _0024iLb._0024kkD(configDataRiftSectionInfo.UnlockConditions, out _1);
	}

	public bool _0024ncc(int _1, out int _1)
	{
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(_1);
		if (configDataRiftChapterInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (configDataRiftChapterInfo.ProgressOpenPoint != DateTime.MinValue && configDataRiftChapterInfo.ProgressOpenPoint > m_compBasicBase._0024QDD())
		{
			_1 = 3313;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024yrD(int _1, out int _1)
	{
		if (!_0024ncc(_1, out _1))
		{
			return false;
		}
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(_1);
		if (configDataRiftChapterInfo == null)
		{
			_1 = 3101;
			return false;
		}
		return _0024iLb._0024kkD(configDataRiftChapterInfo.UnlockConditions, out _1);
	}

	public bool _0024BEe(int _1, RiftSectionGradeType _1, out int _1)
	{
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(_1);
		if (configDataRiftChapterInfo == null)
		{
			_1 = 3101;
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
						riftSectionGradeType = _1;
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
					GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.RiftTotalStarCountUp);
					m_compEventPipeBase._0024AnD(gameEventDefault);
				}
			}
			m_compEventPipeBase._0024AnD(new EnumableGameEvent(GameEventIdDefine.RiftSectionPass, riftSectionInfo.ID));
		}
		RiftChapterInfo chapterInfo = m_dcBase.GetChapterInfo(_1);
		if (chapterInfo == null)
		{
			chapterInfo = new RiftChapterInfo();
			chapterInfo.m_id = _1;
			m_dcBase.AddChapterInfo(chapterInfo);
		}
		_1 = 0;
		return true;
	}

	public bool _0024aRD(int _1)
	{
		return m_dcBase.IsSectionCompleted(_1);
	}

	public int _0024ARD()
	{
		return m_dcBase.GetTotalStarCount();
	}

	public int _0024bRD()
	{
		return m_dcBase.GetLastTotalStarCountRank();
	}

	public int _0024BRD()
	{
		return m_dcBase.GetTotalAchievementCount();
	}

	public int _0024cRD()
	{
		return m_dcBase.GetLastTotalAchievementCountRank();
	}

	public ConfigDataRiftUnrealSeaInfo _0024CRD()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024ILb._0024FTD(OperationalActivityType.OperationalActivityType_RiftNewChapter);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024hCe(m_compBasicBase._0024Jpd()))
		{
			return null;
		}
		return ConfigDataRiftUnrealSeaInfo.GetEntryConfigByActivityId(iLBOperationalActivityBase._0024dCe());
	}

	public bool _0024dRD(int _1)
	{
		ConfigDataRiftUnrealSeaInfo configDataRiftUnrealSeaInfo = _0024CRD();
		if (configDataRiftUnrealSeaInfo == null)
		{
			return false;
		}
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1);
		if (configDataRiftSectionInfo == null || configDataRiftSectionInfo.ChapterInfo == null)
		{
			return false;
		}
		if (!configDataRiftUnrealSeaInfo.Chapters.Contains(configDataRiftSectionInfo.ChapterInfo.ID) && !configDataRiftUnrealSeaInfo.HardChapters.Contains(configDataRiftSectionInfo.ChapterInfo.ID) && !configDataRiftUnrealSeaInfo.RealChapters.Contains(configDataRiftSectionInfo.ChapterInfo.ID))
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataRiftSectionExtInfo(_1) == null)
		{
			return false;
		}
		return true;
	}

	public bool _0024DRD(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024jLb._0024lpD(GameFunctionType.GameFunctionType_UnrealSea, out _1))
		{
			return false;
		}
		ConfigDataRiftSectionExtInfo configDataRiftSectionExtInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionExtInfo(_1);
		if (configDataRiftSectionExtInfo.PreSection > 0 && !_0024aRD(configDataRiftSectionExtInfo.PreSection))
		{
			_1 = 3311;
			return false;
		}
		if (!_0024iLb._0024kkD(configDataRiftSectionExtInfo.UnlockCond, out _1))
		{
			return false;
		}
		if (configDataRiftSectionExtInfo.DaysSinceActivity > 0)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = _0024ILb._0024FTD(OperationalActivityType.OperationalActivityType_RiftNewChapter);
			if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024FCe().AddDays(configDataRiftSectionExtInfo.DaysSinceActivity) > m_compBasicBase._0024Jpd())
			{
				_1 = 3318;
				return false;
			}
		}
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1);
		if (configDataRiftSectionInfo.SectionContentType == RiftSectionContentType.RiftSectionContentType_Battle)
		{
			ConfigDataRiftLevelInfo configDataRiftLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftLevelInfo(configDataRiftSectionInfo.RiftLevelId);
			if (!_0024aRD(_1) && !m_compBasicBase._0024bDD(configDataRiftLevelInfo.FirstEnergySuccess))
			{
				_1 = 2005;
				return false;
			}
		}
		return true;
	}

	protected virtual void _0024cEe()
	{
		m_dcBase.ResetBattleLeveChallengeNums();
	}

	protected int _0024Ncc(int _1, RiftSectionGradeType _1)
	{
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(_1);
		if (configDataRiftChapterInfo == null)
		{
			return 0;
		}
		int num = 0;
		foreach (int riftSectionId in configDataRiftChapterInfo.RiftSectionIds)
		{
			RiftBattleLevelInfo levelInfoBySectionId = m_dcBase.GetLevelInfoBySectionId(riftSectionId);
			if (levelInfoBySectionId != null && levelInfoBySectionId.m_grade >= _1)
			{
				num++;
			}
		}
		return num;
	}

	public bool _0024ZrD(int _1, List<BagItem> _1, out int _1)
	{
		if (!_0024VrD(_1, out _1))
		{
			return false;
		}
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1);
		switch (configDataRiftSectionInfo.SectionContentType)
		{
		case RiftSectionContentType.RiftSectionContentType_Dialog:
			if (!m_dcBase.IsSectionCompleted(_1))
			{
				if (!_0024Qcc(configDataRiftSectionInfo, null, _1, out _1, _1))
				{
					return false;
				}
				_0024JLb.OutputFightOperateLog(_1, BattleType.BattleType_Rift, BattleControlType.BattleControlType_Mone, BattleResult.Win);
			}
			break;
		case RiftSectionContentType.RiftSectionContentType_Battle:
			m_compBattleBase._0024Hfd(BattleType.BattleType_Rift, _1, configDataRiftSectionInfo.RiftLevelInfo.BattleSceneId, configDataRiftSectionInfo.RiftLevelId);
			_0024JLb.OutputFightOperateLog(_1, BattleType.BattleType_Rift, BattleControlType.BattleControlType_Mone, BattleResult.Start);
			break;
		}
		return true;
	}

	public bool _0024CEe(int _1, RiftSectionGradeType _1, List<int> _1, List<int> _1, List<BagItem> _1, int _1, out int _1)
	{
		return _0024qcc(_1, (int)_1, _1: true, _1, _1, null, _1, _1, _1, _1, _1, out _1);
	}

	public bool _0024dEe(int _1, out int _1)
	{
		_0024occ(_1, out _1);
		m_dcBase.RemoveCompletedSection(_1);
		_1 = 0;
		return true;
	}

	private bool _0024occ(int _1, out int _1)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1);
		if (configDataRiftSectionInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (configDataRiftSectionInfo.RiftLevelInfo == null)
		{
			_1 = 0;
			return true;
		}
		m_compBattleBase._0024Vfd(configDataRiftSectionInfo.RiftLevelInfo.BattleSceneId, _1: true);
		_1 = 0;
		return true;
	}

	public bool _0024DEe(int _1, out int _1)
	{
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(_1);
		if (configDataRiftChapterInfo == null)
		{
			_1 = 3101;
			return false;
		}
		foreach (int riftSectionId in configDataRiftChapterInfo.RiftSectionIds)
		{
			_0024dEe(riftSectionId, out _1);
		}
		m_dcBase.RemoveCompleteChapter(_1);
		_1 = 0;
		return true;
	}

	public bool _0024Occ(List<int> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return true;
		}
		foreach (int item in _1)
		{
			if (!_0024aRD(item))
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024eEe(out int _1)
	{
		foreach (int completeSectionId in m_dcBase.GetCompleteSectionIds())
		{
			_0024occ(completeSectionId, out _1);
		}
		m_dcBase.ClearCompleteSections();
		m_dcBase.ClearChapters();
		_1 = 0;
		return true;
	}

	public void _0024EEe()
	{
		m_dcBase.ResetBattleLeveChallengeNums();
	}

	public int _0024fEe(int _1)
	{
		return _0024Tcc(_1, _1: true).Keys.Count;
	}

	public int _0024FEe(int _1)
	{
		return _0024Tcc(_1, _1: false).SelectMany((KeyValuePair<int, List<int>> keyValuePair) => keyValuePair.Value).Sum((int num) => _0024vrD(num)?.m_grade.GetStarCount() ?? 0);
	}

	public int _0024gEe()
	{
		return m_dcBase.GetTotalAchievementCount();
	}

	public void _0024pcc(int _1, int _1)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1);
		m_dcBase.CostBattleLevelChallengeNums(_1, _1);
		m_compBasicBase._0024deD(-configDataRiftSectionInfo.RiftLevelInfo.EnergySuccess * _1, GameFunctionType.GameFunctionType_RiftRaid, _1: true, _1.ToString());
		m_compBasicBase._0024CeD(configDataRiftSectionInfo.PlayerExpReward * _1, GameFunctionType.GameFunctionType_RiftRaid, _1.ToString());
		m_compEventPipeBase._0024AnD(new EnumableGameEvent(GameEventIdDefine.RiftSectionPass, _1));
	}

	protected void _0024Pcc(int _1, int _1)
	{
		ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(_1);
		RiftChapterInfo chapterInfo = m_dcBase.GetChapterInfo(_1);
		if (chapterInfo == null)
		{
			chapterInfo = new RiftChapterInfo();
			chapterInfo.m_id = _1;
			m_dcBase.AddChapterInfo(chapterInfo);
		}
		m_dcBase.AddGainedRewardIndex(_1, _1);
	}

	protected bool _0024qcc(int _1, int _1, bool _1, List<int> _1, List<int> _1, List<int> _1, List<BagItem> _1, List<BagItem> _1, List<BagItem> _1, List<BagItem> _1, int _1, out int _1)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1);
		if (configDataRiftSectionInfo == null)
		{
			_1 = 3101;
			return false;
		}
		bool flag = _0024dRD(_1);
		RiftBattleLevelInfo riftBattleLevelInfo = m_dcBase.GetLevelInfoBySectionId(_1);
		if (_1 == null)
		{
			_1 = new List<int>();
		}
		if (_1)
		{
			if (riftBattleLevelInfo == null)
			{
				riftBattleLevelInfo = new RiftBattleLevelInfo(_1);
				m_dcBase.AddLevelInfo(riftBattleLevelInfo);
			}
			if (!flag)
			{
				m_dcBase.CostBattleLevelChallengeNums(_1, 1);
			}
			if (configDataRiftSectionInfo.RiftLevelInfo != null && configDataRiftSectionInfo.RiftLevelInfo.BattleSceneInfo != null && configDataRiftSectionInfo.RiftLevelInfo.BattleSceneInfo.IsNeedStarStat && _1 > (int)riftBattleLevelInfo.m_grade)
			{
				m_dcBase.UpdateBattleLevelGrade(_1, (RiftSectionGradeType)_1);
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.RiftTotalStarCountUp);
				m_compEventPipeBase._0024AnD(gameEventDefault);
			}
			if (_1 != null)
			{
				foreach (int item in _1)
				{
					if (!m_compBattleBase._0024ufd(item) && !_0024Scc(item, _1, out _1))
					{
						return false;
					}
				}
			}
			if (_1 != null)
			{
				foreach (int item2 in _1)
				{
					if (!m_compBattleBase._0024Wfd(item2) && !_0024tcc(item2, _1, out _1))
					{
						return false;
					}
				}
			}
			if (flag)
			{
				if (!m_dcBase.IsSectionCompleted(configDataRiftSectionInfo.ID))
				{
					if (!_0024Qcc(configDataRiftSectionInfo, _1, _1, out _1, _1))
					{
						return false;
					}
				}
				else
				{
					m_compEventPipeBase._0024AnD(new EnumableGameEvent(GameEventIdDefine.RiftSectionPass, _1, 0, 0, 0, 0, 0, _1));
				}
			}
			else
			{
				if (_1 != null && configDataRiftSectionInfo.RiftLevelInfo != null && configDataRiftSectionInfo.RiftLevelInfo.NoviceSpeedReward > 0 && m_compBasicBase._0024KeD())
				{
					_0024evd(configDataRiftSectionInfo.RiftLevelInfo.NoviceSpeedReward, _1, out _1, GameFunctionType.GameFunctionType_Rift, configDataRiftSectionInfo.ID);
				}
				if (m_dcBase.IsSectionCompleted(configDataRiftSectionInfo.ID))
				{
					if (!_0024scc(configDataRiftSectionInfo, _1, _1, out _1))
					{
						return false;
					}
				}
				else if (!_0024Qcc(configDataRiftSectionInfo, _1, _1, out _1, _1))
				{
					return false;
				}
			}
		}
		else if (!flag && configDataRiftSectionInfo.RiftLevelInfo != null)
		{
			m_compBasicBase._0024deD(-configDataRiftSectionInfo.RiftLevelInfo.EnergyFail, GameFunctionType.GameFunctionType_Rift, _1: true, _1.ToString());
		}
		m_compBattleBase._0024nfd();
		_1 = 0;
		return true;
	}

	protected bool _0024Qcc(ConfigDataRiftSectionInfo _1, List<int> _1, List<BagItem> _1, out int _1, int _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			foreach (int item in _1)
			{
				m_compCharacterBase._0024chD(item, _1.RiftLevelInfo.FirstCharacterExpReward, GameFunctionType.GameFunctionType_Rift);
			}
		}
		if (_1.RiftLevelInfo != null)
		{
			m_compBasicBase._0024deD(-_1.RiftLevelInfo.FirstEnergySuccess, GameFunctionType.GameFunctionType_Rift, _1: true, _1.ToString());
		}
		if (!_0024evd(_1.FirstRewardDropId, _1, out _1, GameFunctionType.GameFunctionType_Rift, _1.ID))
		{
			return false;
		}
		m_dcBase.AddCompletedSection(_1.ID);
		m_compBasicBase._0024CeD(_1.FirstPlayerExpReward, GameFunctionType.GameFunctionType_Rift, _1.ToString());
		m_compEventPipeBase._0024AnD(new EnumableGameEvent(GameEventIdDefine.RiftSectionPass, _1, 0, 0, 0, 0, 0, _1));
		Dictionary<string, string> dictionary = new Dictionary<string, string> { 
		{
			"stagetypeid",
			_1.ToString()
		} };
		_0024JLb.OutputWebActivityOperateLog("fight", WebActivityEventId.WebActivityEventId_FinishRiftSection, dictionary);
		_1 = 0;
		return true;
	}

	private MultiDropFuncType _0024rcc(ConfigDataRiftSectionInfo _1)
	{
		return _1.ChapterInfo.Hard switch
		{
			RiftChapterDifficult.RiftChapterDifficult_Normal => MultiDropFuncType.MultiDropFuncType_RiftNormal, 
			RiftChapterDifficult.RiftChapterDifficult_Hard => MultiDropFuncType.MultiDropFuncType_RiftHard, 
			_ => MultiDropFuncType.MultiDropFuncType_None, 
		};
	}

	protected int _0024Rcc(ConfigDataRiftSectionInfo _1)
	{
		UTuple<bool, int> uTuple = new UTuple<bool, int>(_1: false, 0);
		MultiDropFuncType multiDropFuncType = _0024rcc(_1);
		uTuple = _0024ILb._0024VvD(multiDropFuncType);
		if (!uTuple.Item1)
		{
			return 1;
		}
		return uTuple.Item2;
	}

	protected bool _0024scc(ConfigDataRiftSectionInfo _1, List<int> _1, List<BagItem> _1, out int _1)
	{
		int iD = _1.ID;
		m_compBasicBase._0024CeD(_1.PlayerExpReward, GameFunctionType.GameFunctionType_Rift, iD.ToString());
		if (_1 != null && _1.Count > 0)
		{
			foreach (int item in _1)
			{
				m_compCharacterBase._0024chD(item, _1.RiftLevelInfo.CharacterExpReward, GameFunctionType.GameFunctionType_Rift);
			}
		}
		if (_1.RiftLevelInfo != null)
		{
			m_compBasicBase._0024deD(-_1.RiftLevelInfo.EnergySuccess, GameFunctionType.GameFunctionType_Rift, _1: true, iD.ToString());
			if (!_0024evd(_1.RiftLevelInfo.DropId, _1, out _1, GameFunctionType.GameFunctionType_Rift, _1.ID))
			{
				return false;
			}
			int multiRate = _0024Rcc(_1);
			if (multiRate > 1 && _1 != null)
			{
				for (int i = 1; i < multiRate; i++)
				{
					_1.ForEach((BagItem bagItem) =>
					{
						m_compBagBase._0024pcD(bagItem, GameFunctionType.GameFunctionType_RiftRaid);
					});
				}
				_1.ForEach((BagItem bagItem) =>
				{
					bagItem.m_count *= multiRate;
				});
			}
		}
		m_compEventPipeBase._0024AnD(new EnumableGameEvent(GameEventIdDefine.RiftSectionPass, iD, 0, 0, 0, 0, 0, _1));
		_1 = 0;
		return true;
	}

	protected bool _0024Scc(int _1, List<BagItem> _1, out int _1)
	{
		m_compBattleBase._0024Ufd(_1);
		if (ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(_1) != null)
		{
			m_dcBase.AddTotalAchievementCount(1);
		}
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.RiftTotalAchievementCountUp);
		m_compEventPipeBase._0024AnD(gameEventDefault);
		_0024JLb.OutputAchievementOperateLog(AchievementType.AchievementType_Rift, _1);
		ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(_1);
		if (!_0024evd(configDataBattleAchievementInfo.Reward, _1, out _1, GameFunctionType.GameFunctionType_BattleAchievement, _1))
		{
			return false;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string> { 
		{
			"achievementid",
			_1.ToString()
		} };
		_0024JLb.OutputWebActivityOperateLog("finishtask", WebActivityEventId.WebActivityEventId_CompleteRiftAchievement, dictionary);
		return true;
	}

	protected bool _0024tcc(int _1, List<BagItem> _1, out int _1)
	{
		m_compBattleBase._0024xfd(_1);
		ConfigDataBattleTreasureBoxInfo configDataBattleTreasureBoxInfo = ConfigDataLoader.Instance.GetConfigDataBattleTreasureBoxInfo(_1);
		if (!_0024evd(configDataBattleTreasureBoxInfo.DropId, _1, out _1, GameFunctionType.GameFunctionType_TreasureBox, _1))
		{
			return false;
		}
		return true;
	}

	protected abstract bool _0024evd(int _1, List<BagItem> _1, out int _1, GameFunctionType _1, int _1);

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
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

	public void OnEvent(GameEvent _1)
	{
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.PlayerLevelUp:
		case GameEventIdDefine.RiftSectionPass:
		case GameEventIdDefine.CompleteMission:
		case GameEventIdDefine.CompleteWayPointEvent:
		case GameEventIdDefine.CampDialogComplete:
		{
			ConfigDataRiftChapterInfo configDataRiftChapterInfo = null;
			foreach (ConfigDataRiftChapterInfo item in _0024kLb)
			{
				if (_0024yrD(item.ID, out var _))
				{
					configDataRiftChapterInfo = item;
					break;
				}
			}
			if (configDataRiftChapterInfo != null)
			{
				_0024kLb.Remove(configDataRiftChapterInfo);
				m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.RiftChapterUnlock, configDataRiftChapterInfo.ID));
			}
			break;
		}
		}
	}

	private IDictionary<int, List<int>> _0024Tcc(int _1, bool _1)
	{
		List<int> completedSectionIds = m_dcBase.GetCompleteSectionIds();
		IList<int> list = _0024ucc();
		Dictionary<int, List<int>> chapterIdAndCompletedSections = new Dictionary<int, List<int>>();
		if (_1)
		{
			foreach (int chapterId in list)
			{
				ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(chapterId);
				if (configDataRiftChapterInfo.RiftSectionIds.Intersect(completedSectionIds).Count() != Enumerable.Count(configDataRiftChapterInfo.RiftSectionIds))
				{
					continue;
				}
				if (_1 == -1)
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
					if (configDataRiftChapterInfo.Hard != (RiftChapterDifficult)_1)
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
		else if (_1 == -1)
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
					if (configDataRiftSectionInfo.ChapterInfo.Hard == (RiftChapterDifficult)_1)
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

	private IList<int> _0024ucc()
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

	protected void _0024Ucc(int _1, bool _1, out List<int> _1, out List<int> _1, out int _1)
	{
		_1 = new List<int>();
		_1 = new List<int>();
		_1 = 0;
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		if (configDataBattleSceneInfo == null)
		{
			return;
		}
		if (configDataBattleSceneInfo.BattleAchievementIds != null)
		{
			if (_1)
			{
				_1.AddRange(configDataBattleSceneInfo.BattleAchievementIds);
			}
			else
			{
				foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
				{
					if (!m_compBattleBase._0024ufd(battleAchievementId))
					{
						_1.Add(battleAchievementId);
					}
				}
			}
		}
		if (configDataBattleSceneInfo.BattleTreasureBoxIds != null)
		{
			if (_1)
			{
				_1.AddRange(configDataBattleSceneInfo.BattleTreasureBoxIds);
			}
			else
			{
				foreach (int battleTreasureBoxId in configDataBattleSceneInfo.BattleTreasureBoxIds)
				{
					if (!m_compBattleBase._0024Wfd(battleTreasureBoxId))
					{
						_1.Add(battleTreasureBoxId);
					}
				}
			}
		}
		if (configDataBattleSceneInfo.IsNeedStarStat)
		{
			_1 = 3;
		}
	}

	private IEnumerable<BattleType> _0024GEe()
	{
		return new List<BattleType> { BattleType.BattleType_Rift };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024nFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GEe
		return this._0024GEe();
	}

	private bool _0024hEe(BattleType _1, out int _1)
	{
		int num = m_compBattleBase._0024Gfd(0);
		if (_0024dRD(num))
		{
			_1 = 4181;
			return false;
		}
		int num2 = m_compBattleBase._0024Gfd(1);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(num2);
		if (configDataBattleSceneInfo != null && m_compCharacterBase._0024phD(configDataBattleSceneInfo.AttackStaticActorPoolId))
		{
			_1 = 4181;
			return false;
		}
		_1 = 0;
		return true;
	}

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hEe
		return this._0024hEe(_1, out _1);
	}

	private IEnumerable<int> _0024HEe(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HEe
		return this._0024HEe(_1);
	}

	private BattleBase _0024iEe(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iEe
		return this._0024iEe(_1, _1);
	}

	private void _0024IEe(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IEe
		this._0024IEe(_1);
	}

	private void _0024jEe(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jEe
		this._0024jEe(_1, out _1);
	}

	private BattleCamp _0024JEe(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JEe
		return this._0024JEe(_1);
	}

	private bool _0024kEe(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kEe
		return this._0024kEe(_1);
	}

	private bool _0024KEe(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KEe
		return this._0024KEe(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024lEe(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lEe
		this._0024lEe(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024LEe(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		int[] array = m_compBattleBase._0024hfd();
		if (array.Length < 2)
		{
			_0024mPB("BattleType_Rift param count invalid");
		}
		else
		{
			_1 = array[1];
		}
	}

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LEe
		this._0024LEe(_1, ref _1, ref _1, _1);
	}

	private void _0024mEe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mEe
		this._0024mEe(_1, _1, ref _1, ref _1);
	}

	private void _0024MEe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MEe
		this._0024MEe(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024nEe(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nEe
		return this._0024nEe(_1);
	}
}
