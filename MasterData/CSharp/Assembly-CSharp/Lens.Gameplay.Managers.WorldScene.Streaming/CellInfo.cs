using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

[Serializable]
public class CellInfo
{
	[NonSerialized]
	private List<uint> footSwithIdList;

	[NonSerialized]
	private List<float> footSwitchYList;

	private Dictionary<uint, List<float>> grassDataMap;

	[SerializeField]
	private uint[] footSwithIdArray;

	[SerializeField]
	private uint footSwithId;

	[SerializeField]
	private uint[] footSwitchYArray;

	[SerializeField]
	private uint footSwitchY;

	[SerializeField]
	private uint[] grassIdArray;

	[SerializeField]
	private uint grassId;

	[SerializeField]
	private uint[] grassValueArray;

	[SerializeField]
	private uint grassValue;

	public bool IsDefaultValue()
	{
		bool num = (footSwithIdArray == null || footSwithIdArray.Length == 0) && footSwithId == 0;
		bool flag = footSwitchYArray == null || footSwitchYArray.Length == 0;
		bool flag2 = (grassIdArray == null || grassIdArray.Length == 0) && grassId == 0;
		bool flag3 = grassValueArray == null || grassValueArray.Length == 0;
		return num & flag & flag2 & flag3;
	}

	public void AddFootSwitch(uint id, float y)
	{
		if (footSwithIdList == null)
		{
			footSwithIdList = new List<uint>();
		}
		if (footSwitchYList == null)
		{
			footSwitchYList = new List<float>();
		}
		footSwithIdList.Add(id);
		footSwitchYList.Add(y);
	}

	public void AddGrass(uint id, float y)
	{
		if (grassDataMap == null)
		{
			grassDataMap = new Dictionary<uint, List<float>>();
		}
		if (!grassDataMap.TryGetValue(id, out var value))
		{
			value = new List<float> { y };
		}
		else
		{
			value.Add(y);
		}
		grassDataMap.set_Item(id, value);
	}

	public void List2Array()
	{
		if (footSwithIdList != null)
		{
			if (footSwithIdList.Count == 1)
			{
				footSwithId = footSwithIdList.get_Item(0);
			}
			else if (footSwithIdList.Count > 1)
			{
				footSwithIdArray = footSwithIdList.ToArray();
			}
		}
		if (footSwitchYList != null)
		{
			if (footSwitchYList.Count == 1)
			{
				footSwitchY = (uint)(footSwitchYList.get_Item(0) * 1000f);
			}
			else if (footSwitchYList.Count > 1)
			{
				footSwitchYArray = new uint[footSwitchYList.Count];
				for (int i = 0; i < footSwitchYList.Count; i++)
				{
					footSwitchYArray[i] = (uint)(footSwitchYList.get_Item(i) * 1000f);
				}
			}
		}
		if (grassDataMap == null)
		{
			return;
		}
		List<CellGroupInfo> list = new List<CellGroupInfo>();
		foreach (KeyValuePair<uint, List<float>> item2 in grassDataMap)
		{
			uint key = item2.Key;
			List<List<float>> list2 = GroupByDifference(item2.Value, 1f);
			for (int j = 0; j < list2.Count; j++)
			{
				List<float> list3 = list2.get_Item(j);
				float num = 0f;
				for (int k = 0; k < list3.Count; k++)
				{
					num += list3.get_Item(k);
				}
				float averageY = num / (float)list3.Count;
				CellGroupInfo item = new CellGroupInfo
				{
					id = key,
					averageY = averageY,
					count = list3.Count
				};
				list.Add(item);
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		if (list.Count == 1)
		{
			grassId = list.get_Item(0).id;
			grassValue = (uint)(list.get_Item(0).averageY * 1000f);
		}
		else if (list.Count > 1)
		{
			grassIdArray = new uint[list.Count];
			grassValueArray = new uint[list.Count];
			for (int l = 0; l < list.Count; l++)
			{
				grassIdArray[l] = list.get_Item(l).id;
				grassValueArray[l] = (uint)(list.get_Item(l).averageY * 1000f);
			}
		}
	}

	private List<List<float>> GroupByDifference(List<float> list, float maxDifference)
	{
		list.Sort();
		List<List<float>> list2 = new List<List<float>>();
		List<float> list3 = new List<float>();
		foreach (float item in list)
		{
			if (list3.Count == 0 || Mathf.Abs(list3.get_Item(list3.Count - 1) - item) <= maxDifference)
			{
				list3.Add(item);
				continue;
			}
			list2.Add(list3);
			list3 = new List<float> { item };
		}
		if (list3.Count > 0)
		{
			list2.Add(list3);
		}
		return list2;
	}

	public uint[] GetFootstepSwitchIdArray()
	{
		if (footSwithId != 0)
		{
			return new uint[1] { footSwithId };
		}
		return footSwithIdArray;
	}

	public uint[] GetFootstepSwitchYArray()
	{
		if (footSwithId != 0)
		{
			return new uint[1] { footSwitchY };
		}
		return footSwitchYArray;
	}

	public uint[] GetGrassStateArray()
	{
		if (grassId != 0)
		{
			return new uint[1] { grassId };
		}
		return grassIdArray;
	}

	public uint[] GetGrassYArray()
	{
		if (grassId != 0)
		{
			return new uint[1] { grassValue };
		}
		return grassValueArray;
	}

	public uint GetFootstepSwitchId(float height)
	{
		if (footSwithId != 0)
		{
			float num = (float)footSwitchY * 0.001f;
			if (Mathf.Abs(height - num) < 0.5f)
			{
				return footSwithId;
			}
		}
		else if (footSwithIdArray != null && footSwithIdArray.Length != 0 && footSwitchYArray != null && footSwitchYArray.Length != 0)
		{
			int num2 = 0;
			for (int i = 0; i < footSwitchYArray.Length; i++)
			{
				float num3 = (float)footSwitchYArray[i] * 0.001f;
				if (Mathf.Abs(height - num3) < 0.5f)
				{
					num2 = i;
				}
			}
			return footSwithIdArray[num2];
		}
		return 0u;
	}

	public uint GetGrassState(float height)
	{
		if (grassId != 0)
		{
			float num = (float)grassValue * 0.001f;
			if (Mathf.Abs(height - num) < 0.5f)
			{
				return grassId;
			}
		}
		else if (grassIdArray != null && grassIdArray.Length != 0 && grassValueArray != null && grassValueArray.Length != 0)
		{
			int num2 = 0;
			for (int i = 0; i < grassValueArray.Length; i++)
			{
				float num3 = (float)grassValueArray[i] * 0.001f;
				if (Mathf.Abs(height - num3) < 0.5f)
				{
					num2 = i;
				}
			}
			return grassIdArray[num2];
		}
		return 0u;
	}

	public void WriteTo(BinaryWriter writer)
	{
		long position = writer.BaseStream.Position;
		writer.Write(0);
		long position2 = writer.BaseStream.Position;
		WriteCompactUIntArray(writer, footSwithIdArray, footSwithId);
		WriteCompactUIntArray(writer, footSwitchYArray, footSwitchY);
		WriteCompactUIntArray(writer, grassIdArray, grassId);
		WriteCompactUIntArray(writer, grassValueArray, grassValue);
		int value = (int)(writer.BaseStream.Position - position2);
		long position3 = writer.BaseStream.Position;
		writer.BaseStream.Seek(position, SeekOrigin.Begin);
		writer.Write(value);
		writer.BaseStream.Seek(position3, SeekOrigin.Begin);
	}

	public static (CellInfo, int) ReadFromSpan(ReadOnlySpan<byte> span)
	{
		if (span.Length < 4)
		{
			throw new InvalidDataException("Span too short for CellInfo header");
		}
		int num = MemoryMarshal.Read<int>(span);
		int offset = 4;
		CellInfo cellInfo = new CellInfo();
		ReadCompactUIntArray(span, ref offset, out cellInfo.footSwithIdArray, out cellInfo.footSwithId);
		ReadCompactUIntArray(span, ref offset, out cellInfo.footSwitchYArray, out cellInfo.footSwitchY);
		ReadCompactUIntArray(span, ref offset, out cellInfo.grassIdArray, out cellInfo.grassId);
		ReadCompactUIntArray(span, ref offset, out cellInfo.grassValueArray, out cellInfo.grassValue);
		return (cellInfo, 4 + num);
	}

	private static void WriteCompactUIntArray(BinaryWriter writer, uint[] array, uint singleValue)
	{
		if (array != null && array.Length != 0)
		{
			writer.Write((byte)2);
			writer.Write(array.Length);
			foreach (uint value in array)
			{
				writer.Write(value);
			}
		}
		else
		{
			writer.Write((byte)1);
			writer.Write(singleValue);
		}
	}

	private static void ReadCompactUIntArray(ReadOnlySpan<byte> span, ref int offset, out uint[] arrayOut, out uint singleValueOut)
	{
		arrayOut = null;
		singleValueOut = 0u;
		if (offset >= span.Length)
		{
			return;
		}
		byte b = span.get_Item(offset++);
		switch (b)
		{
		case 1:
			singleValueOut = MemoryMarshal.Read<uint>(span.Slice(offset));
			offset += 4;
			break;
		case 2:
		{
			int num = MemoryMarshal.Read<int>(span.Slice(offset));
			offset += 4;
			if (num > 0)
			{
				arrayOut = new uint[num];
				MemoryMarshal.Cast<byte, uint>(span.Slice(offset, num * 4)).CopyTo(arrayOut);
				offset += num * 4;
			}
			else
			{
				arrayOut = Array.Empty<uint>();
			}
			break;
		}
		default:
			throw new InvalidDataException($"Invalid compact flag={b}");
		case 0:
			break;
		}
	}
}
