using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KIKJDCOFFCL : FNJFJGIKAEC, IMessage<KIKJDCOFFCL>, IMessage, IEquatable<KIKJDCOFFCL>, IDeepCloneable<KIKJDCOFFCL>
{
	private static readonly MessageParser<KIKJDCOFFCL> MMNJJHHIGGP = new MessageParser<KIKJDCOFFCL>(() => new KIKJDCOFFCL());

	public const int JAIPMFKJLHG = 1;

	private uint ABJCENBIBJF;

	public const int ILOJLGNHEMD = 2;

	private uint FFCBAHGMLBB;

	public const int ACJOIOJCNFI = 3;

	private uint OHHNPFCDMGA;

	public const int KDNDIOKOEIB = 4;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<KIKJDCOFFCL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCafeLevelReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint KONOAELJELG
	{
		get
		{
			return ABJCENBIBJF;
		}
		set
		{
			ABJCENBIBJF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DKNDMDDOHPM
	{
		get
		{
			return FFCBAHGMLBB;
		}
		set
		{
			FFCBAHGMLBB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JINKPHMFNAN
	{
		get
		{
			return OHHNPFCDMGA;
		}
		set
		{
			OHHNPFCDMGA = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	public uint NMGLCKOGMPM => KONOAELJELG;

	public uint OGCAPAPBEFE => DKNDMDDOHPM;

	public uint HJIEKEMOAPE => JINKPHMFNAN;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KIKJDCOFFCL);
	}

	[DebuggerNonUserCode]
	public KIKJDCOFFCL Clone()
	{
		return new KIKJDCOFFCL(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (KONOAELJELG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KONOAELJELG);
		}
		if (DKNDMDDOHPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DKNDMDDOHPM);
		}
		if (JINKPHMFNAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JINKPHMFNAN);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
	}

	public override long GetID()
	{
		return KONOAELJELG;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KIKJDCOFFCL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KONOAELJELG != 0)
			{
				KONOAELJELG = FAGMGGJEEDO.KONOAELJELG;
			}
			if (FAGMGGJEEDO.DKNDMDDOHPM != 0)
			{
				DKNDMDDOHPM = FAGMGGJEEDO.DKNDMDDOHPM;
			}
			if (FAGMGGJEEDO.JINKPHMFNAN != 0)
			{
				JINKPHMFNAN = FAGMGGJEEDO.JINKPHMFNAN;
			}
			CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
		}
	}

	[DebuggerNonUserCode]
	public KIKJDCOFFCL()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KONOAELJELG != 0)
		{
			num ^= KONOAELJELG.GetHashCode();
		}
		if (DKNDMDDOHPM != 0)
		{
			num ^= DKNDMDDOHPM.GetHashCode();
		}
		if (JINKPHMFNAN != 0)
		{
			num ^= JINKPHMFNAN.GetHashCode();
		}
		return num ^ NLDIEBOKMDP.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(KIKJDCOFFCL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KONOAELJELG != FAGMGGJEEDO.KONOAELJELG)
		{
			return false;
		}
		if (DKNDMDDOHPM != FAGMGGJEEDO.DKNDMDDOHPM)
		{
			return false;
		}
		if (JINKPHMFNAN != FAGMGGJEEDO.JINKPHMFNAN)
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KIKJDCOFFCL(KIKJDCOFFCL FAGMGGJEEDO)
		: this()
	{
		ABJCENBIBJF = FAGMGGJEEDO.ABJCENBIBJF;
		FFCBAHGMLBB = FAGMGGJEEDO.FFCBAHGMLBB;
		OHHNPFCDMGA = FAGMGGJEEDO.OHHNPFCDMGA;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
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
				KONOAELJELG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DKNDMDDOHPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JINKPHMFNAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KONOAELJELG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KONOAELJELG);
		}
		if (DKNDMDDOHPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DKNDMDDOHPM);
		}
		if (JINKPHMFNAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JINKPHMFNAN);
		}
		return num + CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
