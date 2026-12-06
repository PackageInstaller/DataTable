using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LMIIMLBOJLF : FNJFJGIKAEC, IMessage<LMIIMLBOJLF>, IMessage, IEquatable<LMIIMLBOJLF>, IDeepCloneable<LMIIMLBOJLF>
{
	private static readonly MessageParser<LMIIMLBOJLF> MMNJJHHIGGP = new MessageParser<LMIIMLBOJLF>(() => new LMIIMLBOJLF());

	public const int ACGHGLLJJJP = 1;

	private uint LNHPJJNENCC;

	public const int EKJEKMCIOOH = 2;

	private uint LIIHLGMNBHJ;

	[DebuggerNonUserCode]
	public static MessageParser<LMIIMLBOJLF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitGroupComboReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PDMKPKOJOFD
	{
		get
		{
			return LIIHLGMNBHJ;
		}
		set
		{
			LIIHLGMNBHJ = value;
		}
	}

	public uint HNIDJCFPKDO => CBNANIEIDMO;

	public uint EBGDFPKGDBA => PDMKPKOJOFD;

	[DebuggerNonUserCode]
	public LMIIMLBOJLF(LMIIMLBOJLF FAGMGGJEEDO)
		: this()
	{
		LNHPJJNENCC = FAGMGGJEEDO.LNHPJJNENCC;
		LIIHLGMNBHJ = FAGMGGJEEDO.LIIHLGMNBHJ;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LMIIMLBOJLF);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CBNANIEIDMO != 0)
		{
			num ^= CBNANIEIDMO.GetHashCode();
		}
		if (PDMKPKOJOFD != 0)
		{
			num ^= PDMKPKOJOFD.GetHashCode();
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
		if (PDMKPKOJOFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PDMKPKOJOFD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LMIIMLBOJLF()
	{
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
				CBNANIEIDMO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PDMKPKOJOFD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CBNANIEIDMO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CBNANIEIDMO);
		}
		if (PDMKPKOJOFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PDMKPKOJOFD);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return CBNANIEIDMO;
	}

	[DebuggerNonUserCode]
	public bool Equals(LMIIMLBOJLF FAGMGGJEEDO)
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
		if (PDMKPKOJOFD != FAGMGGJEEDO.PDMKPKOJOFD)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LMIIMLBOJLF Clone()
	{
		return new LMIIMLBOJLF(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LMIIMLBOJLF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CBNANIEIDMO != 0)
			{
				CBNANIEIDMO = FAGMGGJEEDO.CBNANIEIDMO;
			}
			if (FAGMGGJEEDO.PDMKPKOJOFD != 0)
			{
				PDMKPKOJOFD = FAGMGGJEEDO.PDMKPKOJOFD;
			}
		}
	}
}
