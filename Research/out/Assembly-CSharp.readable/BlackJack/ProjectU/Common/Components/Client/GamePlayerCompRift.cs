using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompRift : GamePlayerCompRiftBase, IGamePlayerCompRift, IGamePlayerRift, IGamePlayerRiftBase, IGamePlayerCompRiftBase, IGamePlayerComp
{
	private RiftDataContainer _0024ZEb;

	private IGamePlayerCompBasicCtx _0024afb;

	private IGamePlayerCompBattle _0024Afb;

	private IGamePlayerCompBag _0024bfb;

	public GamePlayerCompRift(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024ZEb = m_dcBase as RiftDataContainer;
		_0024afb = m_compBasicBase as GamePlayerCompBasicCtx;
		_0024Afb = m_compBattleBase as GamePlayerCompBattle;
		_0024bfb = m_compBagBase as GamePlayerCompBag;
		return true;
	}

	protected override bool _0024qAD(int p1, List<BagItem> p2, out int p3, GameFunctionType p4, int p5)
	{
		p3 = 0;
		return true;
	}

	public void _0024QAD(int p1, RiftSectionGradeType p2, List<int> p3, List<int> p4)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p1);
		if (configDataRiftSectionInfo == null || !_0024rXD(p1, out var _))
		{
			return;
		}
		m_dcBase.AddCompletedSection(p1);
		if (configDataRiftSectionInfo.SectionContentType != RiftSectionContentType.RiftSectionContentType_Battle)
		{
			return;
		}
		RiftBattleLevelInfo levelInfoBySectionId = m_dcBase.GetLevelInfoBySectionId(p1);
		if (levelInfoBySectionId == null)
		{
			levelInfoBySectionId = new RiftBattleLevelInfo(p1);
			levelInfoBySectionId.m_grade = p2;
			m_dcBase.AddLevelInfo(levelInfoBySectionId);
		}
		m_compBasicBase._0024dkD(configDataRiftSectionInfo.PlayerExpReward, GameFunctionType.GameFunctionType_Rift, p1.ToString());
		m_dcBase.CostBattleLevelChallengeNums(p1, 1);
		m_dcBase.UpdateBattleLevelGrade(p1, p2);
		GameEventDefault p6 = new GameEventDefault(GameEventIdDefine.RiftTotalStarCountUp);
		m_compEventPipeBase._0024StD(p6);
		int battleSceneId = configDataRiftSectionInfo.RiftLevelInfo.BattleSceneId;
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(battleSceneId);
		foreach (ConfigDataBattleAchievementInfo battleAchievementInfo in configDataBattleSceneInfo.BattleAchievementInfos)
		{
			if ((p3.Contains(1) || p3.Contains(battleAchievementInfo.ID)) && !m_compBattleBase._0024yKd(battleAchievementInfo.ID))
			{
				m_compBattleBase._0024YKd(battleAchievementInfo.ID);
			}
		}
		foreach (ConfigDataBattleTreasureBoxInfo battleTreasureBoxInfo in configDataBattleSceneInfo.BattleTreasureBoxInfos)
		{
			if ((p4.Contains(1) || p4.Contains(battleTreasureBoxInfo.ID)) && !_0024Afb._0024Ald(battleTreasureBoxInfo.ID))
			{
				_0024Afb._0024bld(battleTreasureBoxInfo.ID);
			}
		}
		if (_0024ZEb.IsSectionCompleted(p1))
		{
			_0024afb._0024DkD(-configDataRiftSectionInfo.RiftLevelInfo.EnergySuccess, GameFunctionType.GameFunctionType_Rift, p3: true, p1.ToString());
			return;
		}
		_0024afb._0024DkD(-configDataRiftSectionInfo.RiftLevelInfo.FirstEnergySuccess, GameFunctionType.GameFunctionType_Rift, p3: true, p1.ToString());
		_0024ZEb.AddCompletedSection(configDataRiftSectionInfo.ID);
	}

	public void _0024rAD(int p1)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p1);
		if (configDataRiftSectionInfo == null)
		{
			return;
		}
		switch (configDataRiftSectionInfo.SectionContentType)
		{
		case RiftSectionContentType.RiftSectionContentType_Dialog:
			if (!m_dcBase.IsSectionCompleted(p1))
			{
				m_dcBase.AddCompletedSection(p1);
				_0024afb._0024dkD(configDataRiftSectionInfo.PlayerExpReward, GameFunctionType.GameFunctionType_Rift, p1.ToString());
			}
			break;
		case RiftSectionContentType.RiftSectionContentType_Battle:
			_0024Afb._0024LKd(BattleType.BattleType_Rift, p1, configDataRiftSectionInfo.RiftLevelInfo.BattleSceneId);
			break;
		}
	}

	public void _0024RAD(int p1, int p2, bool p3, List<int> p4, List<int> p5, BattleRecord p6, int p7, bool p8)
	{
		BattleResultStatInfo battleResultStatInfo = _0024Afb._0024QUd();
		int p9 = 0;
		bool flag = _0024WXD(p1);
		if (p3)
		{
			string key = m_compBasicBase._0024qkD();
			if (!battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(key, out var value))
			{
				_0024PrB("OnRiftBattleSectionFinished, GameEvent::RiftSectionPass Push Failed,SectionId={0}", p1);
			}
			if (value != null && p7 != 0)
			{
				value.Remove(p7);
			}
			if (p8)
			{
				int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WorldRiftBattleTicketId);
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataConfigableConstInt);
				_0024bfb._0024OiD(configDataItemInfo.ItemType, configDataItemInfo.ID, 1, GameFunctionType.GameFunctionType_Rift, p1.ToString() ?? "");
			}
			_0024DFc(p1, p2, p3: true, p4, p5, value, null, null, null, null, battleResultStatInfo.m_battleTurnCount, out p9);
		}
		else if (!flag)
		{
			_0024DFc(p1, p2, p3: false, p4, p5, null, null, null, null, null, 0, out p9);
		}
		if (p3)
		{
			_0024Afb._0024Eld(BattleType.BattleType_Rift, p6, battleResultStatInfo._0024Sfb());
		}
	}

	public void _0024sAD(int p1, int p2)
	{
		if (ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p1) != null)
		{
			_0024CFc(p1, p2);
		}
	}

	public void _0024SAD(int p1, int p2)
	{
		RiftChapterInfo chapterInfo = _0024ZEb.GetChapterInfo(p1);
		if (chapterInfo == null)
		{
			chapterInfo = new RiftChapterInfo();
			chapterInfo.m_id = p1;
			_0024ZEb.AddChapterInfo(chapterInfo);
		}
		_0024ZEb.AddGainedRewardIndex(p1, p2);
	}

	public IEnumerable<RiftChapterInfo> _0024tAD(int p1)
	{
		ConfigDataRiftBookInfo configDataRiftBookInfo = ConfigDataLoader.Instance.GetConfigDataRiftBookInfo(p1);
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

	public bool _0024SJB(int p1)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p1);
		if (configDataRiftSectionInfo == null)
		{
			return false;
		}
		if (m_dcBase.IsSectionCompleted(p1))
		{
			return configDataRiftSectionInfo.SectionBehavieType == RiftSectionBehavieType.RiftSectionBehavieType_Scenario;
		}
		int p2 = 0;
		return _0024rXD(p1, out p2);
	}

	public RiftSectionBehavieInfo _0024tJB(int p1)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p1);
		if (configDataRiftSectionInfo == null)
		{
			return null;
		}
		int p2 = 0;
		RiftSectionBehavieInfo riftSectionBehavieInfo = new RiftSectionBehavieInfo();
		riftSectionBehavieInfo.m_sectionId = p1;
		riftSectionBehavieInfo.m_isCompleted = m_dcBase.IsSectionCompleted(p1);
		riftSectionBehavieInfo.m_isUnlock = _0024rXD(p1, out p2);
		if (configDataRiftSectionInfo.SectionContentType == RiftSectionContentType.RiftSectionContentType_Battle)
		{
			riftSectionBehavieInfo.m_levelInfo = m_dcBase.GetLevelInfoBySectionId(p1);
			ConfigDataRiftLevelInfo configDataRiftLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftLevelInfo(configDataRiftSectionInfo.RiftLevelId);
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataRiftLevelInfo.BattleSceneId);
			foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
			{
				if (m_compBattleBase._0024yKd(battleAchievementId))
				{
					riftSectionBehavieInfo.m_achievements.Add(battleAchievementId);
				}
			}
			foreach (int battleTreasureBoxId in configDataBattleSceneInfo.BattleTreasureBoxIds)
			{
				if (m_compBattleBase._0024Ald(battleTreasureBoxId))
				{
					riftSectionBehavieInfo.m_treasureBoxIds.Add(battleTreasureBoxId);
				}
			}
		}
		return riftSectionBehavieInfo;
	}

	public RiftChapterBehavieInfo _0024TAD(int p1)
	{
		RiftChapterBehavieInfo riftChapterBehavieInfo = new RiftChapterBehavieInfo();
		riftChapterBehavieInfo.m_id = p1;
		riftChapterBehavieInfo.m_gradeSCount = _0024bFc(p1, RiftSectionGradeType.RiftSectionGradeType_S);
		riftChapterBehavieInfo.m_gradeACount = _0024bFc(p1, RiftSectionGradeType.RiftSectionGradeType_A);
		riftChapterBehavieInfo.m_gradeBCount = _0024bFc(p1, RiftSectionGradeType.RiftSectionGradeType_B);
		riftChapterBehavieInfo.m_gotStarCount = _0024SXD(p1);
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(p1);
		if (configDataRiftChapterInfo == null)
		{
			return null;
		}
		foreach (ConfigDataRiftSectionInfo riftSectionInfo in configDataRiftChapterInfo.RiftSectionInfos)
		{
			int p2 = 0;
			RiftSectionBehavieInfo riftSectionBehavieInfo = new RiftSectionBehavieInfo();
			riftSectionBehavieInfo.m_sectionId = riftSectionInfo.ID;
			riftSectionBehavieInfo.m_isCompleted = _0024ZEb.IsSectionCompleted(riftSectionInfo.ID);
			riftSectionBehavieInfo.m_isUnlock = riftSectionBehavieInfo.m_isCompleted || _0024rXD(riftSectionInfo.ID, out p2);
			if (riftSectionInfo.SectionContentType == RiftSectionContentType.RiftSectionContentType_Battle)
			{
				riftSectionBehavieInfo.m_levelInfo = _0024ZEb.GetLevelInfoBySectionId(riftSectionInfo.ID);
				ConfigDataRiftLevelInfo configDataRiftLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftLevelInfo(riftSectionInfo.RiftLevelId);
				ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataRiftLevelInfo.BattleSceneId);
				foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
				{
					if (m_compBattleBase._0024yKd(battleAchievementId))
					{
						riftSectionBehavieInfo.m_achievements.Add(battleAchievementId);
					}
				}
				foreach (int battleTreasureBoxId in configDataBattleSceneInfo.BattleTreasureBoxIds)
				{
					if (m_compBattleBase._0024Ald(battleTreasureBoxId))
					{
						riftSectionBehavieInfo.m_treasureBoxIds.Add(battleTreasureBoxId);
					}
				}
			}
			riftChapterBehavieInfo.m_sectionInfos.Add(riftSectionBehavieInfo);
			riftChapterBehavieInfo.m_gainedAchievements.AddRange(riftSectionBehavieInfo.m_achievements);
			riftChapterBehavieInfo.m_levelTreaurseIds.AddRange(riftSectionBehavieInfo.m_treasureBoxIds);
		}
		RiftChapterInfo chapterInfo = _0024ZEb.GetChapterInfo(p1);
		if (chapterInfo != null)
		{
			riftChapterBehavieInfo.m_gainedRewardIdxes.AddRange(chapterInfo.m_gainedRewardIndexes);
		}
		return riftChapterBehavieInfo;
	}

	public bool _0024uAD()
	{
		if (m_compBattleBase._0024kKd() != BattleType.BattleType_Rift)
		{
			return false;
		}
		int p = m_compBattleBase._0024KKd(0);
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p);
		if (configDataRiftSectionInfo == null)
		{
			return false;
		}
		if (_0024WXD(p))
		{
			return false;
		}
		int p2 = m_compBattleBase._0024KKd(1);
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
			List<int> p3 = null;
			List<int> p4 = null;
			int p5 = 0;
			_0024iFc(p2, p2: false, out p3, out p4, out p5);
			bool flag = false;
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p2);
			if (configDataBattleSceneInfo != null && !configDataBattleSceneInfo.IsNeedStarStat)
			{
				flag = true;
			}
			RiftBattleLevelInfo levelInfoBySectionId = _0024ZEb.GetLevelInfoBySectionId(p);
			if (levelInfoBySectionId != null && (int)levelInfoBySectionId.m_grade >= p5)
			{
				flag = true;
			}
			if ((p3.Count == 0 && p4.Count == 0) & flag)
			{
				return false;
			}
		}
		return true;
	}
}
