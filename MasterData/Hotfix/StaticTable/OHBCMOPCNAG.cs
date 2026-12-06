using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OHBCMOPCNAG : FNJFJGIKAEC, IMessage<OHBCMOPCNAG>, IMessage, IEquatable<OHBCMOPCNAG>, IDeepCloneable<OHBCMOPCNAG>
{
	private static readonly MessageParser<OHBCMOPCNAG> MMNJJHHIGGP = new MessageParser<OHBCMOPCNAG>(() => new OHBCMOPCNAG());

	public const int ACGHGLLJJJP = 1;

	private uint LNHPJJNENCC;

	public const int LPGBBNAJJDI = 2;

	private uint GHGICCKKGLJ;

	[DebuggerNonUserCode]
	public static MessageParser<OHBCMOPCNAG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitSubReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PPOMIMKADIJ
	{
		get
		{
			return GHGICCKKGLJ;
		}
		set
		{
			GHGICCKKGLJ = value;
		}
	}

	public uint HNIDJCFPKDO => CBNANIEIDMO;

	public uint PHKLLBNJFEF => PPOMIMKADIJ;

	[DebuggerNonUserCode]
	public OHBCMOPCNAG(OHBCMOPCNAG FAGMGGJEEDO)
		: this()
	{
		LNHPJJNENCC = FAGMGGJEEDO.LNHPJJNENCC;
		GHGICCKKGLJ = FAGMGGJEEDO.GHGICCKKGLJ;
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
				PPOMIMKADIJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(OHBCMOPCNAG FAGMGGJEEDO)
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
		if (PPOMIMKADIJ != FAGMGGJEEDO.PPOMIMKADIJ)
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
	public int CalculateSize()
	{
		int num = 0;
		if (CBNANIEIDMO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBNANIEIDMO);
		}
		if (PPOMIMKADIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPOMIMKADIJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CBNANIEIDMO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CBNANIEIDMO);
		}
		if (PPOMIMKADIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PPOMIMKADIJ);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OHBCMOPCNAG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CBNANIEIDMO != 0)
			{
				CBNANIEIDMO = FAGMGGJEEDO.CBNANIEIDMO;
			}
			if (FAGMGGJEEDO.PPOMIMKADIJ != 0)
			{
				PPOMIMKADIJ = FAGMGGJEEDO.PPOMIMKADIJ;
			}
		}
	}

	public override long GetID()
	{
		return CBNANIEIDMO;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OHBCMOPCNAG);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CBNANIEIDMO != 0)
		{
			num ^= CBNANIEIDMO.GetHashCode();
		}
		if (PPOMIMKADIJ != 0)
		{
			num ^= PPOMIMKADIJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public OHBCMOPCNAG Clone()
	{
		return new OHBCMOPCNAG(this);
	}

	[DebuggerNonUserCode]
	public OHBCMOPCNAG()
	{
	}
}
