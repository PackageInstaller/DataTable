using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BKBDKIMEANJ : FNJFJGIKAEC, IMessage<BKBDKIMEANJ>, IMessage, IEquatable<BKBDKIMEANJ>, IDeepCloneable<BKBDKIMEANJ>
{
	private static readonly MessageParser<BKBDKIMEANJ> MMNJJHHIGGP = new MessageParser<BKBDKIMEANJ>(() => new BKBDKIMEANJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NPODHDAMNOI = 2;

	private uint HMIBAMICFIK;

	public const int DJICEPKHFKI = 3;

	private uint GMPFKGGNGFG;

	public const int BAIEJKHDKKP = 4;

	private static readonly FieldCodec<int> FNHGDKHIEGL = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> HECJMGJOHNB = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<BKBDKIMEANJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AiChatSelfThemeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint KMOADEHGHGO
	{
		get
		{
			return HMIBAMICFIK;
		}
		set
		{
			HMIBAMICFIK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CMALJOOHIME
	{
		get
		{
			return GMPFKGGNGFG;
		}
		set
		{
			GMPFKGGNGFG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> MAPCELAKEAH => HECJMGJOHNB;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KNKKOKLLMCC => KMOADEHGHGO;

	public uint FBPMCGIMNAC => CMALJOOHIME;

	public RepeatedField<int> BGCIPKJIEDO => MAPCELAKEAH;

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
				KMOADEHGHGO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CMALJOOHIME = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				HECJMGJOHNB.AddEntriesFrom(NJLELAOLJLP, FNHGDKHIEGL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public BKBDKIMEANJ Clone()
	{
		return new BKBDKIMEANJ(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BKBDKIMEANJ);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (KMOADEHGHGO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KMOADEHGHGO);
		}
		if (CMALJOOHIME != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CMALJOOHIME);
		}
		HECJMGJOHNB.WriteTo(PIDKCNDGKEF, FNHGDKHIEGL);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BKBDKIMEANJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.KMOADEHGHGO != 0)
			{
				KMOADEHGHGO = FAGMGGJEEDO.KMOADEHGHGO;
			}
			if (FAGMGGJEEDO.CMALJOOHIME != 0)
			{
				CMALJOOHIME = FAGMGGJEEDO.CMALJOOHIME;
			}
			HECJMGJOHNB.Add(FAGMGGJEEDO.HECJMGJOHNB);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (KMOADEHGHGO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMOADEHGHGO);
		}
		if (CMALJOOHIME != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CMALJOOHIME);
		}
		return num + HECJMGJOHNB.CalculateSize(FNHGDKHIEGL);
	}

	[DebuggerNonUserCode]
	public BKBDKIMEANJ(BKBDKIMEANJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HMIBAMICFIK = FAGMGGJEEDO.HMIBAMICFIK;
		GMPFKGGNGFG = FAGMGGJEEDO.GMPFKGGNGFG;
		HECJMGJOHNB = FAGMGGJEEDO.HECJMGJOHNB.Clone();
	}

	[DebuggerNonUserCode]
	public BKBDKIMEANJ()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(BKBDKIMEANJ FAGMGGJEEDO)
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
		if (KMOADEHGHGO != FAGMGGJEEDO.KMOADEHGHGO)
		{
			return false;
		}
		if (CMALJOOHIME != FAGMGGJEEDO.CMALJOOHIME)
		{
			return false;
		}
		if (!HECJMGJOHNB.Equals(FAGMGGJEEDO.HECJMGJOHNB))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (KMOADEHGHGO != 0)
		{
			num ^= KMOADEHGHGO.GetHashCode();
		}
		if (CMALJOOHIME != 0)
		{
			num ^= CMALJOOHIME.GetHashCode();
		}
		return num ^ HECJMGJOHNB.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
