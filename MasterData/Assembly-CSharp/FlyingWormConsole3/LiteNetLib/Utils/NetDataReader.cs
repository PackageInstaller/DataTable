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

	public void SkipBytes(int p1)
	{
		_position += p1;
	}

	public void SetSource(NetDataWriter p1)
	{
		_data = p1.Data;
		_position = 0;
		_offset = 0;
		_dataSize = p1.Length;
	}

	public void SetSource(byte[] p1)
	{
		_data = p1;
		_position = 0;
		_offset = 0;
		_dataSize = p1.Length;
	}

	public void SetSource(byte[] p1, int p2)
	{
		_data = p1;
		_position = p2;
		_offset = p2;
		_dataSize = p1.Length;
	}

	public void SetSource(byte[] p1, int p2, int p3)
	{
		_data = p1;
		_position = p2;
		_offset = p2;
		_dataSize = p3;
	}

	public NetDataReader()
	{
	}

	public NetDataReader(NetDataWriter p1)
	{
		SetSource(p1);
	}

	public NetDataReader(byte[] p1)
	{
		SetSource(p1);
	}

	public NetDataReader(byte[] p1, int p2)
	{
		SetSource(p1, p2);
	}

	public NetDataReader(byte[] p1, int p2, int p3)
	{
		SetSource(p1, p2, p3);
	}

	public IPEndPoint GetNetEndPoint()
	{
		string p = GetString(1000);
		int p2 = GetInt();
		return NetUtils.MakeEndPoint(p, p2);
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

	public string[] GetStringArray(int p1)
	{
		ushort num = BitConverter.ToUInt16(_data, _position);
		_position += 2;
		string[] array = new string[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = GetString(p1);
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

	public string GetString(int p1)
	{
		int num = GetInt();
		if (num <= 0 || num > p1 * 2)
		{
			return string.Empty;
		}
		if (Encoding.UTF8.GetCharCount(_data, _position, num) > p1)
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

	public void GetBytes(byte[] p1, int p2, int p3)
	{
		Buffer.BlockCopy(_data, _position, p1, p2, p3);
		_position += p3;
	}

	public void GetBytes(byte[] p1, int p2)
	{
		Buffer.BlockCopy(_data, _position, p1, 0, p2);
		_position += p2;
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

	public string PeekString(int p1)
	{
		int num = BitConverter.ToInt32(_data, _position);
		if (num <= 0 || num > p1 * 2)
		{
			return string.Empty;
		}
		if (Encoding.UTF8.GetCharCount(_data, _position + 4, num) > p1)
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

	public bool TryGetByte(out byte p1)
	{
		if (AvailableBytes >= 1)
		{
			p1 = GetByte();
			return true;
		}
		p1 = 0;
		return false;
	}

	public bool TryGetSByte(out sbyte p1)
	{
		if (AvailableBytes >= 1)
		{
			p1 = GetSByte();
			return true;
		}
		p1 = 0;
		return false;
	}

	public bool TryGetBool(out bool p1)
	{
		if (AvailableBytes >= 1)
		{
			p1 = GetBool();
			return true;
		}
		p1 = false;
		return false;
	}

	public bool TryGetChar(out char p1)
	{
		if (AvailableBytes >= 2)
		{
			p1 = GetChar();
			return true;
		}
		p1 = '\0';
		return false;
	}

	public bool TryGetShort(out short p1)
	{
		if (AvailableBytes >= 2)
		{
			p1 = GetShort();
			return true;
		}
		p1 = 0;
		return false;
	}

	public bool TryGetUShort(out ushort p1)
	{
		if (AvailableBytes >= 2)
		{
			p1 = GetUShort();
			return true;
		}
		p1 = 0;
		return false;
	}

	public bool TryGetInt(out int p1)
	{
		if (AvailableBytes >= 4)
		{
			p1 = GetInt();
			return true;
		}
		p1 = 0;
		return false;
	}

	public bool TryGetUInt(out uint p1)
	{
		if (AvailableBytes >= 4)
		{
			p1 = GetUInt();
			return true;
		}
		p1 = 0u;
		return false;
	}

	public bool TryGetLong(out long p1)
	{
		if (AvailableBytes >= 8)
		{
			p1 = GetLong();
			return true;
		}
		p1 = 0L;
		return false;
	}

	public bool TryGetULong(out ulong p1)
	{
		if (AvailableBytes >= 8)
		{
			p1 = GetULong();
			return true;
		}
		p1 = 0uL;
		return false;
	}

	public bool TryGetFloat(out float p1)
	{
		if (AvailableBytes >= 4)
		{
			p1 = GetFloat();
			return true;
		}
		p1 = 0f;
		return false;
	}

	public bool TryGetDouble(out double p1)
	{
		if (AvailableBytes >= 8)
		{
			p1 = GetDouble();
			return true;
		}
		p1 = 0.0;
		return false;
	}

	public bool TryGetString(out string p1)
	{
		if (AvailableBytes >= 4)
		{
			int num = PeekInt();
			if (AvailableBytes >= num + 4)
			{
				p1 = GetString();
				return true;
			}
		}
		p1 = null;
		return false;
	}

	public bool TryGetStringArray(out string[] p1)
	{
		if (!TryGetUShort(out var p2))
		{
			p1 = null;
			return false;
		}
		p1 = new string[p2];
		for (int i = 0; i < p2; i++)
		{
			if (!TryGetString(out p1[i]))
			{
				p1 = null;
				return false;
			}
		}
		return true;
	}

	public bool TryGetBytesWithLength(out byte[] p1)
	{
		if (AvailableBytes >= 4)
		{
			int num = PeekInt();
			if (num >= 0 && AvailableBytes >= num + 4)
			{
				p1 = GetBytesWithLength();
				return true;
			}
		}
		p1 = null;
		return false;
	}

	public void Clear()
	{
		_position = 0;
		_dataSize = 0;
		_data = null;
	}
}
