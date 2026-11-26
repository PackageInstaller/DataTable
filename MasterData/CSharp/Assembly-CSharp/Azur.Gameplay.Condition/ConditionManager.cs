using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Lens.Gameplay.Modules.BigWorld;
using XLua;

namespace Azur.Gameplay.Condition;

public class ConditionManager : BasePlay, IConditionManager
{
	private Dictionary<ECondType, QueueMatrix<IWorldCond>> m_CacheCondDict = new Dictionary<ECondType, QueueMatrix<IWorldCond>>();

	private Dictionary<int, IBaseCond> m_CondMap = new Dictionary<int, IBaseCond>();

	private Dictionary<ECondType, Type> m_CreateCondFuncDict = new Dictionary<ECondType, Type>();

	private Dictionary<ELogicConditionType, QueueMatrix<ILogicCond>> m_CacheLogicCondDict = new Dictionary<ELogicConditionType, QueueMatrix<ILogicCond>>();

	private Dictionary<ELogicConditionType, Type> m_LogicCondTypeDict = new Dictionary<ELogicConditionType, Type>();

	private List<IBaseCond> m_UpdateList = new List<IBaseCond>(128);

	private List<int> m_FreeCondList = new List<int>();

	private int m_Rid;

	private AzurPlayCommonDegradeItem m_degradeItem;

	private int GetRid()
	{
		m_Rid++;
		return m_Rid;
	}

	public bool CheckCond(List<List<int>> condList)
	{
		int lockIndex;
		return CheckCondAndIndex(condList, out lockIndex);
	}

	public bool CheckCondAndIndex(List<List<int>> condList, out int lockIndex)
	{
		lockIndex = -1;
		if (condList == null || condList.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < condList.Count; i++)
		{
			List<int> cond = condList.get_Item(i);
			if (!CheckCond(cond))
			{
				lockIndex = i;
				return false;
			}
		}
		return true;
	}

	public bool CheckCond(List<int> cond)
	{
		if (cond == null || cond.Count == 0)
		{
			return false;
		}
		int condId = CreateCond(cond, null);
		bool result = CheckCond(condId);
		Free(condId);
		return result;
	}

	public IWorldCond GetCond(int condId)
	{
		if (m_FreeCondList.Contains(condId))
		{
			return null;
		}
		if (!m_CondMap.TryGetValue(condId, out var value))
		{
			return null;
		}
		return value as IWorldCond;
	}

	public bool SafeQuickCheck(List<int> cond)
	{
		if (cond == null || cond.Count <= 0)
		{
			return false;
		}
		ECondType type = (ECondType)cond.get_Item(0);
		IWorldCond worldCond = GetWorldCond(type);
		if (worldCond == null)
		{
			return false;
		}
		int rid = GetRid();
		worldCond.Init(rid, cond, null);
		bool result = worldCond.CheckCond();
		Free(worldCond);
		return result;
	}

	public bool SafeQuickCheckByLua(LuaTable table)
	{
		List<int> list = new List<int>();
		int length = table.Length;
		for (int i = 1; i <= length; i++)
		{
			int item = table.SafeGet<int, int>(i);
			list.Add(item);
		}
		return SafeQuickCheck(list);
	}

	public int CreateCond(List<int> cond, Action<int> changeCallback)
	{
		if (cond == null || cond.Count == 0)
		{
			return 0;
		}
		ECondType type = (ECondType)cond.get_Item(0);
		IWorldCond worldCond = GetWorldCond(type);
		if (worldCond == null)
		{
			return 0;
		}
		int rid = GetRid();
		worldCond.Init(rid, cond, changeCallback);
		m_CondMap.set_Item(rid, (IBaseCond)worldCond);
		if (worldCond.NeedUpdate())
		{
			m_UpdateList.Add(worldCond);
		}
		return rid;
	}

	public IBaseCond CreateCond(ConditionData conditionData, Action<int> changeCallback, bool isSub = false)
	{
		IBaseCond baseCond = null;
		baseCond = ((!conditionData.IsLogicCondition) ? ((IBaseCond)GetWorldCond(conditionData.EWorldConditionType)) : ((IBaseCond)GetLogicCond(conditionData.LogicConditionType)));
		baseCond.Init(GetRid(), conditionData, changeCallback);
		if (!isSub)
		{
			m_CondMap.set_Item(baseCond.GetId(), baseCond);
			if (baseCond.NeedUpdate())
			{
				m_UpdateList.Add(baseCond);
			}
		}
		return baseCond;
	}

	public int CreateCond(List<int> cond, string languageKey, Action<int> changeCallback)
	{
		if (cond == null || cond.Count == 0)
		{
			return 0;
		}
		ECondType type = (ECondType)cond.get_Item(0);
		IWorldCond worldCond = GetWorldCond(type);
		if (worldCond == null)
		{
			return 0;
		}
		int rid = GetRid();
		worldCond.Init(rid, cond, languageKey, changeCallback);
		m_CondMap.set_Item(rid, (IBaseCond)worldCond);
		if (worldCond.NeedUpdate())
		{
			m_UpdateList.Add(worldCond);
		}
		return rid;
	}

	public bool CheckCond(int condId)
	{
		if (!m_CondMap.TryGetValue(condId, out var value))
		{
			return false;
		}
		return value.CheckCond();
	}

	protected override void OnCreate()
	{
		RegisterWorldBattleDegradeItems();
		m_LogicCondTypeDict.set_Item(ELogicConditionType.And, typeof(AndCondition));
		m_LogicCondTypeDict.set_Item(ELogicConditionType.Or, typeof(OrCondition));
		m_LogicCondTypeDict.set_Item(ELogicConditionType.Not, typeof(NotCondition));
		m_CreateCondFuncDict.set_Item(ECondType.LuaCond, typeof(LuaCond));
		m_CreateCondFuncDict.set_Item(ECondType.ClientCheckTimePeriod, typeof(ClientCheckTimePeriodCond));
		m_CreateCondFuncDict.set_Item(ECondType.RandomEvtGroupState, typeof(RandomEvtStateCond));
		m_CreateCondFuncDict.set_Item(ECondType.RandomEvtState, typeof(RandomEvtGroupStateCond));
		m_CreateCondFuncDict.set_Item(ECondType.WorldObjState, typeof(WorldObjStateCond));
		m_CreateCondFuncDict.set_Item(ECondType.WorldObjChangerNum, typeof(WorldObjChangerNumCond));
		m_CreateCondFuncDict.set_Item(ECondType.PetHave, typeof(PetHaveCond));
		m_CreateCondFuncDict.set_Item(ECondType.KillEnemyPointCount, typeof(KillEnemyPointCountCond));
		m_CreateCondFuncDict.set_Item(ECondType.KillEnemyCount, typeof(KillEnemyCountCond));
		m_CreateCondFuncDict.set_Item(ECondType.WorldKillMonster, typeof(WorldKillMonsterCond));
		m_CreateCondFuncDict.set_Item(ECondType.DungeonTimeLimited, typeof(DungeonTimeLimitedCond));
		m_CreateCondFuncDict.set_Item(ECondType.SuYaHuaKillMonsterGroup, typeof(SuYaHuaMonsterGroupCond));
		m_CreateCondFuncDict.set_Item(ECondType.SuYaHuaInteractiveNumber, typeof(SuYaHuaInteractiveNumberCond));
		m_CreateCondFuncDict.set_Item(ECondType.RiderChallengeCollectCond, typeof(RiderChallengeCollectCond));
		m_CreateCondFuncDict.set_Item(ECondType.TaskPicturesCond, typeof(WorldTaskPicturesCond));
		m_CreateCondFuncDict.set_Item(ECondType.LimitTimeGuardCollectCond, typeof(LimitTimeGuardCollectCond));
		m_CreateCondFuncDict.set_Item(ECondType.PlayableMount, typeof(PlayableMountCond));
		m_CreateCondFuncDict.set_Item(ECondType.PlayableFly, typeof(PlayableFlyCond));
		m_CreateCondFuncDict.set_Item(ECondType.CheckPlayerLevel, typeof(CheckPlayerLevel));
		m_CreateCondFuncDict.set_Item(ECondType.CheckHomeLevel, typeof(CheckHomeLevel));
		m_CreateCondFuncDict.set_Item(ECondType.CompleteTask, typeof(CompleteTask));
		m_CreateCondFuncDict.set_Item(ECondType.CheckTimeRange, typeof(CheckTimeRange));
		m_CreateCondFuncDict.set_Item(ECondType.BattleReleaseSkillCount, typeof(BattleReleaseSkillCountCond));
		m_CreateCondFuncDict.set_Item(ECondType.BattleAttackHitCount, typeof(BattleAttackHitCountCond));
		m_CreateCondFuncDict.set_Item(ECondType.BattlePileUpDisorderCount, typeof(BattlePileUpDisorderCountCond));
		m_CreateCondFuncDict.set_Item(ECondType.BattleDepleteDisorderCount, typeof(BattleDepleteDisorderCountCond));
		m_CreateCondFuncDict.set_Item(ECondType.BattleExceedDisorderCount, typeof(BattleExceedDisorderCountCond));
		m_CreateCondFuncDict.set_Item(ECondType.BattleReleaseSkillTagCount, typeof(BattleReleaseSkillTagCountCond));
		m_CreateCondFuncDict.set_Item(ECondType.FormationHeroLessDieCount, typeof(FormationHeroDieLessCountCond));
		m_CreateCondFuncDict.set_Item(ECondType.DungeonWorldTagHpChange, typeof(DungeonWorldTagHpChangeCond));
		m_CreateCondFuncDict.set_Item(ECondType.SquadAliveCount, typeof(SquadAliveCountCond));
		m_CreateCondFuncDict.set_Item(ECondType.BattleChallengeCount, typeof(BattleChallengeCountCond));
		m_CreateCondFuncDict.set_Item(ECondType.PetDuelElementSuppressionVictory, typeof(PetDuelElementVictoryCond));
		m_CreateCondFuncDict.set_Item(ECondType.PetDuelTagVictory, typeof(PetDuelTagVictoryCond));
		m_CreateCondFuncDict.set_Item(ECondType.PetDuelSkillVictory, typeof(PetDuelSkillVictoryCond));
		m_CreateCondFuncDict.set_Item(ECondType.PetDuelOccupiedEnemy, typeof(PetDuelOccupiedEnemyCond));
		m_CreateCondFuncDict.set_Item(ECondType.PetDuelDestroyTower, typeof(PetDuelDestroyTowerCond));
		m_CreateCondFuncDict.set_Item(ECondType.PetDuelVictoryNoDamage, typeof(PetDuelVictoryNoDamageCond));
		m_CreateCondFuncDict.set_Item(ECondType.PetDuelVictoryNoSkill, typeof(PetDuelVictoryNoSkillCond));
		m_CreateCondFuncDict.set_Item(ECondType.PetDuelVictoryLowHp, typeof(PetDuelVictoryLowHpCond));
		m_CreateCondFuncDict.set_Item(ECondType.PetDuelVictoryAllSkill, typeof(PetDuelVictoryAllSkillCond));
		m_CreateCondFuncDict.set_Item(ECondType.PetDuelVictoryNoKiboDie, typeof(PetDuelVictoryNoKiboDieCond));
		m_CreateCondFuncDict.set_Item(ECondType.DungeonEnter, typeof(DungeonEnterCond));
		m_CreateCondFuncDict.set_Item(ECondType.MultiDungeonEnter, typeof(MultiTeamMatchCond));
		m_CreateCondFuncDict.set_Item(ECondType.MultiDungeonReady, typeof(MultiTeamReadyCond));
		m_CreateCondFuncDict.set_Item(ECondType.HomeLevel, typeof(HomeLevelCond));
		m_CreateCondFuncDict.set_Item(ECondType.TechnologyLevel, typeof(TechnologyLevelCond));
		m_CreateCondFuncDict.set_Item(ECondType.TechnologySubLevel, typeof(TechnologySubLevelCond));
		m_CreateCondFuncDict.set_Item(ECondType.HomeEnjoyUpdate, typeof(HomeEnjoyUpdateCond));
		m_CreateCondFuncDict.set_Item(ECondType.CompleteTaskStep, typeof(CompleteTaskStepCond));
		m_CreateCondFuncDict.set_Item(ECondType.TaskStepExecuting, typeof(TaskStepExecutingCond));
		m_CreateCondFuncDict.set_Item(ECondType.FinishJourney, typeof(FinishJourneyCond));
		m_CreateCondFuncDict.set_Item(ECondType.JourneyTaskTargetUnlock, typeof(JourneyTaskTargetUnlockCond));
		m_CreateCondFuncDict.set_Item(ECondType.TaskStepInRange, typeof(TaskStepInRangeCond));
		m_CreateCondFuncDict.set_Item(ECondType.AbbysLevelPass, typeof(AbbysLevelPassCond));
		m_CreateCondFuncDict.set_Item(ECondType.AbbysLevelPassStar, typeof(AbbysLevelPassStarCond));
		m_CreateCondFuncDict.set_Item(ECondType.DungeonEntrustTagStar, typeof(DungeonEntrustTagStarCond));
		m_CreateCondFuncDict.set_Item(ECondType.DungeonEntrustFinish, typeof(DungeonEntrustFinishCond));
		m_CreateCondFuncDict.set_Item(ECondType.DungeonEntrustDiffFinish, typeof(DungeonEntrustDiffFinishCond));
		m_CreateCondFuncDict.set_Item(ECondType.TrainTask, typeof(TrainTaskCond));
		m_CreateCondFuncDict.set_Item(ECondType.MaterialStarFinish, typeof(MaterialStarFinishCond));
		m_CreateCondFuncDict.set_Item(ECondType.MaterialFinishNum, typeof(MaterialFinishNumCond));
		m_CreateCondFuncDict.set_Item(ECondType.MaterialTypeFinishNum, typeof(MaterialTypeFinishNumCond));
		m_CreateCondFuncDict.set_Item(ECondType.MaterialTypeStarNum, typeof(MaterialTypeStarNumCond));
		m_CreateCondFuncDict.set_Item(ECondType.MaterialDiffAll, typeof(MaterialDiffAllCond));
		m_CreateCondFuncDict.set_Item(ECondType.DungeonWeeklyStarFinish, typeof(DungeonWeeklyStarFinish));
		m_CreateCondFuncDict.set_Item(ECondType.RogueSkillUnlocked, typeof(RogueSkillUnlockedCond));
		m_CreateCondFuncDict.set_Item(ECondType.KiboDuelAreaLevel, typeof(KiboDuelAreaLevelCond));
		m_CreateCondFuncDict.set_Item(ECondType.HaveItem, typeof(HaveItemCond));
		m_CreateCondFuncDict.set_Item(ECondType.HaveLimitItem, typeof(HaveLimitItemCond));
		m_CreateCondFuncDict.set_Item(ECondType.FinishJourneyReward, typeof(FinishJourneyRewardCond));
		m_CreateCondFuncDict.set_Item(ECondType.JourneyAccumulatedPoint, typeof(JourneyAccumulatedPointCond));
		m_CreateCondFuncDict.set_Item(ECondType.ShopGoodsSoldOut, typeof(ShopGoodsSoldOutCond));
		m_CreateCondFuncDict.set_Item(ECondType.GrowUpTraning, typeof(GrowUpTraningCond));
		m_CreateCondFuncDict.set_Item(ECondType.GrowUpFinishEvent, typeof(GrowUpFinishEventCond));
		m_CreateCondFuncDict.set_Item(ECondType.GrowUpEndNum, typeof(GrowUpEndNumCond));
		m_CreateCondFuncDict.set_Item(ECondType.GrowUpFishEndOne, typeof(GrowUpFishEndOneCond));
		m_CreateCondFuncDict.set_Item(ECondType.GrowUpAssistCharInner, typeof(GrowUpAssistCharInner));
		m_CreateCondFuncDict.set_Item(ECondType.GrowUpEndingGrade, typeof(GrowUpEndingGrade));
		m_CreateCondFuncDict.set_Item(ECondType.GrowUpEndlessGrade, typeof(GrowUpEndlessGrade));
		m_CreateCondFuncDict.set_Item(ECondType.GrowUpEndlessRank, typeof(GrowUpEndlessRank));
		m_CreateCondFuncDict.set_Item(ECondType.GrowUpTrainRank, typeof(GrowUpTrainRank));
		m_CreateCondFuncDict.set_Item(ECondType.GrowUpAssistCharOutter, typeof(GrowUpAssistCharOutter));
		m_CreateCondFuncDict.set_Item(ECondType.GrowUpTrainCount, typeof(GrowUpTrainCount));
		m_CreateCondFuncDict.set_Item(ECondType.GrowUpRestCount, typeof(GrowUpRestCount));
		m_CreateCondFuncDict.set_Item(ECondType.GrowUpEventStepCount, typeof(GrowUpEventStepCount));
		m_CreateCondFuncDict.set_Item(ECondType.GrowUpTrainStamina, typeof(GrowUpTrainStamina));
		m_CreateCondFuncDict.set_Item(ECondType.GrowUpEventMoney, typeof(GrowUpEventMoney));
		m_CreateCondFuncDict.set_Item(ECondType.GrowUpRoundSelectStarting, typeof(GrowUpRoundSelectStarting));
		m_CreateCondFuncDict.set_Item(ECondType.GrowUpRoundTrainCount, typeof(GrowUpRoundTrainCount));
		m_CreateCondFuncDict.set_Item(ECondType.GrowUpRoundRestCount, typeof(GrowUpRoundRestCount));
		m_CreateCondFuncDict.set_Item(ECondType.GrowUpRoundEventStepCount, typeof(GrowUpRoundEventStepCount));
		m_CreateCondFuncDict.set_Item(ECondType.GrowUpRoundTrainStamina, typeof(GrowUpRoundTrainStamina));
		m_CreateCondFuncDict.set_Item(ECondType.GrowUpRoundEventMoney, typeof(GrowUpRoundEventMoney));
		m_CreateCondFuncDict.set_Item(ECondType.GrowUpRoundEffectCount, typeof(GrowUpRoundEffectCount));
		m_CreateCondFuncDict.set_Item(ECondType.GrowUpRoundSpendMoney, typeof(GrowUpRoundSpendMoney));
		m_CreateCondFuncDict.set_Item(ECondType.GrowUpRoundAssistBond, typeof(GrowUpRoundAssistBond));
		m_CreateCondFuncDict.set_Item(ECondType.GrowUpRoundRandValueRange, typeof(GrowUpRoundRandValueRange));
		m_CreateCondFuncDict.set_Item(ECondType.GrowUpRoundCurMoney, typeof(GrowUpRoundCurMoney));
		m_CreateCondFuncDict.set_Item(ECondType.TimelimitOpen, typeof(TimeLimitOpenCond));
		m_CreateCondFuncDict.set_Item(ECondType.OpenPage, typeof(OpenPageCountCond));
		m_CreateCondFuncDict.set_Item(ECondType.RewardsGuideAllLocked, typeof(RewardsGuideAllLockedCond));
		m_CreateCondFuncDict.set_Item(ECondType.RewardsGuideAnyShow, typeof(RewardsGuideAnyShowCond));
		m_CreateCondFuncDict.set_Item(ECondType.SystemUnlock, typeof(SystemUnlockCond));
		m_CreateCondFuncDict.set_Item(ECondType.ActivityOpen, typeof(ActivityOpenCond));
		m_CreateCondFuncDict.set_Item(ECondType.GameEventFinish, typeof(GameEventFinishCond));
	}

	private IWorldCond GetWorldCond(ECondType type)
	{
		if (m_CacheCondDict.TryGetValue(type, out var value) && value.Count > 0)
		{
			return value.Dequeue();
		}
		if (m_CreateCondFuncDict.TryGetValue(type, out var value2))
		{
			return Activator.CreateInstance(value2) as IWorldCond;
		}
		return Activator.CreateInstance(m_CreateCondFuncDict.get_Item(ECondType.LuaCond)) as IWorldCond;
	}

	private ILogicCond GetLogicCond(ELogicConditionType conditionType)
	{
		if (m_CacheLogicCondDict.TryGetValue(conditionType, out var value) && value.Count > 0)
		{
			return value.Dequeue();
		}
		if (m_LogicCondTypeDict.TryGetValue(conditionType, out var value2))
		{
			return Activator.CreateInstance(value2) as ILogicCond;
		}
		return null;
	}

	private void FreeWorldCond(IWorldCond worldCond)
	{
		if (!m_CacheCondDict.TryGetValue(worldCond.GetCondType(), out var value))
		{
			value = new QueueMatrix<IWorldCond>();
			m_CacheCondDict.Add(worldCond.GetCondType(), value);
		}
		worldCond.Clear();
		value.Enqueue(worldCond);
	}

	private void FreeLogicCond(ILogicCond logicCond)
	{
		if (!m_CacheLogicCondDict.TryGetValue(logicCond.GetCondType(), out var value))
		{
			value = new QueueMatrix<ILogicCond>();
			m_CacheLogicCondDict.Add(logicCond.GetCondType(), value);
		}
		logicCond.Clear();
		value.Enqueue(logicCond);
	}

	public void Free(int condId)
	{
		if (!m_FreeCondList.Contains(condId) && m_CondMap.TryGetValue(condId, out var value))
		{
			Free(value);
			m_UpdateList.Remove(value);
			m_FreeCondList.Add(condId);
		}
	}

	public void Free(IBaseCond condition)
	{
		if (condition is IWorldCond)
		{
			FreeWorldCond((IWorldCond)condition);
		}
		else
		{
			FreeLogicCond((ILogicCond)condition);
		}
	}

	public List<List<int>> ParseConditionStrGroup(string conditionStr)
	{
		List<List<int>> list = new List<List<int>>();
		string[] array = conditionStr.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			list.Add(ParseConditionStr(array[i]));
		}
		return list;
	}

	public List<int> ParseConditionStr(string conditionStr)
	{
		List<int> list = new List<int>();
		string[] array = ((conditionStr.IndexOf('#') > 0) ? conditionStr.Split('#') : conditionStr.Split('|'));
		for (int i = 0; i < array.Length; i++)
		{
			list.Add(int.Parse(array[i]));
		}
		return list;
	}

	public bool TryGetConditionDesc(List<List<int>> conditionList, out string desc)
	{
		for (int i = 0; i < conditionList.Count; i++)
		{
			if (TryGetConditionDesc(conditionList.get_Item(i), out var desc2))
			{
				desc = desc2;
				return true;
			}
		}
		desc = string.Empty;
		return false;
	}

	public bool TryGetConditionDesc(List<int> condition, out string desc)
	{
		int condId = CreateCond(condition, null);
		IWorldCond cond = GetCond(condId);
		bool flag = cond.CheckCond();
		desc = (flag ? string.Empty : cond.ShowMsg());
		Free(condId);
		return !flag;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!m_degradeItem.TryGetUpdateDeltaTime(deltaTime, out deltaTime))
		{
			return;
		}
		foreach (IBaseCond update in m_UpdateList)
		{
			update.Update(deltaTime);
		}
		for (int i = 0; i < m_FreeCondList.Count; i++)
		{
			int key = m_FreeCondList.get_Item(i);
			m_CondMap.Remove(key);
		}
		m_FreeCondList.Clear();
	}

	protected override void OnDispose()
	{
		UnregisterWorldBattleDegradeItems();
		foreach (KeyValuePair<int, IBaseCond> item in m_CondMap)
		{
			item.Value.Clear();
		}
		m_CondMap.Clear();
		m_CacheCondDict.Clear();
		m_CreateCondFuncDict.Clear();
		m_FreeCondList.Clear();
		m_Rid = 0;
	}

	private void RegisterWorldBattleDegradeItems()
	{
		m_degradeItem = AzurPlayCommonDegradeItem.Register("ConditionManager.OnUpdate", Macro.EWorldDegradeSlot.ConditionManager);
	}

	private void UnregisterWorldBattleDegradeItems()
	{
		AzurPlayCommonDegradeItem.Unregister(ref m_degradeItem);
	}
}
