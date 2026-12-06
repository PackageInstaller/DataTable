using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ICGGGLDFCOJ : FNJFJGIKAEC, IMessage<ICGGGLDFCOJ>, IMessage, IEquatable<ICGGGLDFCOJ>, IDeepCloneable<ICGGGLDFCOJ>
{
	private static readonly MessageParser<ICGGGLDFCOJ> MMNJJHHIGGP = new MessageParser<ICGGGLDFCOJ>(() => new ICGGGLDFCOJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EBNDOPBLGNM = 2;

	private string FAKOGDKKHEN = "";

	public const int DCAMFHAMIIB = 3;

	private static readonly FieldCodec<uint> AKEGNCILBBN = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> JLKEDIJPEMH = new RepeatedField<uint>();

	public const int HKLELLBJJIJ = 4;

	private static readonly FieldCodec<uint> JDJGGNINDMF = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> EFNPLDPDBEL = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<ICGGGLDFCOJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PunctuationsReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string BOABHPBAHKB
	{
		get
		{
			return FAKOGDKKHEN;
		}
		set
		{
			FAKOGDKKHEN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> FJBDNEFBFDJ => JLKEDIJPEMH;

	[DebuggerNonUserCode]
	public RepeatedField<uint> OPPJLAANDMD => EFNPLDPDBEL;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string HDNOIKPINFI => BOABHPBAHKB;

	public RepeatedField<uint> LJOFMCLKPKA => FJBDNEFBFDJ;

	public RepeatedField<uint> EFKLPICPEEE => OPPJLAANDMD;

	[DebuggerNonUserCode]
	public bool Equals(ICGGGLDFCOJ FAGMGGJEEDO)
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
		if (BOABHPBAHKB != FAGMGGJEEDO.BOABHPBAHKB)
		{
			return false;
		}
		if (!JLKEDIJPEMH.Equals(FAGMGGJEEDO.JLKEDIJPEMH))
		{
			return false;
		}
		if (!EFNPLDPDBEL.Equals(FAGMGGJEEDO.EFNPLDPDBEL))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ICGGGLDFCOJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ICGGGLDFCOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BOABHPBAHKB.Length != 0)
			{
				BOABHPBAHKB = FAGMGGJEEDO.BOABHPBAHKB;
			}
			JLKEDIJPEMH.Add(FAGMGGJEEDO.JLKEDIJPEMH);
			EFNPLDPDBEL.Add(FAGMGGJEEDO.EFNPLDPDBEL);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public ICGGGLDFCOJ(ICGGGLDFCOJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FAKOGDKKHEN = FAGMGGJEEDO.FAKOGDKKHEN;
		JLKEDIJPEMH = FAGMGGJEEDO.JLKEDIJPEMH.Clone();
		EFNPLDPDBEL = FAGMGGJEEDO.EFNPLDPDBEL.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BOABHPBAHKB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BOABHPBAHKB);
		}
		num += JLKEDIJPEMH.CalculateSize(AKEGNCILBBN);
		return num + EFNPLDPDBEL.CalculateSize(JDJGGNINDMF);
	}

	[DebuggerNonUserCode]
	public ICGGGLDFCOJ Clone()
	{
		return new ICGGGLDFCOJ(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BOABHPBAHKB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(BOABHPBAHKB);
		}
		JLKEDIJPEMH.WriteTo(PIDKCNDGKEF, AKEGNCILBBN);
		EFNPLDPDBEL.WriteTo(PIDKCNDGKEF, JDJGGNINDMF);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				BOABHPBAHKB = NJLELAOLJLP.ReadString();
				break;
			case 24u:
			case 26u:
				JLKEDIJPEMH.AddEntriesFrom(NJLELAOLJLP, AKEGNCILBBN);
				break;
			case 32u:
			case 34u:
				EFNPLDPDBEL.AddEntriesFrom(NJLELAOLJLP, JDJGGNINDMF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BOABHPBAHKB.Length != 0)
		{
			num ^= BOABHPBAHKB.GetHashCode();
		}
		num ^= JLKEDIJPEMH.GetHashCode();
		return num ^ EFNPLDPDBEL.GetHashCode();
	}

	[DebuggerNonUserCode]
	public ICGGGLDFCOJ()
	{
	}
}
