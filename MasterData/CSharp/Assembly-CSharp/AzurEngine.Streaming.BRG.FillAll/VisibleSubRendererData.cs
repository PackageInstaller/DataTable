using System;
using System.Text;
using AzurEngine.Internal.BRG;
using AzurEngine.Streaming.Utils;
using TaggedAlloc;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace AzurEngine.Streaming.BRG.FillAll;

public class VisibleSubRendererData
{
	public int totalInstObjCount;

	public int totalSubRendererCount;

	public int maxLod0SubRendererCount;

	public NativeArray<NativeParallelMultiHashMap<SubRendererKey, int>> allVisibleSubRendererToTrsIndexMaps;

	public NativeArray<NativeParallelHashMap<SubRendererKey, SubRendererKeyTrsRange>> allVisibleSubRendererToTrsRanges;

	public NativeArray<NativeList<int>> allVisibleTrsIndexLists;

	public NativeArray<NativeParallelHashSet<SubRendererKey>> allVisibleSubRendererSets;

	public NativeArray<NativeList<SubRendererKey>> allVisibleSubRendererLists;

	public NativeArray<NativeList<SubRendererKey>> allKeyLists;

	public NativeArray<NativeParallelHashMap<SubRendererKey, int>> keyToSortedIndex;

	public NativeArray<NativeList<int>> countArr;

	public NativeArray<NativeList<int>> writePosArr;

	public NativeArray<NativeList<int>> pairSortedIndexArr;

	public NativeArray<NativeList<VisibleSubRendererPair>> allVisibleSubRendererPairs;

	public NativeArray<NativeParallelHashMap<int, int2>> rangeFilterOffsetCount;

	public NativeList<int> fadableTrsBufferIndices;

	public NativeArray<NativeReference<int>> offSetRef;

	public NativeArray<NativeReference<IntPtr>> drawCmdsRef;

	public NativeArray<NativeReference<IntPtr>> visibleCountRef;

	public NativeArray<NativeReference<IntPtr>> sortingPositionRef;

	public VisibleSubRendererData(int capacity)
	{
		totalInstObjCount = capacity;
		totalSubRendererCount = capacity;
		maxLod0SubRendererCount = capacity;
		allVisibleSubRendererToTrsIndexMaps = NativeTagFactory.CreateArray<NativeParallelMultiHashMap<SubRendererKey, int>>(2, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData);
		allVisibleSubRendererToTrsRanges = NativeTagFactory.CreateArray<NativeParallelHashMap<SubRendererKey, SubRendererKeyTrsRange>>(2, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData);
		allVisibleTrsIndexLists = NativeTagFactory.CreateArray<NativeList<int>>(2, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData);
		allVisibleSubRendererSets = NativeTagFactory.CreateArray<NativeParallelHashSet<SubRendererKey>>(2, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData);
		allVisibleSubRendererLists = NativeTagFactory.CreateArray<NativeList<SubRendererKey>>(2, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData);
		allKeyLists = NativeTagFactory.CreateArray<NativeList<SubRendererKey>>(2, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData);
		keyToSortedIndex = NativeTagFactory.CreateArray<NativeParallelHashMap<SubRendererKey, int>>(2, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData);
		countArr = NativeTagFactory.CreateArray<NativeList<int>>(2, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData);
		writePosArr = NativeTagFactory.CreateArray<NativeList<int>>(2, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData);
		pairSortedIndexArr = NativeTagFactory.CreateArray<NativeList<int>>(2, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData);
		allVisibleSubRendererPairs = NativeTagFactory.CreateArray<NativeList<VisibleSubRendererPair>>(2, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData);
		rangeFilterOffsetCount = NativeTagFactory.CreateArray<NativeParallelHashMap<int, int2>>(2, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData);
		fadableTrsBufferIndices = new NativeList<int>(capacity, Allocator.Persistent);
		offSetRef = NativeTagFactory.CreateArray<NativeReference<int>>(2, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData);
		drawCmdsRef = NativeTagFactory.CreateArray<NativeReference<IntPtr>>(2, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData);
		visibleCountRef = NativeTagFactory.CreateArray<NativeReference<IntPtr>>(2, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData);
		sortingPositionRef = NativeTagFactory.CreateArray<NativeReference<IntPtr>>(2, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData);
		for (int i = 0; i < 2; i++)
		{
			allVisibleSubRendererToTrsIndexMaps.set_Item(i, NativeTagFactory.CreateParallelMultiHashMap<SubRendererKey, int>(capacity, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData));
			allVisibleSubRendererToTrsRanges.set_Item(i, NativeTagFactory.CreateParallelHashMap<SubRendererKey, SubRendererKeyTrsRange>(capacity, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData));
			allVisibleTrsIndexLists.set_Item(i, NativeTagFactory.CreateList<int>(capacity, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData));
			allVisibleSubRendererSets.set_Item(i, NativeTagFactory.CreateParallelHashSet<SubRendererKey>(capacity, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData));
			allVisibleSubRendererLists.set_Item(i, NativeTagFactory.CreateList<SubRendererKey>(capacity, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData));
			allKeyLists.set_Item(i, NativeTagFactory.CreateList<SubRendererKey>(math.max(5000, capacity), Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData));
			keyToSortedIndex.set_Item(i, NativeTagFactory.CreateParallelHashMap<SubRendererKey, int>(capacity, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData));
			countArr.set_Item(i, NativeTagFactory.CreateList<int>(capacity, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData));
			writePosArr.set_Item(i, NativeTagFactory.CreateList<int>(capacity, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData));
			pairSortedIndexArr.set_Item(i, NativeTagFactory.CreateList<int>(capacity, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData));
			allVisibleSubRendererPairs.set_Item(i, NativeTagFactory.CreateList<VisibleSubRendererPair>(capacity, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData));
			rangeFilterOffsetCount.set_Item(i, NativeTagFactory.CreateParallelHashMap<int, int2>(128, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData));
			offSetRef.set_Item(i, NativeTagFactory.CreateReference(1, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData));
			drawCmdsRef.set_Item(i, NativeTagFactory.CreateReference<IntPtr>(Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData));
			visibleCountRef.set_Item(i, NativeTagFactory.CreateReference<IntPtr>(Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData));
			sortingPositionRef.set_Item(i, NativeTagFactory.CreateReference<IntPtr>(Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData));
		}
	}

	public void Clear(bool light)
	{
		int index = (light ? 1 : 0);
		allVisibleSubRendererToTrsIndexMaps.get_Item(index).Clear();
		allVisibleSubRendererToTrsRanges.get_Item(index).Clear();
		allVisibleTrsIndexLists.get_Item(index).Clear();
		allVisibleSubRendererSets.get_Item(index).Clear();
		allVisibleSubRendererLists.get_Item(index).Clear();
		allKeyLists.get_Item(index).Clear();
		keyToSortedIndex.get_Item(index).Clear();
		countArr.get_Item(index).Clear();
		writePosArr.get_Item(index).Clear();
		pairSortedIndexArr.get_Item(index).Clear();
		allVisibleSubRendererPairs.get_Item(index).Clear();
		rangeFilterOffsetCount.get_Item(index).Clear();
		NativeReference<int> value = offSetRef.get_Item(index);
		value.Value = 0;
		offSetRef.set_Item(index, value);
	}

	public JobHandle ClearByJob(bool light)
	{
		int index = (light ? 1 : 0);
		NativeReference<int> value = offSetRef.get_Item(index);
		value.Value = 0;
		offSetRef.set_Item(index, value);
		return new RendererClearJob
		{
			allVisibleSubRendererList = allVisibleSubRendererLists.get_Item(index),
			allKeyList = allKeyLists.get_Item(index),
			allVisibleSubRendererToTrsRanges = allVisibleSubRendererToTrsRanges.get_Item(index),
			allVisibleTrsIndexList = allVisibleTrsIndexLists.get_Item(index),
			keyToSortedIndex = keyToSortedIndex.get_Item(index),
			countArr = countArr.get_Item(index),
			writePosArr = writePosArr.get_Item(index),
			allVisibleSubRendererPair = allVisibleSubRendererPairs.get_Item(index),
			rangeFilterOffsetCount = rangeFilterOffsetCount.get_Item(index),
			allVisibleSubRendererToTrsIndexMap = allVisibleSubRendererToTrsIndexMaps.get_Item(index),
			allVisibleSubRendererSet = allVisibleSubRendererSets.get_Item(index),
			pairSortedIndexArr = pairSortedIndexArr.get_Item(index)
		}.Schedule();
	}

	public void AdjustCapacityNew(bool light, int capacity, bool recreate)
	{
		int index = (light ? 1 : 0);
		if (!light)
		{
			_ = ProfilerHelper.AdjustCapacityCamera;
		}
		else
		{
			_ = ProfilerHelper.AdjustCapacityLight;
		}
		NativeParallelMultiHashMap<SubRendererKey, int> map = allVisibleSubRendererToTrsIndexMaps.get_Item(index);
		if (recreate)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref map);
			allVisibleSubRendererToTrsIndexMaps.set_Item(index, NativeTagFactory.CreateParallelMultiHashMap<SubRendererKey, int>(capacity, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData));
		}
		else if (map.Capacity < capacity)
		{
			map.Capacity = capacity;
			allVisibleSubRendererToTrsIndexMaps.set_Item(index, map);
		}
		NativeParallelHashMap<SubRendererKey, SubRendererKeyTrsRange> map2 = allVisibleSubRendererToTrsRanges.get_Item(index);
		if (recreate)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref map2);
			allVisibleSubRendererToTrsRanges.set_Item(index, NativeTagFactory.CreateParallelHashMap<SubRendererKey, SubRendererKeyTrsRange>(capacity, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData));
		}
		else if (map2.Capacity < capacity)
		{
			map2.Capacity = capacity;
			allVisibleSubRendererToTrsRanges.set_Item(index, map2);
		}
		NativeList<int> value = allVisibleTrsIndexLists.get_Item(index);
		if (value.Capacity < capacity)
		{
			value.Capacity = capacity;
			allVisibleTrsIndexLists.set_Item(index, value);
		}
		NativeParallelHashSet<SubRendererKey> hashSet = allVisibleSubRendererSets.get_Item(index);
		if (recreate)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref hashSet);
			allVisibleSubRendererSets.set_Item(index, NativeTagFactory.CreateParallelHashSet<SubRendererKey>(capacity, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData));
		}
		else if (hashSet.Capacity < capacity)
		{
			hashSet.Capacity = capacity;
			allVisibleSubRendererSets.set_Item(index, hashSet);
		}
		NativeList<SubRendererKey> value2 = allVisibleSubRendererLists.get_Item(index);
		if (value2.Capacity < capacity)
		{
			value2.Capacity = capacity;
			allVisibleSubRendererLists.set_Item(index, value2);
		}
		NativeList<SubRendererKey> value3 = allKeyLists.get_Item(index);
		if (value3.Capacity < capacity)
		{
			value3.Capacity = capacity;
			allKeyLists.set_Item(index, value3);
		}
		NativeParallelHashMap<SubRendererKey, int> map3 = keyToSortedIndex.get_Item(index);
		if (recreate)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref map3);
			keyToSortedIndex.set_Item(index, NativeTagFactory.CreateParallelHashMap<SubRendererKey, int>(capacity, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData));
		}
		else if (map3.Capacity < capacity)
		{
			map3.Capacity = capacity;
			keyToSortedIndex.set_Item(index, map3);
		}
		NativeList<int> value4 = countArr.get_Item(index);
		if (value4.Capacity < capacity)
		{
			value4.Capacity = capacity;
			countArr.set_Item(index, value4);
		}
		NativeList<int> value5 = writePosArr.get_Item(index);
		if (value5.Capacity < capacity)
		{
			value5.Capacity = capacity;
			writePosArr.set_Item(index, value5);
		}
		if (recreate)
		{
			NativeParallelHashMap<int, int2> map4 = rangeFilterOffsetCount.get_Item(index);
			NativeTaggedDisposeExtensions.DisposeWithStat(ref map4);
			rangeFilterOffsetCount.set_Item(index, NativeTagFactory.CreateParallelHashMap<int, int2>(128, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData));
		}
		NativeList<VisibleSubRendererPair> list = allVisibleSubRendererPairs.get_Item(index);
		if (recreate)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref list);
			allVisibleSubRendererPairs.set_Item(index, NativeTagFactory.CreateList<VisibleSubRendererPair>(capacity, Allocator.Persistent, NativeTagId.BrgVisibleSubRendererData));
		}
		else if (list.Capacity < capacity)
		{
			list.Capacity = capacity;
			allVisibleSubRendererPairs.set_Item(index, list);
		}
	}

	public void LogNativeContainerMemoryUsage()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("[BRG] VisibleSubRendererData() NativeContainer memory usage:");
		NativeContainerMemoryLogUtility.AppendNativeArrayOfParallelMultiHashMaps(stringBuilder, "allVisibleSubRendererToTrsIndexMaps", allVisibleSubRendererToTrsIndexMaps);
		NativeContainerMemoryLogUtility.AppendNativeArrayOfParallelHashSets(stringBuilder, "allVisibleSubRendererSets", allVisibleSubRendererSets);
		NativeContainerMemoryLogUtility.AppendNativeArrayOfLists(stringBuilder, "allVisibleSubRendererLists", allVisibleSubRendererLists);
		NativeContainerMemoryLogUtility.AppendNativeArrayOfLists(stringBuilder, "allKeyLists", allKeyLists);
		NativeContainerMemoryLogUtility.AppendNativeArrayOfReferences(stringBuilder, "offSetRef", offSetRef);
		NativeContainerMemoryLogUtility.AppendNativeArrayOfReferences(stringBuilder, "drawCmdsRef", drawCmdsRef);
		NativeContainerMemoryLogUtility.AppendNativeArrayOfReferences(stringBuilder, "visibleCountRef", visibleCountRef);
		NativeContainerMemoryLogUtility.AppendNativeArrayOfReferences(stringBuilder, "sortingPositionRef", sortingPositionRef);
	}

	private static void DisposeNativeArrayWithElements<T>(ref NativeArray<NativeReference<T>> array) where T : unmanaged
	{
		if (!array.IsCreated)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (array.get_Item(i).IsCreated)
			{
				NativeReference<T> reference = array.get_Item(i);
				NativeTaggedDisposeExtensions.DisposeWithStat(ref reference);
				array.set_Item(i, default(NativeReference<T>));
			}
		}
		NativeTaggedDisposeExtensions.DisposeWithStat(ref array);
	}

	private static void DisposeNativeArrayWithElements<T>(ref NativeArray<NativeList<T>> array) where T : unmanaged
	{
		UnityContainerUtils.SafeDisposeNested(ref array);
	}

	public void Dispose()
	{
		if (allVisibleSubRendererToTrsIndexMaps.IsCreated)
		{
			UnityContainerUtils.SafeDisposeNested(ref allVisibleSubRendererToTrsIndexMaps);
		}
		if (allVisibleSubRendererToTrsRanges.IsCreated)
		{
			UnityContainerUtils.SafeDisposeNested(ref allVisibleSubRendererToTrsRanges);
		}
		DisposeNativeArrayWithElements(ref allVisibleTrsIndexLists);
		if (allVisibleSubRendererSets.IsCreated)
		{
			UnityContainerUtils.SafeDisposeNested(ref allVisibleSubRendererSets);
		}
		if (keyToSortedIndex.IsCreated)
		{
			UnityContainerUtils.SafeDisposeNested(ref keyToSortedIndex);
		}
		DisposeNativeArrayWithElements(ref countArr);
		DisposeNativeArrayWithElements(ref writePosArr);
		DisposeNativeArrayWithElements(ref pairSortedIndexArr);
		DisposeNativeArrayWithElements(ref allVisibleSubRendererPairs);
		if (rangeFilterOffsetCount.IsCreated)
		{
			UnityContainerUtils.SafeDisposeNested(ref rangeFilterOffsetCount);
		}
		DisposeNativeArrayWithElements(ref allVisibleSubRendererLists);
		DisposeNativeArrayWithElements(ref allKeyLists);
		NativeTaggedDisposeExtensions.DisposeWithStat(ref fadableTrsBufferIndices);
		DisposeNativeArrayWithElements(ref offSetRef);
		DisposeNativeArrayWithElements(ref drawCmdsRef);
		DisposeNativeArrayWithElements(ref visibleCountRef);
		DisposeNativeArrayWithElements(ref sortingPositionRef);
	}
}
