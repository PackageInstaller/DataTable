using System;
using System.Collections.Generic;

namespace IQIGame.Onigao.Framework;

public class SOutputStream : IDisposable
{
	private SiByteBuffer _buffer;

	public int Size => _buffer.Size;

	public int Capacity => _buffer.Capacity;

	public byte[] Buf => _buffer.Buf;

	public SOutputStream()
	{
		_buffer = SiByteBuffer.Allocate(32);
	}

	public SOutputStream(int capacity)
	{
		_buffer = SiByteBuffer.Allocate(capacity);
	}

	public void WriterIndex(int index)
	{
		_buffer.WriterIndex = index;
	}

	public void WriteByte(byte value)
	{
		_buffer.WriteByte(value);
	}

	public void SetInt(int index, int value)
	{
		_buffer.SetInt(index, value);
	}

	public byte[] ToByteArray()
	{
		return _buffer.ToByteArray();
	}

	public void Write_short(short value)
	{
		_buffer.Write_short(value);
	}

	public void Write_int(int value)
	{
		_buffer.Write_int(value);
	}

	public void Write_intArr(int[] value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		int num = value.Length;
		_buffer.WriteSize((uint)num, 224);
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				_buffer.Write_int(value[i]);
			}
		}
	}

	public void Write_long(long value)
	{
		_buffer.Write_long(value);
	}

	public void Write_byte(sbyte value)
	{
		_buffer.Write_byte(value);
	}

	public void Write_boolean(bool value)
	{
		_buffer.Write_boolean(value);
	}

	public void Write_float(float value)
	{
		_buffer.Write_float(value);
	}

	public void Write_double(double value)
	{
		_buffer.Write_double(value);
	}

	public void Write_ubyte(byte value)
	{
		_buffer.Write_ubyte(value);
	}

	public void Write_ushort(ushort value)
	{
		_buffer.Write_ushort(value);
	}

	public void Write_uint(uint value)
	{
		_buffer.Write_uint(value);
	}

	public void Write_bytes(byte[] value)
	{
		_buffer.Write_bytes(value);
	}

	public void Write_bytes_span(Span<byte> value)
	{
		_buffer.Write_bytes_span(value);
	}

	public void Write_string(string value)
	{
		_buffer.Write_string(value);
	}

	public void Write_pod(IPOD value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteByte(240);
		_buffer.EnsureWrite(4);
		_buffer.WriterIndex += 4;
		int writerIndex = _buffer.WriterIndex;
		value.Serial(this);
		int value2 = _buffer.WriterIndex - writerIndex;
		_buffer.SetInt(writerIndex - 4, value2);
	}

	public void Write_list_pod<T>(List<T> list) where T : IPOD
	{
		if (list == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)list.Count, 224);
		if (list.Count <= 0)
		{
			return;
		}
		foreach (T item in list)
		{
			IPOD value = item;
			Write_pod(value);
		}
	}

	public void Write_map_pod_pod<K, V>(Dictionary<K, V> map) where K : IPOD where V : IPOD
	{
		if (map == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)map.Count, 208);
		if (map.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<K, V> item in map)
		{
			Write_pod(item.Key);
			Write_pod(item.Value);
		}
	}

	public void Clear()
	{
		_buffer.Clear();
	}

	public void Dispose()
	{
		if (_buffer != null)
		{
			_buffer.Dispose();
			_buffer = null;
		}
	}

	public void Write_map_boolean_boolean(Dictionary<bool, bool> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<bool, bool> item in value)
		{
			_buffer.Write_boolean(item.Key);
			_buffer.Write_boolean(item.Value);
		}
	}

	public void Write_map_boolean_byte(Dictionary<bool, sbyte> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<bool, sbyte> item in value)
		{
			_buffer.Write_boolean(item.Key);
			_buffer.Write_byte(item.Value);
		}
	}

	public void Write_map_boolean_ubyte(Dictionary<bool, byte> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<bool, byte> item in value)
		{
			_buffer.Write_boolean(item.Key);
			_buffer.Write_ubyte(item.Value);
		}
	}

	public void Write_map_boolean_short(Dictionary<bool, short> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<bool, short> item in value)
		{
			_buffer.Write_boolean(item.Key);
			_buffer.Write_short(item.Value);
		}
	}

	public void Write_map_boolean_ushort(Dictionary<bool, ushort> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<bool, ushort> item in value)
		{
			_buffer.Write_boolean(item.Key);
			_buffer.Write_ushort(item.Value);
		}
	}

	public void Write_map_boolean_int(Dictionary<bool, int> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<bool, int> item in value)
		{
			_buffer.Write_boolean(item.Key);
			_buffer.Write_int(item.Value);
		}
	}

	public void Write_map_boolean_uint(Dictionary<bool, uint> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<bool, uint> item in value)
		{
			_buffer.Write_boolean(item.Key);
			_buffer.Write_uint(item.Value);
		}
	}

	public void Write_map_boolean_float(Dictionary<bool, float> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<bool, float> item in value)
		{
			_buffer.Write_boolean(item.Key);
			_buffer.Write_float(item.Value);
		}
	}

	public void Write_map_boolean_double(Dictionary<bool, double> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<bool, double> item in value)
		{
			_buffer.Write_boolean(item.Key);
			_buffer.Write_double(item.Value);
		}
	}

	public void Write_map_boolean_long(Dictionary<bool, long> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<bool, long> item in value)
		{
			_buffer.Write_boolean(item.Key);
			_buffer.Write_long(item.Value);
		}
	}

	public void Write_map_boolean_string(Dictionary<bool, string> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<bool, string> item in value)
		{
			_buffer.Write_boolean(item.Key);
			_buffer.Write_string(item.Value);
		}
	}

	public void Write_map_boolean_bytes(Dictionary<bool, byte[]> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<bool, byte[]> item in value)
		{
			_buffer.Write_boolean(item.Key);
			_buffer.Write_bytes(item.Value);
		}
	}

	public void Write_map_byte_boolean(Dictionary<sbyte, bool> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<sbyte, bool> item in value)
		{
			_buffer.Write_byte(item.Key);
			_buffer.Write_boolean(item.Value);
		}
	}

	public void Write_map_byte_byte(Dictionary<sbyte, sbyte> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<sbyte, sbyte> item in value)
		{
			_buffer.Write_byte(item.Key);
			_buffer.Write_byte(item.Value);
		}
	}

	public void Write_map_byte_ubyte(Dictionary<sbyte, byte> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<sbyte, byte> item in value)
		{
			_buffer.Write_byte(item.Key);
			_buffer.Write_ubyte(item.Value);
		}
	}

	public void Write_map_byte_short(Dictionary<sbyte, short> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<sbyte, short> item in value)
		{
			_buffer.Write_byte(item.Key);
			_buffer.Write_short(item.Value);
		}
	}

	public void Write_map_byte_ushort(Dictionary<sbyte, ushort> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<sbyte, ushort> item in value)
		{
			_buffer.Write_byte(item.Key);
			_buffer.Write_ushort(item.Value);
		}
	}

	public void Write_map_byte_int(Dictionary<sbyte, int> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<sbyte, int> item in value)
		{
			_buffer.Write_byte(item.Key);
			_buffer.Write_int(item.Value);
		}
	}

	public void Write_map_byte_uint(Dictionary<sbyte, uint> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<sbyte, uint> item in value)
		{
			_buffer.Write_byte(item.Key);
			_buffer.Write_uint(item.Value);
		}
	}

	public void Write_map_byte_float(Dictionary<sbyte, float> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<sbyte, float> item in value)
		{
			_buffer.Write_byte(item.Key);
			_buffer.Write_float(item.Value);
		}
	}

	public void Write_map_byte_double(Dictionary<sbyte, double> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<sbyte, double> item in value)
		{
			_buffer.Write_byte(item.Key);
			_buffer.Write_double(item.Value);
		}
	}

	public void Write_map_byte_long(Dictionary<sbyte, long> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<sbyte, long> item in value)
		{
			_buffer.Write_byte(item.Key);
			_buffer.Write_long(item.Value);
		}
	}

	public void Write_map_byte_string(Dictionary<sbyte, string> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<sbyte, string> item in value)
		{
			_buffer.Write_byte(item.Key);
			_buffer.Write_string(item.Value);
		}
	}

	public void Write_map_byte_bytes(Dictionary<sbyte, byte[]> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<sbyte, byte[]> item in value)
		{
			_buffer.Write_byte(item.Key);
			_buffer.Write_bytes(item.Value);
		}
	}

	public void Write_map_ubyte_boolean(Dictionary<byte, bool> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<byte, bool> item in value)
		{
			_buffer.Write_ubyte(item.Key);
			_buffer.Write_boolean(item.Value);
		}
	}

	public void Write_map_ubyte_byte(Dictionary<byte, sbyte> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<byte, sbyte> item in value)
		{
			_buffer.Write_ubyte(item.Key);
			_buffer.Write_byte(item.Value);
		}
	}

	public void Write_map_ubyte_ubyte(Dictionary<byte, byte> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<byte, byte> item in value)
		{
			_buffer.Write_ubyte(item.Key);
			_buffer.Write_ubyte(item.Value);
		}
	}

	public void Write_map_ubyte_short(Dictionary<byte, short> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<byte, short> item in value)
		{
			_buffer.Write_ubyte(item.Key);
			_buffer.Write_short(item.Value);
		}
	}

	public void Write_map_ubyte_ushort(Dictionary<byte, ushort> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<byte, ushort> item in value)
		{
			_buffer.Write_ubyte(item.Key);
			_buffer.Write_ushort(item.Value);
		}
	}

	public void Write_map_ubyte_int(Dictionary<byte, int> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<byte, int> item in value)
		{
			_buffer.Write_ubyte(item.Key);
			_buffer.Write_int(item.Value);
		}
	}

	public void Write_map_ubyte_uint(Dictionary<byte, uint> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<byte, uint> item in value)
		{
			_buffer.Write_ubyte(item.Key);
			_buffer.Write_uint(item.Value);
		}
	}

	public void Write_map_ubyte_float(Dictionary<byte, float> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<byte, float> item in value)
		{
			_buffer.Write_ubyte(item.Key);
			_buffer.Write_float(item.Value);
		}
	}

	public void Write_map_ubyte_double(Dictionary<byte, double> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<byte, double> item in value)
		{
			_buffer.Write_ubyte(item.Key);
			_buffer.Write_double(item.Value);
		}
	}

	public void Write_map_ubyte_long(Dictionary<byte, long> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<byte, long> item in value)
		{
			_buffer.Write_ubyte(item.Key);
			_buffer.Write_long(item.Value);
		}
	}

	public void Write_map_ubyte_string(Dictionary<byte, string> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<byte, string> item in value)
		{
			_buffer.Write_ubyte(item.Key);
			_buffer.Write_string(item.Value);
		}
	}

	public void Write_map_ubyte_bytes(Dictionary<byte, byte[]> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<byte, byte[]> item in value)
		{
			_buffer.Write_ubyte(item.Key);
			_buffer.Write_bytes(item.Value);
		}
	}

	public void Write_map_short_boolean(Dictionary<short, bool> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<short, bool> item in value)
		{
			_buffer.Write_short(item.Key);
			_buffer.Write_boolean(item.Value);
		}
	}

	public void Write_map_short_byte(Dictionary<short, sbyte> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<short, sbyte> item in value)
		{
			_buffer.Write_short(item.Key);
			_buffer.Write_byte(item.Value);
		}
	}

	public void Write_map_short_ubyte(Dictionary<short, byte> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<short, byte> item in value)
		{
			_buffer.Write_short(item.Key);
			_buffer.Write_ubyte(item.Value);
		}
	}

	public void Write_map_short_short(Dictionary<short, short> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<short, short> item in value)
		{
			_buffer.Write_short(item.Key);
			_buffer.Write_short(item.Value);
		}
	}

	public void Write_map_short_ushort(Dictionary<short, ushort> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<short, ushort> item in value)
		{
			_buffer.Write_short(item.Key);
			_buffer.Write_ushort(item.Value);
		}
	}

	public void Write_map_short_int(Dictionary<short, int> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<short, int> item in value)
		{
			_buffer.Write_short(item.Key);
			_buffer.Write_int(item.Value);
		}
	}

	public void Write_map_short_uint(Dictionary<short, uint> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<short, uint> item in value)
		{
			_buffer.Write_short(item.Key);
			_buffer.Write_uint(item.Value);
		}
	}

	public void Write_map_short_float(Dictionary<short, float> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<short, float> item in value)
		{
			_buffer.Write_short(item.Key);
			_buffer.Write_float(item.Value);
		}
	}

	public void Write_map_short_double(Dictionary<short, double> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<short, double> item in value)
		{
			_buffer.Write_short(item.Key);
			_buffer.Write_double(item.Value);
		}
	}

	public void Write_map_short_long(Dictionary<short, long> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<short, long> item in value)
		{
			_buffer.Write_short(item.Key);
			_buffer.Write_long(item.Value);
		}
	}

	public void Write_map_short_string(Dictionary<short, string> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<short, string> item in value)
		{
			_buffer.Write_short(item.Key);
			_buffer.Write_string(item.Value);
		}
	}

	public void Write_map_short_bytes(Dictionary<short, byte[]> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<short, byte[]> item in value)
		{
			_buffer.Write_short(item.Key);
			_buffer.Write_bytes(item.Value);
		}
	}

	public void Write_map_ushort_boolean(Dictionary<ushort, bool> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<ushort, bool> item in value)
		{
			_buffer.Write_ushort(item.Key);
			_buffer.Write_boolean(item.Value);
		}
	}

	public void Write_map_ushort_byte(Dictionary<ushort, sbyte> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<ushort, sbyte> item in value)
		{
			_buffer.Write_ushort(item.Key);
			_buffer.Write_byte(item.Value);
		}
	}

	public void Write_map_ushort_ubyte(Dictionary<ushort, byte> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<ushort, byte> item in value)
		{
			_buffer.Write_ushort(item.Key);
			_buffer.Write_ubyte(item.Value);
		}
	}

	public void Write_map_ushort_short(Dictionary<ushort, short> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<ushort, short> item in value)
		{
			_buffer.Write_ushort(item.Key);
			_buffer.Write_short(item.Value);
		}
	}

	public void Write_map_ushort_ushort(Dictionary<ushort, ushort> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<ushort, ushort> item in value)
		{
			_buffer.Write_ushort(item.Key);
			_buffer.Write_ushort(item.Value);
		}
	}

	public void Write_map_ushort_int(Dictionary<ushort, int> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<ushort, int> item in value)
		{
			_buffer.Write_ushort(item.Key);
			_buffer.Write_int(item.Value);
		}
	}

	public void Write_map_ushort_uint(Dictionary<ushort, uint> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<ushort, uint> item in value)
		{
			_buffer.Write_ushort(item.Key);
			_buffer.Write_uint(item.Value);
		}
	}

	public void Write_map_ushort_float(Dictionary<ushort, float> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<ushort, float> item in value)
		{
			_buffer.Write_ushort(item.Key);
			_buffer.Write_float(item.Value);
		}
	}

	public void Write_map_ushort_double(Dictionary<ushort, double> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<ushort, double> item in value)
		{
			_buffer.Write_ushort(item.Key);
			_buffer.Write_double(item.Value);
		}
	}

	public void Write_map_ushort_long(Dictionary<ushort, long> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<ushort, long> item in value)
		{
			_buffer.Write_ushort(item.Key);
			_buffer.Write_long(item.Value);
		}
	}

	public void Write_map_ushort_string(Dictionary<ushort, string> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<ushort, string> item in value)
		{
			_buffer.Write_ushort(item.Key);
			_buffer.Write_string(item.Value);
		}
	}

	public void Write_map_ushort_bytes(Dictionary<ushort, byte[]> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<ushort, byte[]> item in value)
		{
			_buffer.Write_ushort(item.Key);
			_buffer.Write_bytes(item.Value);
		}
	}

	public void Write_map_int_boolean(Dictionary<int, bool> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, bool> item in value)
		{
			_buffer.Write_int(item.Key);
			_buffer.Write_boolean(item.Value);
		}
	}

	public void Write_map_int_byte(Dictionary<int, sbyte> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, sbyte> item in value)
		{
			_buffer.Write_int(item.Key);
			_buffer.Write_byte(item.Value);
		}
	}

	public void Write_map_int_ubyte(Dictionary<int, byte> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, byte> item in value)
		{
			_buffer.Write_int(item.Key);
			_buffer.Write_ubyte(item.Value);
		}
	}

	public void Write_map_int_short(Dictionary<int, short> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, short> item in value)
		{
			_buffer.Write_int(item.Key);
			_buffer.Write_short(item.Value);
		}
	}

	public void Write_map_int_ushort(Dictionary<int, ushort> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, ushort> item in value)
		{
			_buffer.Write_int(item.Key);
			_buffer.Write_ushort(item.Value);
		}
	}

	public void Write_map_int_int(Dictionary<int, int> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in value)
		{
			_buffer.Write_int(item.Key);
			_buffer.Write_int(item.Value);
		}
	}

	public void Write_map_int_uint(Dictionary<int, uint> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, uint> item in value)
		{
			_buffer.Write_int(item.Key);
			_buffer.Write_uint(item.Value);
		}
	}

	public void Write_map_int_float(Dictionary<int, float> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, float> item in value)
		{
			_buffer.Write_int(item.Key);
			_buffer.Write_float(item.Value);
		}
	}

	public void Write_map_int_double(Dictionary<int, double> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, double> item in value)
		{
			_buffer.Write_int(item.Key);
			_buffer.Write_double(item.Value);
		}
	}

	public void Write_map_int_long(Dictionary<int, long> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, long> item in value)
		{
			_buffer.Write_int(item.Key);
			_buffer.Write_long(item.Value);
		}
	}

	public void Write_map_int_string(Dictionary<int, string> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, string> item in value)
		{
			_buffer.Write_int(item.Key);
			_buffer.Write_string(item.Value);
		}
	}

	public void Write_map_int_bytes(Dictionary<int, byte[]> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, byte[]> item in value)
		{
			_buffer.Write_int(item.Key);
			_buffer.Write_bytes(item.Value);
		}
	}

	public void Write_map_uint_boolean(Dictionary<uint, bool> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, bool> item in value)
		{
			_buffer.Write_uint(item.Key);
			_buffer.Write_boolean(item.Value);
		}
	}

	public void Write_map_uint_byte(Dictionary<uint, sbyte> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, sbyte> item in value)
		{
			_buffer.Write_uint(item.Key);
			_buffer.Write_byte(item.Value);
		}
	}

	public void Write_map_uint_ubyte(Dictionary<uint, byte> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, byte> item in value)
		{
			_buffer.Write_uint(item.Key);
			_buffer.Write_ubyte(item.Value);
		}
	}

	public void Write_map_uint_short(Dictionary<uint, short> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, short> item in value)
		{
			_buffer.Write_uint(item.Key);
			_buffer.Write_short(item.Value);
		}
	}

	public void Write_map_uint_ushort(Dictionary<uint, ushort> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, ushort> item in value)
		{
			_buffer.Write_uint(item.Key);
			_buffer.Write_ushort(item.Value);
		}
	}

	public void Write_map_uint_int(Dictionary<uint, int> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, int> item in value)
		{
			_buffer.Write_uint(item.Key);
			_buffer.Write_int(item.Value);
		}
	}

	public void Write_map_uint_uint(Dictionary<uint, uint> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, uint> item in value)
		{
			_buffer.Write_uint(item.Key);
			_buffer.Write_uint(item.Value);
		}
	}

	public void Write_map_uint_float(Dictionary<uint, float> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, float> item in value)
		{
			_buffer.Write_uint(item.Key);
			_buffer.Write_float(item.Value);
		}
	}

	public void Write_map_uint_double(Dictionary<uint, double> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, double> item in value)
		{
			_buffer.Write_uint(item.Key);
			_buffer.Write_double(item.Value);
		}
	}

	public void Write_map_uint_long(Dictionary<uint, long> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, long> item in value)
		{
			_buffer.Write_uint(item.Key);
			_buffer.Write_long(item.Value);
		}
	}

	public void Write_map_uint_string(Dictionary<uint, string> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, string> item in value)
		{
			_buffer.Write_uint(item.Key);
			_buffer.Write_string(item.Value);
		}
	}

	public void Write_map_uint_bytes(Dictionary<uint, byte[]> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, byte[]> item in value)
		{
			_buffer.Write_uint(item.Key);
			_buffer.Write_bytes(item.Value);
		}
	}

	public void Write_map_float_boolean(Dictionary<float, bool> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<float, bool> item in value)
		{
			_buffer.Write_float(item.Key);
			_buffer.Write_boolean(item.Value);
		}
	}

	public void Write_map_float_byte(Dictionary<float, sbyte> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<float, sbyte> item in value)
		{
			_buffer.Write_float(item.Key);
			_buffer.Write_byte(item.Value);
		}
	}

	public void Write_map_float_ubyte(Dictionary<float, byte> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<float, byte> item in value)
		{
			_buffer.Write_float(item.Key);
			_buffer.Write_ubyte(item.Value);
		}
	}

	public void Write_map_float_short(Dictionary<float, short> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<float, short> item in value)
		{
			_buffer.Write_float(item.Key);
			_buffer.Write_short(item.Value);
		}
	}

	public void Write_map_float_ushort(Dictionary<float, ushort> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<float, ushort> item in value)
		{
			_buffer.Write_float(item.Key);
			_buffer.Write_ushort(item.Value);
		}
	}

	public void Write_map_float_int(Dictionary<float, int> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<float, int> item in value)
		{
			_buffer.Write_float(item.Key);
			_buffer.Write_int(item.Value);
		}
	}

	public void Write_map_float_uint(Dictionary<float, uint> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<float, uint> item in value)
		{
			_buffer.Write_float(item.Key);
			_buffer.Write_uint(item.Value);
		}
	}

	public void Write_map_float_float(Dictionary<float, float> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<float, float> item in value)
		{
			_buffer.Write_float(item.Key);
			_buffer.Write_float(item.Value);
		}
	}

	public void Write_map_float_double(Dictionary<float, double> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<float, double> item in value)
		{
			_buffer.Write_float(item.Key);
			_buffer.Write_double(item.Value);
		}
	}

	public void Write_map_float_long(Dictionary<float, long> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<float, long> item in value)
		{
			_buffer.Write_float(item.Key);
			_buffer.Write_long(item.Value);
		}
	}

	public void Write_map_float_string(Dictionary<float, string> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<float, string> item in value)
		{
			_buffer.Write_float(item.Key);
			_buffer.Write_string(item.Value);
		}
	}

	public void Write_map_float_bytes(Dictionary<float, byte[]> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<float, byte[]> item in value)
		{
			_buffer.Write_float(item.Key);
			_buffer.Write_bytes(item.Value);
		}
	}

	public void Write_map_double_boolean(Dictionary<double, bool> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<double, bool> item in value)
		{
			_buffer.Write_double(item.Key);
			_buffer.Write_boolean(item.Value);
		}
	}

	public void Write_map_double_byte(Dictionary<double, sbyte> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<double, sbyte> item in value)
		{
			_buffer.Write_double(item.Key);
			_buffer.Write_byte(item.Value);
		}
	}

	public void Write_map_double_ubyte(Dictionary<double, byte> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<double, byte> item in value)
		{
			_buffer.Write_double(item.Key);
			_buffer.Write_ubyte(item.Value);
		}
	}

	public void Write_map_double_short(Dictionary<double, short> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<double, short> item in value)
		{
			_buffer.Write_double(item.Key);
			_buffer.Write_short(item.Value);
		}
	}

	public void Write_map_double_ushort(Dictionary<double, ushort> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<double, ushort> item in value)
		{
			_buffer.Write_double(item.Key);
			_buffer.Write_ushort(item.Value);
		}
	}

	public void Write_map_double_int(Dictionary<double, int> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<double, int> item in value)
		{
			_buffer.Write_double(item.Key);
			_buffer.Write_int(item.Value);
		}
	}

	public void Write_map_double_uint(Dictionary<double, uint> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<double, uint> item in value)
		{
			_buffer.Write_double(item.Key);
			_buffer.Write_uint(item.Value);
		}
	}

	public void Write_map_double_float(Dictionary<double, float> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<double, float> item in value)
		{
			_buffer.Write_double(item.Key);
			_buffer.Write_float(item.Value);
		}
	}

	public void Write_map_double_double(Dictionary<double, double> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<double, double> item in value)
		{
			_buffer.Write_double(item.Key);
			_buffer.Write_double(item.Value);
		}
	}

	public void Write_map_double_long(Dictionary<double, long> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<double, long> item in value)
		{
			_buffer.Write_double(item.Key);
			_buffer.Write_long(item.Value);
		}
	}

	public void Write_map_double_string(Dictionary<double, string> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<double, string> item in value)
		{
			_buffer.Write_double(item.Key);
			_buffer.Write_string(item.Value);
		}
	}

	public void Write_map_double_bytes(Dictionary<double, byte[]> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<double, byte[]> item in value)
		{
			_buffer.Write_double(item.Key);
			_buffer.Write_bytes(item.Value);
		}
	}

	public void Write_map_long_boolean(Dictionary<long, bool> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<long, bool> item in value)
		{
			_buffer.Write_long(item.Key);
			_buffer.Write_boolean(item.Value);
		}
	}

	public void Write_map_long_byte(Dictionary<long, sbyte> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<long, sbyte> item in value)
		{
			_buffer.Write_long(item.Key);
			_buffer.Write_byte(item.Value);
		}
	}

	public void Write_map_long_ubyte(Dictionary<long, byte> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<long, byte> item in value)
		{
			_buffer.Write_long(item.Key);
			_buffer.Write_ubyte(item.Value);
		}
	}

	public void Write_map_long_short(Dictionary<long, short> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<long, short> item in value)
		{
			_buffer.Write_long(item.Key);
			_buffer.Write_short(item.Value);
		}
	}

	public void Write_map_long_ushort(Dictionary<long, ushort> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<long, ushort> item in value)
		{
			_buffer.Write_long(item.Key);
			_buffer.Write_ushort(item.Value);
		}
	}

	public void Write_map_long_int(Dictionary<long, int> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<long, int> item in value)
		{
			_buffer.Write_long(item.Key);
			_buffer.Write_int(item.Value);
		}
	}

	public void Write_map_long_uint(Dictionary<long, uint> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<long, uint> item in value)
		{
			_buffer.Write_long(item.Key);
			_buffer.Write_uint(item.Value);
		}
	}

	public void Write_map_long_float(Dictionary<long, float> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<long, float> item in value)
		{
			_buffer.Write_long(item.Key);
			_buffer.Write_float(item.Value);
		}
	}

	public void Write_map_long_double(Dictionary<long, double> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<long, double> item in value)
		{
			_buffer.Write_long(item.Key);
			_buffer.Write_double(item.Value);
		}
	}

	public void Write_map_long_long(Dictionary<long, long> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<long, long> item in value)
		{
			_buffer.Write_long(item.Key);
			_buffer.Write_long(item.Value);
		}
	}

	public void Write_map_long_string(Dictionary<long, string> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<long, string> item in value)
		{
			_buffer.Write_long(item.Key);
			_buffer.Write_string(item.Value);
		}
	}

	public void Write_map_long_bytes(Dictionary<long, byte[]> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<long, byte[]> item in value)
		{
			_buffer.Write_long(item.Key);
			_buffer.Write_bytes(item.Value);
		}
	}

	public void Write_map_string_boolean(Dictionary<string, bool> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<string, bool> item in value)
		{
			_buffer.Write_string(item.Key);
			_buffer.Write_boolean(item.Value);
		}
	}

	public void Write_map_string_byte(Dictionary<string, sbyte> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<string, sbyte> item in value)
		{
			_buffer.Write_string(item.Key);
			_buffer.Write_byte(item.Value);
		}
	}

	public void Write_map_string_ubyte(Dictionary<string, byte> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<string, byte> item in value)
		{
			_buffer.Write_string(item.Key);
			_buffer.Write_ubyte(item.Value);
		}
	}

	public void Write_map_string_short(Dictionary<string, short> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<string, short> item in value)
		{
			_buffer.Write_string(item.Key);
			_buffer.Write_short(item.Value);
		}
	}

	public void Write_map_string_ushort(Dictionary<string, ushort> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<string, ushort> item in value)
		{
			_buffer.Write_string(item.Key);
			_buffer.Write_ushort(item.Value);
		}
	}

	public void Write_map_string_int(Dictionary<string, int> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<string, int> item in value)
		{
			_buffer.Write_string(item.Key);
			_buffer.Write_int(item.Value);
		}
	}

	public void Write_map_string_uint(Dictionary<string, uint> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<string, uint> item in value)
		{
			_buffer.Write_string(item.Key);
			_buffer.Write_uint(item.Value);
		}
	}

	public void Write_map_string_float(Dictionary<string, float> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<string, float> item in value)
		{
			_buffer.Write_string(item.Key);
			_buffer.Write_float(item.Value);
		}
	}

	public void Write_map_string_double(Dictionary<string, double> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<string, double> item in value)
		{
			_buffer.Write_string(item.Key);
			_buffer.Write_double(item.Value);
		}
	}

	public void Write_map_string_long(Dictionary<string, long> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<string, long> item in value)
		{
			_buffer.Write_string(item.Key);
			_buffer.Write_long(item.Value);
		}
	}

	public void Write_map_string_string(Dictionary<string, string> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<string, string> item in value)
		{
			_buffer.Write_string(item.Key);
			_buffer.Write_string(item.Value);
		}
	}

	public void Write_map_string_bytes(Dictionary<string, byte[]> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<string, byte[]> item in value)
		{
			_buffer.Write_string(item.Key);
			_buffer.Write_bytes(item.Value);
		}
	}

	public void Write_map_bytes_boolean(Dictionary<byte[], bool> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<byte[], bool> item in value)
		{
			_buffer.Write_bytes(item.Key);
			_buffer.Write_boolean(item.Value);
		}
	}

	public void Write_map_bytes_byte(Dictionary<byte[], sbyte> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<byte[], sbyte> item in value)
		{
			_buffer.Write_bytes(item.Key);
			_buffer.Write_byte(item.Value);
		}
	}

	public void Write_map_bytes_ubyte(Dictionary<byte[], byte> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<byte[], byte> item in value)
		{
			_buffer.Write_bytes(item.Key);
			_buffer.Write_ubyte(item.Value);
		}
	}

	public void Write_map_bytes_short(Dictionary<byte[], short> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<byte[], short> item in value)
		{
			_buffer.Write_bytes(item.Key);
			_buffer.Write_short(item.Value);
		}
	}

	public void Write_map_bytes_ushort(Dictionary<byte[], ushort> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<byte[], ushort> item in value)
		{
			_buffer.Write_bytes(item.Key);
			_buffer.Write_ushort(item.Value);
		}
	}

	public void Write_map_bytes_int(Dictionary<byte[], int> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<byte[], int> item in value)
		{
			_buffer.Write_bytes(item.Key);
			_buffer.Write_int(item.Value);
		}
	}

	public void Write_map_bytes_uint(Dictionary<byte[], uint> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<byte[], uint> item in value)
		{
			_buffer.Write_bytes(item.Key);
			_buffer.Write_uint(item.Value);
		}
	}

	public void Write_map_bytes_float(Dictionary<byte[], float> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<byte[], float> item in value)
		{
			_buffer.Write_bytes(item.Key);
			_buffer.Write_float(item.Value);
		}
	}

	public void Write_map_bytes_double(Dictionary<byte[], double> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<byte[], double> item in value)
		{
			_buffer.Write_bytes(item.Key);
			_buffer.Write_double(item.Value);
		}
	}

	public void Write_map_bytes_long(Dictionary<byte[], long> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<byte[], long> item in value)
		{
			_buffer.Write_bytes(item.Key);
			_buffer.Write_long(item.Value);
		}
	}

	public void Write_map_bytes_string(Dictionary<byte[], string> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<byte[], string> item in value)
		{
			_buffer.Write_bytes(item.Key);
			_buffer.Write_string(item.Value);
		}
	}

	public void Write_map_bytes_bytes(Dictionary<byte[], byte[]> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 208);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<byte[], byte[]> item in value)
		{
			_buffer.Write_bytes(item.Key);
			_buffer.Write_bytes(item.Value);
		}
	}

	public void Write_map_boolean_pod<V>(Dictionary<bool, V> map) where V : IPOD
	{
		if (map == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)map.Count, 208);
		if (map.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<bool, V> item in map)
		{
			_buffer.Write_boolean(item.Key);
			Write_pod(item.Value);
		}
	}

	public void Write_map_byte_pod<V>(Dictionary<sbyte, V> map) where V : IPOD
	{
		if (map == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)map.Count, 208);
		if (map.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<sbyte, V> item in map)
		{
			_buffer.Write_byte(item.Key);
			Write_pod(item.Value);
		}
	}

	public void Write_map_ubyte_pod<V>(Dictionary<byte, V> map) where V : IPOD
	{
		if (map == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)map.Count, 208);
		if (map.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<byte, V> item in map)
		{
			_buffer.Write_ubyte(item.Key);
			Write_pod(item.Value);
		}
	}

	public void Write_map_short_pod<V>(Dictionary<short, V> map) where V : IPOD
	{
		if (map == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)map.Count, 208);
		if (map.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<short, V> item in map)
		{
			_buffer.Write_short(item.Key);
			Write_pod(item.Value);
		}
	}

	public void Write_map_ushort_pod<V>(Dictionary<ushort, V> map) where V : IPOD
	{
		if (map == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)map.Count, 208);
		if (map.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<ushort, V> item in map)
		{
			_buffer.Write_ushort(item.Key);
			Write_pod(item.Value);
		}
	}

	public void Write_map_int_pod<V>(Dictionary<int, V> map) where V : IPOD
	{
		if (map == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)map.Count, 208);
		if (map.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, V> item in map)
		{
			_buffer.Write_int(item.Key);
			Write_pod(item.Value);
		}
	}

	public void Write_map_uint_pod<V>(Dictionary<uint, V> map) where V : IPOD
	{
		if (map == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)map.Count, 208);
		if (map.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, V> item in map)
		{
			_buffer.Write_uint(item.Key);
			Write_pod(item.Value);
		}
	}

	public void Write_map_float_pod<V>(Dictionary<float, V> map) where V : IPOD
	{
		if (map == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)map.Count, 208);
		if (map.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<float, V> item in map)
		{
			_buffer.Write_float(item.Key);
			Write_pod(item.Value);
		}
	}

	public void Write_map_double_pod<V>(Dictionary<double, V> map) where V : IPOD
	{
		if (map == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)map.Count, 208);
		if (map.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<double, V> item in map)
		{
			_buffer.Write_double(item.Key);
			Write_pod(item.Value);
		}
	}

	public void Write_map_long_pod<V>(Dictionary<long, V> map) where V : IPOD
	{
		if (map == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)map.Count, 208);
		if (map.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<long, V> item in map)
		{
			_buffer.Write_long(item.Key);
			Write_pod(item.Value);
		}
	}

	public void Write_map_string_pod<V>(Dictionary<string, V> map) where V : IPOD
	{
		if (map == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)map.Count, 208);
		if (map.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<string, V> item in map)
		{
			_buffer.Write_string(item.Key);
			Write_pod(item.Value);
		}
	}

	public void Write_map_bytes_pod<V>(Dictionary<byte[], V> map) where V : IPOD
	{
		if (map == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)map.Count, 208);
		if (map.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<byte[], V> item in map)
		{
			_buffer.Write_bytes(item.Key);
			Write_pod(item.Value);
		}
	}

	public void Write_map_pod_boolean<K>(Dictionary<K, bool> map) where K : IPOD
	{
		if (map == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)map.Count, 208);
		if (map.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<K, bool> item in map)
		{
			Write_pod(item.Key);
			_buffer.Write_boolean(item.Value);
		}
	}

	public void Write_map_pod_byte<K>(Dictionary<K, sbyte> map) where K : IPOD
	{
		if (map == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)map.Count, 208);
		if (map.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<K, sbyte> item in map)
		{
			Write_pod(item.Key);
			_buffer.Write_byte(item.Value);
		}
	}

	public void Write_map_pod_ubyte<K>(Dictionary<K, byte> map) where K : IPOD
	{
		if (map == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)map.Count, 208);
		if (map.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<K, byte> item in map)
		{
			Write_pod(item.Key);
			_buffer.Write_ubyte(item.Value);
		}
	}

	public void Write_map_pod_short<K>(Dictionary<K, short> map) where K : IPOD
	{
		if (map == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)map.Count, 208);
		if (map.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<K, short> item in map)
		{
			Write_pod(item.Key);
			_buffer.Write_short(item.Value);
		}
	}

	public void Write_map_pod_ushort<K>(Dictionary<K, ushort> map) where K : IPOD
	{
		if (map == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)map.Count, 208);
		if (map.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<K, ushort> item in map)
		{
			Write_pod(item.Key);
			_buffer.Write_ushort(item.Value);
		}
	}

	public void Write_map_pod_int<K>(Dictionary<K, int> map) where K : IPOD
	{
		if (map == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)map.Count, 208);
		if (map.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<K, int> item in map)
		{
			Write_pod(item.Key);
			_buffer.Write_int(item.Value);
		}
	}

	public void Write_map_pod_uint<K>(Dictionary<K, uint> map) where K : IPOD
	{
		if (map == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)map.Count, 208);
		if (map.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<K, uint> item in map)
		{
			Write_pod(item.Key);
			_buffer.Write_uint(item.Value);
		}
	}

	public void Write_map_pod_float<K>(Dictionary<K, float> map) where K : IPOD
	{
		if (map == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)map.Count, 208);
		if (map.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<K, float> item in map)
		{
			Write_pod(item.Key);
			_buffer.Write_float(item.Value);
		}
	}

	public void Write_map_pod_double<K>(Dictionary<K, double> map) where K : IPOD
	{
		if (map == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)map.Count, 208);
		if (map.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<K, double> item in map)
		{
			Write_pod(item.Key);
			_buffer.Write_double(item.Value);
		}
	}

	public void Write_map_pod_long<K>(Dictionary<K, long> map) where K : IPOD
	{
		if (map == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)map.Count, 208);
		if (map.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<K, long> item in map)
		{
			Write_pod(item.Key);
			_buffer.Write_long(item.Value);
		}
	}

	public void Write_map_pod_string<K>(Dictionary<K, string> map) where K : IPOD
	{
		if (map == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)map.Count, 208);
		if (map.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<K, string> item in map)
		{
			Write_pod(item.Key);
			_buffer.Write_string(item.Value);
		}
	}

	public void Write_map_pod_bytes<K>(Dictionary<K, byte[]> map) where K : IPOD
	{
		if (map == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)map.Count, 208);
		if (map.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<K, byte[]> item in map)
		{
			Write_pod(item.Key);
			_buffer.Write_bytes(item.Value);
		}
	}

	public void Write_list_boolean(List<bool> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 224);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (bool item in value)
		{
			_buffer.Write_boolean(item);
		}
	}

	public void Write_list_byte(List<sbyte> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 224);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (sbyte item in value)
		{
			_buffer.Write_byte(item);
		}
	}

	public void Write_list_ubyte(List<byte> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 224);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (byte item in value)
		{
			_buffer.Write_ubyte(item);
		}
	}

	public void Write_list_short(List<short> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 224);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (short item in value)
		{
			_buffer.Write_short(item);
		}
	}

	public void Write_list_ushort(List<ushort> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 224);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (ushort item in value)
		{
			_buffer.Write_ushort(item);
		}
	}

	public void Write_list_int(List<int> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 224);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (int item in value)
		{
			_buffer.Write_int(item);
		}
	}

	public void Write_list_uint(List<uint> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 224);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (uint item in value)
		{
			_buffer.Write_uint(item);
		}
	}

	public void Write_list_float(List<float> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 224);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (float item in value)
		{
			_buffer.Write_float(item);
		}
	}

	public void Write_list_double(List<double> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 224);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (double item in value)
		{
			_buffer.Write_double(item);
		}
	}

	public void Write_list_long(List<long> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 224);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (long item in value)
		{
			_buffer.Write_long(item);
		}
	}

	public void Write_list_string(List<string> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 224);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (string item in value)
		{
			_buffer.Write_string(item);
		}
	}

	public void Write_list_bytes(List<byte[]> value)
	{
		if (value == null)
		{
			_buffer.WriteNull();
			return;
		}
		_buffer.WriteSize((uint)value.Count, 224);
		if (value.Count <= 0)
		{
			return;
		}
		foreach (byte[] item in value)
		{
			_buffer.Write_bytes(item);
		}
	}
}
