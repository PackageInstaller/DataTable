using System;
using System.Net;
using System.Text;

namespace FlyingWormConsole3.LiteNetLib.Utils;

public class NetDataReader
{
	protected byte[] _data;

	protected int _position;

	protected int _dataSize;

	private int _offset;

	public byte[] RawData => _data;

	public int RawDataSize => _dataSize;

	public int UserDataOffset => _offset;

	public int UserDataSize => _dataSize - _offset;

	public bool IsNull => _data == null;

	public int Position => _position;

	public bool EndOfData => _position == _dataSize;

	public int AvailableBytes => _dataSize - _position;

	public void SkipBytes(int _1)
	{
		_position += _1;
	}

	public void SetSource(NetDataWriter _1)
	{
		_data = _1.Data;
		_position = 0;
		_offset = 0;
		_dataSize = _1.Length;
	}

	public void SetSource(byte[] _1)
	{
		_data = _1;
		_position = 0;
		_offset = 0;
		_dataSize = _1.Length;
	}

	public void SetSource(byte[] _1, int _1)
	{
		_data = _1;
		_position = _1;
		_offset = _1;
		_dataSize = _1.Length;
	}

	public void SetSource(byte[] _1, int _1, int _1)
	{
		_data = _1;
		_position = _1;
		_offset = _1;
		_dataSize = _1;
	}

	public NetDataReader()
	{
	}

	public NetDataReader(NetDataWriter _1)
	{
		SetSource(_1);
	}

	public NetDataReader(byte[] _1)
	{
		SetSource(_1);
	}

	public NetDataReader(byte[] _1, int _1)
	{
		SetSource(_1, _1);
	}

	public NetDataReader(byte[] _1, int _1, int _1)
	{
		SetSource(_1, _1, _1);
	}

	public IPEndPoint GetNetEndPoint()
	{
		string text = GetString(1000);
		int num = GetInt();
		return NetUtils.MakeEndPoint(text, num);
	}

	public byte GetByte()
	{
		byte result = _data[_position];
		_position++;
		return result;
	}

	public sbyte GetSByte()
	{
		sbyte result = (sbyte)_data[_position];
		_position++;
		return result;
	}

	public bool[] GetBoolArray()
	{
		ushort num = BitConverter.ToUInt16(_data, _position);
		_position += 2;
		bool[] array = new bool[num];
		Buffer.BlockCopy(_data, _position, array, 0, num);
		_position += num;
		return array;
	}

	public ushort[] GetUShortArray()
	{
		ushort num = BitConverter.ToUInt16(_data, _position);
		_position += 2;
		ushort[] array = new ushort[num];
		Buffer.BlockCopy(_data, _position, array, 0, num * 2);
		_position += num * 2;
		return array;
	}

	public short[] GetShortArray()
	{
		ushort num = BitConverter.ToUInt16(_data, _position);
		_position += 2;
		short[] array = new short[num];
		Buffer.BlockCopy(_data, _position, array, 0, num * 2);
		_position += num * 2;
		return array;
	}

	public long[] GetLongArray()
	{
		ushort num = BitConverter.ToUInt16(_data, _position);
		_position += 2;
		long[] array = new long[num];
		Buffer.BlockCopy(_data, _position, array, 0, num * 8);
		_position += num * 8;
		return array;
	}

	public ulong[] GetULongArray()
	{
		ushort num = BitConverter.ToUInt16(_data, _position);
		_position += 2;
		ulong[] array = new ulong[num];
		Buffer.BlockCopy(_data, _position, array, 0, num * 8);
		_position += num * 8;
		return array;
	}

	public int[] GetIntArray()
	{
		ushort num = BitConverter.ToUInt16(_data, _position);
		_position += 2;
		int[] array = new int[num];
		Buffer.BlockCopy(_data, _position, array, 0, num * 4);
		_position += num * 4;
		return array;
	}

	public uint[] GetUIntArray()
	{
		ushort num = BitConverter.ToUInt16(_data, _position);
		_position += 2;
		uint[] array = new uint[num];
		Buffer.BlockCopy(_data, _position, array, 0, num * 4);
		_position += num * 4;
		return array;
	}

	public float[] GetFloatArray()
	{
		ushort num = BitConverter.ToUInt16(_data, _position);
		_position += 2;
		float[] array = new float[num];
		Buffer.BlockCopy(_data, _position, array, 0, num * 4);
		_position += num * 4;
		return array;
	}

	public double[] GetDoubleArray()
	{
		ushort num = BitConverter.ToUInt16(_data, _position);
		_position += 2;
		double[] array = new double[num];
		Buffer.BlockCopy(_data, _position, array, 0, num * 8);
		_position += num * 8;
		return array;
	}

	public string[] GetStringArray()
	{
		ushort num = BitConverter.ToUInt16(_data, _position);
		_position += 2;
		string[] array = new string[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = GetString();
		}
		return array;
	}

	public string[] GetStringArray(int _1)
	{
		ushort num = BitConverter.ToUInt16(_data, _position);
		_position += 2;
		string[] array = new string[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = GetString(_1);
		}
		return array;
	}

	public bool GetBool()
	{
		bool result = _data[_position] > 0;
		_position++;
		return result;
	}

	public char GetChar()
	{
		char result = BitConverter.ToChar(_data, _position);
		_position += 2;
		return result;
	}

	public ushort GetUShort()
	{
		ushort result = BitConverter.ToUInt16(_data, _position);
		_position += 2;
		return result;
	}

	public short GetShort()
	{
		short result = BitConverter.ToInt16(_data, _position);
		_position += 2;
		return result;
	}

	public long GetLong()
	{
		long result = BitConverter.ToInt64(_data, _position);
		_position += 8;
		return result;
	}

	public ulong GetULong()
	{
		ulong result = BitConverter.ToUInt64(_data, _position);
		_position += 8;
		return result;
	}

	public int GetInt()
	{
		int result = BitConverter.ToInt32(_data, _position);
		_position += 4;
		return result;
	}

	public uint GetUInt()
	{
		uint result = BitConverter.ToUInt32(_data, _position);
		_position += 4;
		return result;
	}

	public float GetFloat()
	{
		float result = BitConverter.ToSingle(_data, _position);
		_position += 4;
		return result;
	}

	public double GetDouble()
	{
		double result = BitConverter.ToDouble(_data, _position);
		_position += 8;
		return result;
	}

	public string GetString(int _1)
	{
		int num = GetInt();
		if (num <= 0 || num > _1 * 2)
		{
			return string.Empty;
		}
		if (Encoding.UTF8.GetCharCount(_data, _position, num) > _1)
		{
			return string.Empty;
		}
		string result = Encoding.UTF8.GetString(_data, _position, num);
		_position += num;
		return result;
	}

	public string GetString()
	{
		int num = GetInt();
		if (num <= 0)
		{
			return string.Empty;
		}
		string result = Encoding.UTF8.GetString(_data, _position, num);
		_position += num;
		return result;
	}

	public ArraySegment<byte> GetRemainingBytesSegment()
	{
		ArraySegment<byte> result = new ArraySegment<byte>(_data, _position, AvailableBytes);
		_position = _data.Length;
		return result;
	}

	public T Get<T>() where T : INetSerializable, new()
	{
		T result = new T();
		result.Deserialize(this);
		return result;
	}

	public byte[] GetRemainingBytes()
	{
		byte[] array = new byte[AvailableBytes];
		Buffer.BlockCopy(_data, _position, array, 0, AvailableBytes);
		_position = _data.Length;
		return array;
	}

	public void GetBytes(byte[] _1, int _1, int _1)
	{
		Buffer.BlockCopy(_data, _position, _1, _1, _1);
		_position += _1;
	}

	public void GetBytes(byte[] _1, int _1)
	{
		Buffer.BlockCopy(_data, _position, _1, 0, _1);
		_position += _1;
	}

	public sbyte[] GetSBytesWithLength()
	{
		int num = GetInt();
		sbyte[] array = new sbyte[num];
		Buffer.BlockCopy(_data, _position, array, 0, num);
		_position += num;
		return array;
	}

	public byte[] GetBytesWithLength()
	{
		int num = GetInt();
		byte[] array = new byte[num];
		Buffer.BlockCopy(_data, _position, array, 0, num);
		_position += num;
		return array;
	}

	public byte PeekByte()
	{
		return _data[_position];
	}

	public sbyte PeekSByte()
	{
		return (sbyte)_data[_position];
	}

	public bool PeekBool()
	{
		return _data[_position] > 0;
	}

	public char PeekChar()
	{
		return BitConverter.ToChar(_data, _position);
	}

	public ushort PeekUShort()
	{
		return BitConverter.ToUInt16(_data, _position);
	}

	public short PeekShort()
	{
		return BitConverter.ToInt16(_data, _position);
	}

	public long PeekLong()
	{
		return BitConverter.ToInt64(_data, _position);
	}

	public ulong PeekULong()
	{
		return BitConverter.ToUInt64(_data, _position);
	}

	public int PeekInt()
	{
		return BitConverter.ToInt32(_data, _position);
	}

	public uint PeekUInt()
	{
		return BitConverter.ToUInt32(_data, _position);
	}

	public float PeekFloat()
	{
		return BitConverter.ToSingle(_data, _position);
	}

	public double PeekDouble()
	{
		return BitConverter.ToDouble(_data, _position);
	}

	public string PeekString(int _1)
	{
		int num = BitConverter.ToInt32(_data, _position);
		if (num <= 0 || num > _1 * 2)
		{
			return string.Empty;
		}
		if (Encoding.UTF8.GetCharCount(_data, _position + 4, num) > _1)
		{
			return string.Empty;
		}
		return Encoding.UTF8.GetString(_data, _position + 4, num);
	}

	public string PeekString()
	{
		int num = BitConverter.ToInt32(_data, _position);
		if (num <= 0)
		{
			return string.Empty;
		}
		return Encoding.UTF8.GetString(_data, _position + 4, num);
	}

	public bool TryGetByte(out byte _1)
	{
		if (AvailableBytes >= 1)
		{
			_1 = GetByte();
			return true;
		}
		_1 = 0;
		return false;
	}

	public bool TryGetSByte(out sbyte _1)
	{
		if (AvailableBytes >= 1)
		{
			_1 = GetSByte();
			return true;
		}
		_1 = 0;
		return false;
	}

	public bool TryGetBool(out bool _1)
	{
		if (AvailableBytes >= 1)
		{
			_1 = GetBool();
			return true;
		}
		_1 = false;
		return false;
	}

	public bool TryGetChar(out char _1)
	{
		if (AvailableBytes >= 2)
		{
			_1 = GetChar();
			return true;
		}
		_1 = '\0';
		return false;
	}

	public bool TryGetShort(out short _1)
	{
		if (AvailableBytes >= 2)
		{
			_1 = GetShort();
			return true;
		}
		_1 = 0;
		return false;
	}

	public bool TryGetUShort(out ushort _1)
	{
		if (AvailableBytes >= 2)
		{
			_1 = GetUShort();
			return true;
		}
		_1 = 0;
		return false;
	}

	public bool TryGetInt(out int _1)
	{
		if (AvailableBytes >= 4)
		{
			_1 = GetInt();
			return true;
		}
		_1 = 0;
		return false;
	}

	public bool TryGetUInt(out uint _1)
	{
		if (AvailableBytes >= 4)
		{
			_1 = GetUInt();
			return true;
		}
		_1 = 0u;
		return false;
	}

	public bool TryGetLong(out long _1)
	{
		if (AvailableBytes >= 8)
		{
			_1 = GetLong();
			return true;
		}
		_1 = 0L;
		return false;
	}

	public bool TryGetULong(out ulong _1)
	{
		if (AvailableBytes >= 8)
		{
			_1 = GetULong();
			return true;
		}
		_1 = 0uL;
		return false;
	}

	public bool TryGetFloat(out float _1)
	{
		if (AvailableBytes >= 4)
		{
			_1 = GetFloat();
			return true;
		}
		_1 = 0f;
		return false;
	}

	public bool TryGetDouble(out double _1)
	{
		if (AvailableBytes >= 8)
		{
			_1 = GetDouble();
			return true;
		}
		_1 = 0.0;
		return false;
	}

	public bool TryGetString(out string _1)
	{
		if (AvailableBytes >= 4)
		{
			int num = PeekInt();
			if (AvailableBytes >= num + 4)
			{
				_1 = GetString();
				return true;
			}
		}
		_1 = null;
		return false;
	}

	public bool TryGetStringArray(out string[] _1)
	{
		if (!TryGetUShort(out var _2))
		{
			_1 = null;
			return false;
		}
		_1 = new string[_2];
		for (int i = 0; i < _2; i++)
		{
			if (!TryGetString(out _1[i]))
			{
				_1 = null;
				return false;
			}
		}
		return true;
	}

	public bool TryGetBytesWithLength(out byte[] _1)
	{
		if (AvailableBytes >= 4)
		{
			int num = PeekInt();
			if (num >= 0 && AvailableBytes >= num + 4)
			{
				_1 = GetBytesWithLength();
				return true;
			}
		}
		_1 = null;
		return false;
	}

	public void Clear()
	{
		_position = 0;
		_dataSize = 0;
		_data = null;
	}
}
