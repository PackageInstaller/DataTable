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

	public XorEncryptLayer(byte[] p1)
		: this()
	{
		SetKey(p1);
	}

	public XorEncryptLayer(string p1)
		: this()
	{
		SetKey(p1);
	}

	public void SetKey(string p1)
	{
		_byteKey = Encoding.UTF8.GetBytes(p1);
	}

	public void SetKey(byte[] p1)
	{
		if (_byteKey == null || _byteKey.Length != p1.Length)
		{
			_byteKey = new byte[p1.Length];
		}
		Buffer.BlockCopy(p1, 0, _byteKey, 0, p1.Length);
	}

	public override void ProcessInboundPacket(IPEndPoint p1, ref byte[] p2, ref int p3, ref int p4)
	{
		if (_byteKey != null)
		{
			int num = p3;
			int num2 = 0;
			while (num2 < p4)
			{
				p2[num] ^= _byteKey[num2 % _byteKey.Length];
				num2++;
				num++;
			}
		}
	}

	public override void ProcessOutBoundPacket(IPEndPoint p1, ref byte[] p2, ref int p3, ref int p4)
	{
		if (_byteKey != null)
		{
			int num = p3;
			int num2 = 0;
			while (num2 < p4)
			{
				p2[num] ^= _byteKey[num2 % _byteKey.Length];
				num2++;
				num++;
			}
		}
	}
}
