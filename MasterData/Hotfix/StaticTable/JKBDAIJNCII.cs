using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JKBDAIJNCII : FNJFJGIKAEC, IMessage<JKBDAIJNCII>, IMessage, IEquatable<JKBDAIJNCII>, IDeepCloneable<JKBDAIJNCII>
{
	private static readonly MessageParser<JKBDAIJNCII> MMNJJHHIGGP = new MessageParser<JKBDAIJNCII>(() => new JKBDAIJNCII());

	public const int MLIJALMOODK = 1;

	private uint OOPFIGDPJFP;

	public const int NBOOAHDCEKD = 2;

	private uint EHCKIMFKAOK;

	[DebuggerNonUserCode]
	public static MessageParser<JKBDAIJNCII> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMagnetObjectReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BHKLIAFGFBL
	{
		get
		{
			return OOPFIGDPJFP;
		}
		set
		{
			OOPFIGDPJFP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HBLLANIANHO
	{
		get
		{
			return EHCKIMFKAOK;
		}
		set
		{
			EHCKIMFKAOK = value;
		}
	}

	public uint HGPIFEECAEE => BHKLIAFGFBL;

	public uint IGODHGLMPKI => HBLLANIANHO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BHKLIAFGFBL != 0)
		{
			num ^= BHKLIAFGFBL.GetHashCode();
		}
		if (HBLLANIANHO != 0)
		{
			num ^= HBLLANIANHO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BHKLIAFGFBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHKLIAFGFBL);
		}
		if (HBLLANIANHO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HBLLANIANHO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JKBDAIJNCII()
	{
	}

	[DebuggerNonUserCode]
	public JKBDAIJNCII Clone()
	{
		return new JKBDAIJNCII(this);
	}

	[DebuggerNonUserCode]
	public JKBDAIJNCII(JKBDAIJNCII FAGMGGJEEDO)
		: this()
	{
		OOPFIGDPJFP = FAGMGGJEEDO.OOPFIGDPJFP;
		EHCKIMFKAOK = FAGMGGJEEDO.EHCKIMFKAOK;
	}

	public override long GetID()
	{
		return BHKLIAFGFBL;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BHKLIAFGFBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BHKLIAFGFBL);
		}
		if (HBLLANIANHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HBLLANIANHO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JKBDAIJNCII);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JKBDAIJNCII FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BHKLIAFGFBL != 0)
			{
				BHKLIAFGFBL = FAGMGGJEEDO.BHKLIAFGFBL;
			}
			if (FAGMGGJEEDO.HBLLANIANHO != 0)
			{
				HBLLANIANHO = FAGMGGJEEDO.HBLLANIANHO;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BHKLIAFGFBL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HBLLANIANHO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JKBDAIJNCII FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BHKLIAFGFBL != FAGMGGJEEDO.BHKLIAFGFBL)
		{
			return false;
		}
		if (HBLLANIANHO != FAGMGGJEEDO.HBLLANIANHO)
		{
			return false;
		}
		return true;
	}
}
