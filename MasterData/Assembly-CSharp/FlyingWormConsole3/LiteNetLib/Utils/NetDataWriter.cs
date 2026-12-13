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
		: this(_1: true, 64)
	{
	}

	public NetDataWriter(bool _1)
		: this(_1, 64)
	{
	}

	public NetDataWriter(bool _1, int _1)
	{
		_data = new byte[_1];
		_autoResize = _1;
	}

	public static NetDataWriter FromBytes(byte[] _1, bool _1)
	{
		if (_1)
		{
			NetDataWriter netDataWriter = new NetDataWriter(_1: true, _1.Length);
			netDataWriter.Put(_1);
			return netDataWriter;
		}
		return new NetDataWriter(_1: true, 0)
		{
			_data = _1,
			_position = _1.Length
		};
	}

	public static NetDataWriter FromBytes(byte[] _1, int _1, int _1)
	{
		NetDataWriter netDataWriter = new NetDataWriter(_1: true, _1.Length);
		netDataWriter.Put(_1, _1, _1);
		return netDataWriter;
	}

	public static NetDataWriter FromString(string _1)
	{
		NetDataWriter netDataWriter = new NetDataWriter();
		netDataWriter.Put(_1);
		return netDataWriter;
	}

	public void ResizeIfNeed(int _1)
	{
		int num = _data.Length;
		if (num < _1)
		{
			while (num < _1)
			{
				num *= 2;
			}
			Array.Resize(ref _data, num);
		}
	}

	public void Reset(int _1)
	{
		ResizeIfNeed(_1);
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

	public int SetPosition(int _1)
	{
		int position = _position;
		_position = _1;
		return position;
	}

	public void Put(float _1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + 4);
		}
		FastBitConverter.GetBytes(_data, _position, _1);
		_position += 4;
	}

	public void Put(double _1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + 8);
		}
		FastBitConverter.GetBytes(_data, _position, _1);
		_position += 8;
	}

	public void Put(long _1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + 8);
		}
		FastBitConverter.GetBytes(_data, _position, _1);
		_position += 8;
	}

	public void Put(ulong _1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + 8);
		}
		FastBitConverter.GetBytes(_data, _position, _1);
		_position += 8;
	}

	public void Put(int _1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + 4);
		}
		FastBitConverter.GetBytes(_data, _position, _1);
		_position += 4;
	}

	public void Put(uint _1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + 4);
		}
		FastBitConverter.GetBytes(_data, _position, _1);
		_position += 4;
	}

	public void Put(char _1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + 2);
		}
		FastBitConverter.GetBytes(_data, _position, _1);
		_position += 2;
	}

	public void Put(ushort _1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + 2);
		}
		FastBitConverter.GetBytes(_data, _position, _1);
		_position += 2;
	}

	public void Put(short _1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + 2);
		}
		FastBitConverter.GetBytes(_data, _position, _1);
		_position += 2;
	}

	public void Put(sbyte _1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + 1);
		}
		_data[_position] = (byte)_1;
		_position++;
	}

	public void Put(byte _1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + 1);
		}
		_data[_position] = _1;
		_position++;
	}

	public void Put(byte[] _1, int _1, int _1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + _1);
		}
		Buffer.BlockCopy(_1, _1, _data, _position, _1);
		_position += _1;
	}

	public void Put(byte[] _1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + _1.Length);
		}
		Buffer.BlockCopy(_1, 0, _data, _position, _1.Length);
		_position += _1.Length;
	}

	public void PutSBytesWithLength(sbyte[] _1, int _1, int _1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + _1 + 4);
		}
		FastBitConverter.GetBytes(_data, _position, _1);
		Buffer.BlockCopy(_1, _1, _data, _position + 4, _1);
		_position += _1 + 4;
	}

	public void PutSBytesWithLength(sbyte[] _1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + _1.Length + 4);
		}
		FastBitConverter.GetBytes(_data, _position, _1.Length);
		Buffer.BlockCopy(_1, 0, _data, _position + 4, _1.Length);
		_position += _1.Length + 4;
	}

	public void PutBytesWithLength(byte[] _1, int _1, int _1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + _1 + 4);
		}
		FastBitConverter.GetBytes(_data, _position, _1);
		Buffer.BlockCopy(_1, _1, _data, _position + 4, _1);
		_position += _1 + 4;
	}

	public void PutBytesWithLength(byte[] _1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + _1.Length + 4);
		}
		FastBitConverter.GetBytes(_data, _position, _1.Length);
		Buffer.BlockCopy(_1, 0, _data, _position + 4, _1.Length);
		_position += _1.Length + 4;
	}

	public void Put(bool _1)
	{
		if (_autoResize)
		{
			ResizeIfNeed(_position + 1);
		}
		_data[_position] = (byte)(_1 ? 1u : 0u);
		_position++;
	}

	private void PutArray(Array _1, int _1)
	{
		ushort num = (ushort)((_1 != null) ? ((ushort)_1.Length) : 0);
		_1 *= num;
		if (_autoResize)
		{
			ResizeIfNeed(_position + _1 + 2);
		}
		FastBitConverter.GetBytes(_data, _position, num);
		if (_1 != null)
		{
			Buffer.BlockCopy(_1, 0, _data, _position + 2, _1);
		}
		_position += _1 + 2;
	}

	public void PutArray(float[] _1)
	{
		PutArray(_1, 4);
	}

	public void PutArray(double[] _1)
	{
		PutArray(_1, 8);
	}

	public void PutArray(long[] _1)
	{
		PutArray(_1, 8);
	}

	public void PutArray(ulong[] _1)
	{
		PutArray(_1, 8);
	}

	public void PutArray(int[] _1)
	{
		PutArray(_1, 4);
	}

	public void PutArray(uint[] _1)
	{
		PutArray(_1, 4);
	}

	public void PutArray(ushort[] _1)
	{
		PutArray(_1, 2);
	}

	public void PutArray(short[] _1)
	{
		PutArray(_1, 2);
	}

	public void PutArray(bool[] _1)
	{
		PutArray(_1, 1);
	}

	public void PutArray(string[] _1)
	{
		ushort num = (ushort)((_1 != null) ? ((ushort)_1.Length) : 0);
		Put(num);
		for (int i = 0; i < num; i++)
		{
			Put(_1[i]);
		}
	}

	public void PutArray(string[] _1, int _1)
	{
		ushort num = (ushort)((_1 != null) ? ((ushort)_1.Length) : 0);
		Put(num);
		for (int i = 0; i < num; i++)
		{
			Put(_1[i], _1);
		}
	}

	public void Put(IPEndPoint _1)
	{
		Put(_1.Address.ToString());
		Put(_1.Port);
	}

	public void Put(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			Put(0);
			return;
		}
		int byteCount = Encoding.UTF8.GetByteCount(_1);
		if (_autoResize)
		{
			ResizeIfNeed(_position + byteCount + 4);
		}
		Put(byteCount);
		Encoding.UTF8.GetBytes(_1, 0, _1.Length, _data, _position);
		_position += byteCount;
	}

	public void Put(string _1, int _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			Put(0);
			return;
		}
		int charCount = ((_1.Length > _1) ? _1 : _1.Length);
		int byteCount = Encoding.UTF8.GetByteCount(_1);
		if (_autoResize)
		{
			ResizeIfNeed(_position + byteCount + 4);
		}
		Put(byteCount);
		Encoding.UTF8.GetBytes(_1, 0, charCount, _data, _position);
		_position += byteCount;
	}

	public void Put<T>(T _1) where T : INetSerializable
	{
		_1.Serialize(this);
	}
}
