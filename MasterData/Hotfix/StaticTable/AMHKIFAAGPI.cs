using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AMHKIFAAGPI : FNJFJGIKAEC, IMessage<AMHKIFAAGPI>, IMessage, IEquatable<AMHKIFAAGPI>, IDeepCloneable<AMHKIFAAGPI>
{
	private static readonly MessageParser<AMHKIFAAGPI> MMNJJHHIGGP = new MessageParser<AMHKIFAAGPI>(() => new AMHKIFAAGPI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MIPBPKKPDPN = 2;

	private static readonly MapField<uint, int>.Codec APCELFLHEAO = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForInt32(16u), 18u);

	private readonly MapField<uint, int> OPAANCPHGCG = new MapField<uint, int>();

	[DebuggerNonUserCode]
	public static MessageParser<AMHKIFAAGPI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PropertyNewReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MapField<uint, int> BBPGBLCHMHN => OPAANCPHGCG;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public MapField<uint, int> ENBACOMPGGG => BBPGBLCHMHN;

	[DebuggerNonUserCode]
	public bool Equals(AMHKIFAAGPI FAGMGGJEEDO)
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
		if (!BBPGBLCHMHN.Equals(FAGMGGJEEDO.BBPGBLCHMHN))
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AMHKIFAAGPI);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public AMHKIFAAGPI Clone()
	{
		return new AMHKIFAAGPI(this);
	}

	[DebuggerNonUserCode]
	public AMHKIFAAGPI(AMHKIFAAGPI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OPAANCPHGCG = FAGMGGJEEDO.OPAANCPHGCG.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AMHKIFAAGPI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			OPAANCPHGCG.Add(FAGMGGJEEDO.OPAANCPHGCG);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				OPAANCPHGCG.AddEntriesFrom(NJLELAOLJLP, APCELFLHEAO);
				break;
			}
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
		return num + OPAANCPHGCG.CalculateSize(APCELFLHEAO);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		return num ^ BBPGBLCHMHN.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		OPAANCPHGCG.WriteTo(PIDKCNDGKEF, APCELFLHEAO);
	}

	[DebuggerNonUserCode]
	public AMHKIFAAGPI()
	{
	}
}
