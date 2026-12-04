using System;
using System.Collections.Generic;

namespace IQIGame.Onigao.Framework.Serialization;

public static class SerializeByteBufUtil
{
	public static void SerializeObject(this ByteBuf _buf, ISerializeByteBuf rObject)
	{
		_buf.WriteBool(rObject != null);
		rObject?.Serialize(_buf);
	}

	public static bool DeSerializeObject<T>(this ByteBuf _buf, ref T rObject) where T : ISerializeByteBuf, new()
	{
		if (_buf.ReadBool())
		{
			if (rObject == null)
			{
				rObject = new T();
			}
			rObject.DeSerialize(_buf);
			return true;
		}
		return false;
	}

	public static T DeSerializeObject<T>(this ByteBuf _buf) where T : ISerializeByteBuf, new()
	{
		if (_buf.ReadBool())
		{
			T result = new T();
			result.DeSerialize(_buf);
			return result;
		}
		return default;
	}

	public static void SerializeList<T>(this ByteBuf _buf, IReadOnlyList<T> rList) where T : ISerializeByteBuf
	{
		int num = rList?.Count ?? 0;
		_buf.WriteInt(num);
		if (num <= 0)
		{
			return;
		}
		Type typeFromHandle = typeof(T);
		for (int i = 0; i < rList.Count; i++)
		{
			if (typeFromHandle.IsValueType)
			{
				rList[i].Serialize(_buf);
			}
			else
			{
				_buf.SerializeObject(rList[i]);
			}
		}
	}

	[Obsolete]
	public static void DeSerializeList<T>(this ByteBuf _buf, ref List<T> rList) where T : ISerializeByteBuf, new()
	{
		int num = _buf.ReadInt();
		rList = new List<T>(num);
		for (int i = 0; i < num; i++)
		{
			T rObject = new T();
			_buf.DeSerializeObject(ref rObject);
			rList.Add(rObject);
		}
	}

	public static List<T> DeSerializeList<T>(this ByteBuf _buf) where T : ISerializeByteBuf, new()
	{
		int num = _buf.ReadInt();
		List<T> list = new List<T>(num);
		if (num <= 0)
		{
			return list;
		}
		Type typeFromHandle = typeof(T);
		for (int i = 0; i < num; i++)
		{
			T item = default;
			if (typeFromHandle.IsValueType)
			{
				item.DeSerialize(_buf);
			}
			else
			{
				item = _buf.DeSerializeObject<T>();
			}
			list.Add(item);
		}
		return list;
	}

	public static T[] DeSerializeArray<T>(this ByteBuf _buf) where T : ISerializeByteBuf, new()
	{
		int num = _buf.ReadInt();
		T[] array = new T[num];
		for (int i = 0; i < num; i++)
		{
			T rObject = new T();
			_buf.DeSerializeObject(ref rObject);
			array[i] = rObject;
		}
		return array;
	}

	public static void SerializeListInt(this ByteBuf _buf, IReadOnlyList<int> rList)
	{
		int num = rList?.Count ?? 0;
		_buf.WriteInt(num);
		if (num > 0)
		{
			for (int i = 0; i < rList.Count; i++)
			{
				_buf.WriteInt(rList[i]);
			}
		}
	}

	public static List<int> DeSerializeListInt(this ByteBuf _buf)
	{
		int num = _buf.ReadInt();
		List<int> list = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			list.Add(_buf.ReadInt());
		}
		return list;
	}

	public static void SerializeListFloat(this ByteBuf _buf, IReadOnlyList<float> rList)
	{
		int num = rList?.Count ?? 0;
		_buf.WriteInt(num);
		if (num > 0)
		{
			for (int i = 0; i < rList.Count; i++)
			{
				_buf.WriteFloat(rList[i]);
			}
		}
	}

	public static List<float> DeSerializeListFloat(this ByteBuf _buf)
	{
		int num = _buf.ReadInt();
		List<float> list = new List<float>(num);
		for (int i = 0; i < num; i++)
		{
			list.Add(_buf.ReadFloat());
		}
		return list;
	}

	public static void SerializeListLong(this ByteBuf _buf, IReadOnlyList<long> rList)
	{
		int num = rList?.Count ?? 0;
		_buf.WriteInt(num);
		if (num > 0)
		{
			for (int i = 0; i < rList.Count; i++)
			{
				_buf.WriteLong(rList[i]);
			}
		}
	}

	public static List<long> DeSerializeListLong(this ByteBuf _buf)
	{
		int num = _buf.ReadInt();
		List<long> list = new List<long>(num);
		for (int i = 0; i < num; i++)
		{
			list.Add(_buf.ReadLong());
		}
		return list;
	}

	public static void SerializeListShort(this ByteBuf _buf, IReadOnlyList<short> rList)
	{
		int num = rList?.Count ?? 0;
		_buf.WriteInt(num);
		if (num > 0)
		{
			for (int i = 0; i < rList.Count; i++)
			{
				_buf.WriteShort(rList[i]);
			}
		}
	}

	public static List<short> DeSerializeListShort(this ByteBuf _buf)
	{
		int num = _buf.ReadInt();
		List<short> list = new List<short>(num);
		for (int i = 0; i < num; i++)
		{
			list.Add(_buf.ReadShort());
		}
		return list;
	}

	public static void SerializeListUshort(this ByteBuf _buf, IReadOnlyList<ushort> rList)
	{
		int num = rList?.Count ?? 0;
		_buf.WriteInt(num);
		if (num > 0)
		{
			for (int i = 0; i < rList.Count; i++)
			{
				_buf.WriteShort((short)rList[i]);
			}
		}
	}

	public static List<ushort> DeSerializeListUshort(this ByteBuf _buf)
	{
		int num = _buf.ReadInt();
		List<ushort> list = new List<ushort>(num);
		for (int i = 0; i < num; i++)
		{
			list.Add((ushort)_buf.ReadShort());
		}
		return list;
	}

	public static void SerializeListString(this ByteBuf _buf, IReadOnlyList<string> rList)
	{
		int num = rList?.Count ?? 0;
		_buf.WriteInt(num);
		if (num > 0)
		{
			for (int i = 0; i < rList.Count; i++)
			{
				_buf.WriteString(rList[i]);
			}
		}
	}

	public static List<string> DeSerializeListString(this ByteBuf _buf)
	{
		int num = _buf.ReadInt();
		List<string> list = new List<string>(num);
		for (int i = 0; i < num; i++)
		{
			list.Add(_buf.ReadString());
		}
		return list;
	}

	public static void SerializeListBool(this ByteBuf _buf, IReadOnlyList<bool> rList)
	{
		int num = rList?.Count ?? 0;
		_buf.WriteInt(num);
		if (num > 0)
		{
			for (int i = 0; i < rList.Count; i++)
			{
				_buf.WriteBool(rList[i]);
			}
		}
	}

	public static List<bool> DeSerializeListBool(this ByteBuf _buf)
	{
		int num = _buf.ReadInt();
		List<bool> list = new List<bool>(num);
		for (int i = 0; i < num; i++)
		{
			list.Add(_buf.ReadBool());
		}
		return list;
	}
}
