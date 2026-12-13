using System;
using FlyingWormConsole3.LiteNetLib.Utils;

namespace FlyingWormConsole3.LiteNetLib;

internal sealed class NetPacket
{
	private static readonly int LastProperty;

	private static readonly int[] HeaderSizes;

	public byte[] RawData;

	public int Size;

	public object UserData;

	public NetPacket Next;

	public PacketProperty Property
	{
		get
		{
			return (PacketProperty)(RawData[0] & 0x1F);
		}
		set
		{
			RawData[0] = (byte)((uint)(RawData[0] & 0xE0) | (uint)value);
		}
	}

	public byte ConnectionNumber
	{
		get
		{
			return (byte)((RawData[0] & 0x60) >> 5);
		}
		set
		{
			RawData[0] = (byte)((RawData[0] & 0x9F) | (value << 5));
		}
	}

	public ushort Sequence
	{
		get
		{
			return BitConverter.ToUInt16(RawData, 1);
		}
		set
		{
			FastBitConverter.GetBytes(RawData, 1, value);
		}
	}

	public bool IsFragmented => (RawData[0] & 0x80) != 0;

	public byte ChannelId
	{
		get
		{
			return RawData[3];
		}
		set
		{
			RawData[3] = value;
		}
	}

	public ushort FragmentId
	{
		get
		{
			return BitConverter.ToUInt16(RawData, 4);
		}
		set
		{
			FastBitConverter.GetBytes(RawData, 4, value);
		}
	}

	public ushort FragmentPart
	{
		get
		{
			return BitConverter.ToUInt16(RawData, 6);
		}
		set
		{
			FastBitConverter.GetBytes(RawData, 6, value);
		}
	}

	public ushort FragmentsTotal
	{
		get
		{
			return BitConverter.ToUInt16(RawData, 8);
		}
		set
		{
			FastBitConverter.GetBytes(RawData, 8, value);
		}
	}

	static NetPacket()
	{
		LastProperty = Enum.GetValues(typeof(PacketProperty)).Length;
		HeaderSizes = new int[LastProperty + 1];
		for (int i = 0; i < HeaderSizes.Length; i++)
		{
			switch ((PacketProperty)(byte)i)
			{
			case PacketProperty.Channeled:
			case PacketProperty.Ack:
				HeaderSizes[i] = 4;
				break;
			case PacketProperty.Ping:
				HeaderSizes[i] = 3;
				break;
			case PacketProperty.ConnectRequest:
				HeaderSizes[i] = 14;
				break;
			case PacketProperty.ConnectAccept:
				HeaderSizes[i] = 11;
				break;
			case PacketProperty.Disconnect:
				HeaderSizes[i] = 9;
				break;
			case PacketProperty.Pong:
				HeaderSizes[i] = 11;
				break;
			default:
				HeaderSizes[i] = 1;
				break;
			}
		}
	}

	public void MarkFragmented()
	{
		RawData[0] |= 128;
	}

	public NetPacket(int _1)
	{
		RawData = new byte[_1];
		Size = _1;
	}

	public NetPacket(PacketProperty _1, int _1)
	{
		_1 += GetHeaderSize(_1);
		RawData = new byte[_1];
		Property = _1;
		Size = _1;
	}

	public static int GetHeaderSize(PacketProperty _1)
	{
		return HeaderSizes[(uint)_1];
	}

	public int GetHeaderSize()
	{
		return HeaderSizes[RawData[0] & 0x1F];
	}

	public bool Verify()
	{
		byte b = (byte)(RawData[0] & 0x1F);
		if (b > LastProperty)
		{
			return false;
		}
		int num = HeaderSizes[b];
		bool flag = (RawData[0] & 0x80) != 0;
		if (Size >= num)
		{
			if (flag)
			{
				return Size >= num + 6;
			}
			return true;
		}
		return false;
	}
}
