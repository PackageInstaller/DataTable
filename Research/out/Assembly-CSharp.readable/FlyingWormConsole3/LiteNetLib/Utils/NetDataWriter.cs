using System;
using System.Net;
using System.Text;

namespace FlyingWormConsole3.LiteNetLib.Utils;

public class NetDataWriter
{
	protected byte[] _data;

	protected int _position;

	private const int InitialSize = 64;

	private readonly bool _autoResize;

	public int Capacity => _data.Length;

	public byte[] Data => _data;

	public int Length => _position;

	public NetDataWriter()
		: this(p1: true, 64)
	{
	}

	public NetDataWriter(bool p1)
		: this(p1, 64)
	{
	}

	public NetDataWriter(bool p1, int p2)
	{
		_data = new byte[p2];
		_autoResize = p1;
	}

	public static NetDataWriter FromBytes(byte[] p1, bool p2)
	{
		if (p2)
		{
			NetDataWriter netDataWriter = new NetDataWriter(p1: true, p1.Length);
			netDataWriter.Put(p1);
			return netDataWriter;
		}
		return new NetDataWriter(p1: true, 0)
		{
			_data = p1,
			_position = p1.Length
		};
	}

	public static NetDataWriter FromBytes(byte[] p1, int p2, int p3)
	{
		NetDataWriter netDataWriter = new NetDataWriter(p1: true, p1.Length);
		netDataWriter.Put(p1, p2, p3);
		return netDataWriter;
	}

	public static NetDataWriter FromString(string p1)
	{
		NetDataWriter netDataWriter = new NetDataWriter();
		netDataWriter.Put(p1);
		return netDataWriter;
	}

	public void ResizeIfNeed(int p1)
	{
		int num = _data.Length;
		if (num < p1)
		{
			while (num < p1)
			{
				num *= 2;
			}
			Array.Resize(ref _data, num);
		}
	}

	public void Reset(int p1)
	{
		ResizeIfNeed(p1);
		_position = 0;
	}

	public void Reset()
	{
		_position = 0;
	}

	public byte[] CopyData()
	{
		byte[] array = new byte[_position];
		Buffer.BlockCopy(_data, 0, array, 0, _position);
		return array;
	}

	public int SetPosition(int p1)
	{
		int position = _position;
		_position = p1;
		return position;
	}

	public void Put(float p1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + 4);
		}
		FastBitConverter.GetBytes(_data, _position, p1);
		_position += 4;
	}

	public void Put(double p1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + 8);
		}
		FastBitConverter.GetBytes(_data, _position, p1);
		_position += 8;
	}

	public void Put(long p1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + 8);
		}
		FastBitConverter.GetBytes(_data, _position, p1);
		_position += 8;
	}

	public void Put(ulong p1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + 8);
		}
		FastBitConverter.GetBytes(_data, _position, p1);
		_position += 8;
	}

	public void Put(int p1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + 4);
		}
		FastBitConverter.GetBytes(_data, _position, p1);
		_position += 4;
	}

	public void Put(uint p1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + 4);
		}
		FastBitConverter.GetBytes(_data, _position, p1);
		_position += 4;
	}

	public void Put(char p1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + 2);
		}
		FastBitConverter.GetBytes(_data, _position, p1);
		_position += 2;
	}

	public void Put(ushort p1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + 2);
		}
		FastBitConverter.GetBytes(_data, _position, p1);
		_position += 2;
	}

	public void Put(short p1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + 2);
		}
		FastBitConverter.GetBytes(_data, _position, p1);
		_position += 2;
	}

	public void Put(sbyte p1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + 1);
		}
		_data[_position] = (byte)p1;
		_position++;
	}

	public void Put(byte p1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + 1);
		}
		_data[_position] = p1;
		_position++;
	}

	public void Put(byte[] p1, int p2, int p3)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + p3);
		}
		Buffer.BlockCopy(p1, p2, _data, _position, p3);
		_position += p3;
	}

	public void Put(byte[] p1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + p1.Length);
		}
		Buffer.BlockCopy(p1, 0, _data, _position, p1.Length);
		_position += p1.Length;
	}

	public void PutSBytesWithLength(sbyte[] p1, int p2, int p3)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + p3 + 4);
		}
		FastBitConverter.GetBytes(_data, _position, p3);
		Buffer.BlockCopy(p1, p2, _data, _position + 4, p3);
		_position += p3 + 4;
	}

	public void PutSBytesWithLength(sbyte[] p1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + p1.Length + 4);
		}
		FastBitConverter.GetBytes(_data, _position, p1.Length);
		Buffer.BlockCopy(p1, 0, _data, _position + 4, p1.Length);
		_position += p1.Length + 4;
	}

	public void PutBytesWithLength(byte[] p1, int p2, int p3)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + p3 + 4);
		}
		FastBitConverter.GetBytes(_data, _position, p3);
		Buffer.BlockCopy(p1, p2, _data, _position + 4, p3);
		_position += p3 + 4;
	}

	public void PutBytesWithLength(byte[] p1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + p1.Length + 4);
		}
		FastBitConverter.GetBytes(_data, _position, p1.Length);
		Buffer.BlockCopy(p1, 0, _data, _position + 4, p1.Length);
		_position += p1.Length + 4;
	}

	public void Put(bool p1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + 1);
		}
		_data[_position] = (byte)(p1 ? 1u : 0u);
		_position++;
	}

	private void PutArray(Array p1, int p2)
	{
		ushort num = (ushort)((p1 != null) ? ((ushort)p1.Length) : 0);
		p2 *= num;
		if (_autoResize)
		{
			ResizeIfNeed(_position + p2 + 2);
		}
		FastBitConverter.GetBytes(_data, _position, num);
		if (p1 != null)
		{
			Buffer.BlockCopy(p1, 0, _data, _position + 2, p2);
		}
		_position += p2 + 2;
	}

	public void PutArray(float[] p1)
	{
		PutArray(p1, 4);
	}

	public void PutArray(double[] p1)
	{
		PutArray(p1, 8);
	}

	public void PutArray(long[] p1)
	{
		PutArray(p1, 8);
	}

	public void PutArray(ulong[] p1)
	{
		PutArray(p1, 8);
	}

	public void PutArray(int[] p1)
	{
		PutArray(p1, 4);
	}

	public void PutArray(uint[] p1)
	{
		PutArray(p1, 4);
	}

	public void PutArray(ushort[] p1)
	{
		PutArray(p1, 2);
	}

	public void PutArray(short[] p1)
	{
		PutArray(p1, 2);
	}

	public void PutArray(bool[] p1)
	{
		PutArray(p1, 1);
	}

	public void PutArray(string[] p1)
	{
		ushort num = (ushort)((p1 != null) ? ((ushort)p1.Length) : 0);
		Put(num);
		for (int i = 0; i < num; i++)
		{
			Put(p1[i]);
		}
	}

	public void PutArray(string[] p1, int p2)
	{
		ushort num = (ushort)((p1 != null) ? ((ushort)p1.Length) : 0);
		Put(num);
		for (int i = 0; i < num; i++)
		{
			Put(p1[i], p2);
		}
	}

	public void Put(IPEndPoint p1)
	{
		Put(p1.Address.ToString());
		Put(p1.Port);
	}

	public void Put(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			Put(0);
			return;
		}
		int byteCount = Encoding.UTF8.GetByteCount(p1);
		if (_autoResize)
		{
			ResizeIfNeed(_position + byteCount + 4);
		}
		Put(byteCount);
		Encoding.UTF8.GetBytes(p1, 0, p1.Length, _data, _position);
		_position += byteCount;
	}

	public void Put(string p1, int p2)
	{
		if (string.IsNullOrEmpty(p1))
		{
			Put(0);
			return;
		}
		int charCount = ((p1.Length > p2) ? p2 : p1.Length);
		int byteCount = Encoding.UTF8.GetByteCount(p1);
		if (_autoResize)
		{
			ResizeIfNeed(_position + byteCount + 4);
		}
		Put(byteCount);
		Encoding.UTF8.GetBytes(p1, 0, charCount, _data, _position);
		_position += byteCount;
	}

	public void Put<T>(T p1) where T : INetSerializable
	{
		p1.Serialize(this);
	}
}
