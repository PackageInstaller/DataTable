using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Koenigz.PerfectCulling.IO;
using UnityEngine;

namespace Koenigz.PerfectCulling;

[PreferBinarySerialization]
public class PerfectCullingVolumeBakeData : PerfectCullingBakeData
{
	[Serializable]
	public struct VisibilitySet
	{
		public byte[] compressed;

		public ushort len;
	}

	[Serializable]
	public struct RawData
	{
		public ushort[] uncompressed;
	}

	public Vector3 cellCount;

	public Vector3 cellSize;

	public Quaternion orientation;

	[HideInInspector]
	public VisibilitySet[] data;

	[HideInInspector]
	public RawData[] rawData;

	public int maxStoredIndex = -1;

	public int numberOfGroups = -1;

	private const int MaxValue = 15;

	private const int HeaderBitSize = 2;

	private static uint[] BITS = new uint[4] { 1u, 2u, 3u, 4u };

	private static BitStreamReader m_bitStreamReader = new BitStreamReader();

	public void SetVolumeBakeData(PerfectCullingVolume volume)
	{
		cellSize = volume.bakeCellSize;
		cellCount = new Vector3(Mathf.Round(volume.volumeSize.x / cellSize.x), Mathf.Round(volume.volumeSize.y / cellSize.y), Mathf.Round(volume.volumeSize.z / cellSize.z));
	}

	public override void PrepareForBake(PerfectCullingBakingBehaviour bakingBehaviour)
	{
		orientation = bakingBehaviour.transform.rotation;
		data = new VisibilitySet[bakingBehaviour.GetSamplingPositions().Count];
		rawData = new RawData[data.Length];
		maxStoredIndex = -1;
		numberOfGroups = bakingBehaviour.bakeGroups.Length;
	}

	public override void SetRawData(int index, ushort[] indices, bool validateData = true)
	{
		if (validateData && indices.Length == 0)
		{
			PerfectCullingLogger.LogWarning("Cell without any visible renderers. Should be highly unlikely to happen unless you are performing a multi-scene bake with additional occluders and/or using a very small rendering distance.");
		}
		rawData[index] = new RawData
		{
			uncompressed = indices
		};
		foreach (ushort a in indices)
		{
			maxStoredIndex = Mathf.Max(a, maxStoredIndex);
		}
	}

	private void SetDataCompressed(int index, ushort[] indices, BitStreamReader streamReader, BitStreamWriter streamWriter)
	{
		if (indices.Length == 0)
		{
			return;
		}
		List<int> list = new List<int>();
		AddValue(indices[0], list);
		for (int i = 1; i < indices.Length; i++)
		{
			AddValue(indices[i] - indices[i - 1], list);
		}
		streamWriter.Reset();
		for (int j = 0; j < list.Count; j++)
		{
			int num;
			if (list.get_Item(j) <= 1)
			{
				num = 0;
			}
			else if (list.get_Item(j) <= 3)
			{
				num = 1;
			}
			else if (list.get_Item(j) <= 7)
			{
				num = 2;
			}
			else
			{
				if (list.get_Item(j) > 15)
				{
					throw new Exception("Hmm");
				}
				num = 3;
			}
			streamWriter.Write((uint)num, 2);
			streamWriter.Write((uint)list.get_Item(j), (int)BITS[num]);
		}
		streamWriter.Flush();
		byte[] array = new byte[streamWriter.Length];
		Array.Copy(streamWriter.Buffer, array, streamWriter.Length);
		data[index] = new VisibilitySet
		{
			compressed = ((array.Length == 0) ? null : array),
			len = (ushort)list.Count
		};
		List<ushort> list2 = new List<ushort>();
		SampleAtIndex(index, list2, streamReader);
		if (indices.Length != list2.Count)
		{
			throw new Exception("Length mismatch: " + indices.Length + " vs " + list2.Count);
		}
		for (int k = 0; k < indices.Length; k++)
		{
			if (indices[k] != list2.get_Item(k))
			{
				throw new Exception("Mismatch " + indices[k] + " " + list2.get_Item(k) + " @ index " + index + " : " + k + " - Maybe the array was unsorted?");
			}
		}
		static void AddValue(int value, List<int> values)
		{
			while (value >= 15)
			{
				values.Add(15);
				value -= 15;
			}
			values.Add(value);
		}
	}

	public override void CompleteBake()
	{
		if (rawData == null || rawData.Length == 0)
		{
			return;
		}
		data = new VisibilitySet[rawData.Length];
		int num = rawData.Length;
		IEnumerable<IGrouping<int, int>> source = from val in Enumerable.Range(0, num)
			group val by val % 32;
		int processedElementCount = 0;
		Task task = Task.WhenAll(source.Select((IGrouping<int, int> groups) => Task.Run(async () =>
		{
			BitStreamReader streamReader = new BitStreamReader();
			BitStreamWriter streamWriter = new BitStreamWriter();
			int num3 = 0;
			foreach (int group in groups)
			{
				Array.Sort(rawData[group].uncompressed);
				SetDataCompressed(group, rawData[group].uncompressed, streamReader, streamWriter);
				num3++;
			}
			Interlocked.Add(ref processedElementCount, num3);
		})));
		TaskAwaiter awaiter = task.GetAwaiter();
		int num2 = 0;
		while (num2 != num && !task.Wait(500))
		{
			num2 = Interlocked.CompareExchange(ref processedElementCount, 0, 0);
		}
		awaiter.GetResult();
		rawData = null;
	}

	public void MergeDownsample(Vector3Int mergeAxes)
	{
		if (Mathf.Approximately(cellCount.x, 1f) && Mathf.Approximately(cellCount.y, 1f) && Mathf.Approximately(cellCount.z, 1f))
		{
			PerfectCullingLogger.LogWarning($"Unable to down-sample any further: {cellCount}");
			return;
		}
		PerfectCullingVolumeBakeData tmpBakeData = ScriptableObject.CreateInstance<PerfectCullingVolumeBakeData>();
		if (mergeAxes == Vector3Int.zero)
		{
			PerfectCullingLogger.LogWarning($"Nothing to merge for provided merge axes: {mergeAxes}");
			return;
		}
		Vector3Int OptimizedCellSize = new Vector3Int((mergeAxes.x == 0) ? 1 : 2, (mergeAxes.y == 0) ? 1 : 2, (mergeAxes.z == 0) ? 1 : 2);
		Vector3Int vector3Int = new Vector3Int((int)((cellCount.x % (float)OptimizedCellSize.x == 0f) ? cellCount.x : (cellCount.x + (float)OptimizedCellSize.x - cellCount.x % (float)OptimizedCellSize.x)), (int)((cellCount.y % (float)OptimizedCellSize.y == 0f) ? cellCount.y : (cellCount.y + (float)OptimizedCellSize.y - cellCount.y % (float)OptimizedCellSize.y)), (int)((cellCount.z % (float)OptimizedCellSize.z == 0f) ? cellCount.z : (cellCount.z + (float)OptimizedCellSize.z - cellCount.z % (float)OptimizedCellSize.z)));
		Vector3Int optDim = new Vector3Int(vector3Int.x / OptimizedCellSize.x, vector3Int.y / OptimizedCellSize.y, vector3Int.z / OptimizedCellSize.z);
		tmpBakeData.rawData = new RawData[optDim.x * optDim.y * optDim.z];
		tmpBakeData.cellCount = optDim;
		tmpBakeData.cellSize = new Vector3(cellSize.x * (float)OptimizedCellSize.x, cellSize.y * (float)OptimizedCellSize.y, cellSize.z * (float)OptimizedCellSize.z);
		int num = Mathf.RoundToInt(cellCount.x * cellCount.y * cellCount.z);
		IEnumerable<IGrouping<int, int>> source = from val in Enumerable.Range(0, num)
			group val by val % 32;
		int processedElementCount = 0;
		Task task = Task.WhenAll(source.Select((IGrouping<int, int> groups) => Task.Run(async () =>
		{
			HashSet<ushort> hashSet = new HashSet<ushort>();
			int num3 = 0;
			foreach (int group in groups)
			{
				PerfectCullingMath.UnflattenToXYZ(group, out var x, out var y, out var z, cellCount);
				int x2 = x / OptimizedCellSize.x;
				int y2 = y / OptimizedCellSize.y;
				int z2 = z / OptimizedCellSize.z;
				int num4 = PerfectCullingMath.FlattenXYZDouble(x2, y2, z2, optDim);
				hashSet.Clear();
				for (int i = -1; i <= 1; i++)
				{
					for (int j = -1; j <= 1; j++)
					{
						for (int k = -1; k <= 1; k++)
						{
							if ((mergeAxes.x != 0 || i == 0) && (mergeAxes.y != 0 || j == 0) && (mergeAxes.z != 0 || k == 0) && PerfectCullingMath.IsXYZInBounds(x + i, y + j, z + k, cellCount))
							{
								int num5 = PerfectCullingMath.FlattenXYZDouble(x + i, y + j, z + k, cellCount);
								if (rawData[num5].uncompressed != null)
								{
									ushort[] uncompressed = rawData[num5].uncompressed;
									foreach (ushort item in uncompressed)
									{
										hashSet.Add(item);
									}
								}
							}
						}
					}
				}
				if (tmpBakeData.rawData[num4].uncompressed != null)
				{
					ushort[] uncompressed = tmpBakeData.rawData[num4].uncompressed;
					foreach (ushort item2 in uncompressed)
					{
						hashSet.Add(item2);
					}
				}
				tmpBakeData.rawData[num4].uncompressed = hashSet.ToArray();
				num3++;
			}
			Interlocked.Add(ref processedElementCount, num3);
		})));
		TaskAwaiter awaiter = task.GetAwaiter();
		int num2 = 0;
		while (num2 != num && !task.Wait(500))
		{
			num2 = Interlocked.CompareExchange(ref processedElementCount, 0, 0);
		}
		awaiter.GetResult();
		rawData = tmpBakeData.rawData;
		cellCount = tmpBakeData.cellCount;
		cellSize = tmpBakeData.cellSize;
		UnityEngine.Object.DestroyImmediate(tmpBakeData);
	}

	public override void SampleAtIndex(int index, List<ushort> indices)
	{
		SampleAtIndex(index, indices, m_bitStreamReader);
	}

	private void SampleAtIndex(int index, List<ushort> indices, BitStreamReader bitStreamReader)
	{
		if (data[index].compressed == null)
		{
			return;
		}
		bitStreamReader.Reset(data[index].compressed);
		ushort num = 0;
		int len = data[index].len;
		for (int i = 0; i < len; i++)
		{
			uint num2 = bitStreamReader.Read(2);
			uint bits = BITS[num2];
			uint num3 = bitStreamReader.Read((int)bits);
			num += (ushort)num3;
			if (num3 < 15)
			{
				indices.Add(num);
			}
		}
	}

	public override int SearchIndexForClosestNonEmptyCell(int index)
	{
		if (data[index].len > 0)
		{
			return index;
		}
		PerfectCullingMath.UnflattenToXYZ(index, out var x, out var y, out var z, cellCount);
		int num = int.MaxValue;
		int result = -1;
		for (int i = -3; i <= 3; i++)
		{
			for (int j = -3; j <= 3; j++)
			{
				for (int k = -3; k <= 3; k++)
				{
					if (!PerfectCullingMath.IsXYZInBounds(x + i, y + j, z + k, cellCount))
					{
						continue;
					}
					int num2 = PerfectCullingMath.FlattenXYZDouble(x + i, y + j, z + k, cellCount);
					if (data[num2].len > 0)
					{
						int num3 = i * i + j * j + k * k;
						if (num > num3)
						{
							num = num3;
							result = num2;
						}
					}
				}
			}
		}
		return result;
	}

	public override void DrawInspectorGUI()
	{
	}
}
