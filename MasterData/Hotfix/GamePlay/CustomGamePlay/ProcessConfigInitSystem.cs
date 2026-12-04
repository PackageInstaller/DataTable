#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class ProcessConfigInitSystem : SystemBase, IInitializeSystem, ISystem
{
	public ProcessConfigInitSystem()
		: base(null)
	{
	}

	public void Initialize()
	{
		ProcessedConfigSingletonComponent singletonComponent = GetWorld().GetSingletonComponent<ProcessedConfigSingletonComponent>();
		Initialize_GamePlayTag(singletonComponent);
		Initialize_PropertyMaxDict(singletonComponent);
		Initialize_PropertyRelativeDict(singletonComponent);
		Initialize_PropertyDirectBroadcastHashSet(singletonComponent);
		Initialize_Other(singletonComponent);
		Initialize_AntiCheatSwitch();
	}

	private void Initialize_GamePlayTag(ProcessedConfigSingletonComponent processedConfigSingletonComponent)
	{
		List<GamePlayTagConfig> dataList = GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TBGamePlayTagConfig.DataList;
		Dictionary<int, GamePlayTag> gamePlayTagDic = processedConfigSingletonComponent.GamePlayTagDic;
		gamePlayTagDic.Clear();
		for (int i = 0; i < dataList.Count; i++)
		{
			new GamePlayTag(dataList[i].Id, gamePlayTagDic);
		}
		for (int j = 0; j < dataList.Count; j++)
		{
			List<int> childTagList = dataList[j].ChildTagList;
			for (int k = 0; k < childTagList.Count; k++)
			{
				GamePlayStaticUtils.AllocGamePlayTag(GetWorld(), childTagList[k]).SetGamePlayTagParent(dataList[j].Id, gamePlayTagDic);
			}
		}
	}

	private void Initialize_PropertyMaxDict(ProcessedConfigSingletonComponent processedConfigSingletonComponent)
	{
		TbPropertyClamp tbPropertyClamp = GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPropertyClamp;
		processedConfigSingletonComponent.SubPropertyDic = CollectionPool<Dictionary<EPropertyEnum, List<EPropertyEnum>>, KeyValuePair<EPropertyEnum, List<EPropertyEnum>>>.Get();
		Dictionary<EPropertyEnum, List<EPropertyEnum>> subPropertyDic = processedConfigSingletonComponent.SubPropertyDic;
		foreach (PropertyClampConfig data in tbPropertyClamp.DataList)
		{
			if (data.BindPropertyMax != 0)
			{
				if (!subPropertyDic.TryGetValue((EPropertyEnum)data.BindPropertyMax, out var value))
				{
					value = CollectionPool<List<EPropertyEnum>, EPropertyEnum>.Get();
					subPropertyDic.Add((EPropertyEnum)data.BindPropertyMax, value);
				}
				value.Add((EPropertyEnum)data.Id);
			}
		}
	}

	private void Initialize_PropertyRelativeDict(ProcessedConfigSingletonComponent processedConfigSingletonComponent)
	{
		TbPropertyClamp tbPropertyClamp = GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPropertyClamp;
		processedConfigSingletonComponent.RelativePropertyDic = CollectionPool<Dictionary<EPropertyEnum, List<EPropertyEnum>>, KeyValuePair<EPropertyEnum, List<EPropertyEnum>>>.Get();
		Dictionary<EPropertyEnum, List<EPropertyEnum>> relativePropertyDic = processedConfigSingletonComponent.RelativePropertyDic;
		foreach (PropertyClampConfig data in tbPropertyClamp.DataList)
		{
			foreach (int item in data.RelativeProperty)
			{
				if (!relativePropertyDic.TryGetValue((EPropertyEnum)data.Id, out var value))
				{
					value = CollectionPool<List<EPropertyEnum>, EPropertyEnum>.Get();
					relativePropertyDic.Add((EPropertyEnum)data.Id, value);
				}
				value.Add((EPropertyEnum)item);
			}
		}
	}

	private void Initialize_PropertyDirectBroadcastHashSet(ProcessedConfigSingletonComponent processedConfigSingletonComponent)
	{
		TbPropertyConfig tbPropertyConfig = GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPropertyConfig;
		processedConfigSingletonComponent.DirectBroadcastPropertyHashSet = CollectionPool<HashSet<EPropertyEnum>, EPropertyEnum>.Get();
		HashSet<EPropertyEnum> directBroadcastPropertyHashSet = processedConfigSingletonComponent.DirectBroadcastPropertyHashSet;
		foreach (PropertyConfig data in tbPropertyConfig.DataList)
		{
			if (data.IsForceBroadcast > 0)
			{
				directBroadcastPropertyHashSet.Add((EPropertyEnum)data.Id);
			}
		}
	}

	private void Initialize_Other(ProcessedConfigSingletonComponent processedConfigSingletonComponent)
	{
		IPbConfigService service = GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig);
		processedConfigSingletonComponent.RoleMinionLimit = (service?.GetTables().TbGameConst.Get(75000))?.IntData ?? 3;
		processedConfigSingletonComponent.RoleObstacleItemLimit = (service?.GetTables().TbGameConst.Get(75001))?.IntData ?? 3;
	}

	private void Initialize_AntiCheatSwitch()
	{
		AntiCheatSwitchSingletonComponent singletonComponent = GetWorld().GetSingletonComponent<AntiCheatSwitchSingletonComponent>();
		foreach (AntiCheatSwitch data in GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbAntiCheatSwitch.DataList)
		{
			if (data.Id < singletonComponent.SwitchList.Count)
			{
				singletonComponent.SwitchList[data.Id] = data.IsOn > 0;
				Log.Publish($"[Initialize_AntiCheatSwitch] type:{(EAntiCheatSwitchType)data.Id} IsOn:{data.IsOn > 0}");
			}
		}
	}
}
