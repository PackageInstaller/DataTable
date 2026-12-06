using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HLGPFEEGHGF : FNJFJGIKAEC, IMessage<HLGPFEEGHGF>, IMessage, IEquatable<HLGPFEEGHGF>, IDeepCloneable<HLGPFEEGHGF>
{
	private static readonly MessageParser<HLGPFEEGHGF> MMNJJHHIGGP = new MessageParser<HLGPFEEGHGF>(() => new HLGPFEEGHGF());

	public const int ACGHGLLJJJP = 1;

	private uint LNHPJJNENCC;

	public const int EJHIGEIJKDK = 2;

	private uint BOLKGHMIINA;

	[DebuggerNonUserCode]
	public static MessageParser<HLGPFEEGHGF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitThemeGrpReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CBNANIEIDMO
	{
		get
		{
			return LNHPJJNENCC;
		}
		set
		{
			LNHPJJNENCC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GLDNBCBEKBC
	{
		get
		{
			return BOLKGHMIINA;
		}
		set
		{
			BOLKGHMIINA = value;
		}
	}

	public uint HNIDJCFPKDO => CBNANIEIDMO;

	public uint EJAINCBCOHJ => GLDNBCBEKBC;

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
				CBNANIEIDMO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GLDNBCBEKBC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public HLGPFEEGHGF()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CBNANIEIDMO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CBNANIEIDMO);
		}
		if (GLDNBCBEKBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GLDNBCBEKBC);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CBNANIEIDMO != 0)
		{
			num ^= CBNANIEIDMO.GetHashCode();
		}
		if (GLDNBCBEKBC != 0)
		{
			num ^= GLDNBCBEKBC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CBNANIEIDMO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBNANIEIDMO);
		}
		if (GLDNBCBEKBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GLDNBCBEKBC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HLGPFEEGHGF);
	}

	[DebuggerNonUserCode]
	public HLGPFEEGHGF(HLGPFEEGHGF FAGMGGJEEDO)
		: this()
	{
		LNHPJJNENCC = FAGMGGJEEDO.LNHPJJNENCC;
		BOLKGHMIINA = FAGMGGJEEDO.BOLKGHMIINA;
	}

	[DebuggerNonUserCode]
	public bool Equals(HLGPFEEGHGF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CBNANIEIDMO != FAGMGGJEEDO.CBNANIEIDMO)
		{
			return false;
		}
		if (GLDNBCBEKBC != FAGMGGJEEDO.GLDNBCBEKBC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HLGPFEEGHGF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CBNANIEIDMO != 0)
			{
				CBNANIEIDMO = FAGMGGJEEDO.CBNANIEIDMO;
			}
			if (FAGMGGJEEDO.GLDNBCBEKBC != 0)
			{
				GLDNBCBEKBC = FAGMGGJEEDO.GLDNBCBEKBC;
			}
		}
	}

	[DebuggerNonUserCode]
	public HLGPFEEGHGF Clone()
	{
		return new HLGPFEEGHGF(this);
	}

	public override long GetID()
	{
		return CBNANIEIDMO;
	}
}
