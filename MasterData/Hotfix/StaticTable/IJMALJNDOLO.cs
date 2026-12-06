using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IJMALJNDOLO : FNJFJGIKAEC, IMessage<IJMALJNDOLO>, IMessage, IEquatable<IJMALJNDOLO>, IDeepCloneable<IJMALJNDOLO>
{
	private static readonly MessageParser<IJMALJNDOLO> MMNJJHHIGGP = new MessageParser<IJMALJNDOLO>(() => new IJMALJNDOLO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HOBJGBKJPNN = 2;

	private uint MCIFDMFHDLC;

	public const int DLIDOPPJGDH = 3;

	private string HCBJODBMHIK = "";

	public const int LLNNHFIALPG = 4;

	private static readonly FieldCodec<uint> KFPLAIEEJFM = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> ODHNBMAOGDA = new RepeatedField<uint>();

	public const int EEOGBIFIHKG = 5;

	private static readonly FieldCodec<uint> IBKLDOBMDNE = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> IMDJFAGKMGD = new RepeatedField<uint>();

	public const int GAEDICHLDBF = 6;

	private string CHNJOCFOGGD = "";

	public const int DHJGLCKBLFC = 7;

	private uint ENNJLLLJGBC;

	[DebuggerNonUserCode]
	public static MessageParser<IJMALJNDOLO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzStaticIobjDepotSchemaReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint FABOHEPPGNP
	{
		get
		{
			return MCIFDMFHDLC;
		}
		set
		{
			MCIFDMFHDLC = value;
		}
	}

	[DebuggerNonUserCode]
	public string DDFILLABJKL
	{
		get
		{
			return HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PAHBAAHGMHP => ODHNBMAOGDA;

	[DebuggerNonUserCode]
	public RepeatedField<uint> DFDLCIEFJNF => IMDJFAGKMGD;

	[DebuggerNonUserCode]
	public string JFBFGOGKOIH
	{
		get
		{
			return CHNJOCFOGGD;
		}
		set
		{
			CHNJOCFOGGD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint HHCCAHJMEKB
	{
		get
		{
			return ENNJLLLJGBC;
		}
		set
		{
			ENNJLLLJGBC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint EDEOEMFKHNK => FABOHEPPGNP;

	public string BLBAOLKJKLI => DDFILLABJKL;

	public RepeatedField<uint> OMCAIALPDBI => PAHBAAHGMHP;

	public RepeatedField<uint> ECFOPJMNFDP => DFDLCIEFJNF;

	public string NJDPBBKEGJK => JFBFGOGKOIH;

	public uint NJIJLOFCGGO => HHCCAHJMEKB;

	[DebuggerNonUserCode]
	public void MergeFrom(IJMALJNDOLO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.FABOHEPPGNP != 0)
			{
				FABOHEPPGNP = FAGMGGJEEDO.FABOHEPPGNP;
			}
			if (FAGMGGJEEDO.DDFILLABJKL.Length != 0)
			{
				DDFILLABJKL = FAGMGGJEEDO.DDFILLABJKL;
			}
			ODHNBMAOGDA.Add(FAGMGGJEEDO.ODHNBMAOGDA);
			IMDJFAGKMGD.Add(FAGMGGJEEDO.IMDJFAGKMGD);
			if (FAGMGGJEEDO.JFBFGOGKOIH.Length != 0)
			{
				JFBFGOGKOIH = FAGMGGJEEDO.JFBFGOGKOIH;
			}
			if (FAGMGGJEEDO.HHCCAHJMEKB != 0)
			{
				HHCCAHJMEKB = FAGMGGJEEDO.HHCCAHJMEKB;
			}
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
			case 16u:
				FABOHEPPGNP = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				DDFILLABJKL = NJLELAOLJLP.ReadString();
				break;
			case 32u:
			case 34u:
				ODHNBMAOGDA.AddEntriesFrom(NJLELAOLJLP, KFPLAIEEJFM);
				break;
			case 40u:
			case 42u:
				IMDJFAGKMGD.AddEntriesFrom(NJLELAOLJLP, IBKLDOBMDNE);
				break;
			case 50u:
				JFBFGOGKOIH = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				HHCCAHJMEKB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public IJMALJNDOLO Clone()
	{
		return new IJMALJNDOLO(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FABOHEPPGNP != 0)
		{
			num ^= FABOHEPPGNP.GetHashCode();
		}
		if (DDFILLABJKL.Length != 0)
		{
			num ^= DDFILLABJKL.GetHashCode();
		}
		num ^= ODHNBMAOGDA.GetHashCode();
		num ^= IMDJFAGKMGD.GetHashCode();
		if (JFBFGOGKOIH.Length != 0)
		{
			num ^= JFBFGOGKOIH.GetHashCode();
		}
		if (HHCCAHJMEKB != 0)
		{
			num ^= HHCCAHJMEKB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (FABOHEPPGNP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FABOHEPPGNP);
		}
		if (DDFILLABJKL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DDFILLABJKL);
		}
		num += ODHNBMAOGDA.CalculateSize(KFPLAIEEJFM);
		num += IMDJFAGKMGD.CalculateSize(IBKLDOBMDNE);
		if (JFBFGOGKOIH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JFBFGOGKOIH);
		}
		if (HHCCAHJMEKB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HHCCAHJMEKB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (FABOHEPPGNP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FABOHEPPGNP);
		}
		if (DDFILLABJKL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(DDFILLABJKL);
		}
		ODHNBMAOGDA.WriteTo(PIDKCNDGKEF, KFPLAIEEJFM);
		IMDJFAGKMGD.WriteTo(PIDKCNDGKEF, IBKLDOBMDNE);
		if (JFBFGOGKOIH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(JFBFGOGKOIH);
		}
		if (HHCCAHJMEKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(HHCCAHJMEKB);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(IJMALJNDOLO FAGMGGJEEDO)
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
		if (FABOHEPPGNP != FAGMGGJEEDO.FABOHEPPGNP)
		{
			return false;
		}
		if (DDFILLABJKL != FAGMGGJEEDO.DDFILLABJKL)
		{
			return false;
		}
		if (!ODHNBMAOGDA.Equals(FAGMGGJEEDO.ODHNBMAOGDA))
		{
			return false;
		}
		if (!IMDJFAGKMGD.Equals(FAGMGGJEEDO.IMDJFAGKMGD))
		{
			return false;
		}
		if (JFBFGOGKOIH != FAGMGGJEEDO.JFBFGOGKOIH)
		{
			return false;
		}
		if (HHCCAHJMEKB != FAGMGGJEEDO.HHCCAHJMEKB)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IJMALJNDOLO);
	}

	[DebuggerNonUserCode]
	public IJMALJNDOLO(IJMALJNDOLO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MCIFDMFHDLC = FAGMGGJEEDO.MCIFDMFHDLC;
		HCBJODBMHIK = FAGMGGJEEDO.HCBJODBMHIK;
		ODHNBMAOGDA = FAGMGGJEEDO.ODHNBMAOGDA.Clone();
		IMDJFAGKMGD = FAGMGGJEEDO.IMDJFAGKMGD.Clone();
		CHNJOCFOGGD = FAGMGGJEEDO.CHNJOCFOGGD;
		ENNJLLLJGBC = FAGMGGJEEDO.ENNJLLLJGBC;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IJMALJNDOLO()
	{
	}
}
