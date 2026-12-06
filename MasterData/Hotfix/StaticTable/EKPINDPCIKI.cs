using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EKPINDPCIKI : FNJFJGIKAEC, IMessage<EKPINDPCIKI>, IMessage, IEquatable<EKPINDPCIKI>, IDeepCloneable<EKPINDPCIKI>
{
	private static readonly MessageParser<EKPINDPCIKI> MMNJJHHIGGP = new MessageParser<EKPINDPCIKI>(() => new EKPINDPCIKI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ANLBHDABNPC = 2;

	private uint AKBCOLFOCIP;

	public const int JCPOALAGMBC = 3;

	private static readonly MapField<uint, uint>.Codec HHNEICKJJMB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> APGDCJCAGDJ = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<EKPINDPCIKI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatTutorialProgressReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OBGLJGFJDKA
	{
		get
		{
			return AKBCOLFOCIP;
		}
		set
		{
			AKBCOLFOCIP = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> JLMBMBFEDOJ => APGDCJCAGDJ;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JLEGJBCJAKA => OBGLJGFJDKA;

	public MapField<uint, uint> MAAJOGBJMBC => JLMBMBFEDOJ;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EKPINDPCIKI(EKPINDPCIKI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AKBCOLFOCIP = FAGMGGJEEDO.AKBCOLFOCIP;
		APGDCJCAGDJ = FAGMGGJEEDO.APGDCJCAGDJ.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OBGLJGFJDKA != 0)
		{
			num ^= OBGLJGFJDKA.GetHashCode();
		}
		return num ^ JLMBMBFEDOJ.GetHashCode();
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OBGLJGFJDKA = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				APGDCJCAGDJ.AddEntriesFrom(NJLELAOLJLP, HHNEICKJJMB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OBGLJGFJDKA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OBGLJGFJDKA);
		}
		APGDCJCAGDJ.WriteTo(PIDKCNDGKEF, HHNEICKJJMB);
	}

	[DebuggerNonUserCode]
	public bool Equals(EKPINDPCIKI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (OBGLJGFJDKA != FAGMGGJEEDO.OBGLJGFJDKA)
		{
			return false;
		}
		if (!JLMBMBFEDOJ.Equals(FAGMGGJEEDO.JLMBMBFEDOJ))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public EKPINDPCIKI()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public EKPINDPCIKI Clone()
	{
		return new EKPINDPCIKI(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EKPINDPCIKI);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OBGLJGFJDKA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBGLJGFJDKA);
		}
		return num + APGDCJCAGDJ.CalculateSize(HHNEICKJJMB);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EKPINDPCIKI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OBGLJGFJDKA != 0)
			{
				OBGLJGFJDKA = FAGMGGJEEDO.OBGLJGFJDKA;
			}
			APGDCJCAGDJ.Add(FAGMGGJEEDO.APGDCJCAGDJ);
		}
	}
}
