using System;
using System.Collections.Generic;
using System.Reflection;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Azur.Core.MMap;

public static class SODataHelper
{
	public static VString[] ConvertToArray(List<string> stringList)
	{
		int num = stringList?.Count ?? 0;
		VString[] array = new VString[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = ToVString(stringList.get_Item(i));
		}
		return array;
	}

	public static VString[] ConvertAssetPath(List<string> stringList)
	{
		int num = stringList?.Count ?? 0;
		VString[] array = new VString[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = AssetPathToVString(stringList.get_Item(i));
		}
		return array;
	}

	public static VString AssetPathToVString(string assetPath)
	{
		if (string.IsNullOrEmpty(assetPath))
		{
			return VString.Invalid;
		}
		assetPath = VStringHelper.ToFullAssetPath(assetPath);
		return ToVString(assetPath);
	}

	public static VString ToVString_EmptyIsNull(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return VString.Invalid;
		}
		return ToVString(input);
	}

	public static VString ToVString(string input)
	{
		if (VStringDefine.isBuildingMode)
		{
			return VStringBuilder.AddString("SOData", input);
		}
		return VString.SmartToVString(input);
	}

	public static int GetBytesLength(VString[] vsList)
	{
		return 4 + (vsList?.Length ?? 0) * 4;
	}

	public static void Write(IMemoryWriter writer, VString[] vsList)
	{
		int num = vsList?.Length ?? 0;
		writer.Write(num);
		for (int i = 0; i < num; i++)
		{
			writer.Write(vsList[i].key);
		}
	}

	public static void Read(IMemoryReader reader, out VString[] vsList)
	{
		int num = reader.ReadInt32();
		vsList = new VString[num];
		for (int i = 0; i < num; i++)
		{
			vsList[i] = new VString(reader.ReadInt32());
		}
	}

	public static int GetBytesLength(List<Vector3Int> list)
	{
		return 4 + (list?.Count ?? 0) * 12;
	}

	public static void Write(IMemoryWriter writer, List<Vector3Int> list)
	{
		int num = list?.Count ?? 0;
		writer.Write(num);
		for (int i = 0; i < num; i++)
		{
			writer.Write(list.get_Item(i).x);
			writer.Write(list.get_Item(i).y);
			writer.Write(list.get_Item(i).z);
		}
	}

	public static void Read(IMemoryReader reader, out List<Vector3Int> list)
	{
		int num = reader.ReadInt32();
		list = new List<Vector3Int>(num);
		for (int i = 0; i < num; i++)
		{
			int x = reader.ReadInt32();
			int y = reader.ReadInt32();
			int z = reader.ReadInt32();
			list.Add(new Vector3Int(x, y, z));
		}
	}

	public static void Write(this IMemoryWriter writer, VString vs)
	{
		writer.Write(vs.key);
	}

	public static VString ReadVString(this IMemoryReader reader)
	{
		return new VString(reader.ReadInt32());
	}

	public unsafe static bool CompareBytes(ReadOnlySpan<byte> bytesA, ReadOnlySpan<byte> bytesB)
	{
		if (bytesA.Length != bytesB.Length)
		{
			return false;
		}
		fixed (byte* ptr = bytesA)
		{
			fixed (byte* ptr2 = bytesB)
			{
				long* ptr3 = (long*)ptr;
				long* ptr4 = (long*)ptr2;
				int num = bytesA.Length >> 3;
				for (int i = 0; i < num; i++)
				{
					if (*(ptr3++) != *(ptr4++))
					{
						return false;
					}
				}
				byte* ptr5 = (byte*)ptr3;
				byte* ptr6 = (byte*)ptr4;
				int num2 = bytesA.Length & 7;
				for (int j = 0; j < num2; j++)
				{
					if (*(ptr5++) != *(ptr6++))
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	public static List<Type> GetTypes(Assembly[] assemblies, Type baseType, Type attributeType, bool logError)
	{
		List<Type> list = new List<Type>();
		for (int i = 0; i < assemblies.Length; i++)
		{
			Type[] types = assemblies[i].GetTypes();
			foreach (Type type in types)
			{
				if (!type.IsAbstract && baseType.IsAssignableFrom(type))
				{
					if (type.GetCustomAttribute(attributeType, inherit: true) != null)
					{
						list.Add(type);
					}
					else if (logError)
					{
						MJLog.LogError("{0} is {1} but has no {2}!", type, baseType.Name, attributeType.Name, ELogModule.MMap);
					}
				}
			}
		}
		return list;
	}
}
