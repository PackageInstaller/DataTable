using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CreateAssetMenu(fileName = "BottomGamepadCutsData", menuName = "Lens/BottomGamepadCuts Data Asset")]
public class BottomGamepadCutsDataAsset : ScriptableObject
{
	public List<BottomGamepadCutEntry> cutList;

	public List<BottomGamepadCutsGroupEntry> commonGroups;

	public List<BottomGamepadCutsPageEntry> pageEntries;

	private static BottomGamepadCutsDataAsset s_cachedDataAsset;

	private static bool s_dataAssetLoaded;

	private static AssetOperation s_dataAssetOperation;

	private static Dictionary<string, BottomGamepadCutsPageEntry> s_pageEntryIndex;

	private static Dictionary<string, BottomGamepadCutsGroupEntry> s_commonGroupIndex;

	private static Dictionary<string, BottomGamepadCutEntry> s_cutEntryIndex;

	private static bool s_indexesBuilt;

	private static Dictionary<string, BottomGamepadCutsPageEntry> s_runtimeMigratedEntries;

	private static Dictionary<string, BottomGamepadCutEntry> s_runtimeCutEntries;

	public static EBottomGamepadCutsPlatform GetCurrentPlatform()
	{
		if (AppConfigManager.IsConsolePlatformForUI)
		{
			return EBottomGamepadCutsPlatform.Console;
		}
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			return EBottomGamepadCutsPlatform.Mobile;
		}
		return EBottomGamepadCutsPlatform.Standalone;
	}

	public static bool IsPlatformMatched(EBottomGamepadCutsPlatform platform)
	{
		if (platform != EBottomGamepadCutsPlatform.All)
		{
			return platform == GetCurrentPlatform();
		}
		return true;
	}

	public static BottomGamepadCutsDataAsset GetDataAsset()
	{
		if (!s_dataAssetLoaded)
		{
			s_dataAssetOperation = AssetManager.Instance.LoadAssetSync<BottomGamepadCutsDataAsset>("Program/UIConfig/BottomGamepadCutsData.asset", EAssetOperationModule.UI);
			if (s_dataAssetOperation.IsValid)
			{
				s_cachedDataAsset = s_dataAssetOperation.GetAsset<BottomGamepadCutsDataAsset>();
				s_dataAssetLoaded = true;
				BuildLookupIndexes(s_cachedDataAsset);
			}
		}
		return s_cachedDataAsset;
	}

	public static void ClearCache()
	{
		s_pageEntryIndex = null;
		s_commonGroupIndex = null;
		s_cutEntryIndex = null;
		s_indexesBuilt = false;
		s_runtimeMigratedEntries = null;
		s_runtimeCutEntries = null;
		s_cachedDataAsset = null;
		s_dataAssetLoaded = false;
		s_dataAssetOperation.Dispose();
		s_dataAssetOperation = default;
	}

	private static void BuildLookupIndexes(BottomGamepadCutsDataAsset asset)
	{
		if (s_indexesBuilt || asset == null)
		{
			return;
		}
		if (asset.pageEntries != null)
		{
			s_pageEntryIndex = new Dictionary<string, BottomGamepadCutsPageEntry>();
			foreach (BottomGamepadCutsPageEntry pageEntry in asset.pageEntries)
			{
				if (!string.IsNullOrEmpty(pageEntry.prefabKey))
				{
					if (s_pageEntryIndex.ContainsKey(pageEntry.prefabKey))
					{
						MJLog.LogError("[BottomGamepadCutsDataAsset] 重复的 prefabKey \"{0}\"，已忽略后续条目", pageEntry.prefabKey);
					}
					else
					{
						s_pageEntryIndex.set_Item(pageEntry.prefabKey, pageEntry);
					}
				}
			}
		}
		if (asset.commonGroups != null)
		{
			s_commonGroupIndex = new Dictionary<string, BottomGamepadCutsGroupEntry>();
			foreach (BottomGamepadCutsGroupEntry commonGroup in asset.commonGroups)
			{
				if (!string.IsNullOrEmpty(commonGroup.groupName))
				{
					if (s_commonGroupIndex.ContainsKey(commonGroup.groupName))
					{
						MJLog.LogError("[BottomGamepadCutsDataAsset] 重复的 groupName \"{0}\"，已忽略后续条目", commonGroup.groupName);
					}
					else
					{
						s_commonGroupIndex.set_Item(commonGroup.groupName, commonGroup);
					}
				}
			}
		}
		if (asset.cutList != null)
		{
			s_cutEntryIndex = new Dictionary<string, BottomGamepadCutEntry>();
			foreach (BottomGamepadCutEntry cut in asset.cutList)
			{
				if (!string.IsNullOrEmpty(cut.cutName))
				{
					if (s_cutEntryIndex.ContainsKey(cut.cutName))
					{
						MJLog.LogError("[BottomGamepadCutsDataAsset] 重复的 cutName \"{0}\"，已忽略后续条目", cut.cutName);
					}
					else
					{
						s_cutEntryIndex.set_Item(cut.cutName, cut);
					}
				}
			}
		}
		s_indexesBuilt = true;
	}

	public static bool TryGetPageEntry(string prefabKey, out BottomGamepadCutsPageEntry entry)
	{
		GetDataAsset();
		bool flag = false;
		if (s_pageEntryIndex != null && s_pageEntryIndex.TryGetValue(prefabKey, out entry))
		{
			flag = true;
		}
		else if (s_runtimeMigratedEntries != null && s_runtimeMigratedEntries.TryGetValue(prefabKey, out entry))
		{
			flag = true;
		}
		else
		{
			entry = default;
		}
		if (flag && !string.IsNullOrEmpty(entry.aliasTo) && s_pageEntryIndex != null && s_pageEntryIndex.TryGetValue(entry.aliasTo, out var value))
		{
			entry = value;
		}
		return flag;
	}

	public static bool HasGroup(string prefabKey, string groupName)
	{
		if (!TryGetPageEntry(prefabKey, out var entry))
		{
			return false;
		}
		if (entry.groups == null)
		{
			return false;
		}
		foreach (BottomGamepadCutsGroupEntry group in entry.groups)
		{
			if (group.groupName == groupName)
			{
				return true;
			}
		}
		return false;
	}

	public static bool TryGetCommonGroup(string groupName, out BottomGamepadCutsGroupEntry entry)
	{
		GetDataAsset();
		if (s_commonGroupIndex != null && s_commonGroupIndex.TryGetValue(groupName, out entry))
		{
			return true;
		}
		entry = default;
		return false;
	}

	public static void RegisterMigratedEntry(string prefabKey, BottomGamepadCutsPageEntry entry)
	{
		if (s_runtimeMigratedEntries == null)
		{
			s_runtimeMigratedEntries = new Dictionary<string, BottomGamepadCutsPageEntry>();
		}
		s_runtimeMigratedEntries.set_Item(prefabKey, entry);
	}

	public static bool TryGetCutEntry(string cutName, out BottomGamepadCutEntry entry)
	{
		GetDataAsset();
		if (s_cutEntryIndex != null && s_cutEntryIndex.TryGetValue(cutName, out entry))
		{
			return true;
		}
		if (s_runtimeCutEntries != null && s_runtimeCutEntries.TryGetValue(cutName, out entry))
		{
			return true;
		}
		entry = default;
		return false;
	}

	public static bool TryBuildCellParam(string cutName, out CellBottomGamepadCutParam param)
	{
		param = null;
		if (string.IsNullOrEmpty(cutName) || !TryGetCutEntry(cutName, out var entry))
		{
			return false;
		}
		UIInputActionBinding.ResolveActionsAndSeparators(entry.inputActionEntries, entry.separators, out var actionNames, out var separators);
		if (actionNames == null || actionNames.Count == 0)
		{
			return false;
		}
		param = new CellBottomGamepadCutParam
		{
			textKey = entry.key,
			inputActionNames = actionNames,
			separators = separators
		};
		return true;
	}

	public static bool TryBuildGroupCellParams(string groupName, out List<CellBottomGamepadCutParam> cellParams)
	{
		cellParams = null;
		if (string.IsNullOrEmpty(groupName) || !TryGetCommonGroup(groupName, out var entry))
		{
			return false;
		}
		string[] cutNames = entry.cutsEntry.cutNames;
		if (cutNames == null || cutNames.Length == 0)
		{
			return false;
		}
		cellParams = new List<CellBottomGamepadCutParam>(cutNames.Length);
		string[] array = cutNames;
		for (int i = 0; i < array.Length; i++)
		{
			if (TryBuildCellParam(array[i], out var param))
			{
				cellParams.Add(param);
			}
		}
		if (cellParams.Count == 0)
		{
			return false;
		}
		return true;
	}

	public static void RegisterRuntimeCutEntry(BottomGamepadCutEntry entry)
	{
		if (s_runtimeCutEntries == null)
		{
			s_runtimeCutEntries = new Dictionary<string, BottomGamepadCutEntry>();
		}
		if (!string.IsNullOrEmpty(entry.cutName))
		{
			s_runtimeCutEntries.set_Item(entry.cutName, entry);
		}
	}

	public static List<BottomGamepadCutsGroupEntry> ConvertGroupsFromLegacy(BottomGamepadCutsGroup[] groups)
	{
		List<BottomGamepadCutsGroupEntry> list = new List<BottomGamepadCutsGroupEntry>();
		if (groups == null)
		{
			return list;
		}
		for (int i = 0; i < groups.Length; i++)
		{
			BottomGamepadCutsGroup bottomGamepadCutsGroup = groups[i];
			List<(EBottomGamepadCutsPosition, BottomGamepadCutsConfig)> list2 = new List<(EBottomGamepadCutsPosition, BottomGamepadCutsConfig)>();
			if (bottomGamepadCutsGroup.leftConfig.infos != null && bottomGamepadCutsGroup.leftConfig.infos.Length != 0)
			{
				list2.Add((EBottomGamepadCutsPosition.Left, bottomGamepadCutsGroup.leftConfig));
			}
			if (bottomGamepadCutsGroup.centerConfig.infos != null && bottomGamepadCutsGroup.centerConfig.infos.Length != 0)
			{
				list2.Add((EBottomGamepadCutsPosition.Center, bottomGamepadCutsGroup.centerConfig));
			}
			if (bottomGamepadCutsGroup.rightConfig.infos != null && bottomGamepadCutsGroup.rightConfig.infos.Length != 0)
			{
				list2.Add((EBottomGamepadCutsPosition.Right, bottomGamepadCutsGroup.rightConfig));
			}
			if (list2.Count == 0)
			{
				continue;
			}
			if (list2.Count == 1)
			{
				(EBottomGamepadCutsPosition, BottomGamepadCutsConfig) tuple = list2.get_Item(0);
				EBottomGamepadCutsPosition item = tuple.Item1;
				BottomGamepadCutsConfig item2 = tuple.Item2;
				List<string> list3 = new List<string>();
				if (item2.infos != null)
				{
					BottomGamepadCutsInfo[] infos = item2.infos;
					for (int j = 0; j < infos.Length; j++)
					{
						BottomGamepadCutEntry bottomGamepadCutEntry = ConvertInfoToCutEntry(infos[j]);
						string text = FindIdenticalCutRuntime(bottomGamepadCutEntry);
						if (text != null)
						{
							list3.Add(text);
							continue;
						}
						string item3 = (bottomGamepadCutEntry.cutName = GenerateUniqueCutNameRuntime(string.IsNullOrEmpty(bottomGamepadCutEntry.key) ? "Cut" : bottomGamepadCutEntry.key.Replace(' ', '_')));
						RegisterRuntimeCutEntry(bottomGamepadCutEntry);
						list3.Add(item3);
					}
				}
				list.Add(new BottomGamepadCutsGroupEntry
				{
					groupName = bottomGamepadCutsGroup.groupName,
					position = item,
					cutsEntry = new BottomGamepadCutsEntry
					{
						enableBg = item2.enableBg,
						bgColor = item2.bgColor,
						anchorOffset = item2.anchorOffset,
						cutNames = list3.ToArray()
					}
				});
			}
			else
			{
				MJLog.LogError("[BottomGamepadCutsDataAsset] RuntimeMigrate: group \"{0}\" 含 {1} 个 position 数据，仅支持单 position，已跳过", bottomGamepadCutsGroup.groupName, list2.Count);
			}
		}
		return list;
	}

	private static string FindIdenticalCutRuntime(BottomGamepadCutEntry target)
	{
		BottomGamepadCutsDataAsset dataAsset = GetDataAsset();
		if (dataAsset != null && dataAsset.cutList != null)
		{
			foreach (BottomGamepadCutEntry cut in dataAsset.cutList)
			{
				if (AreCutEntriesIdentical(cut, target))
				{
					return cut.cutName;
				}
			}
		}
		if (s_runtimeCutEntries != null)
		{
			foreach (KeyValuePair<string, BottomGamepadCutEntry> s_runtimeCutEntry in s_runtimeCutEntries)
			{
				if (AreCutEntriesIdentical(s_runtimeCutEntry.Value, target))
				{
					return s_runtimeCutEntry.Key;
				}
			}
		}
		return null;
	}

	private static bool AreCutEntriesIdentical(BottomGamepadCutEntry a, BottomGamepadCutEntry b)
	{
		if (a.key != b.key)
		{
			return false;
		}
		if (a.inputActionEntries == null && b.inputActionEntries == null)
		{
			return true;
		}
		if (a.inputActionEntries == null || b.inputActionEntries == null)
		{
			return false;
		}
		if (a.inputActionEntries.Length != b.inputActionEntries.Length)
		{
			return false;
		}
		for (int i = 0; i < a.inputActionEntries.Length; i++)
		{
			if (!AreActionEntriesEqual(a.inputActionEntries[i], b.inputActionEntries[i]))
			{
				return false;
			}
		}
		int num = a.inputActionEntries.Length - 1;
		for (int j = 0; j < num; j++)
		{
			if (a.separators[j] != b.separators[j])
			{
				return false;
			}
		}
		return true;
	}

	private static bool AreActionEntriesEqual(BottomGamepadActionEntry a, BottomGamepadActionEntry b)
	{
		if (a.activeField != b.activeField)
		{
			return false;
		}
		return a.activeField switch
		{
			BottomGamepadActionEntry.EActiveField.InputKeyType => a.inputKeyTypeName == b.inputKeyTypeName, 
			BottomGamepadActionEntry.EActiveField.InputAxisType => a.inputAxisTypeName == b.inputAxisTypeName, 
			_ => a.specialTypeName == b.specialTypeName, 
		};
	}

	private static string GenerateUniqueCutNameRuntime(string baseName)
	{
		if (!CutNameExists(baseName))
		{
			return baseName;
		}
		int num = 0;
		string text;
		do
		{
			text = $"{baseName}_{num}";
			num++;
		}
		while (CutNameExists(text));
		return text;
	}

	private static bool CutNameExists(string cutName)
	{
		GetDataAsset();
		if (s_cutEntryIndex != null && s_cutEntryIndex.ContainsKey(cutName))
		{
			return true;
		}
		if (s_runtimeCutEntries != null && s_runtimeCutEntries.ContainsKey(cutName))
		{
			return true;
		}
		return false;
	}

	public static BottomGamepadCutEntry ConvertInfoToCutEntry(BottomGamepadCutsInfo info)
	{
		BottomGamepadActionEntry[] array = new BottomGamepadActionEntry[info.inputInfos?.Length ?? 0];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new BottomGamepadActionEntry
			{
				activeField = (BottomGamepadActionEntry.EActiveField)info.inputInfos[i].activeField,
				inputKeyTypeName = info.inputInfos[i].inputKeyTypeName,
				inputAxisTypeName = info.inputInfos[i].inputAxisTypeName,
				specialTypeName = info.inputInfos[i].specialTypeName
			};
		}
		return new BottomGamepadCutEntry
		{
			cutName = info.key,
			key = info.key,
			inputActionEntries = array,
			separators = new EBottomGamepadCutSeparator[Math.Max(0, array.Length - 1)]
		};
	}
}
