using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class APIUIWorldCollect
{
	public const float CollapsedLevelHeight = 201f;

	public const float ExpandedLevelHeight = 465f;

	private static readonly Comparison<CfgQuestPhase> PhaseComparison = (CfgQuestPhase left, CfgQuestPhase right) => left.Phase.CompareTo(right.Phase);

	public static string NoUnlockedWorldText => UIAPI.GetText(1000237);

	public static string GetWorldProgressText(int current, int max)
	{
		return string.Format(UIAPI.GetText(1000238), current, max);
	}

	public static string GetLevelProgressText(int current, int max)
	{
		return $"<color=#54c5cf><size=40>{current}</size></color>/{max}";
	}

	public static bool IsRegionVisible(CfgRegionInstance region)
	{
		if (region == null || region.IsHide || !region.IsCollectValid(RegionEntityCollectType.SoulShade))
		{
			return false;
		}
		return ConditionSystemUtil.Check(region.ShowCondition).Item1;
	}

	public static bool HasVisibleRegion(CfgWorld world)
	{
		for (int i = 0; i < world.Regions.Count; i++)
		{
			if (IsRegionVisible(TableCenter.regionInstance.GetWithoutError(world.Regions.get_Item(i))))
			{
				return true;
			}
		}
		return false;
	}

	public static void FillQuestPhases(CfgRegionInstance region, List<CfgQuestPhase> result)
	{
		result.Clear();
		if (region == null || TableCenter.questPhase == null)
		{
			return;
		}
		FillQuestPhases(region.SceneId, result);
		if (result.Count == 0 && region.Id != region.SceneId)
		{
			FillQuestPhases(region.Id, result);
		}
		if (result.Count <= 1)
		{
			return;
		}
		result.Sort(PhaseComparison);
		int questId = result.get_Item(0).QuestId;
		for (int num = result.Count - 1; num >= 1; num--)
		{
			if (result.get_Item(num).QuestId != questId)
			{
				LogGame.LogError(string.Format(UIAPI.GetText(1000239), region.Id, result.get_Item(num).Id));
				result.RemoveAt(num);
			}
		}
	}

	public static int GetQuestId(IReadOnlyList<CfgQuestPhase> phases)
	{
		if (phases == null || phases.Count <= 0)
		{
			return 0;
		}
		return phases.get_Item(0).QuestId;
	}

	public static int GetCurrentProgress(int questId)
	{
		if (questId == 0 || !GameDataCenter.PlayerData.quest.currentQuests.TryGetValue(questId, out var value))
		{
			return 0;
		}
		return value.progress;
	}

	public static int GetMaxProgress(IReadOnlyList<CfgQuestPhase> phases)
	{
		if (phases == null || phases.Count <= 0)
		{
			return 0;
		}
		return phases.get_Item(phases.Count - 1).Progress;
	}

	public static CfgQuestPhase GetCurrentPhase(IReadOnlyList<CfgQuestPhase> phases, int currentProgress)
	{
		if (phases == null || phases.Count == 0)
		{
			return null;
		}
		for (int i = 0; i < phases.Count; i++)
		{
			if (phases.get_Item(i).Progress > currentProgress)
			{
				return phases.get_Item(i);
			}
		}
		return phases.get_Item(phases.Count - 1);
	}

	public static int GetCompletePhase(IReadOnlyList<CfgQuestPhase> phases, int currentProgress)
	{
		CfgQuestPhase currentPhase = GetCurrentPhase(phases, currentProgress);
		if (currentPhase == null)
		{
			return 0;
		}
		return Mathf.Max(0, (currentPhase.Progress <= currentProgress) ? currentPhase.Phase : (currentPhase.Phase - 1));
	}

	public static bool TryGetClaimablePhase(IReadOnlyList<CfgQuestPhase> phases, out int questId, out int phase)
	{
		questId = GetQuestId(phases);
		phase = 0;
		if (questId == 0 || !GameDataCenter.PlayerData.quest.currentQuests.TryGetValue(questId, out var value))
		{
			return false;
		}
		CfgQuest withoutError = TableCenter.quest.GetWithoutError(questId);
		if (withoutError == null)
		{
			return false;
		}
		phase = GetCompletePhase(phases, value.progress);
		if (phase > 0 && phase > value.rewardPhase)
		{
			return value.rewardPhase < withoutError.MaxPhase;
		}
		return false;
	}

	public static void FillWorldClaimablePhases(CfgWorld world, List<CfgQuestPhase> phaseCache, Dictionary<int, int> result)
	{
		result.Clear();
		phaseCache.Clear();
		if (world == null)
		{
			return;
		}
		for (int i = 0; i < world.Regions.Count; i++)
		{
			CfgRegionInstance withoutError = TableCenter.regionInstance.GetWithoutError(world.Regions.get_Item(i));
			if (IsRegionVisible(withoutError))
			{
				FillQuestPhases(withoutError, phaseCache);
				if (TryGetClaimablePhase(phaseCache, out var questId, out var phase) && (!result.TryGetValue(questId, out var value) || phase > value))
				{
					result.set_Item(questId, phase);
				}
			}
		}
		phaseCache.Clear();
	}

	public static void GetWorldProgress(CfgWorld world, List<CfgQuestPhase> phaseCache, out int currentProgress, out int maxProgress)
	{
		currentProgress = 0;
		maxProgress = 0;
		if (world == null || world.Regions == null || TableCenter.regionInstance == null)
		{
			return;
		}
		for (int i = 0; i < world.Regions.Count; i++)
		{
			CfgRegionInstance withoutError = TableCenter.regionInstance.GetWithoutError(world.Regions.get_Item(i));
			if (withoutError != null && withoutError.IsCollectValid(RegionEntityCollectType.SoulShade))
			{
				FillQuestPhases(withoutError, phaseCache);
				int maxProgress2 = GetMaxProgress(phaseCache);
				int questId = GetQuestId(phaseCache);
				currentProgress += Mathf.Clamp(GetCurrentProgress(questId), 0, maxProgress2);
				maxProgress += maxProgress2;
			}
		}
		phaseCache.Clear();
	}

	private static void FillQuestPhases(int sceneId, List<CfgQuestPhase> result)
	{
		if (sceneId == 0 || !TableCenter.questPhase.sceneIdMap.TryGetValue(sceneId, out var value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			CfgQuestPhase withoutError = TableCenter.questPhase.GetWithoutError(value.get_Item(i));
			if (withoutError != null)
			{
				result.Add(withoutError);
			}
		}
	}
}
