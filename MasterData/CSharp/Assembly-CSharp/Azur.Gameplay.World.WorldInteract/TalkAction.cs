using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.Playable;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public class TalkAction : WorldInteractActionBase
{
	public struct StoryOptions
	{
		public bool isS;

		public List<TDRewardOption> optionInfos;
	}

	private Dictionary<int, StoryOptions> m_StoryOptions = new Dictionary<int, StoryOptions>();

	private List<int> m_StoryIds = new List<int>();

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		m_TarHandle = GetHostEntityHandle();
		if (m_TarHandle == null)
		{
			return;
		}
		WorldEntity entity = m_TarHandle.GetEntity<WorldEntity>();
		if (entity != null)
		{
			TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(entity.worldData.spawnerId);
			if (data != null)
			{
				Data.SetCustomBtnName(data.name.value);
			}
		}
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	private void InitStoryOptions()
	{
		m_StoryOptions.Clear();
		m_StoryIds.Clear();
		foreach (string satisfyCondStory in GetSatisfyCondStoryList())
		{
			StoryOptions value = default;
			string text = satisfyCondStory;
			int num = text.IndexOf('B');
			if (num > 0)
			{
				value.optionInfos = new List<TDRewardOption>();
				string text2 = text.Substring(num + 1);
				text = text.Substring(0, num);
				string[] array = text2.Split('&');
				for (int i = 0; i < array.Length; i++)
				{
					if (int.TryParse(array[i], out var result))
					{
						TDRewardOption data = TDBaseTable<TDRewardOptionTable, TDRewardOption, int>.GetData(result);
						if (data == null)
						{
							MJLog.LogError("不存在的Reward_Option Id：{0}！", result);
						}
						else
						{
							value.optionInfos.Add(data);
						}
					}
				}
			}
			bool flag = (value.isS = text.StartsWith("S"));
			if (flag)
			{
				text = text.Substring(1);
			}
			if (int.TryParse(text, out var result2) && (flag || AzurWorld.StoryMgr.IsStoryCanPlay(result2)))
			{
				m_StoryIds.Add(result2);
			}
			m_StoryOptions.Add(result2, value);
		}
	}

	public List<string> GetSatisfyCondStoryList()
	{
		string[] array = Data.overrideParam.Split(',');
		List<string> list = new List<string>();
		int curPeriod = (int)GameTime.GetCurPeriod();
		int num = 8;
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (text.EndsWith("D"))
			{
				if (curPeriod < num)
				{
					string item = text.Substring(0, text.Length - 1);
					list.Add(item);
				}
			}
			else if (text.EndsWith("N"))
			{
				if (curPeriod >= num)
				{
					string item2 = text.Substring(0, text.Length - 1);
					list.Add(item2);
				}
			}
			else if (text.Contains("IC"))
			{
				if (CheckStoryCondition(text, shouldInverse: true, out var storyId))
				{
					list.Add(storyId);
				}
			}
			else if (text.Contains("C"))
			{
				if (CheckStoryCondition(text, shouldInverse: false, out var storyId2))
				{
					list.Add(storyId2);
				}
			}
			else
			{
				list.Add(text);
			}
		}
		return list;
	}

	private bool CheckStoryCondition(string param, bool shouldInverse, out string storyId)
	{
		ReadOnlySpan<char> readOnlySpan = param;
		int num = 0;
		storyId = string.Empty;
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			switch (readOnlySpan.get_Item(i))
			{
			case 'I':
				storyId = readOnlySpan.Slice(num, i - num).ToString();
				num = i + 1;
				continue;
			case 'C':
				if (!shouldInverse)
				{
					storyId = readOnlySpan.Slice(num, i - num).ToString();
				}
				num = i + 1;
				continue;
			case '-':
			{
				int result = 0;
				if (!int.TryParse(readOnlySpan.Slice(num, i - num), out result))
				{
					MJLog.LogError("[交互][NPC对话][{0}] 配置参数错误 conditionParam", Host.GetHostName(), ELogModule.WorldInteract);
				}
				list.Add(result);
				num = i + 1;
				continue;
			}
			}
			if (i == readOnlySpan.Length - 1)
			{
				int result2 = 0;
				if (!int.TryParse(readOnlySpan.Slice(num, i - num + 1), out result2))
				{
					MJLog.LogError("[交互][NPC对话][{0}] 配置参数错误 conditionParam", Host.GetHostName(), ELogModule.WorldInteract);
				}
				list.Add(result2);
			}
		}
		bool flag = AzurWorld.ConditionMgr.CheckCond(list);
		AzurCollectionPool<List<int>, int>.Release(list);
		if (!shouldInverse)
		{
			return flag;
		}
		return !flag;
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) > 1u)
		{
			return;
		}
		RegisterWorldEvent(m_TarHandle, EWorldEvent.OnStoryEnd, OnCommonUnregister);
		InitStoryOptions();
		int num = 0;
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity != null)
		{
			int num2 = worldEntity.worldData.worldMapId;
			if (num2 == 0)
			{
				num2 = TaskDerivedIdUtility.ToLegacyIntId(AzurWorld.TaskMgr.GetTaskObjectByEntityId(worldEntity.data.entityId)?.createNpcId ?? 0);
			}
			num = AzurWorld.TaskMgr.GetStaticCoverStoryId(num2);
			if (num != 0)
			{
				AzurWorld.StoryMgr.PlayStory(num);
				return;
			}
		}
		foreach (int storyId2 in m_StoryIds)
		{
			if (m_StoryOptions.get_Item(storyId2).isS && AzurWorld.StoryMgr.IsStoryCanPlay(storyId2))
			{
				num = storyId2;
			}
		}
		if (num == 0 && m_StoryIds.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, m_StoryIds.Count);
			num = m_StoryIds.get_Item(index);
		}
		if (num == 0)
		{
			return;
		}
		StoryOptions storyOptions = m_StoryOptions.get_Item(num);
		StoryCallPlayParam storyCallPlayParam = null;
		if (storyOptions.optionInfos != null && storyOptions.optionInfos.Count > 0)
		{
			storyCallPlayParam = new StoryCallPlayParam();
			storyCallPlayParam.customMode = StoryCallPlayParam.ECustomDisplayMode.BlackList;
			storyCallPlayParam.customDisplayFragmentOptionDic = new Dictionary<int, List<int>>();
			int currentStep = GetCurrentStep();
			TDRewardOption tDRewardOption = default;
			int num3 = int.MaxValue;
			foreach (TDRewardOption optionInfo in storyOptions.optionInfos)
			{
				if (AzurWorld.ConditionMgr.CheckCond(optionInfo.conditionList()) && optionInfo.step > currentStep && optionInfo.step < num3)
				{
					num3 = optionInfo.step;
					tDRewardOption = optionInfo;
				}
			}
			foreach (TDRewardOption optionInfo2 in storyOptions.optionInfos)
			{
				if (optionInfo2.id != tDRewardOption.id)
				{
					if (!storyCallPlayParam.customDisplayFragmentOptionDic.TryGetValue(optionInfo2.fragmentId, out var value))
					{
						value = new List<int>();
						storyCallPlayParam.customDisplayFragmentOptionDic.Add(optionInfo2.fragmentId, value);
					}
					value.Add(optionInfo2.optionIndex);
				}
			}
		}
		StoryManager storyMgr = AzurWorld.StoryMgr;
		int storyId = num;
		StoryCallPlayParam param = storyCallPlayParam;
		storyMgr.PlayStory(storyId, null, isContinuous: false, null, null, OnStoryEnd, param);
	}

	private int GetCurrentStep()
	{
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity != null)
		{
			WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldEntity.worldData.worldUnitId);
			if (worldUnit != null)
			{
				WorldUnitStateComponent component = worldUnit.GetComponent<WorldUnitStateComponent>();
				if (component != null)
				{
					return component.StateStep;
				}
			}
		}
		return 0;
	}

	private void OnStoryEnd(StoryReturnParam param)
	{
		try
		{
			WorldEntity worldEntity = Host.GetWorldEntity();
			if (worldEntity == null)
			{
				return;
			}
			if (param.EndTag > 0)
			{
				uint endTag = (uint)param.EndTag;
				if (worldEntity.worldData.worldMapId > 0)
				{
					AzurWorld.service.map.TryGetStepReward(endTag, Data.ConfigId, worldEntity.worldData.worldMapId);
				}
			}
			if (PlayableUnitHelper.GetEntityPlayableObject(worldEntity, out var playableObject))
			{
				InteractStateComponent component = playableObject.GetComponent<InteractStateComponent>();
				if (component != null && component.GetInteractHandler(Data.ConfigId) is TalkInteractStateHandler talkInteractStateHandler)
				{
					talkInteractStateHandler.StoryEndCall(param.EndTag);
				}
			}
		}
		catch (Exception ex)
		{
			MJLog.LogError(ex.Message, ELogModule.WorldInteract);
		}
	}
}
