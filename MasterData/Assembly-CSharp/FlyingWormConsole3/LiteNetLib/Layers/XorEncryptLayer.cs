using System;
using System.Net;
using System.Text;

namespace FlyingWormConsole3.LiteNetLib.Layers;

public class XorEncryptLayer : PacketLayerBase
{
	private byte[] _byteKey;

	public XorEncryptLayer()
		: base(0)
	{
	}

	public XorEncryptLayer(byte[] _1)
		: this()
	{
		SetKey(_1);
	}

	public XorEncryptLayer(string _1)
		: this()
	{
		SetKey(_1);
	}

	public void SetKey(string _1)
	{
		_byteKey = Encoding.UTF8.GetBytes(_1);
	}

	public void SetKey(byte[] _1)
	{
		if (_byteKey == null || _byteKey.Length != _1.Length)
		{
			_byteKey = new byte[_1.Length];
		}
		Buffer.BlockCopy(_1, 0, _byteKey, 0, _1.Length);
	}

	public override void ProcessInboundPacket(IPEndPoint _1, ref byte[] _1, ref int _1, ref int _1)
	{
		if (_byteKey != null)
		{
			int num = _1;
			int num2 = 0;
			while (num2 < _1)
			{
				_1[num] ^= _byteKey[num2 % _byteKey.Length];
				num2++;
				num++;
			}
		}
	}

	public override void ProcessOutBoundPacket(IPEndPoint _1, ref byte[] _1, ref int _1, ref int _1)
	{
		if (_byteKey != null)
		{
			int num = _1;
			int num2 = 0;
			while (num2 < _1)
			{
				_1[num] ^= _byteKey[num2 % _byteKey.Length];
				num2++;
				num++;
			}
		}
	}
}
