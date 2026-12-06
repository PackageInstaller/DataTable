using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EOCBKKBJFJM : IMessage<EOCBKKBJFJM>, IMessage, IEquatable<EOCBKKBJFJM>, IDeepCloneable<EOCBKKBJFJM>, IBufferMessage
{
	private static readonly MessageParser<EOCBKKBJFJM> MMNJJHHIGGP = new MessageParser<EOCBKKBJFJM>(() => new EOCBKKBJFJM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DLBKJPPCCOB = 1;

	private static readonly MapField<uint, HBINEAKOOGO>.Codec IIGAHBOAKFJ = new MapField<uint, HBINEAKOOGO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HBINEAKOOGO.IDHIIDONIOL), 10u);

	private readonly MapField<uint, HBINEAKOOGO> LOMMLHFDEBO = new MapField<uint, HBINEAKOOGO>();

	public const int MLHNPMKKCGL = 2;

	private bool HOCOELALJCN;

	public const int JPGLLBOHKLL = 4;

	private static readonly MapField<uint, JDEJMJAMGAI>.Codec DIBAPNPLGHK = new MapField<uint, JDEJMJAMGAI>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JDEJMJAMGAI.IDHIIDONIOL), 34u);

	private readonly MapField<uint, JDEJMJAMGAI> CGMEBDNGHBD = new MapField<uint, JDEJMJAMGAI>();

	public const int ABHONKGKDEI = 5;

	private static readonly MapField<uint, JELEDKIGEGF>.Codec KKAIAEOGDGL = new MapField<uint, JELEDKIGEGF>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JELEDKIGEGF.IDHIIDONIOL), 42u);

	private readonly MapField<uint, JELEDKIGEGF> GFMHNLHHECA = new MapField<uint, JELEDKIGEGF>();

	public const int DGMBMEGHOJN = 6;

	private static readonly FieldCodec<uint> LMAEHDMPNLA = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> CDKIAAKFBPD = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EOCBKKBJFJM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => AfkReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, HBINEAKOOGO> MDOEPDEILIN => LOMMLHFDEBO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool GKAJGGPDEPI
	{
		get
		{
			return HOCOELALJCN;
		}
		set
		{
			HOCOELALJCN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, JDEJMJAMGAI> FDAHKFEJPBI => CGMEBDNGHBD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, JELEDKIGEGF> BOIFOEHKONO => GFMHNLHHECA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> CNOGGPFOGFB => CDKIAAKFBPD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EOCBKKBJFJM Clone()
	{
		return new EOCBKKBJFJM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EOCBKKBJFJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
			if (FAGMGGJEEDO.GKAJGGPDEPI)
			{
				GKAJGGPDEPI = FAGMGGJEEDO.GKAJGGPDEPI;
			}
			CGMEBDNGHBD.Add(FAGMGGJEEDO.CGMEBDNGHBD);
			GFMHNLHHECA.Add(FAGMGGJEEDO.GFMHNLHHECA);
			CDKIAAKFBPD.Add(FAGMGGJEEDO.CDKIAAKFBPD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EOCBKKBJFJM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EOCBKKBJFJM(EOCBKKBJFJM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
		HOCOELALJCN = FAGMGGJEEDO.HOCOELALJCN;
		CGMEBDNGHBD = FAGMGGJEEDO.CGMEBDNGHBD.Clone();
		GFMHNLHHECA = FAGMGGJEEDO.GFMHNLHHECA.Clone();
		CDKIAAKFBPD = FAGMGGJEEDO.CDKIAAKFBPD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MDOEPDEILIN.GetHashCode();
		if (GKAJGGPDEPI)
		{
			num ^= GKAJGGPDEPI.GetHashCode();
		}
		num ^= FDAHKFEJPBI.GetHashCode();
		num ^= BOIFOEHKONO.GetHashCode();
		num ^= CDKIAAKFBPD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 10u:
				LOMMLHFDEBO.AddEntriesFrom(ref NJLELAOLJLP, IIGAHBOAKFJ);
				break;
			case 16u:
				GKAJGGPDEPI = NJLELAOLJLP.ReadBool();
				break;
			case 34u:
				CGMEBDNGHBD.AddEntriesFrom(ref NJLELAOLJLP, DIBAPNPLGHK);
				break;
			case 42u:
				GFMHNLHHECA.AddEntriesFrom(ref NJLELAOLJLP, KKAIAEOGDGL);
				break;
			case 48u:
			case 50u:
				CDKIAAKFBPD.AddEntriesFrom(ref NJLELAOLJLP, LMAEHDMPNLA);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(ref PIDKCNDGKEF, IIGAHBOAKFJ);
		if (GKAJGGPDEPI)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(GKAJGGPDEPI);
		}
		CGMEBDNGHBD.WriteTo(ref PIDKCNDGKEF, DIBAPNPLGHK);
		GFMHNLHHECA.WriteTo(ref PIDKCNDGKEF, KKAIAEOGDGL);
		CDKIAAKFBPD.WriteTo(ref PIDKCNDGKEF, LMAEHDMPNLA);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EOCBKKBJFJM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(EOCBKKBJFJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!MDOEPDEILIN.Equals(FAGMGGJEEDO.MDOEPDEILIN))
		{
			return false;
		}
		if (GKAJGGPDEPI != FAGMGGJEEDO.GKAJGGPDEPI)
		{
			return false;
		}
		if (!FDAHKFEJPBI.Equals(FAGMGGJEEDO.FDAHKFEJPBI))
		{
			return false;
		}
		if (!BOIFOEHKONO.Equals(FAGMGGJEEDO.BOIFOEHKONO))
		{
			return false;
		}
		if (!CDKIAAKFBPD.Equals(FAGMGGJEEDO.CDKIAAKFBPD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += LOMMLHFDEBO.CalculateSize(IIGAHBOAKFJ);
		if (GKAJGGPDEPI)
		{
			num += 2;
		}
		num += CGMEBDNGHBD.CalculateSize(DIBAPNPLGHK);
		num += GFMHNLHHECA.CalculateSize(KKAIAEOGDGL);
		num += CDKIAAKFBPD.CalculateSize(LMAEHDMPNLA);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
