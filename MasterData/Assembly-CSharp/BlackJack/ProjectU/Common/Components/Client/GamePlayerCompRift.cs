using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompRift : GamePlayerCompRiftBase, IGamePlayerCompRift, IGamePlayerRift, IGamePlayerRiftBase, IGamePlayerCompRiftBase, IGamePlayerComp
{
	private RiftDataContainer _0024cEb;

	private IGamePlayerCompBasicCtx _0024CEb;

	private IGamePlayerCompBattle _0024dEb;

	private IGamePlayerCompBag _0024DEb;

	public GamePlayerCompRift(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024cEb = m_dcBase as RiftDataContainer;
		_0024CEb = m_compBasicBase as GamePlayerCompBasicCtx;
		_0024dEb = m_compBattleBase as GamePlayerCompBattle;
		_0024DEb = m_compBagBase as GamePlayerCompBag;
		return true;
	}

	protected override bool _0024oZd(int _1, List<BagItem> _1, out int _1, GameFunctionType _1, int _1)
	{
		_1 = 0;
		return true;
	}

	public void _0024OZd(int _1, RiftSectionGradeType _1, List<int> _1, List<int> _1)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1);
		if (configDataRiftSectionInfo == null || !_0024pWD(_1, out var _))
		{
			return;
		}
		m_dcBase.AddCompletedSection(_1);
		if (configDataRiftSectionInfo.SectionContentType != RiftSectionContentType.RiftSectionContentType_Battle)
		{
			return;
		}
		RiftBattleLevelInfo levelInfoBySectionId = m_dcBase.GetLevelInfoBySectionId(_1);
		if (levelInfoBySectionId == null)
		{
			levelInfoBySectionId = new RiftBattleLevelInfo(_1);
			levelInfoBySectionId.m_grade = _1;
			m_dcBase.AddLevelInfo(levelInfoBySectionId);
		}
		m_compBasicBase._0024bjD(configDataRiftSectionInfo.PlayerExpReward, GameFunctionType.GameFunctionType_Rift, _1.ToString());
		m_dcBase.CostBattleLevelChallengeNums(_1, 1);
		m_dcBase.UpdateBattleLevelGrade(_1, _1);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.RiftTotalStarCountUp);
		m_compEventPipeBase._0024QsD(gameEventDefault);
		int battleSceneId = configDataRiftSectionInfo.RiftLevelInfo.BattleSceneId;
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(battleSceneId);
		foreach (ConfigDataBattleAchievementInfo battleAchievementInfo in configDataBattleSceneInfo.BattleAchievementInfos)
		{
			if ((_1.Contains(1) || _1.Contains(battleAchievementInfo.ID)) && !m_compBattleBase._0024wJd(battleAchievementInfo.ID))
			{
				m_compBattleBase._0024WJd(battleAchievementInfo.ID);
			}
		}
		foreach (ConfigDataBattleTreasureBoxInfo battleTreasureBoxInfo in configDataBattleSceneInfo.BattleTreasureBoxInfos)
		{
			if ((_1.Contains(1) || _1.Contains(battleTreasureBoxInfo.ID)) && !_0024dEb._0024YJd(battleTreasureBoxInfo.ID))
			{
				_0024dEb._0024zJd(battleTreasureBoxInfo.ID);
			}
		}
		if (_0024cEb.IsSectionCompleted(_1))
		{
			_0024CEb._0024BjD(-configDataRiftSectionInfo.RiftLevelInfo.EnergySuccess, GameFunctionType.GameFunctionType_Rift, _1: true, _1.ToString());
			return;
		}
		_0024CEb._0024BjD(-configDataRiftSectionInfo.RiftLevelInfo.FirstEnergySuccess, GameFunctionType.GameFunctionType_Rift, _1: true, _1.ToString());
		_0024cEb.AddCompletedSection(configDataRiftSectionInfo.ID);
	}

	public void _0024pZd(int _1)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1);
		if (configDataRiftSectionInfo == null)
		{
			return;
		}
		switch (configDataRiftSectionInfo.SectionContentType)
		{
		case RiftSectionContentType.RiftSectionContentType_Dialog:
			if (!m_dcBase.IsSectionCompleted(_1))
			{
				m_dcBase.AddCompletedSection(_1);
				_0024CEb._0024bjD(configDataRiftSectionInfo.PlayerExpReward, GameFunctionType.GameFunctionType_Rift, _1.ToString());
			}
			break;
		case RiftSectionContentType.RiftSectionContentType_Battle:
			_0024dEb._0024JJd(BattleType.BattleType_Rift, _1, configDataRiftSectionInfo.RiftLevelInfo.BattleSceneId);
			break;
		}
	}

	public void _0024PZd(int _1, int _1, bool _1, List<int> _1, List<int> _1, BattleRecord _1, int _1, bool _1)
	{
		BattleResultStatInfo battleResultStatInfo = _0024dEb._0024OTd();
		int _2 = 0;
		bool flag = _0024UWD(_1);
		if (_1)
		{
			string key = m_compBasicBase._0024ojD();
			if (!battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(key, out var value))
			{
				_0024hQB("OnRiftBattleSectionFinished, GameEvent::RiftSectionPass Push Failed,SectionId={0}", _1);
			}
			if (value != null && _1 != 0)
			{
				value.Remove(_1);
			}
			if (_1)
			{
				int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WorldRiftBattleTicketId);
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataConfigableConstInt);
				_0024DEb._0024MhD(configDataItemInfo.ItemType, configDataItemInfo.ID, 1, GameFunctionType.GameFunctionType_Rift, _1.ToString() ?? "");
			}
			_0024PEc(_1, _1, _1: true, _1, _1, value, null, null, null, null, battleResultStatInfo.m_battleTurnCount, out _2);
		}
		else if (!flag)
		{
			_0024PEc(_1, _1, _1: false, _1, _1, null, null, null, null, null, 0, out _2);
		}
		if (_1)
		{
			_0024dEb._0024Ckd(BattleType.BattleType_Rift, _1, battleResultStatInfo._0024MEb());
		}
	}

	public void _0024qZd(int _1, int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1) != null)
		{
			_0024OEc(_1, _1);
		}
	}

	public void _0024QZd(int _1, int _1)
	{
		RiftChapterInfo chapterInfo = _0024cEb.GetChapterInfo(_1);
		if (chapterInfo == null)
		{
			chapterInfo = new RiftChapterInfo();
			chapterInfo.m_id = _1;
			_0024cEb.AddChapterInfo(chapterInfo);
		}
		_0024cEb.AddGainedRewardIndex(_1, _1);
	}

	public IEnumerable<RiftChapterInfo> _0024rZd(int _1)
	{
		ConfigDataRiftBookInfo configDataRiftBookInfo = ConfigDataLoader.Instance.GetConfigDataRiftBookInfo(_1);
		if (configDataRiftBookInfo == null)
		{
			return null;
		}
		List<RiftChapterInfo> list = new List<RiftChapterInfo>();
		foreach (int chapter in configDataRiftBookInfo.Chapters)
		{
			RiftChapterInfo chapterInfo = m_dcBase.GetChapterInfo(chapter);
			if (chapterInfo != null)
			{
				list.Add(chapterInfo);
			}
		}
		return list;
	}

	public bool _0024kjB(int _1)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1);
		if (configDataRiftSectionInfo == null)
		{
			return false;
		}
		if (m_dcBase.IsSectionCompleted(_1))
		{
			return configDataRiftSectionInfo.SectionBehavieType == RiftSectionBehavieType.RiftSectionBehavieType_Scenario;
		}
		int _2 = 0;
		return _0024pWD(_1, out _2);
	}

	public RiftSectionBehavieInfo _0024KjB(int _1)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1);
		if (configDataRiftSectionInfo == null)
		{
			return null;
		}
		int _2 = 0;
		RiftSectionBehavieInfo riftSectionBehavieInfo = new RiftSectionBehavieInfo();
		riftSectionBehavieInfo.m_sectionId = _1;
		riftSectionBehavieInfo.m_isCompleted = m_dcBase.IsSectionCompleted(_1);
		riftSectionBehavieInfo.m_isUnlock = _0024pWD(_1, out _2);
		if (configDataRiftSectionInfo.SectionContentType == RiftSectionContentType.RiftSectionContentType_Battle)
		{
			riftSectionBehavieInfo.m_levelInfo = m_dcBase.GetLevelInfoBySectionId(_1);
			ConfigDataRiftLevelInfo configDataRiftLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftLevelInfo(configDataRiftSectionInfo.RiftLevelId);
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataRiftLevelInfo.BattleSceneId);
			foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
			{
				if (m_compBattleBase._0024wJd(battleAchievementId))
				{
					riftSectionBehavieInfo.m_achievements.Add(battleAchievementId);
				}
			}
			foreach (int battleTreasureBoxId in configDataBattleSceneInfo.BattleTreasureBoxIds)
			{
				if (m_compBattleBase._0024YJd(battleTreasureBoxId))
				{
					riftSectionBehavieInfo.m_treasureBoxIds.Add(battleTreasureBoxId);
				}
			}
		}
		return riftSectionBehavieInfo;
	}

	public RiftChapterBehavieInfo _0024RZd(int _1)
	{
		RiftChapterBehavieInfo riftChapterBehavieInfo = new RiftChapterBehavieInfo();
		riftChapterBehavieInfo.m_id = _1;
		riftChapterBehavieInfo.m_gradeSCount = _0024nEc(_1, RiftSectionGradeType.RiftSectionGradeType_S);
		riftChapterBehavieInfo.m_gradeACount = _0024nEc(_1, RiftSectionGradeType.RiftSectionGradeType_A);
		riftChapterBehavieInfo.m_gradeBCount = _0024nEc(_1, RiftSectionGradeType.RiftSectionGradeType_B);
		riftChapterBehavieInfo.m_gotStarCount = _0024QWD(_1);
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(_1);
		if (configDataRiftChapterInfo == null)
		{
			return null;
		}
		foreach (ConfigDataRiftSectionInfo riftSectionInfo in configDataRiftChapterInfo.RiftSectionInfos)
		{
			int _2 = 0;
			RiftSectionBehavieInfo riftSectionBehavieInfo = new RiftSectionBehavieInfo();
			riftSectionBehavieInfo.m_sectionId = riftSectionInfo.ID;
			riftSectionBehavieInfo.m_isCompleted = _0024cEb.IsSectionCompleted(riftSectionInfo.ID);
			riftSectionBehavieInfo.m_isUnlock = riftSectionBehavieInfo.m_isCompleted || _0024pWD(riftSectionInfo.ID, out _2);
			if (riftSectionInfo.SectionContentType == RiftSectionContentType.RiftSectionContentType_Battle)
			{
				riftSectionBehavieInfo.m_levelInfo = _0024cEb.GetLevelInfoBySectionId(riftSectionInfo.ID);
				ConfigDataRiftLevelInfo configDataRiftLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftLevelInfo(riftSectionInfo.RiftLevelId);
				ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataRiftLevelInfo.BattleSceneId);
				foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
				{
					if (m_compBattleBase._0024wJd(battleAchievementId))
					{
						riftSectionBehavieInfo.m_achievements.Add(battleAchievementId);
					}
				}
				foreach (int battleTreasureBoxId in configDataBattleSceneInfo.BattleTreasureBoxIds)
				{
					if (m_compBattleBase._0024YJd(battleTreasureBoxId))
					{
						riftSectionBehavieInfo.m_treasureBoxIds.Add(battleTreasureBoxId);
					}
				}
			}
			riftChapterBehavieInfo.m_sectionInfos.Add(riftSectionBehavieInfo);
			riftChapterBehavieInfo.m_gainedAchievements.AddRange(riftSectionBehavieInfo.m_achievements);
			riftChapterBehavieInfo.m_levelTreaurseIds.AddRange(riftSectionBehavieInfo.m_treasureBoxIds);
		}
		RiftChapterInfo chapterInfo = _0024cEb.GetChapterInfo(_1);
		if (chapterInfo != null)
		{
			riftChapterBehavieInfo.m_gainedRewardIdxes.AddRange(chapterInfo.m_gainedRewardIndexes);
		}
		return riftChapterBehavieInfo;
	}

	public bool _0024sZd()
	{
		if (m_compBattleBase._0024iJd() != BattleType.BattleType_Rift)
		{
			return false;
		}
		int num = m_compBattleBase._0024IJd(0);
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(num);
		if (configDataRiftSectionInfo == null)
		{
			return false;
		}
		if (_0024UWD(num))
		{
			return false;
		}
		int num2 = m_compBattleBase._0024IJd(1);
		if (configDataRiftSectionInfo.ChapterInfo.Hard != RiftChapterDifficult.RiftChapterDifficult_Normal && configDataRiftSectionInfo.ChapterInfo.Hard != RiftChapterDifficult.RiftChapterDifficult_Hard)
		{
			return false;
		}
		if (configDataRiftSectionInfo.SectionBehavieType != RiftSectionBehavieType.RiftSectionBehavieType_Scenario && configDataRiftSectionInfo.SectionBehavieType != RiftSectionBehavieType.RiftSectionBehavieType_Event && configDataRiftSectionInfo.SectionBehavieType != RiftSectionBehavieType.RiftSectionBehavieType_Hide)
		{
			return false;
		}
		if (m_dcBase.IsSectionCompleted(configDataRiftSectionInfo.ID))
		{
			List<int>  = null;
			List<int> _2 = null;
			int _3 = 0;
			_0024uEc(num2, _1: false, out , out _2, out _3);
			bool flag = false;
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(num2);
			if (configDataBattleSceneInfo != null && !configDataBattleSceneInfo.IsNeedStarStat)
			{
				flag = true;
			}
			RiftBattleLevelInfo levelInfoBySectionId = _0024cEb.GetLevelInfoBySectionId(num);
			if (levelInfoBySectionId != null && (int)levelInfoBySectionId.m_grade >= _3)
			{
				flag = true;
			}
			if ((.Count == 0 && _2.Count == 0) & flag)
			{
				return false;
			}
		}
		return true;
	}
}
