using System;
using System.Collections.Generic;

namespace IQIGame.Onigao.Framework;

public class SInputStream : IDisposable
{
	private SiByteBuffer _buffer;

	public int Size => _buffer.Size;

	public int Capacity => _buffer.Capacity;

	public void Init(byte[] buf, int offset, int length)
	{
		if (_buffer == null)
		{
			_buffer = SiByteBuffer.Wrap(buf, offset, length);
		}
		else
		{
			_buffer.Init(buf, offset, length);
		}
	}

	public bool HasRemaining()
	{
		return _buffer.HasRemaining();
	}

	public void SkipBinary()
	{
		byte b = _buffer.Read();
		switch ((byte)(b & 0xF0))
		{
		case 32:
		case 48:
			if ((b & 1) != 0)
			{
				_buffer.ReaderIndex++;
			}
			break;
		case 64:
		case 80:
		{
			for (int i = 0; i < 2; i++)
			{
				if ((b & (1 << i)) != 0)
				{
					_buffer.ReaderIndex++;
				}
			}
			break;
		}
		case 96:
		case 112:
		case 128:
		{
			for (int k = 0; k < 4; k++)
			{
				if ((b & (1 << k)) != 0)
				{
					_buffer.ReaderIndex++;
				}
			}
			break;
		}
		case 144:
		case 160:
		{
			int num5 = b & 0xF;
			_buffer.ReaderIndex += num5;
			break;
		}
		case 176:
		case 192:
		{
			int num2 = (int)_buffer.ReadSize(b);
			if (num2 < 0 || num2 > _buffer.ReadableBytes)
			{
				throw new Exception($"invalid binary length: {num2}");
			}
			_buffer.ReaderIndex += num2;
			break;
		}
		case 208:
		{
			uint num4 = _buffer.ReadSize(b);
			for (int l = 0; l < num4; l++)
			{
				SkipBinary();
				SkipBinary();
			}
			break;
		}
		case 224:
		{
			uint num3 = _buffer.ReadSize(b);
			for (int j = 0; j < num3; j++)
			{
				SkipBinary();
			}
			break;
		}
		case 240:
		{
			int num = _buffer.ReadInt();
			if (num < 0 || num > _buffer.ReadableBytes)
			{
				throw new Exception($"invalid pod length: {num}");
			}
			_buffer.ReaderIndex += num;
			break;
		}
		default:
			throw new Exception($"not support type = {b}");
		case 0:
		case 16:
			break;
		}
	}

	public byte ReadByte()
	{
		return _buffer.Read();
	}

	public byte Read_ubyte()
	{
		return _buffer.Read_ubyte();
	}

	public sbyte Read_byte()
	{
		return _buffer.Read_byte();
	}

	public bool Read_boolean()
	{
		return _buffer.Read_boolean();
	}

	public short Read_short()
	{
		return _buffer.Read_short();
	}

	public ushort Read_ushort()
	{
		return _buffer.Read_ushort();
	}

	public int Read_int()
	{
		return _buffer.Read_int();
	}

	public int[] Read_intArr()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 224)
		{
			throw new Exception("can't convert to arr");
		}
		uint num = _buffer.ReadSize(b);
		int[] array = new int[num];
		for (uint num2 = 0u; num2 < num; num2++)
		{
			array[num2] = _buffer.Read_int();
		}
		return array;
	}

	public uint Read_uint()
	{
		return _buffer.Read_uint();
	}

	public long Read_long()
	{
		return _buffer.Read_long();
	}

	public float Read_float()
	{
		return _buffer.Read_float();
	}

	public double Read_double()
	{
		return _buffer.Read_double();
	}

	public string Read_string()
	{
		return _buffer.Read_string();
	}

	public byte[] Read_bytes()
	{
		return _buffer.Read_bytes();
	}

	public Span<byte> Read_bytes_span()
	{
		return _buffer.Read_bytes_span();
	}

	public byte[] ToByteArray()
	{
		return _buffer.ToByteArray();
	}

	public T Read_pod<T>(Func<T> factory) where T : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return default;
		}
		if ((byte)(b & 0xF0) != 240)
		{
			throw new Exception("can't convert to pod");
		}
		int num = _buffer.ReadInt();
		if (num < 0 || num > _buffer.ReadableBytes)
		{
			throw new Exception($"invalid pod length: {num}");
		}
		int readerIndex = _buffer.ReaderIndex;
		int writerIndex = _buffer.WriterIndex;
		_buffer.WriterIndex = readerIndex + num;
		T result = factory();
		result.UnSerial(this);
		_buffer.WriterIndex = writerIndex;
		_buffer.ReaderIndex = readerIndex + num;
		return result;
	}

	public List<T> Read_list_pod<T>(List<T> list, Func<T> factory) where T : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 224)
		{
			throw new Exception("can't convert to list");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			list.Add(Read_pod(factory));
		}
		return list;
	}

	public List<T> Read_list_pod<T>(Func<T> factory) where T : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 224)
		{
			throw new Exception("can't convert to list");
		}
		uint num = _buffer.ReadSize(b);
		List<T> list = new List<T>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			list.Add(Read_pod(factory));
		}
		return list;
	}

	public Dictionary<K, V> Read_map_pod_pod<K, V>(Dictionary<K, V> map, Func<K> kFactory, Func<V> vFactory) where K : IPOD where V : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(Read_pod(kFactory), Read_pod(vFactory));
		}
		return map;
	}

	public Dictionary<K, V> Read_map_pod_pod<K, V>(Func<K> kFactory, Func<V> vFactory) where K : IPOD where V : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<K, V> dictionary = new Dictionary<K, V>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(Read_pod(kFactory), Read_pod(vFactory));
		}
		return dictionary;
	}

	public void Clear()
	{
		if (_buffer != null)
		{
			_buffer.Clear();
		}
	}

	public void Dispose()
	{
		if (_buffer != null)
		{
			_buffer.Dispose();
			_buffer = null;
		}
	}

	public Dictionary<bool, bool> Read_map_boolean_boolean()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<bool, bool> dictionary = new Dictionary<bool, bool>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_boolean(), _buffer.Read_boolean());
		}
		return dictionary;
	}

	public Dictionary<bool, sbyte> Read_map_boolean_byte()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<bool, sbyte> dictionary = new Dictionary<bool, sbyte>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_boolean(), _buffer.Read_byte());
		}
		return dictionary;
	}

	public Dictionary<bool, byte> Read_map_boolean_ubyte()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<bool, byte> dictionary = new Dictionary<bool, byte>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_boolean(), _buffer.Read_ubyte());
		}
		return dictionary;
	}

	public Dictionary<bool, short> Read_map_boolean_short()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<bool, short> dictionary = new Dictionary<bool, short>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_boolean(), _buffer.Read_short());
		}
		return dictionary;
	}

	public Dictionary<bool, ushort> Read_map_boolean_ushort()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<bool, ushort> dictionary = new Dictionary<bool, ushort>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_boolean(), _buffer.Read_ushort());
		}
		return dictionary;
	}

	public Dictionary<bool, int> Read_map_boolean_int()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<bool, int> dictionary = new Dictionary<bool, int>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_boolean(), _buffer.Read_int());
		}
		return dictionary;
	}

	public Dictionary<bool, uint> Read_map_boolean_uint()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<bool, uint> dictionary = new Dictionary<bool, uint>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_boolean(), _buffer.Read_uint());
		}
		return dictionary;
	}

	public Dictionary<bool, float> Read_map_boolean_float()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<bool, float> dictionary = new Dictionary<bool, float>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_boolean(), _buffer.Read_float());
		}
		return dictionary;
	}

	public Dictionary<bool, double> Read_map_boolean_double()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<bool, double> dictionary = new Dictionary<bool, double>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_boolean(), _buffer.Read_double());
		}
		return dictionary;
	}

	public Dictionary<bool, long> Read_map_boolean_long()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<bool, long> dictionary = new Dictionary<bool, long>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_boolean(), _buffer.Read_long());
		}
		return dictionary;
	}

	public Dictionary<bool, string> Read_map_boolean_string()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<bool, string> dictionary = new Dictionary<bool, string>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_boolean(), _buffer.Read_string());
		}
		return dictionary;
	}

	public Dictionary<bool, byte[]> Read_map_boolean_bytes()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<bool, byte[]> dictionary = new Dictionary<bool, byte[]>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_boolean(), _buffer.Read_bytes());
		}
		return dictionary;
	}

	public Dictionary<sbyte, bool> Read_map_byte_boolean()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<sbyte, bool> dictionary = new Dictionary<sbyte, bool>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_byte(), _buffer.Read_boolean());
		}
		return dictionary;
	}

	public Dictionary<sbyte, sbyte> Read_map_byte_byte()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<sbyte, sbyte> dictionary = new Dictionary<sbyte, sbyte>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_byte(), _buffer.Read_byte());
		}
		return dictionary;
	}

	public Dictionary<sbyte, byte> Read_map_byte_ubyte()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<sbyte, byte> dictionary = new Dictionary<sbyte, byte>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_byte(), _buffer.Read_ubyte());
		}
		return dictionary;
	}

	public Dictionary<sbyte, short> Read_map_byte_short()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<sbyte, short> dictionary = new Dictionary<sbyte, short>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_byte(), _buffer.Read_short());
		}
		return dictionary;
	}

	public Dictionary<sbyte, ushort> Read_map_byte_ushort()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<sbyte, ushort> dictionary = new Dictionary<sbyte, ushort>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_byte(), _buffer.Read_ushort());
		}
		return dictionary;
	}

	public Dictionary<sbyte, int> Read_map_byte_int()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<sbyte, int> dictionary = new Dictionary<sbyte, int>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_byte(), _buffer.Read_int());
		}
		return dictionary;
	}

	public Dictionary<sbyte, uint> Read_map_byte_uint()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<sbyte, uint> dictionary = new Dictionary<sbyte, uint>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_byte(), _buffer.Read_uint());
		}
		return dictionary;
	}

	public Dictionary<sbyte, float> Read_map_byte_float()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<sbyte, float> dictionary = new Dictionary<sbyte, float>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_byte(), _buffer.Read_float());
		}
		return dictionary;
	}

	public Dictionary<sbyte, double> Read_map_byte_double()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<sbyte, double> dictionary = new Dictionary<sbyte, double>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_byte(), _buffer.Read_double());
		}
		return dictionary;
	}

	public Dictionary<sbyte, long> Read_map_byte_long()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<sbyte, long> dictionary = new Dictionary<sbyte, long>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_byte(), _buffer.Read_long());
		}
		return dictionary;
	}

	public Dictionary<sbyte, string> Read_map_byte_string()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<sbyte, string> dictionary = new Dictionary<sbyte, string>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_byte(), _buffer.Read_string());
		}
		return dictionary;
	}

	public Dictionary<sbyte, byte[]> Read_map_byte_bytes()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<sbyte, byte[]> dictionary = new Dictionary<sbyte, byte[]>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_byte(), _buffer.Read_bytes());
		}
		return dictionary;
	}

	public Dictionary<byte, bool> Read_map_ubyte_boolean()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<byte, bool> dictionary = new Dictionary<byte, bool>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_ubyte(), _buffer.Read_boolean());
		}
		return dictionary;
	}

	public Dictionary<byte, sbyte> Read_map_ubyte_byte()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<byte, sbyte> dictionary = new Dictionary<byte, sbyte>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_ubyte(), _buffer.Read_byte());
		}
		return dictionary;
	}

	public Dictionary<byte, byte> Read_map_ubyte_ubyte()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<byte, byte> dictionary = new Dictionary<byte, byte>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_ubyte(), _buffer.Read_ubyte());
		}
		return dictionary;
	}

	public Dictionary<byte, short> Read_map_ubyte_short()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<byte, short> dictionary = new Dictionary<byte, short>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_ubyte(), _buffer.Read_short());
		}
		return dictionary;
	}

	public Dictionary<byte, ushort> Read_map_ubyte_ushort()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<byte, ushort> dictionary = new Dictionary<byte, ushort>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_ubyte(), _buffer.Read_ushort());
		}
		return dictionary;
	}

	public Dictionary<byte, int> Read_map_ubyte_int()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<byte, int> dictionary = new Dictionary<byte, int>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_ubyte(), _buffer.Read_int());
		}
		return dictionary;
	}

	public Dictionary<byte, uint> Read_map_ubyte_uint()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<byte, uint> dictionary = new Dictionary<byte, uint>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_ubyte(), _buffer.Read_uint());
		}
		return dictionary;
	}

	public Dictionary<byte, float> Read_map_ubyte_float()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<byte, float> dictionary = new Dictionary<byte, float>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_ubyte(), _buffer.Read_float());
		}
		return dictionary;
	}

	public Dictionary<byte, double> Read_map_ubyte_double()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<byte, double> dictionary = new Dictionary<byte, double>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_ubyte(), _buffer.Read_double());
		}
		return dictionary;
	}

	public Dictionary<byte, long> Read_map_ubyte_long()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<byte, long> dictionary = new Dictionary<byte, long>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_ubyte(), _buffer.Read_long());
		}
		return dictionary;
	}

	public Dictionary<byte, string> Read_map_ubyte_string()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<byte, string> dictionary = new Dictionary<byte, string>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_ubyte(), _buffer.Read_string());
		}
		return dictionary;
	}

	public Dictionary<byte, byte[]> Read_map_ubyte_bytes()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<byte, byte[]> dictionary = new Dictionary<byte, byte[]>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_ubyte(), _buffer.Read_bytes());
		}
		return dictionary;
	}

	public Dictionary<short, bool> Read_map_short_boolean()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<short, bool> dictionary = new Dictionary<short, bool>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_short(), _buffer.Read_boolean());
		}
		return dictionary;
	}

	public Dictionary<short, sbyte> Read_map_short_byte()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<short, sbyte> dictionary = new Dictionary<short, sbyte>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_short(), _buffer.Read_byte());
		}
		return dictionary;
	}

	public Dictionary<short, byte> Read_map_short_ubyte()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<short, byte> dictionary = new Dictionary<short, byte>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_short(), _buffer.Read_ubyte());
		}
		return dictionary;
	}

	public Dictionary<short, short> Read_map_short_short()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<short, short> dictionary = new Dictionary<short, short>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_short(), _buffer.Read_short());
		}
		return dictionary;
	}

	public Dictionary<short, ushort> Read_map_short_ushort()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<short, ushort> dictionary = new Dictionary<short, ushort>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_short(), _buffer.Read_ushort());
		}
		return dictionary;
	}

	public Dictionary<short, int> Read_map_short_int()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<short, int> dictionary = new Dictionary<short, int>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_short(), _buffer.Read_int());
		}
		return dictionary;
	}

	public Dictionary<short, uint> Read_map_short_uint()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<short, uint> dictionary = new Dictionary<short, uint>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_short(), _buffer.Read_uint());
		}
		return dictionary;
	}

	public Dictionary<short, float> Read_map_short_float()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<short, float> dictionary = new Dictionary<short, float>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_short(), _buffer.Read_float());
		}
		return dictionary;
	}

	public Dictionary<short, double> Read_map_short_double()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<short, double> dictionary = new Dictionary<short, double>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_short(), _buffer.Read_double());
		}
		return dictionary;
	}

	public Dictionary<short, long> Read_map_short_long()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<short, long> dictionary = new Dictionary<short, long>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_short(), _buffer.Read_long());
		}
		return dictionary;
	}

	public Dictionary<short, string> Read_map_short_string()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<short, string> dictionary = new Dictionary<short, string>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_short(), _buffer.Read_string());
		}
		return dictionary;
	}

	public Dictionary<short, byte[]> Read_map_short_bytes()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<short, byte[]> dictionary = new Dictionary<short, byte[]>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_short(), _buffer.Read_bytes());
		}
		return dictionary;
	}

	public Dictionary<ushort, bool> Read_map_ushort_boolean()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<ushort, bool> dictionary = new Dictionary<ushort, bool>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_ushort(), _buffer.Read_boolean());
		}
		return dictionary;
	}

	public Dictionary<ushort, sbyte> Read_map_ushort_byte()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<ushort, sbyte> dictionary = new Dictionary<ushort, sbyte>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_ushort(), _buffer.Read_byte());
		}
		return dictionary;
	}

	public Dictionary<ushort, byte> Read_map_ushort_ubyte()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<ushort, byte> dictionary = new Dictionary<ushort, byte>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_ushort(), _buffer.Read_ubyte());
		}
		return dictionary;
	}

	public Dictionary<ushort, short> Read_map_ushort_short()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<ushort, short> dictionary = new Dictionary<ushort, short>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_ushort(), _buffer.Read_short());
		}
		return dictionary;
	}

	public Dictionary<ushort, ushort> Read_map_ushort_ushort()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<ushort, ushort> dictionary = new Dictionary<ushort, ushort>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_ushort(), _buffer.Read_ushort());
		}
		return dictionary;
	}

	public Dictionary<ushort, int> Read_map_ushort_int()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<ushort, int> dictionary = new Dictionary<ushort, int>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_ushort(), _buffer.Read_int());
		}
		return dictionary;
	}

	public Dictionary<ushort, uint> Read_map_ushort_uint()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<ushort, uint> dictionary = new Dictionary<ushort, uint>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_ushort(), _buffer.Read_uint());
		}
		return dictionary;
	}

	public Dictionary<ushort, float> Read_map_ushort_float()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<ushort, float> dictionary = new Dictionary<ushort, float>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_ushort(), _buffer.Read_float());
		}
		return dictionary;
	}

	public Dictionary<ushort, double> Read_map_ushort_double()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<ushort, double> dictionary = new Dictionary<ushort, double>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_ushort(), _buffer.Read_double());
		}
		return dictionary;
	}

	public Dictionary<ushort, long> Read_map_ushort_long()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<ushort, long> dictionary = new Dictionary<ushort, long>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_ushort(), _buffer.Read_long());
		}
		return dictionary;
	}

	public Dictionary<ushort, string> Read_map_ushort_string()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<ushort, string> dictionary = new Dictionary<ushort, string>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_ushort(), _buffer.Read_string());
		}
		return dictionary;
	}

	public Dictionary<ushort, byte[]> Read_map_ushort_bytes()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<ushort, byte[]> dictionary = new Dictionary<ushort, byte[]>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_ushort(), _buffer.Read_bytes());
		}
		return dictionary;
	}

	public Dictionary<int, bool> Read_map_int_boolean()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_int(), _buffer.Read_boolean());
		}
		return dictionary;
	}

	public Dictionary<int, sbyte> Read_map_int_byte()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<int, sbyte> dictionary = new Dictionary<int, sbyte>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_int(), _buffer.Read_byte());
		}
		return dictionary;
	}

	public Dictionary<int, byte> Read_map_int_ubyte()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<int, byte> dictionary = new Dictionary<int, byte>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_int(), _buffer.Read_ubyte());
		}
		return dictionary;
	}

	public Dictionary<int, short> Read_map_int_short()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<int, short> dictionary = new Dictionary<int, short>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_int(), _buffer.Read_short());
		}
		return dictionary;
	}

	public Dictionary<int, ushort> Read_map_int_ushort()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<int, ushort> dictionary = new Dictionary<int, ushort>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_int(), _buffer.Read_ushort());
		}
		return dictionary;
	}

	public Dictionary<int, int> Read_map_int_int()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<int, int> dictionary = new Dictionary<int, int>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_int(), _buffer.Read_int());
		}
		return dictionary;
	}

	public Dictionary<int, uint> Read_map_int_uint()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<int, uint> dictionary = new Dictionary<int, uint>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_int(), _buffer.Read_uint());
		}
		return dictionary;
	}

	public Dictionary<int, float> Read_map_int_float()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<int, float> dictionary = new Dictionary<int, float>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_int(), _buffer.Read_float());
		}
		return dictionary;
	}

	public Dictionary<int, double> Read_map_int_double()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<int, double> dictionary = new Dictionary<int, double>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_int(), _buffer.Read_double());
		}
		return dictionary;
	}

	public Dictionary<int, long> Read_map_int_long()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<int, long> dictionary = new Dictionary<int, long>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_int(), _buffer.Read_long());
		}
		return dictionary;
	}

	public Dictionary<int, string> Read_map_int_string()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<int, string> dictionary = new Dictionary<int, string>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_int(), _buffer.Read_string());
		}
		return dictionary;
	}

	public Dictionary<int, byte[]> Read_map_int_bytes()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<int, byte[]> dictionary = new Dictionary<int, byte[]>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_int(), _buffer.Read_bytes());
		}
		return dictionary;
	}

	public Dictionary<uint, bool> Read_map_uint_boolean()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<uint, bool> dictionary = new Dictionary<uint, bool>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_uint(), _buffer.Read_boolean());
		}
		return dictionary;
	}

	public Dictionary<uint, sbyte> Read_map_uint_byte()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<uint, sbyte> dictionary = new Dictionary<uint, sbyte>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_uint(), _buffer.Read_byte());
		}
		return dictionary;
	}

	public Dictionary<uint, byte> Read_map_uint_ubyte()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<uint, byte> dictionary = new Dictionary<uint, byte>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_uint(), _buffer.Read_ubyte());
		}
		return dictionary;
	}

	public Dictionary<uint, short> Read_map_uint_short()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<uint, short> dictionary = new Dictionary<uint, short>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_uint(), _buffer.Read_short());
		}
		return dictionary;
	}

	public Dictionary<uint, ushort> Read_map_uint_ushort()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<uint, ushort> dictionary = new Dictionary<uint, ushort>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_uint(), _buffer.Read_ushort());
		}
		return dictionary;
	}

	public Dictionary<uint, int> Read_map_uint_int()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_uint(), _buffer.Read_int());
		}
		return dictionary;
	}

	public Dictionary<uint, uint> Read_map_uint_uint()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_uint(), _buffer.Read_uint());
		}
		return dictionary;
	}

	public Dictionary<uint, float> Read_map_uint_float()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<uint, float> dictionary = new Dictionary<uint, float>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_uint(), _buffer.Read_float());
		}
		return dictionary;
	}

	public Dictionary<uint, double> Read_map_uint_double()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<uint, double> dictionary = new Dictionary<uint, double>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_uint(), _buffer.Read_double());
		}
		return dictionary;
	}

	public Dictionary<uint, long> Read_map_uint_long()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<uint, long> dictionary = new Dictionary<uint, long>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_uint(), _buffer.Read_long());
		}
		return dictionary;
	}

	public Dictionary<uint, string> Read_map_uint_string()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<uint, string> dictionary = new Dictionary<uint, string>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_uint(), _buffer.Read_string());
		}
		return dictionary;
	}

	public Dictionary<uint, byte[]> Read_map_uint_bytes()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<uint, byte[]> dictionary = new Dictionary<uint, byte[]>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_uint(), _buffer.Read_bytes());
		}
		return dictionary;
	}

	public Dictionary<float, bool> Read_map_float_boolean()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<float, bool> dictionary = new Dictionary<float, bool>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_float(), _buffer.Read_boolean());
		}
		return dictionary;
	}

	public Dictionary<float, sbyte> Read_map_float_byte()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<float, sbyte> dictionary = new Dictionary<float, sbyte>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_float(), _buffer.Read_byte());
		}
		return dictionary;
	}

	public Dictionary<float, byte> Read_map_float_ubyte()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<float, byte> dictionary = new Dictionary<float, byte>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_float(), _buffer.Read_ubyte());
		}
		return dictionary;
	}

	public Dictionary<float, short> Read_map_float_short()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<float, short> dictionary = new Dictionary<float, short>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_float(), _buffer.Read_short());
		}
		return dictionary;
	}

	public Dictionary<float, ushort> Read_map_float_ushort()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<float, ushort> dictionary = new Dictionary<float, ushort>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_float(), _buffer.Read_ushort());
		}
		return dictionary;
	}

	public Dictionary<float, int> Read_map_float_int()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<float, int> dictionary = new Dictionary<float, int>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_float(), _buffer.Read_int());
		}
		return dictionary;
	}

	public Dictionary<float, uint> Read_map_float_uint()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<float, uint> dictionary = new Dictionary<float, uint>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_float(), _buffer.Read_uint());
		}
		return dictionary;
	}

	public Dictionary<float, float> Read_map_float_float()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<float, float> dictionary = new Dictionary<float, float>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_float(), _buffer.Read_float());
		}
		return dictionary;
	}

	public Dictionary<float, double> Read_map_float_double()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<float, double> dictionary = new Dictionary<float, double>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_float(), _buffer.Read_double());
		}
		return dictionary;
	}

	public Dictionary<float, long> Read_map_float_long()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<float, long> dictionary = new Dictionary<float, long>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_float(), _buffer.Read_long());
		}
		return dictionary;
	}

	public Dictionary<float, string> Read_map_float_string()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<float, string> dictionary = new Dictionary<float, string>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_float(), _buffer.Read_string());
		}
		return dictionary;
	}

	public Dictionary<float, byte[]> Read_map_float_bytes()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<float, byte[]> dictionary = new Dictionary<float, byte[]>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_float(), _buffer.Read_bytes());
		}
		return dictionary;
	}

	public Dictionary<double, bool> Read_map_double_boolean()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<double, bool> dictionary = new Dictionary<double, bool>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_double(), _buffer.Read_boolean());
		}
		return dictionary;
	}

	public Dictionary<double, sbyte> Read_map_double_byte()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<double, sbyte> dictionary = new Dictionary<double, sbyte>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_double(), _buffer.Read_byte());
		}
		return dictionary;
	}

	public Dictionary<double, byte> Read_map_double_ubyte()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<double, byte> dictionary = new Dictionary<double, byte>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_double(), _buffer.Read_ubyte());
		}
		return dictionary;
	}

	public Dictionary<double, short> Read_map_double_short()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<double, short> dictionary = new Dictionary<double, short>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_double(), _buffer.Read_short());
		}
		return dictionary;
	}

	public Dictionary<double, ushort> Read_map_double_ushort()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<double, ushort> dictionary = new Dictionary<double, ushort>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_double(), _buffer.Read_ushort());
		}
		return dictionary;
	}

	public Dictionary<double, int> Read_map_double_int()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<double, int> dictionary = new Dictionary<double, int>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_double(), _buffer.Read_int());
		}
		return dictionary;
	}

	public Dictionary<double, uint> Read_map_double_uint()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<double, uint> dictionary = new Dictionary<double, uint>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_double(), _buffer.Read_uint());
		}
		return dictionary;
	}

	public Dictionary<double, float> Read_map_double_float()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<double, float> dictionary = new Dictionary<double, float>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_double(), _buffer.Read_float());
		}
		return dictionary;
	}

	public Dictionary<double, double> Read_map_double_double()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<double, double> dictionary = new Dictionary<double, double>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_double(), _buffer.Read_double());
		}
		return dictionary;
	}

	public Dictionary<double, long> Read_map_double_long()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<double, long> dictionary = new Dictionary<double, long>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_double(), _buffer.Read_long());
		}
		return dictionary;
	}

	public Dictionary<double, string> Read_map_double_string()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<double, string> dictionary = new Dictionary<double, string>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_double(), _buffer.Read_string());
		}
		return dictionary;
	}

	public Dictionary<double, byte[]> Read_map_double_bytes()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<double, byte[]> dictionary = new Dictionary<double, byte[]>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_double(), _buffer.Read_bytes());
		}
		return dictionary;
	}

	public Dictionary<long, bool> Read_map_long_boolean()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<long, bool> dictionary = new Dictionary<long, bool>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_long(), _buffer.Read_boolean());
		}
		return dictionary;
	}

	public Dictionary<long, sbyte> Read_map_long_byte()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<long, sbyte> dictionary = new Dictionary<long, sbyte>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_long(), _buffer.Read_byte());
		}
		return dictionary;
	}

	public Dictionary<long, byte> Read_map_long_ubyte()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<long, byte> dictionary = new Dictionary<long, byte>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_long(), _buffer.Read_ubyte());
		}
		return dictionary;
	}

	public Dictionary<long, short> Read_map_long_short()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<long, short> dictionary = new Dictionary<long, short>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_long(), _buffer.Read_short());
		}
		return dictionary;
	}

	public Dictionary<long, ushort> Read_map_long_ushort()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<long, ushort> dictionary = new Dictionary<long, ushort>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_long(), _buffer.Read_ushort());
		}
		return dictionary;
	}

	public Dictionary<long, int> Read_map_long_int()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<long, int> dictionary = new Dictionary<long, int>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_long(), _buffer.Read_int());
		}
		return dictionary;
	}

	public Dictionary<long, uint> Read_map_long_uint()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<long, uint> dictionary = new Dictionary<long, uint>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_long(), _buffer.Read_uint());
		}
		return dictionary;
	}

	public Dictionary<long, float> Read_map_long_float()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<long, float> dictionary = new Dictionary<long, float>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_long(), _buffer.Read_float());
		}
		return dictionary;
	}

	public Dictionary<long, double> Read_map_long_double()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<long, double> dictionary = new Dictionary<long, double>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_long(), _buffer.Read_double());
		}
		return dictionary;
	}

	public Dictionary<long, long> Read_map_long_long()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<long, long> dictionary = new Dictionary<long, long>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_long(), _buffer.Read_long());
		}
		return dictionary;
	}

	public Dictionary<long, string> Read_map_long_string()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<long, string> dictionary = new Dictionary<long, string>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_long(), _buffer.Read_string());
		}
		return dictionary;
	}

	public Dictionary<long, byte[]> Read_map_long_bytes()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<long, byte[]> dictionary = new Dictionary<long, byte[]>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_long(), _buffer.Read_bytes());
		}
		return dictionary;
	}

	public Dictionary<string, bool> Read_map_string_boolean()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_string(), _buffer.Read_boolean());
		}
		return dictionary;
	}

	public Dictionary<string, sbyte> Read_map_string_byte()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<string, sbyte> dictionary = new Dictionary<string, sbyte>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_string(), _buffer.Read_byte());
		}
		return dictionary;
	}

	public Dictionary<string, byte> Read_map_string_ubyte()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<string, byte> dictionary = new Dictionary<string, byte>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_string(), _buffer.Read_ubyte());
		}
		return dictionary;
	}

	public Dictionary<string, short> Read_map_string_short()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<string, short> dictionary = new Dictionary<string, short>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_string(), _buffer.Read_short());
		}
		return dictionary;
	}

	public Dictionary<string, ushort> Read_map_string_ushort()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<string, ushort> dictionary = new Dictionary<string, ushort>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_string(), _buffer.Read_ushort());
		}
		return dictionary;
	}

	public Dictionary<string, int> Read_map_string_int()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<string, int> dictionary = new Dictionary<string, int>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_string(), _buffer.Read_int());
		}
		return dictionary;
	}

	public Dictionary<string, uint> Read_map_string_uint()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<string, uint> dictionary = new Dictionary<string, uint>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_string(), _buffer.Read_uint());
		}
		return dictionary;
	}

	public Dictionary<string, float> Read_map_string_float()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<string, float> dictionary = new Dictionary<string, float>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_string(), _buffer.Read_float());
		}
		return dictionary;
	}

	public Dictionary<string, double> Read_map_string_double()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<string, double> dictionary = new Dictionary<string, double>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_string(), _buffer.Read_double());
		}
		return dictionary;
	}

	public Dictionary<string, long> Read_map_string_long()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<string, long> dictionary = new Dictionary<string, long>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_string(), _buffer.Read_long());
		}
		return dictionary;
	}

	public Dictionary<string, string> Read_map_string_string()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<string, string> dictionary = new Dictionary<string, string>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_string(), _buffer.Read_string());
		}
		return dictionary;
	}

	public Dictionary<string, byte[]> Read_map_string_bytes()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<string, byte[]> dictionary = new Dictionary<string, byte[]>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_string(), _buffer.Read_bytes());
		}
		return dictionary;
	}

	public Dictionary<byte[], bool> Read_map_bytes_boolean()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<byte[], bool> dictionary = new Dictionary<byte[], bool>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_bytes(), _buffer.Read_boolean());
		}
		return dictionary;
	}

	public Dictionary<byte[], sbyte> Read_map_bytes_byte()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<byte[], sbyte> dictionary = new Dictionary<byte[], sbyte>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_bytes(), _buffer.Read_byte());
		}
		return dictionary;
	}

	public Dictionary<byte[], byte> Read_map_bytes_ubyte()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<byte[], byte> dictionary = new Dictionary<byte[], byte>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_bytes(), _buffer.Read_ubyte());
		}
		return dictionary;
	}

	public Dictionary<byte[], short> Read_map_bytes_short()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<byte[], short> dictionary = new Dictionary<byte[], short>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_bytes(), _buffer.Read_short());
		}
		return dictionary;
	}

	public Dictionary<byte[], ushort> Read_map_bytes_ushort()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<byte[], ushort> dictionary = new Dictionary<byte[], ushort>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_bytes(), _buffer.Read_ushort());
		}
		return dictionary;
	}

	public Dictionary<byte[], int> Read_map_bytes_int()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<byte[], int> dictionary = new Dictionary<byte[], int>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_bytes(), _buffer.Read_int());
		}
		return dictionary;
	}

	public Dictionary<byte[], uint> Read_map_bytes_uint()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<byte[], uint> dictionary = new Dictionary<byte[], uint>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_bytes(), _buffer.Read_uint());
		}
		return dictionary;
	}

	public Dictionary<byte[], float> Read_map_bytes_float()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<byte[], float> dictionary = new Dictionary<byte[], float>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_bytes(), _buffer.Read_float());
		}
		return dictionary;
	}

	public Dictionary<byte[], double> Read_map_bytes_double()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<byte[], double> dictionary = new Dictionary<byte[], double>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_bytes(), _buffer.Read_double());
		}
		return dictionary;
	}

	public Dictionary<byte[], long> Read_map_bytes_long()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<byte[], long> dictionary = new Dictionary<byte[], long>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_bytes(), _buffer.Read_long());
		}
		return dictionary;
	}

	public Dictionary<byte[], string> Read_map_bytes_string()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<byte[], string> dictionary = new Dictionary<byte[], string>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_bytes(), _buffer.Read_string());
		}
		return dictionary;
	}

	public Dictionary<byte[], byte[]> Read_map_bytes_bytes()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<byte[], byte[]> dictionary = new Dictionary<byte[], byte[]>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_bytes(), _buffer.Read_bytes());
		}
		return dictionary;
	}

	public Dictionary<bool, bool> Read_map_boolean_boolean(Dictionary<bool, bool> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_boolean(), _buffer.Read_boolean());
		}
		return map;
	}

	public Dictionary<bool, sbyte> Read_map_boolean_byte(Dictionary<bool, sbyte> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_boolean(), _buffer.Read_byte());
		}
		return map;
	}

	public Dictionary<bool, byte> Read_map_boolean_ubyte(Dictionary<bool, byte> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_boolean(), _buffer.Read_ubyte());
		}
		return map;
	}

	public Dictionary<bool, short> Read_map_boolean_short(Dictionary<bool, short> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_boolean(), _buffer.Read_short());
		}
		return map;
	}

	public Dictionary<bool, ushort> Read_map_boolean_ushort(Dictionary<bool, ushort> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_boolean(), _buffer.Read_ushort());
		}
		return map;
	}

	public Dictionary<bool, int> Read_map_boolean_int(Dictionary<bool, int> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_boolean(), _buffer.Read_int());
		}
		return map;
	}

	public Dictionary<bool, uint> Read_map_boolean_uint(Dictionary<bool, uint> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_boolean(), _buffer.Read_uint());
		}
		return map;
	}

	public Dictionary<bool, float> Read_map_boolean_float(Dictionary<bool, float> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_boolean(), _buffer.Read_float());
		}
		return map;
	}

	public Dictionary<bool, double> Read_map_boolean_double(Dictionary<bool, double> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_boolean(), _buffer.Read_double());
		}
		return map;
	}

	public Dictionary<bool, long> Read_map_boolean_long(Dictionary<bool, long> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_boolean(), _buffer.Read_long());
		}
		return map;
	}

	public Dictionary<bool, string> Read_map_boolean_string(Dictionary<bool, string> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_boolean(), _buffer.Read_string());
		}
		return map;
	}

	public Dictionary<bool, byte[]> Read_map_boolean_bytes(Dictionary<bool, byte[]> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_boolean(), _buffer.Read_bytes());
		}
		return map;
	}

	public Dictionary<sbyte, bool> Read_map_byte_boolean(Dictionary<sbyte, bool> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_byte(), _buffer.Read_boolean());
		}
		return map;
	}

	public Dictionary<sbyte, sbyte> Read_map_byte_byte(Dictionary<sbyte, sbyte> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_byte(), _buffer.Read_byte());
		}
		return map;
	}

	public Dictionary<sbyte, byte> Read_map_byte_ubyte(Dictionary<sbyte, byte> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_byte(), _buffer.Read_ubyte());
		}
		return map;
	}

	public Dictionary<sbyte, short> Read_map_byte_short(Dictionary<sbyte, short> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_byte(), _buffer.Read_short());
		}
		return map;
	}

	public Dictionary<sbyte, ushort> Read_map_byte_ushort(Dictionary<sbyte, ushort> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_byte(), _buffer.Read_ushort());
		}
		return map;
	}

	public Dictionary<sbyte, int> Read_map_byte_int(Dictionary<sbyte, int> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_byte(), _buffer.Read_int());
		}
		return map;
	}

	public Dictionary<sbyte, uint> Read_map_byte_uint(Dictionary<sbyte, uint> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_byte(), _buffer.Read_uint());
		}
		return map;
	}

	public Dictionary<sbyte, float> Read_map_byte_float(Dictionary<sbyte, float> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_byte(), _buffer.Read_float());
		}
		return map;
	}

	public Dictionary<sbyte, double> Read_map_byte_double(Dictionary<sbyte, double> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_byte(), _buffer.Read_double());
		}
		return map;
	}

	public Dictionary<sbyte, long> Read_map_byte_long(Dictionary<sbyte, long> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_byte(), _buffer.Read_long());
		}
		return map;
	}

	public Dictionary<sbyte, string> Read_map_byte_string(Dictionary<sbyte, string> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_byte(), _buffer.Read_string());
		}
		return map;
	}

	public Dictionary<sbyte, byte[]> Read_map_byte_bytes(Dictionary<sbyte, byte[]> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_byte(), _buffer.Read_bytes());
		}
		return map;
	}

	public Dictionary<byte, bool> Read_map_ubyte_boolean(Dictionary<byte, bool> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_ubyte(), _buffer.Read_boolean());
		}
		return map;
	}

	public Dictionary<byte, sbyte> Read_map_ubyte_byte(Dictionary<byte, sbyte> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_ubyte(), _buffer.Read_byte());
		}
		return map;
	}

	public Dictionary<byte, byte> Read_map_ubyte_ubyte(Dictionary<byte, byte> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_ubyte(), _buffer.Read_ubyte());
		}
		return map;
	}

	public Dictionary<byte, short> Read_map_ubyte_short(Dictionary<byte, short> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_ubyte(), _buffer.Read_short());
		}
		return map;
	}

	public Dictionary<byte, ushort> Read_map_ubyte_ushort(Dictionary<byte, ushort> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_ubyte(), _buffer.Read_ushort());
		}
		return map;
	}

	public Dictionary<byte, int> Read_map_ubyte_int(Dictionary<byte, int> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_ubyte(), _buffer.Read_int());
		}
		return map;
	}

	public Dictionary<byte, uint> Read_map_ubyte_uint(Dictionary<byte, uint> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_ubyte(), _buffer.Read_uint());
		}
		return map;
	}

	public Dictionary<byte, float> Read_map_ubyte_float(Dictionary<byte, float> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_ubyte(), _buffer.Read_float());
		}
		return map;
	}

	public Dictionary<byte, double> Read_map_ubyte_double(Dictionary<byte, double> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_ubyte(), _buffer.Read_double());
		}
		return map;
	}

	public Dictionary<byte, long> Read_map_ubyte_long(Dictionary<byte, long> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_ubyte(), _buffer.Read_long());
		}
		return map;
	}

	public Dictionary<byte, string> Read_map_ubyte_string(Dictionary<byte, string> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_ubyte(), _buffer.Read_string());
		}
		return map;
	}

	public Dictionary<byte, byte[]> Read_map_ubyte_bytes(Dictionary<byte, byte[]> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_ubyte(), _buffer.Read_bytes());
		}
		return map;
	}

	public Dictionary<short, bool> Read_map_short_boolean(Dictionary<short, bool> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_short(), _buffer.Read_boolean());
		}
		return map;
	}

	public Dictionary<short, sbyte> Read_map_short_byte(Dictionary<short, sbyte> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_short(), _buffer.Read_byte());
		}
		return map;
	}

	public Dictionary<short, byte> Read_map_short_ubyte(Dictionary<short, byte> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_short(), _buffer.Read_ubyte());
		}
		return map;
	}

	public Dictionary<short, short> Read_map_short_short(Dictionary<short, short> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_short(), _buffer.Read_short());
		}
		return map;
	}

	public Dictionary<short, ushort> Read_map_short_ushort(Dictionary<short, ushort> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_short(), _buffer.Read_ushort());
		}
		return map;
	}

	public Dictionary<short, int> Read_map_short_int(Dictionary<short, int> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_short(), _buffer.Read_int());
		}
		return map;
	}

	public Dictionary<short, uint> Read_map_short_uint(Dictionary<short, uint> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_short(), _buffer.Read_uint());
		}
		return map;
	}

	public Dictionary<short, float> Read_map_short_float(Dictionary<short, float> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_short(), _buffer.Read_float());
		}
		return map;
	}

	public Dictionary<short, double> Read_map_short_double(Dictionary<short, double> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_short(), _buffer.Read_double());
		}
		return map;
	}

	public Dictionary<short, long> Read_map_short_long(Dictionary<short, long> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_short(), _buffer.Read_long());
		}
		return map;
	}

	public Dictionary<short, string> Read_map_short_string(Dictionary<short, string> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_short(), _buffer.Read_string());
		}
		return map;
	}

	public Dictionary<short, byte[]> Read_map_short_bytes(Dictionary<short, byte[]> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_short(), _buffer.Read_bytes());
		}
		return map;
	}

	public Dictionary<ushort, bool> Read_map_ushort_boolean(Dictionary<ushort, bool> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_ushort(), _buffer.Read_boolean());
		}
		return map;
	}

	public Dictionary<ushort, sbyte> Read_map_ushort_byte(Dictionary<ushort, sbyte> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_ushort(), _buffer.Read_byte());
		}
		return map;
	}

	public Dictionary<ushort, byte> Read_map_ushort_ubyte(Dictionary<ushort, byte> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_ushort(), _buffer.Read_ubyte());
		}
		return map;
	}

	public Dictionary<ushort, short> Read_map_ushort_short(Dictionary<ushort, short> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_ushort(), _buffer.Read_short());
		}
		return map;
	}

	public Dictionary<ushort, ushort> Read_map_ushort_ushort(Dictionary<ushort, ushort> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_ushort(), _buffer.Read_ushort());
		}
		return map;
	}

	public Dictionary<ushort, int> Read_map_ushort_int(Dictionary<ushort, int> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_ushort(), _buffer.Read_int());
		}
		return map;
	}

	public Dictionary<ushort, uint> Read_map_ushort_uint(Dictionary<ushort, uint> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_ushort(), _buffer.Read_uint());
		}
		return map;
	}

	public Dictionary<ushort, float> Read_map_ushort_float(Dictionary<ushort, float> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_ushort(), _buffer.Read_float());
		}
		return map;
	}

	public Dictionary<ushort, double> Read_map_ushort_double(Dictionary<ushort, double> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_ushort(), _buffer.Read_double());
		}
		return map;
	}

	public Dictionary<ushort, long> Read_map_ushort_long(Dictionary<ushort, long> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_ushort(), _buffer.Read_long());
		}
		return map;
	}

	public Dictionary<ushort, string> Read_map_ushort_string(Dictionary<ushort, string> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_ushort(), _buffer.Read_string());
		}
		return map;
	}

	public Dictionary<ushort, byte[]> Read_map_ushort_bytes(Dictionary<ushort, byte[]> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_ushort(), _buffer.Read_bytes());
		}
		return map;
	}

	public Dictionary<int, bool> Read_map_int_boolean(Dictionary<int, bool> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_int(), _buffer.Read_boolean());
		}
		return map;
	}

	public Dictionary<int, sbyte> Read_map_int_byte(Dictionary<int, sbyte> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_int(), _buffer.Read_byte());
		}
		return map;
	}

	public Dictionary<int, byte> Read_map_int_ubyte(Dictionary<int, byte> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_int(), _buffer.Read_ubyte());
		}
		return map;
	}

	public Dictionary<int, short> Read_map_int_short(Dictionary<int, short> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_int(), _buffer.Read_short());
		}
		return map;
	}

	public Dictionary<int, ushort> Read_map_int_ushort(Dictionary<int, ushort> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_int(), _buffer.Read_ushort());
		}
		return map;
	}

	public Dictionary<int, int> Read_map_int_int(Dictionary<int, int> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_int(), _buffer.Read_int());
		}
		return map;
	}

	public Dictionary<int, uint> Read_map_int_uint(Dictionary<int, uint> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_int(), _buffer.Read_uint());
		}
		return map;
	}

	public Dictionary<int, float> Read_map_int_float(Dictionary<int, float> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_int(), _buffer.Read_float());
		}
		return map;
	}

	public Dictionary<int, double> Read_map_int_double(Dictionary<int, double> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_int(), _buffer.Read_double());
		}
		return map;
	}

	public Dictionary<int, long> Read_map_int_long(Dictionary<int, long> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_int(), _buffer.Read_long());
		}
		return map;
	}

	public Dictionary<int, string> Read_map_int_string(Dictionary<int, string> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_int(), _buffer.Read_string());
		}
		return map;
	}

	public Dictionary<int, byte[]> Read_map_int_bytes(Dictionary<int, byte[]> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_int(), _buffer.Read_bytes());
		}
		return map;
	}

	public Dictionary<uint, bool> Read_map_uint_boolean(Dictionary<uint, bool> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_uint(), _buffer.Read_boolean());
		}
		return map;
	}

	public Dictionary<uint, sbyte> Read_map_uint_byte(Dictionary<uint, sbyte> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_uint(), _buffer.Read_byte());
		}
		return map;
	}

	public Dictionary<uint, byte> Read_map_uint_ubyte(Dictionary<uint, byte> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_uint(), _buffer.Read_ubyte());
		}
		return map;
	}

	public Dictionary<uint, short> Read_map_uint_short(Dictionary<uint, short> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_uint(), _buffer.Read_short());
		}
		return map;
	}

	public Dictionary<uint, ushort> Read_map_uint_ushort(Dictionary<uint, ushort> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_uint(), _buffer.Read_ushort());
		}
		return map;
	}

	public Dictionary<uint, int> Read_map_uint_int(Dictionary<uint, int> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_uint(), _buffer.Read_int());
		}
		return map;
	}

	public Dictionary<uint, uint> Read_map_uint_uint(Dictionary<uint, uint> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_uint(), _buffer.Read_uint());
		}
		return map;
	}

	public Dictionary<uint, float> Read_map_uint_float(Dictionary<uint, float> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_uint(), _buffer.Read_float());
		}
		return map;
	}

	public Dictionary<uint, double> Read_map_uint_double(Dictionary<uint, double> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_uint(), _buffer.Read_double());
		}
		return map;
	}

	public Dictionary<uint, long> Read_map_uint_long(Dictionary<uint, long> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_uint(), _buffer.Read_long());
		}
		return map;
	}

	public Dictionary<uint, string> Read_map_uint_string(Dictionary<uint, string> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_uint(), _buffer.Read_string());
		}
		return map;
	}

	public Dictionary<uint, byte[]> Read_map_uint_bytes(Dictionary<uint, byte[]> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_uint(), _buffer.Read_bytes());
		}
		return map;
	}

	public Dictionary<float, bool> Read_map_float_boolean(Dictionary<float, bool> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_float(), _buffer.Read_boolean());
		}
		return map;
	}

	public Dictionary<float, sbyte> Read_map_float_byte(Dictionary<float, sbyte> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_float(), _buffer.Read_byte());
		}
		return map;
	}

	public Dictionary<float, byte> Read_map_float_ubyte(Dictionary<float, byte> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_float(), _buffer.Read_ubyte());
		}
		return map;
	}

	public Dictionary<float, short> Read_map_float_short(Dictionary<float, short> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_float(), _buffer.Read_short());
		}
		return map;
	}

	public Dictionary<float, ushort> Read_map_float_ushort(Dictionary<float, ushort> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_float(), _buffer.Read_ushort());
		}
		return map;
	}

	public Dictionary<float, int> Read_map_float_int(Dictionary<float, int> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_float(), _buffer.Read_int());
		}
		return map;
	}

	public Dictionary<float, uint> Read_map_float_uint(Dictionary<float, uint> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_float(), _buffer.Read_uint());
		}
		return map;
	}

	public Dictionary<float, float> Read_map_float_float(Dictionary<float, float> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_float(), _buffer.Read_float());
		}
		return map;
	}

	public Dictionary<float, double> Read_map_float_double(Dictionary<float, double> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_float(), _buffer.Read_double());
		}
		return map;
	}

	public Dictionary<float, long> Read_map_float_long(Dictionary<float, long> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_float(), _buffer.Read_long());
		}
		return map;
	}

	public Dictionary<float, string> Read_map_float_string(Dictionary<float, string> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_float(), _buffer.Read_string());
		}
		return map;
	}

	public Dictionary<float, byte[]> Read_map_float_bytes(Dictionary<float, byte[]> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_float(), _buffer.Read_bytes());
		}
		return map;
	}

	public Dictionary<double, bool> Read_map_double_boolean(Dictionary<double, bool> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_double(), _buffer.Read_boolean());
		}
		return map;
	}

	public Dictionary<double, sbyte> Read_map_double_byte(Dictionary<double, sbyte> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_double(), _buffer.Read_byte());
		}
		return map;
	}

	public Dictionary<double, byte> Read_map_double_ubyte(Dictionary<double, byte> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_double(), _buffer.Read_ubyte());
		}
		return map;
	}

	public Dictionary<double, short> Read_map_double_short(Dictionary<double, short> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_double(), _buffer.Read_short());
		}
		return map;
	}

	public Dictionary<double, ushort> Read_map_double_ushort(Dictionary<double, ushort> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_double(), _buffer.Read_ushort());
		}
		return map;
	}

	public Dictionary<double, int> Read_map_double_int(Dictionary<double, int> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_double(), _buffer.Read_int());
		}
		return map;
	}

	public Dictionary<double, uint> Read_map_double_uint(Dictionary<double, uint> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_double(), _buffer.Read_uint());
		}
		return map;
	}

	public Dictionary<double, float> Read_map_double_float(Dictionary<double, float> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_double(), _buffer.Read_float());
		}
		return map;
	}

	public Dictionary<double, double> Read_map_double_double(Dictionary<double, double> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_double(), _buffer.Read_double());
		}
		return map;
	}

	public Dictionary<double, long> Read_map_double_long(Dictionary<double, long> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_double(), _buffer.Read_long());
		}
		return map;
	}

	public Dictionary<double, string> Read_map_double_string(Dictionary<double, string> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_double(), _buffer.Read_string());
		}
		return map;
	}

	public Dictionary<double, byte[]> Read_map_double_bytes(Dictionary<double, byte[]> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_double(), _buffer.Read_bytes());
		}
		return map;
	}

	public Dictionary<long, bool> Read_map_long_boolean(Dictionary<long, bool> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_long(), _buffer.Read_boolean());
		}
		return map;
	}

	public Dictionary<long, sbyte> Read_map_long_byte(Dictionary<long, sbyte> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_long(), _buffer.Read_byte());
		}
		return map;
	}

	public Dictionary<long, byte> Read_map_long_ubyte(Dictionary<long, byte> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_long(), _buffer.Read_ubyte());
		}
		return map;
	}

	public Dictionary<long, short> Read_map_long_short(Dictionary<long, short> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_long(), _buffer.Read_short());
		}
		return map;
	}

	public Dictionary<long, ushort> Read_map_long_ushort(Dictionary<long, ushort> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_long(), _buffer.Read_ushort());
		}
		return map;
	}

	public Dictionary<long, int> Read_map_long_int(Dictionary<long, int> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_long(), _buffer.Read_int());
		}
		return map;
	}

	public Dictionary<long, uint> Read_map_long_uint(Dictionary<long, uint> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_long(), _buffer.Read_uint());
		}
		return map;
	}

	public Dictionary<long, float> Read_map_long_float(Dictionary<long, float> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_long(), _buffer.Read_float());
		}
		return map;
	}

	public Dictionary<long, double> Read_map_long_double(Dictionary<long, double> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_long(), _buffer.Read_double());
		}
		return map;
	}

	public Dictionary<long, long> Read_map_long_long(Dictionary<long, long> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_long(), _buffer.Read_long());
		}
		return map;
	}

	public Dictionary<long, string> Read_map_long_string(Dictionary<long, string> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_long(), _buffer.Read_string());
		}
		return map;
	}

	public Dictionary<long, byte[]> Read_map_long_bytes(Dictionary<long, byte[]> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_long(), _buffer.Read_bytes());
		}
		return map;
	}

	public Dictionary<string, bool> Read_map_string_boolean(Dictionary<string, bool> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_string(), _buffer.Read_boolean());
		}
		return map;
	}

	public Dictionary<string, sbyte> Read_map_string_byte(Dictionary<string, sbyte> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_string(), _buffer.Read_byte());
		}
		return map;
	}

	public Dictionary<string, byte> Read_map_string_ubyte(Dictionary<string, byte> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_string(), _buffer.Read_ubyte());
		}
		return map;
	}

	public Dictionary<string, short> Read_map_string_short(Dictionary<string, short> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_string(), _buffer.Read_short());
		}
		return map;
	}

	public Dictionary<string, ushort> Read_map_string_ushort(Dictionary<string, ushort> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_string(), _buffer.Read_ushort());
		}
		return map;
	}

	public Dictionary<string, int> Read_map_string_int(Dictionary<string, int> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_string(), _buffer.Read_int());
		}
		return map;
	}

	public Dictionary<string, uint> Read_map_string_uint(Dictionary<string, uint> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_string(), _buffer.Read_uint());
		}
		return map;
	}

	public Dictionary<string, float> Read_map_string_float(Dictionary<string, float> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_string(), _buffer.Read_float());
		}
		return map;
	}

	public Dictionary<string, double> Read_map_string_double(Dictionary<string, double> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_string(), _buffer.Read_double());
		}
		return map;
	}

	public Dictionary<string, long> Read_map_string_long(Dictionary<string, long> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_string(), _buffer.Read_long());
		}
		return map;
	}

	public Dictionary<string, string> Read_map_string_string(Dictionary<string, string> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_string(), _buffer.Read_string());
		}
		return map;
	}

	public Dictionary<string, byte[]> Read_map_string_bytes(Dictionary<string, byte[]> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_string(), _buffer.Read_bytes());
		}
		return map;
	}

	public Dictionary<byte[], bool> Read_map_bytes_boolean(Dictionary<byte[], bool> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_bytes(), _buffer.Read_boolean());
		}
		return map;
	}

	public Dictionary<byte[], sbyte> Read_map_bytes_byte(Dictionary<byte[], sbyte> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_bytes(), _buffer.Read_byte());
		}
		return map;
	}

	public Dictionary<byte[], byte> Read_map_bytes_ubyte(Dictionary<byte[], byte> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_bytes(), _buffer.Read_ubyte());
		}
		return map;
	}

	public Dictionary<byte[], short> Read_map_bytes_short(Dictionary<byte[], short> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_bytes(), _buffer.Read_short());
		}
		return map;
	}

	public Dictionary<byte[], ushort> Read_map_bytes_ushort(Dictionary<byte[], ushort> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_bytes(), _buffer.Read_ushort());
		}
		return map;
	}

	public Dictionary<byte[], int> Read_map_bytes_int(Dictionary<byte[], int> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_bytes(), _buffer.Read_int());
		}
		return map;
	}

	public Dictionary<byte[], uint> Read_map_bytes_uint(Dictionary<byte[], uint> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_bytes(), _buffer.Read_uint());
		}
		return map;
	}

	public Dictionary<byte[], float> Read_map_bytes_float(Dictionary<byte[], float> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_bytes(), _buffer.Read_float());
		}
		return map;
	}

	public Dictionary<byte[], double> Read_map_bytes_double(Dictionary<byte[], double> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_bytes(), _buffer.Read_double());
		}
		return map;
	}

	public Dictionary<byte[], long> Read_map_bytes_long(Dictionary<byte[], long> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_bytes(), _buffer.Read_long());
		}
		return map;
	}

	public Dictionary<byte[], string> Read_map_bytes_string(Dictionary<byte[], string> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_bytes(), _buffer.Read_string());
		}
		return map;
	}

	public Dictionary<byte[], byte[]> Read_map_bytes_bytes(Dictionary<byte[], byte[]> map)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_bytes(), _buffer.Read_bytes());
		}
		return map;
	}

	public List<bool> Read_list_boolean()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 224)
		{
			throw new Exception("can't convert to list");
		}
		uint num = _buffer.ReadSize(b);
		List<bool> list = new List<bool>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			list.Add(_buffer.Read_boolean());
		}
		return list;
	}

	public List<sbyte> Read_list_byte()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 224)
		{
			throw new Exception("can't convert to list");
		}
		uint num = _buffer.ReadSize(b);
		List<sbyte> list = new List<sbyte>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			list.Add(_buffer.Read_byte());
		}
		return list;
	}

	public List<byte> Read_list_ubyte()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 224)
		{
			throw new Exception("can't convert to list");
		}
		uint num = _buffer.ReadSize(b);
		List<byte> list = new List<byte>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			list.Add(_buffer.Read_ubyte());
		}
		return list;
	}

	public List<short> Read_list_short()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 224)
		{
			throw new Exception("can't convert to list");
		}
		uint num = _buffer.ReadSize(b);
		List<short> list = new List<short>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			list.Add(_buffer.Read_short());
		}
		return list;
	}

	public List<ushort> Read_list_ushort()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 224)
		{
			throw new Exception("can't convert to list");
		}
		uint num = _buffer.ReadSize(b);
		List<ushort> list = new List<ushort>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			list.Add(_buffer.Read_ushort());
		}
		return list;
	}

	public List<int> Read_list_int()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 224)
		{
			throw new Exception("can't convert to list");
		}
		uint num = _buffer.ReadSize(b);
		List<int> list = new List<int>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			list.Add(_buffer.Read_int());
		}
		return list;
	}

	public List<uint> Read_list_uint()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 224)
		{
			throw new Exception("can't convert to list");
		}
		uint num = _buffer.ReadSize(b);
		List<uint> list = new List<uint>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			list.Add(_buffer.Read_uint());
		}
		return list;
	}

	public List<float> Read_list_float()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 224)
		{
			throw new Exception("can't convert to list");
		}
		uint num = _buffer.ReadSize(b);
		List<float> list = new List<float>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			list.Add(_buffer.Read_float());
		}
		return list;
	}

	public List<double> Read_list_double()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 224)
		{
			throw new Exception("can't convert to list");
		}
		uint num = _buffer.ReadSize(b);
		List<double> list = new List<double>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			list.Add(_buffer.Read_double());
		}
		return list;
	}

	public List<long> Read_list_long()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 224)
		{
			throw new Exception("can't convert to list");
		}
		uint num = _buffer.ReadSize(b);
		List<long> list = new List<long>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			list.Add(_buffer.Read_long());
		}
		return list;
	}

	public List<string> Read_list_string()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 224)
		{
			throw new Exception("can't convert to list");
		}
		uint num = _buffer.ReadSize(b);
		List<string> list = new List<string>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			list.Add(_buffer.Read_string());
		}
		return list;
	}

	public List<byte[]> Read_list_bytes()
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 224)
		{
			throw new Exception("can't convert to list");
		}
		uint num = _buffer.ReadSize(b);
		List<byte[]> list = new List<byte[]>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			list.Add(_buffer.Read_bytes());
		}
		return list;
	}

	public List<bool> Read_list_boolean(List<bool> list)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 224)
		{
			throw new Exception("can't convert to list");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			list.Add(_buffer.Read_boolean());
		}
		return list;
	}

	public List<sbyte> Read_list_byte(List<sbyte> list)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 224)
		{
			throw new Exception("can't convert to list");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			list.Add(_buffer.Read_byte());
		}
		return list;
	}

	public List<byte> Read_list_ubyte(List<byte> list)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 224)
		{
			throw new Exception("can't convert to list");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			list.Add(_buffer.Read_ubyte());
		}
		return list;
	}

	public List<short> Read_list_short(List<short> list)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 224)
		{
			throw new Exception("can't convert to list");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			list.Add(_buffer.Read_short());
		}
		return list;
	}

	public List<ushort> Read_list_ushort(List<ushort> list)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 224)
		{
			throw new Exception("can't convert to list");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			list.Add(_buffer.Read_ushort());
		}
		return list;
	}

	public List<int> Read_list_int(List<int> list)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 224)
		{
			throw new Exception("can't convert to list");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			list.Add(_buffer.Read_int());
		}
		return list;
	}

	public List<uint> Read_list_uint(List<uint> list)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 224)
		{
			throw new Exception("can't convert to list");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			list.Add(_buffer.Read_uint());
		}
		return list;
	}

	public List<float> Read_list_float(List<float> list)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 224)
		{
			throw new Exception("can't convert to list");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			list.Add(_buffer.Read_float());
		}
		return list;
	}

	public List<double> Read_list_double(List<double> list)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 224)
		{
			throw new Exception("can't convert to list");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			list.Add(_buffer.Read_double());
		}
		return list;
	}

	public List<long> Read_list_long(List<long> list)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 224)
		{
			throw new Exception("can't convert to list");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			list.Add(_buffer.Read_long());
		}
		return list;
	}

	public List<string> Read_list_string(List<string> list)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 224)
		{
			throw new Exception("can't convert to list");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			list.Add(_buffer.Read_string());
		}
		return list;
	}

	public List<byte[]> Read_list_bytes(List<byte[]> list)
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 224)
		{
			throw new Exception("can't convert to list");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			list.Add(_buffer.Read_bytes());
		}
		return list;
	}

	public Dictionary<bool, V> Read_map_boolean_pod<V>(Func<V> factory) where V : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<bool, V> dictionary = new Dictionary<bool, V>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_boolean(), Read_pod(factory));
		}
		return dictionary;
	}

	public Dictionary<sbyte, V> Read_map_byte_pod<V>(Func<V> factory) where V : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<sbyte, V> dictionary = new Dictionary<sbyte, V>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_byte(), Read_pod(factory));
		}
		return dictionary;
	}

	public Dictionary<byte, V> Read_map_ubyte_pod<V>(Func<V> factory) where V : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<byte, V> dictionary = new Dictionary<byte, V>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_ubyte(), Read_pod(factory));
		}
		return dictionary;
	}

	public Dictionary<short, V> Read_map_short_pod<V>(Func<V> factory) where V : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<short, V> dictionary = new Dictionary<short, V>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_short(), Read_pod(factory));
		}
		return dictionary;
	}

	public Dictionary<ushort, V> Read_map_ushort_pod<V>(Func<V> factory) where V : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<ushort, V> dictionary = new Dictionary<ushort, V>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_ushort(), Read_pod(factory));
		}
		return dictionary;
	}

	public Dictionary<int, V> Read_map_int_pod<V>(Func<V> factory) where V : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<int, V> dictionary = new Dictionary<int, V>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_int(), Read_pod(factory));
		}
		return dictionary;
	}

	public Dictionary<uint, V> Read_map_uint_pod<V>(Func<V> factory) where V : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<uint, V> dictionary = new Dictionary<uint, V>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_uint(), Read_pod(factory));
		}
		return dictionary;
	}

	public Dictionary<float, V> Read_map_float_pod<V>(Func<V> factory) where V : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<float, V> dictionary = new Dictionary<float, V>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_float(), Read_pod(factory));
		}
		return dictionary;
	}

	public Dictionary<double, V> Read_map_double_pod<V>(Func<V> factory) where V : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<double, V> dictionary = new Dictionary<double, V>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_double(), Read_pod(factory));
		}
		return dictionary;
	}

	public Dictionary<long, V> Read_map_long_pod<V>(Func<V> factory) where V : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<long, V> dictionary = new Dictionary<long, V>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_long(), Read_pod(factory));
		}
		return dictionary;
	}

	public Dictionary<string, V> Read_map_string_pod<V>(Func<V> factory) where V : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<string, V> dictionary = new Dictionary<string, V>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_string(), Read_pod(factory));
		}
		return dictionary;
	}

	public Dictionary<byte[], V> Read_map_bytes_pod<V>(Func<V> factory) where V : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<byte[], V> dictionary = new Dictionary<byte[], V>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(_buffer.Read_bytes(), Read_pod(factory));
		}
		return dictionary;
	}

	public Dictionary<bool, V> Read_map_boolean_pod<V>(Dictionary<bool, V> map, Func<V> factory) where V : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_boolean(), Read_pod(factory));
		}
		return map;
	}

	public Dictionary<sbyte, V> Read_map_byte_pod<V>(Dictionary<sbyte, V> map, Func<V> factory) where V : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_byte(), Read_pod(factory));
		}
		return map;
	}

	public Dictionary<byte, V> Read_map_ubyte_pod<V>(Dictionary<byte, V> map, Func<V> factory) where V : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_ubyte(), Read_pod(factory));
		}
		return map;
	}

	public Dictionary<short, V> Read_map_short_pod<V>(Dictionary<short, V> map, Func<V> factory) where V : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_short(), Read_pod(factory));
		}
		return map;
	}

	public Dictionary<ushort, V> Read_map_ushort_pod<V>(Dictionary<ushort, V> map, Func<V> factory) where V : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_ushort(), Read_pod(factory));
		}
		return map;
	}

	public Dictionary<int, V> Read_map_int_pod<V>(Dictionary<int, V> map, Func<V> factory) where V : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_int(), Read_pod(factory));
		}
		return map;
	}

	public Dictionary<uint, V> Read_map_uint_pod<V>(Dictionary<uint, V> map, Func<V> factory) where V : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_uint(), Read_pod(factory));
		}
		return map;
	}

	public Dictionary<float, V> Read_map_float_pod<V>(Dictionary<float, V> map, Func<V> factory) where V : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_float(), Read_pod(factory));
		}
		return map;
	}

	public Dictionary<double, V> Read_map_double_pod<V>(Dictionary<double, V> map, Func<V> factory) where V : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_double(), Read_pod(factory));
		}
		return map;
	}

	public Dictionary<long, V> Read_map_long_pod<V>(Dictionary<long, V> map, Func<V> factory) where V : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_long(), Read_pod(factory));
		}
		return map;
	}

	public Dictionary<string, V> Read_map_string_pod<V>(Dictionary<string, V> map, Func<V> factory) where V : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_string(), Read_pod(factory));
		}
		return map;
	}

	public Dictionary<byte[], V> Read_map_bytes_pod<V>(Dictionary<byte[], V> map, Func<V> factory) where V : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(_buffer.Read_bytes(), Read_pod(factory));
		}
		return map;
	}

	public Dictionary<K, bool> Read_map_pod_boolean<K>(Func<K> factory) where K : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<K, bool> dictionary = new Dictionary<K, bool>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(Read_pod(factory), _buffer.Read_boolean());
		}
		return dictionary;
	}

	public Dictionary<K, sbyte> Read_map_pod_byte<K>(Func<K> factory) where K : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<K, sbyte> dictionary = new Dictionary<K, sbyte>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(Read_pod(factory), _buffer.Read_byte());
		}
		return dictionary;
	}

	public Dictionary<K, byte> Read_map_pod_ubyte<K>(Func<K> factory) where K : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<K, byte> dictionary = new Dictionary<K, byte>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(Read_pod(factory), _buffer.Read_ubyte());
		}
		return dictionary;
	}

	public Dictionary<K, short> Read_map_pod_short<K>(Func<K> factory) where K : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<K, short> dictionary = new Dictionary<K, short>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(Read_pod(factory), _buffer.Read_short());
		}
		return dictionary;
	}

	public Dictionary<K, ushort> Read_map_pod_ushort<K>(Func<K> factory) where K : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<K, ushort> dictionary = new Dictionary<K, ushort>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(Read_pod(factory), _buffer.Read_ushort());
		}
		return dictionary;
	}

	public Dictionary<K, int> Read_map_pod_int<K>(Func<K> factory) where K : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<K, int> dictionary = new Dictionary<K, int>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(Read_pod(factory), _buffer.Read_int());
		}
		return dictionary;
	}

	public Dictionary<K, uint> Read_map_pod_uint<K>(Func<K> factory) where K : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<K, uint> dictionary = new Dictionary<K, uint>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(Read_pod(factory), _buffer.Read_uint());
		}
		return dictionary;
	}

	public Dictionary<K, float> Read_map_pod_float<K>(Func<K> factory) where K : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<K, float> dictionary = new Dictionary<K, float>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(Read_pod(factory), _buffer.Read_float());
		}
		return dictionary;
	}

	public Dictionary<K, double> Read_map_pod_double<K>(Func<K> factory) where K : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<K, double> dictionary = new Dictionary<K, double>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(Read_pod(factory), _buffer.Read_double());
		}
		return dictionary;
	}

	public Dictionary<K, long> Read_map_pod_long<K>(Func<K> factory) where K : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<K, long> dictionary = new Dictionary<K, long>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(Read_pod(factory), _buffer.Read_long());
		}
		return dictionary;
	}

	public Dictionary<K, string> Read_map_pod_string<K>(Func<K> factory) where K : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<K, string> dictionary = new Dictionary<K, string>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(Read_pod(factory), _buffer.Read_string());
		}
		return dictionary;
	}

	public Dictionary<K, byte[]> Read_map_pod_bytes<K>(Func<K> factory) where K : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		Dictionary<K, byte[]> dictionary = new Dictionary<K, byte[]>((int)num);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			dictionary.Add(Read_pod(factory), _buffer.Read_bytes());
		}
		return dictionary;
	}

	public Dictionary<K, bool> Read_map_pod_boolean<K>(Dictionary<K, bool> map, Func<K> factory) where K : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(Read_pod(factory), _buffer.Read_boolean());
		}
		return map;
	}

	public Dictionary<K, sbyte> Read_map_pod_byte<K>(Dictionary<K, sbyte> map, Func<K> factory) where K : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(Read_pod(factory), _buffer.Read_byte());
		}
		return map;
	}

	public Dictionary<K, byte> Read_map_pod_ubyte<K>(Dictionary<K, byte> map, Func<K> factory) where K : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(Read_pod(factory), _buffer.Read_ubyte());
		}
		return map;
	}

	public Dictionary<K, short> Read_map_pod_short<K>(Dictionary<K, short> map, Func<K> factory) where K : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(Read_pod(factory), _buffer.Read_short());
		}
		return map;
	}

	public Dictionary<K, ushort> Read_map_pod_ushort<K>(Dictionary<K, ushort> map, Func<K> factory) where K : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(Read_pod(factory), _buffer.Read_ushort());
		}
		return map;
	}

	public Dictionary<K, int> Read_map_pod_int<K>(Dictionary<K, int> map, Func<K> factory) where K : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(Read_pod(factory), _buffer.Read_int());
		}
		return map;
	}

	public Dictionary<K, uint> Read_map_pod_uint<K>(Dictionary<K, uint> map, Func<K> factory) where K : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(Read_pod(factory), _buffer.Read_uint());
		}
		return map;
	}

	public Dictionary<K, float> Read_map_pod_float<K>(Dictionary<K, float> map, Func<K> factory) where K : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(Read_pod(factory), _buffer.Read_float());
		}
		return map;
	}

	public Dictionary<K, double> Read_map_pod_double<K>(Dictionary<K, double> map, Func<K> factory) where K : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(Read_pod(factory), _buffer.Read_double());
		}
		return map;
	}

	public Dictionary<K, long> Read_map_pod_long<K>(Dictionary<K, long> map, Func<K> factory) where K : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(Read_pod(factory), _buffer.Read_long());
		}
		return map;
	}

	public Dictionary<K, string> Read_map_pod_string<K>(Dictionary<K, string> map, Func<K> factory) where K : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(Read_pod(factory), _buffer.Read_string());
		}
		return map;
	}

	public Dictionary<K, byte[]> Read_map_pod_bytes<K>(Dictionary<K, byte[]> map, Func<K> factory) where K : IPOD
	{
		byte b = _buffer.Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 208)
		{
			throw new Exception("can't convert to map");
		}
		uint num = _buffer.ReadSize(b);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			map.Add(Read_pod(factory), _buffer.Read_bytes());
		}
		return map;
	}
}
