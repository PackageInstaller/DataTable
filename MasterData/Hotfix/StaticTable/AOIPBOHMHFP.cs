using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AOIPBOHMHFP : FNJFJGIKAEC, IMessage<AOIPBOHMHFP>, IMessage, IEquatable<AOIPBOHMHFP>, IDeepCloneable<AOIPBOHMHFP>
{
	private static readonly MessageParser<AOIPBOHMHFP> MMNJJHHIGGP = new MessageParser<AOIPBOHMHFP>(() => new AOIPBOHMHFP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IHBLMEKBBHJ = 2;

	private static readonly FieldCodec<uint> GAHPNJJGGJO = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> PCIDGGHPOFG = new RepeatedField<uint>();

	public const int CCANBAMNLAI = 3;

	private static readonly MapField<uint, uint>.Codec FPFJAIAIFLJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> OKJCHJEKDFA = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<AOIPBOHMHFP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneMapEthnicReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> IGMOELHLMNB => PCIDGGHPOFG;

	[DebuggerNonUserCode]
	public MapField<uint, uint> JPBCBNFLGMA => OKJCHJEKDFA;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> DCHICILLJMH => IGMOELHLMNB;

	public MapField<uint, uint> COLOKMCANBL => JPBCBNFLGMA;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= PCIDGGHPOFG.GetHashCode();
		return num ^ JPBCBNFLGMA.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		PCIDGGHPOFG.WriteTo(PIDKCNDGKEF, GAHPNJJGGJO);
		OKJCHJEKDFA.WriteTo(PIDKCNDGKEF, FPFJAIAIFLJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AOIPBOHMHFP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			PCIDGGHPOFG.Add(FAGMGGJEEDO.PCIDGGHPOFG);
			OKJCHJEKDFA.Add(FAGMGGJEEDO.OKJCHJEKDFA);
		}
	}

	[DebuggerNonUserCode]
	public AOIPBOHMHFP Clone()
	{
		return new AOIPBOHMHFP(this);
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
			case 18u:
				PCIDGGHPOFG.AddEntriesFrom(NJLELAOLJLP, GAHPNJJGGJO);
				break;
			case 26u:
				OKJCHJEKDFA.AddEntriesFrom(NJLELAOLJLP, FPFJAIAIFLJ);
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
	public bool Equals(AOIPBOHMHFP FAGMGGJEEDO)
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
		if (!PCIDGGHPOFG.Equals(FAGMGGJEEDO.PCIDGGHPOFG))
		{
			return false;
		}
		if (!JPBCBNFLGMA.Equals(FAGMGGJEEDO.JPBCBNFLGMA))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public AOIPBOHMHFP(AOIPBOHMHFP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PCIDGGHPOFG = FAGMGGJEEDO.PCIDGGHPOFG.Clone();
		OKJCHJEKDFA = FAGMGGJEEDO.OKJCHJEKDFA.Clone();
	}

	[DebuggerNonUserCode]
	public AOIPBOHMHFP()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += PCIDGGHPOFG.CalculateSize(GAHPNJJGGJO);
		return num + OKJCHJEKDFA.CalculateSize(FPFJAIAIFLJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AOIPBOHMHFP);
	}
}
