using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public static class DynamicEnemyGroupSlotsResolver
{
	private sealed class SlotPool
	{
		public readonly DynamicEnemyGroupSlotSelection[] Groups;

		public readonly int[][] SlotOwnerObjectIds;

		public SlotPool(DynamicEnemyGroupSlotSelection[] groups)
		{
			Groups = groups;
			SlotOwnerObjectIds = new int[groups.Length][];
			for (int i = 0; i < groups.Length; i++)
			{
				SlotOwnerObjectIds[i] = new int[groups[i].Slots.Count];
			}
		}
	}

	private sealed class SlotAssignment
	{
		public readonly long PoolKey;

		public readonly int GroupArrayIndex;

		public readonly int[] SlotIndices;

		public readonly EnemyDisplaySlot[] Slots;

		public readonly List<int> EnemyIndices;

		public SlotAssignment(long poolKey, int groupArrayIndex, int[] slotIndices, EnemyDisplaySlot[] slots, List<int> enemyIndices)
		{
			PoolKey = poolKey;
			GroupArrayIndex = groupArrayIndex;
			SlotIndices = slotIndices;
			Slots = slots;
			EnemyIndices = enemyIndices;
		}
	}

	private const string DisplaySlotsExtraConfigKey = "displaySlots";

	private const string DisplaySlotsAssetPath = "Config/World/DynamicConfig/DisplaySlots/{0}/display_slots_{1}.asset";

	private const int InvalidEnemyIndex = -1;

	private static readonly Dictionary<long, DynamicEnemyGroupSlotSelection[]> s_SlotGroups = new Dictionary<long, DynamicEnemyGroupSlotSelection[]>();

	private static readonly Dictionary<long, SlotPool> s_SlotPools = new Dictionary<long, SlotPool>();

	private static readonly Dictionary<int, SlotAssignment> s_ObjectAssignments = new Dictionary<int, SlotAssignment>();

	public static bool TryGetSlotGroups(int refreshPosId, out IReadOnlyList<DynamicEnemyGroupSlotSelection> slotGroups)
	{
		slotGroups = Array.Empty<DynamicEnemyGroupSlotSelection>();
		if (refreshPosId <= 0)
		{
			return false;
		}
		TDWorldRebornPos data = TDBaseTable<TDWorldRebornPosTable, TDWorldRebornPos, int>.GetData(refreshPosId);
		if (data.rowOffset == 0)
		{
			return false;
		}
		Dictionary<string, int> extraConfig = data.extraConfig;
		if (extraConfig == null || !extraConfig.TryGetValue("displaySlots", out var value) || value <= 0)
		{
			return false;
		}
		long cacheKey = GetCacheKey(data.sceneId, refreshPosId);
		if (!s_SlotGroups.TryGetValue(cacheKey, out var value2))
		{
			try
			{
				value2 = LoadSlotGroups(data.sceneId, refreshPosId, value);
			}
			catch (Exception)
			{
				value2 = Array.Empty<DynamicEnemyGroupSlotSelection>();
			}
			s_SlotGroups.set_Item(cacheKey, value2);
		}
		slotGroups = value2;
		return value2.Length != 0;
	}

	public static DynamicEnemyGroupSlotResolveResult Resolve(int refreshPosId, int dynamicObjectId, IReadOnlyList<int> visibleEnemyIndices, int expectedDisplayCount, out DynamicEnemyGroupSlotSelection selection)
	{
		selection = default;
		if (refreshPosId <= 0 || dynamicObjectId <= 0)
		{
			return DynamicEnemyGroupSlotResolveResult.NotConfigured;
		}
		TDWorldRebornPos data = TDBaseTable<TDWorldRebornPosTable, TDWorldRebornPos, int>.GetData(refreshPosId);
		if (data.rowOffset == 0)
		{
			return DynamicEnemyGroupSlotResolveResult.NotConfigured;
		}
		long cacheKey = GetCacheKey(data.sceneId, refreshPosId);
		if (!TryGetSlotGroups(refreshPosId, out var slotGroups) || slotGroups.Count == 0)
		{
			return DynamicEnemyGroupSlotResolveResult.NotConfigured;
		}
		if (!s_SlotPools.TryGetValue(cacheKey, out var value))
		{
			DynamicEnemyGroupSlotSelection[] array = new DynamicEnemyGroupSlotSelection[slotGroups.Count];
			for (int i = 0; i < slotGroups.Count; i++)
			{
				array[i] = slotGroups.get_Item(i);
			}
			value = new SlotPool(array);
			s_SlotPools.Add(cacheKey, value);
		}
		if (TryGetAssignedSelection(cacheKey, dynamicObjectId, value, out selection))
		{
			return DynamicEnemyGroupSlotResolveResult.Success;
		}
		Release(dynamicObjectId);
		int num = ((visibleEnemyIndices != null) ? Math.Max(visibleEnemyIndices.Count, 1) : Math.Max(expectedDisplayCount, 1));
		int startIndex = (int)((uint)dynamicObjectId % (uint)value.Groups.Length);
		int num2 = FindAvailableGroupIndex(value, startIndex, num);
		if (num2 < 0 || !TrySelectSlots(value, num2, num, out var slotIndices, out var slots))
		{
			return DynamicEnemyGroupSlotResolveResult.Exhausted;
		}
		List<int> list = BuildEnemyIndices(visibleEnemyIndices, num);
		int[] array2 = value.SlotOwnerObjectIds[num2];
		for (int j = 0; j < slotIndices.Length; j++)
		{
			if (list.get_Item(j) != -1)
			{
				array2[slotIndices[j]] = dynamicObjectId;
			}
		}
		SlotAssignment value2 = new SlotAssignment(cacheKey, num2, slotIndices, slots, list);
		s_ObjectAssignments.set_Item(dynamicObjectId, value2);
		DynamicEnemyGroupSlotSelection dynamicEnemyGroupSlotSelection = value.Groups[num2];
		selection = new DynamicEnemyGroupSlotSelection(dynamicEnemyGroupSlotSelection.GroupIndex, dynamicEnemyGroupSlotSelection.Radius, slots);
		return DynamicEnemyGroupSlotResolveResult.Success;
	}

	public static List<int> SyncVisibleEnemies(int dynamicObjectId, List<int> visibleEnemyIndices)
	{
		if (visibleEnemyIndices == null || !s_ObjectAssignments.TryGetValue(dynamicObjectId, out var value))
		{
			return visibleEnemyIndices;
		}
		for (int i = 0; i < value.EnemyIndices.Count; i++)
		{
			int num = value.EnemyIndices.get_Item(i);
			if (num != -1 && !ContainsEnemyIndex(visibleEnemyIndices, num))
			{
				ReleaseSlotAt(dynamicObjectId, value, i);
			}
		}
		return value.EnemyIndices;
	}

	public static void ReleaseEnemySlot(int dynamicObjectId, int enemyIndex)
	{
		if (!s_ObjectAssignments.TryGetValue(dynamicObjectId, out var value))
		{
			return;
		}
		for (int i = 0; i < value.EnemyIndices.Count; i++)
		{
			if (value.EnemyIndices.get_Item(i) == enemyIndex)
			{
				ReleaseSlotAt(dynamicObjectId, value, i);
				break;
			}
		}
	}

	public static void Release(int dynamicObjectId)
	{
		if (!s_ObjectAssignments.TryGetValue(dynamicObjectId, out var value))
		{
			return;
		}
		s_ObjectAssignments.Remove(dynamicObjectId);
		if (!s_SlotPools.TryGetValue(value.PoolKey, out var value2) || value.GroupArrayIndex < 0 || value.GroupArrayIndex >= value2.SlotOwnerObjectIds.Length)
		{
			return;
		}
		int[] array = value2.SlotOwnerObjectIds[value.GroupArrayIndex];
		int num = 0;
		for (int i = 0; i < value.SlotIndices.Length; i++)
		{
			int num2 = value.SlotIndices[i];
			if (num2 >= 0 && num2 < array.Length && array[num2] == dynamicObjectId)
			{
				array[num2] = 0;
				num++;
			}
		}
		_ = ref value2.Groups[value.GroupArrayIndex];
	}

	public static void ClearCache()
	{
		s_ObjectAssignments.Clear();
		s_SlotPools.Clear();
		s_SlotGroups.Clear();
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStaticState()
	{
		ClearCache();
	}

	private static DynamicEnemyGroupSlotSelection[] LoadSlotGroups(int sceneId, int refreshPosId, int configuredGroupCount)
	{
		string address = StringTool.Format("Config/World/DynamicConfig/DisplaySlots/{0}/display_slots_{1}.asset", sceneId, refreshPosId);
		if (!AssetManager.Instance.HasAsset(address))
		{
			return Array.Empty<DynamicEnemyGroupSlotSelection>();
		}
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<DynamicDisplaySlotsConfig>(address, EAssetOperationModule.Enemy);
		try
		{
			if (!assetOperation.IsValid)
			{
				return Array.Empty<DynamicEnemyGroupSlotSelection>();
			}
			DynamicDisplaySlotsConfig asset = assetOperation.GetAsset<DynamicDisplaySlotsConfig>();
			if (asset == null || asset.displaySlots == null || asset.displaySlots.Count == 0)
			{
				return Array.Empty<DynamicEnemyGroupSlotSelection>();
			}
			_ = asset.displaySlots.Count;
			int num = Math.Min(configuredGroupCount, asset.displaySlots.Count);
			List<DynamicDisplaySlotGroup> list = new List<DynamicDisplaySlotGroup>(asset.displaySlots);
			list.Sort(CompareGroupIndex);
			HashSet<int> hashSet = new HashSet<int>();
			List<DynamicEnemyGroupSlotSelection> list2 = new List<DynamicEnemyGroupSlotSelection>(num);
			for (int i = 0; i < list.Count; i++)
			{
				if (list2.Count >= num)
				{
					break;
				}
				DynamicDisplaySlotGroup dynamicDisplaySlotGroup = list.get_Item(i);
				if (dynamicDisplaySlotGroup.slots != null && dynamicDisplaySlotGroup.slots.Count != 0 && hashSet.Add(dynamicDisplaySlotGroup.index))
				{
					EnemyDisplaySlot[] array = new EnemyDisplaySlot[dynamicDisplaySlotGroup.slots.Count];
					for (int j = 0; j < dynamicDisplaySlotGroup.slots.Count; j++)
					{
						DynamicDisplaySlot dynamicDisplaySlot = dynamicDisplaySlotGroup.slots.get_Item(j);
						array[j] = new EnemyDisplaySlot
						{
							pos = dynamicDisplaySlot.pos,
							rot = dynamicDisplaySlot.rot
						};
					}
					list2.Add(new DynamicEnemyGroupSlotSelection(dynamicDisplaySlotGroup.index, dynamicDisplaySlotGroup.radius, array));
				}
			}
			_ = list2.Count;
			return list2.ToArray();
		}
		finally
		{
			assetOperation.Dispose();
		}
	}

	private static bool TryGetAssignedSelection(long poolKey, int dynamicObjectId, SlotPool slotPool, out DynamicEnemyGroupSlotSelection selection)
	{
		selection = default;
		if (!s_ObjectAssignments.TryGetValue(dynamicObjectId, out var value) || value.PoolKey != poolKey || value.GroupArrayIndex < 0 || value.GroupArrayIndex >= slotPool.Groups.Length || value.SlotIndices == null || value.Slots == null || value.EnemyIndices == null || value.SlotIndices.Length != value.Slots.Length || value.SlotIndices.Length != value.EnemyIndices.Count || !IsAssignmentOwned(dynamicObjectId, slotPool, value))
		{
			return false;
		}
		DynamicEnemyGroupSlotSelection dynamicEnemyGroupSlotSelection = slotPool.Groups[value.GroupArrayIndex];
		selection = new DynamicEnemyGroupSlotSelection(dynamicEnemyGroupSlotSelection.GroupIndex, dynamicEnemyGroupSlotSelection.Radius, value.Slots);
		return true;
	}

	private static bool IsAssignmentOwned(int dynamicObjectId, SlotPool slotPool, SlotAssignment assignment)
	{
		int[] array = slotPool.SlotOwnerObjectIds[assignment.GroupArrayIndex];
		for (int i = 0; i < assignment.SlotIndices.Length; i++)
		{
			if (assignment.EnemyIndices.get_Item(i) != -1)
			{
				int num = assignment.SlotIndices[i];
				if (num < 0 || num >= array.Length || array[num] != dynamicObjectId)
				{
					return false;
				}
			}
		}
		return true;
	}

	private static int FindAvailableGroupIndex(SlotPool slotPool, int startIndex, int requiredSlotCount)
	{
		for (int i = 0; i < slotPool.Groups.Length; i++)
		{
			int num = (startIndex + i) % slotPool.Groups.Length;
			if (CountAvailableSlots(slotPool.SlotOwnerObjectIds[num]) >= requiredSlotCount)
			{
				return num;
			}
		}
		return -1;
	}

	private static int CountAvailableSlots(int[] owners)
	{
		int num = 0;
		for (int i = 0; i < owners.Length; i++)
		{
			if (owners[i] == 0)
			{
				num++;
			}
		}
		return num;
	}

	private static bool TrySelectSlots(SlotPool slotPool, int groupArrayIndex, int requiredSlotCount, out int[] slotIndices, out EnemyDisplaySlot[] slots)
	{
		slotIndices = new int[requiredSlotCount];
		slots = new EnemyDisplaySlot[requiredSlotCount];
		int num = 0;
		int[] array = slotPool.SlotOwnerObjectIds[groupArrayIndex];
		IReadOnlyList<EnemyDisplaySlot> slots2 = slotPool.Groups[groupArrayIndex].Slots;
		for (int i = 0; i < array.Length; i++)
		{
			if (num >= requiredSlotCount)
			{
				break;
			}
			if (array[i] == 0)
			{
				slotIndices[num] = i;
				slots[num] = slots2.get_Item(i);
				num++;
			}
		}
		if (num == requiredSlotCount)
		{
			return true;
		}
		slotIndices = Array.Empty<int>();
		slots = Array.Empty<EnemyDisplaySlot>();
		return false;
	}

	private static List<int> BuildEnemyIndices(IReadOnlyList<int> visibleEnemyIndices, int slotCount)
	{
		List<int> list = new List<int>(slotCount);
		for (int i = 0; i < slotCount; i++)
		{
			int item;
			if (visibleEnemyIndices != null && i < visibleEnemyIndices.Count)
			{
				item = visibleEnemyIndices.get_Item(i);
			}
			else
			{
				item = ((visibleEnemyIndices == null) ? i : (-1));
			}
			list.Add(item);
		}
		return list;
	}

	private static bool ContainsEnemyIndex(IReadOnlyList<int> enemyIndices, int enemyIndex)
	{
		for (int i = 0; i < enemyIndices.Count; i++)
		{
			if (enemyIndices.get_Item(i) == enemyIndex)
			{
				return true;
			}
		}
		return false;
	}

	private static void ReleaseSlotAt(int dynamicObjectId, SlotAssignment assignment, int assignmentIndex)
	{
		if (assignmentIndex >= 0 && assignmentIndex < assignment.SlotIndices.Length && assignmentIndex < assignment.EnemyIndices.Count && assignment.EnemyIndices.get_Item(assignmentIndex) != -1 && s_SlotPools.TryGetValue(assignment.PoolKey, out var value) && assignment.GroupArrayIndex >= 0 && assignment.GroupArrayIndex < value.SlotOwnerObjectIds.Length)
		{
			int[] array = value.SlotOwnerObjectIds[assignment.GroupArrayIndex];
			int num = assignment.SlotIndices[assignmentIndex];
			if (num >= 0 && num < array.Length && array[num] == dynamicObjectId)
			{
				assignment.EnemyIndices.get_Item(assignmentIndex);
				array[num] = 0;
				assignment.EnemyIndices.set_Item(assignmentIndex, -1);
				_ = ref value.Groups[assignment.GroupArrayIndex];
			}
		}
	}

	private static long GetCacheKey(int sceneId, int refreshPosId)
	{
		return ((long)sceneId << 32) | (uint)refreshPosId;
	}

	private static int CompareGroupIndex(DynamicDisplaySlotGroup left, DynamicDisplaySlotGroup right)
	{
		return left.index.CompareTo(right.index);
	}
}
