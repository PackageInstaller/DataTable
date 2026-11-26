using System;
using System.Collections.Generic;
using System.Text;

namespace Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization.FullSerializer;

public static class FsDataHelper
{
	public class StringCache
	{
		private List<string> m_List = new List<string>();

		private Dictionary<string, int> m_Dic = new Dictionary<string, int>();

		public string GetString(int id)
		{
			return m_List.get_Item(id);
		}

		public int AddString(string value)
		{
			if (!m_Dic.TryGetValue(value, out var value2))
			{
				m_Dic.set_Item(value, value2 = m_List.Count);
				m_List.Add(value);
			}
			return value2;
		}

		public void Clear()
		{
			m_List.Clear();
			m_Dic.Clear();
		}

		public int CalculateAllStringsBytesLength()
		{
			int num = 0;
			num += 4;
			foreach (string item in m_List)
			{
				num += 4 + CalculateStringBytesLength(item);
			}
			return num;
		}

		public unsafe void WriteAllStrings(ref byte* curP)
		{
			WriteInt(m_List.Count, ref curP);
			foreach (string item in m_List)
			{
				WriteString(item, ref curP);
			}
		}

		public unsafe void ReadAllStrings(ref byte* curP)
		{
			Clear();
			int num = ReadInt(ref curP);
			for (int i = 0; i < num; i++)
			{
				string value = ReadString(ref curP);
				AddString(value);
			}
		}
	}

	private static StringCache m_StringCache = new StringCache();

	private static DictionaryCache<string, fsData> s_DicCache = new DictionaryCache<string, fsData>();

	private static Stack<List<fsData>> m_ListStack = new Stack<List<fsData>>();

	private static void CollectAllStrings(fsData data)
	{
		switch (data.Type)
		{
		case fsDataType.String:
			m_StringCache.AddString(data.AsString);
			break;
		case fsDataType.Array:
		{
			foreach (fsData @as in data.AsList)
			{
				CollectAllStrings(@as);
			}
			break;
		}
		case fsDataType.Object:
		{
			foreach (KeyValuePair<string, fsData> item in data.AsDictionary)
			{
				m_StringCache.AddString(item.Key);
				CollectAllStrings(item.Value);
			}
			break;
		}
		}
	}

	public static int CalculateStringBytesLength(string s)
	{
		return Encoding.UTF8.GetByteCount((ReadOnlySpan<char>)s);
	}

	public static int CalculateBytesLength(fsData data)
	{
		m_StringCache.Clear();
		CollectAllStrings(data);
		int result = m_StringCache.CalculateAllStringsBytesLength() + InternalCalculateBytesLength(data);
		m_StringCache.Clear();
		return result;
	}

	private static int InternalCalculateBytesLength(fsData data)
	{
		fsDataType type = data.Type;
		int num = 1;
		switch (type)
		{
		case fsDataType.Null:
			num = num;
			break;
		case fsDataType.Double:
			num += 8;
			break;
		case fsDataType.Int64:
			num += 8;
			break;
		case fsDataType.Boolean:
			num++;
			break;
		case fsDataType.String:
			num += 4;
			break;
		case fsDataType.Array:
			num += 4;
			foreach (fsData @as in data.AsList)
			{
				num += InternalCalculateBytesLength(@as);
			}
			break;
		case fsDataType.Object:
			num += 4;
			foreach (KeyValuePair<string, fsData> item in data.AsDictionary)
			{
				num += 4;
				num += InternalCalculateBytesLength(item.Value);
			}
			break;
		}
		return num;
	}

	public static byte[] ToBytes(fsData data)
	{
		byte[] array = new byte[CalculateBytesLength(data)];
		ToBytes(data, array);
		return array;
	}

	public unsafe static void ToBytes(fsData data, Span<byte> output)
	{
		fixed (byte* ptr = output)
		{
			byte* curP = ptr;
			m_StringCache.Clear();
			CollectAllStrings(data);
			m_StringCache.WriteAllStrings(ref curP);
			Write(data, ref curP);
			m_StringCache.Clear();
			if (curP - ptr > output.Length)
			{
				throw new Exception($"fsData ToBytes error: pointer out of range: {curP - ptr} > {output.Length}");
			}
		}
	}

	private unsafe static void Write(fsData data, ref byte* curP)
	{
		fsDataType type = data.Type;
		*curP = (byte)type;
		curP++;
		switch (type)
		{
		case fsDataType.Double:
			*(double*)curP = data.AsDouble;
			curP += 8;
			break;
		case fsDataType.Int64:
			*(long*)curP = data.AsInt64;
			curP += 8;
			break;
		case fsDataType.Boolean:
			*curP = (data.AsBool ? ((byte)1) : ((byte)0));
			curP++;
			break;
		case fsDataType.String:
			WriteStringId(data.AsString, ref curP);
			break;
		case fsDataType.Array:
		{
			List<fsData> asList = data.AsList;
			WriteInt(asList.Count, ref curP);
			for (int i = 0; i < asList.Count; i++)
			{
				Write(asList.get_Item(i), ref curP);
			}
			break;
		}
		case fsDataType.Object:
		{
			Dictionary<string, fsData> asDictionary = data.AsDictionary;
			WriteInt(asDictionary.Count, ref curP);
			{
				foreach (KeyValuePair<string, fsData> item in asDictionary)
				{
					WriteStringId(item.Key, ref curP);
					Write(item.Value, ref curP);
				}
				break;
			}
		}
		}
	}

	private unsafe static void WriteInt(int value, ref byte* curP)
	{
		*(int*)curP = value;
		curP += 4;
	}

	private unsafe static void WriteStringId(string s, ref byte* curP)
	{
		WriteInt(m_StringCache.AddString(s), ref curP);
	}

	private unsafe static void WriteString(string s, ref byte* curP)
	{
		Span<byte> bytes = new Span<byte>(curP + 4, s.Length * 4);
		int bytes2 = Encoding.UTF8.GetBytes(s, bytes);
		WriteInt(bytes2, ref curP);
		curP += bytes2;
	}

	private unsafe static int ReadInt(ref byte* curP)
	{
		int result = *(int*)curP;
		curP += 4;
		return result;
	}

	private unsafe static string ReadString(ref byte* curP)
	{
		int num = ReadInt(ref curP);
		string result = Encoding.UTF8.GetString(new ReadOnlySpan<byte>(curP, num));
		curP += num;
		return result;
	}

	private unsafe static string ReadStringById(ref byte* curP)
	{
		int id = ReadInt(ref curP);
		return m_StringCache.GetString(id);
	}

	public unsafe static fsData FromBytes(ReadOnlySpan<byte> bytes)
	{
		fixed (byte* ptr = bytes)
		{
			byte* curP = ptr;
			m_StringCache.ReadAllStrings(ref curP);
			fsData result = FromBytes(ref curP);
			m_StringCache.Clear();
			if (curP - ptr > bytes.Length)
			{
				throw new Exception($"fsData FromBytes error: pointer out of range: {curP - ptr} > {bytes.Length}");
			}
			return result;
		}
	}

	private unsafe static fsData FromBytes(ref byte* curP)
	{
		fsData result = default;
		fsDataType fsDataType2 = (fsDataType)(*curP);
		curP++;
		switch (fsDataType2)
		{
		case fsDataType.Null:
			result = default;
			break;
		case fsDataType.Double:
			result = new fsData(*(double*)curP);
			curP += 8;
			break;
		case fsDataType.Int64:
			result = new fsData(*(long*)curP);
			curP += 8;
			break;
		case fsDataType.Boolean:
			result = new fsData(*curP != 0);
			curP++;
			break;
		case fsDataType.String:
			result = new fsData(ReadStringById(ref curP));
			break;
		case fsDataType.Array:
		{
			int num2 = *(int*)curP;
			curP += 4;
			List<fsData> oneList = GetOneList(num2);
			for (int j = 0; j < num2; j++)
			{
				oneList.Add(FromBytes(ref curP));
			}
			result = new fsData(oneList);
			break;
		}
		case fsDataType.Object:
		{
			int num = *(int*)curP;
			curP += 4;
			Dictionary<string, fsData> oneDictionary = GetOneDictionary(num);
			for (int i = 0; i < num; i++)
			{
				string key = ReadStringById(ref curP);
				fsData value = FromBytes(ref curP);
				oneDictionary.set_Item(key, value);
			}
			result = new fsData(oneDictionary);
			break;
		}
		}
		return result;
	}

	private static Dictionary<string, fsData> GetOneDictionary(int capacity)
	{
		return s_DicCache.GetOne(capacity);
	}

	private static List<fsData> GetOneList(int capacity = 0)
	{
		if (m_ListStack.Count <= 0)
		{
			return new List<fsData>(capacity);
		}
		return m_ListStack.Pop();
	}

	private static void Collect(List<fsData> list)
	{
		list.Clear();
		m_ListStack.Push(list);
	}

	private static void Collect(Dictionary<string, fsData> dic)
	{
		s_DicCache.Collect(dic);
	}

	public static void Free(ref fsData data)
	{
		FreeData(data);
		data.Reset();
	}

	private static void FreeData(fsData data)
	{
		switch (data.Type)
		{
		case fsDataType.Array:
		{
			List<fsData> asList = data.AsList;
			foreach (fsData item in asList)
			{
				FreeData(item);
			}
			Collect(asList);
			break;
		}
		case fsDataType.Object:
		{
			Dictionary<string, fsData> asDictionary = data.AsDictionary;
			foreach (KeyValuePair<string, fsData> item2 in asDictionary)
			{
				FreeData(item2.Value);
			}
			Collect(asDictionary);
			break;
		}
		}
	}
}
