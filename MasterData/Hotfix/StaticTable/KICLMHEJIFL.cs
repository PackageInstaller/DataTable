using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KICLMHEJIFL : FNJFJGIKAEC, IMessage<KICLMHEJIFL>, IMessage, IEquatable<KICLMHEJIFL>, IDeepCloneable<KICLMHEJIFL>
{
	private static readonly MessageParser<KICLMHEJIFL> MMNJJHHIGGP = new MessageParser<KICLMHEJIFL>(() => new KICLMHEJIFL());

	public const int NGFAHLJADEC = 1;

	private uint FMIDEDDGKPO;

	public const int PELLNCEELJA = 2;

	private uint BLBILFJDHGO;

	[DebuggerNonUserCode]
	public static MessageParser<KICLMHEJIFL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlRoomExpOfferReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GAAJEMCOPDN
	{
		get
		{
			return FMIDEDDGKPO;
		}
		set
		{
			FMIDEDDGKPO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GBHMFPHFJIN
	{
		get
		{
			return BLBILFJDHGO;
		}
		set
		{
			BLBILFJDHGO = value;
		}
	}

	public uint JDPPFCPDKJL => GAAJEMCOPDN;

	public uint LKNJKFEHDPF => GBHMFPHFJIN;

	[DebuggerNonUserCode]
	public KICLMHEJIFL Clone()
	{
		return new KICLMHEJIFL(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KICLMHEJIFL);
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
				GAAJEMCOPDN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GBHMFPHFJIN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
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
		if (GAAJEMCOPDN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GAAJEMCOPDN);
		}
		if (GBHMFPHFJIN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GBHMFPHFJIN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KICLMHEJIFL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GAAJEMCOPDN != 0)
			{
				GAAJEMCOPDN = FAGMGGJEEDO.GAAJEMCOPDN;
			}
			if (FAGMGGJEEDO.GBHMFPHFJIN != 0)
			{
				GBHMFPHFJIN = FAGMGGJEEDO.GBHMFPHFJIN;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GAAJEMCOPDN != 0)
		{
			num ^= GAAJEMCOPDN.GetHashCode();
		}
		if (GBHMFPHFJIN != 0)
		{
			num ^= GBHMFPHFJIN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(KICLMHEJIFL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GAAJEMCOPDN != FAGMGGJEEDO.GAAJEMCOPDN)
		{
			return false;
		}
		if (GBHMFPHFJIN != FAGMGGJEEDO.GBHMFPHFJIN)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return GAAJEMCOPDN;
	}

	[DebuggerNonUserCode]
	public KICLMHEJIFL()
	{
	}

	[DebuggerNonUserCode]
	public KICLMHEJIFL(KICLMHEJIFL FAGMGGJEEDO)
		: this()
	{
		FMIDEDDGKPO = FAGMGGJEEDO.FMIDEDDGKPO;
		BLBILFJDHGO = FAGMGGJEEDO.BLBILFJDHGO;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GAAJEMCOPDN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GAAJEMCOPDN);
		}
		if (GBHMFPHFJIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GBHMFPHFJIN);
		}
	}
}
