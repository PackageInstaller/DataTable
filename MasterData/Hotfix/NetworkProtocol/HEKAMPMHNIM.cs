using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HEKAMPMHNIM : IMessage<HEKAMPMHNIM>, IMessage, IEquatable<HEKAMPMHNIM>, IDeepCloneable<HEKAMPMHNIM>, IBufferMessage
{
	private static readonly MessageParser<HEKAMPMHNIM> MMNJJHHIGGP = new MessageParser<HEKAMPMHNIM>(() => new HEKAMPMHNIM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PLCEEJOMEIE = 1;

	private int LKKGOHOCMNJ;

	public const int LABCDAFKDOI = 2;

	private int BBIDLKAOJLP;

	public const int GGKFBHKANLA = 3;

	private uint ANIGEPFCIAD;

	public const int BEHPBBFNDMO = 4;

	private uint LKELOPHJIEH;

	public const int BLBLCMAPACI = 5;

	private static readonly FieldCodec<uint> ABFHHKLBCNI = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> OHEGDLLPADO = new RepeatedField<uint>();

	public const int FLPFENNLIDD = 6;

	private static readonly FieldCodec<PDGMKLNKBLL> FCGHLLPDAJN = FieldCodec.ForMessage(50u, PDGMKLNKBLL.IDHIIDONIOL);

	private readonly RepeatedField<PDGMKLNKBLL> PKFEECJBHFF = new RepeatedField<PDGMKLNKBLL>();

	public const int KHNBJIMCDFP = 7;

	private uint HFJGAGHEMNP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HEKAMPMHNIM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovItemReflection.Descriptor.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FGJNLDPGLHB
	{
		get
		{
			return LKKGOHOCMNJ;
		}
		set
		{
			LKKGOHOCMNJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ODKBLGEPPDD
	{
		get
		{
			return BBIDLKAOJLP;
		}
		set
		{
			BBIDLKAOJLP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GEHDGIPELJC
	{
		get
		{
			return LKELOPHJIEH;
		}
		set
		{
			LKELOPHJIEH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> OFCGMBCDNFE => OHEGDLLPADO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PDGMKLNKBLL> AMOLAHHJGOH => PKFEECJBHFF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MLCJMJCOHCL
	{
		get
		{
			return HFJGAGHEMNP;
		}
		set
		{
			HFJGAGHEMNP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HEKAMPMHNIM Clone()
	{
		return new HEKAMPMHNIM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HEKAMPMHNIM(HEKAMPMHNIM FAGMGGJEEDO)
		: this()
	{
		LKKGOHOCMNJ = FAGMGGJEEDO.LKKGOHOCMNJ;
		BBIDLKAOJLP = FAGMGGJEEDO.BBIDLKAOJLP;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		LKELOPHJIEH = FAGMGGJEEDO.LKELOPHJIEH;
		OHEGDLLPADO = FAGMGGJEEDO.OHEGDLLPADO.Clone();
		PKFEECJBHFF = FAGMGGJEEDO.PKFEECJBHFF.Clone();
		HFJGAGHEMNP = FAGMGGJEEDO.HFJGAGHEMNP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FGJNLDPGLHB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FGJNLDPGLHB);
		}
		if (ODKBLGEPPDD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ODKBLGEPPDD);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (GEHDGIPELJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GEHDGIPELJC);
		}
		num += OHEGDLLPADO.CalculateSize(ABFHHKLBCNI);
		num += PKFEECJBHFF.CalculateSize(FCGHLLPDAJN);
		if (MLCJMJCOHCL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MLCJMJCOHCL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FGJNLDPGLHB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(FGJNLDPGLHB);
		}
		if (ODKBLGEPPDD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(ODKBLGEPPDD);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (GEHDGIPELJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GEHDGIPELJC);
		}
		OHEGDLLPADO.WriteTo(ref PIDKCNDGKEF, ABFHHKLBCNI);
		PKFEECJBHFF.WriteTo(ref PIDKCNDGKEF, FCGHLLPDAJN);
		if (MLCJMJCOHCL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(MLCJMJCOHCL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HEKAMPMHNIM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HEKAMPMHNIM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FGJNLDPGLHB != 0)
			{
				FGJNLDPGLHB = FAGMGGJEEDO.FGJNLDPGLHB;
			}
			if (FAGMGGJEEDO.ODKBLGEPPDD != 0)
			{
				ODKBLGEPPDD = FAGMGGJEEDO.ODKBLGEPPDD;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.GEHDGIPELJC != 0)
			{
				GEHDGIPELJC = FAGMGGJEEDO.GEHDGIPELJC;
			}
			OHEGDLLPADO.Add(FAGMGGJEEDO.OHEGDLLPADO);
			PKFEECJBHFF.Add(FAGMGGJEEDO.PKFEECJBHFF);
			if (FAGMGGJEEDO.MLCJMJCOHCL != 0)
			{
				MLCJMJCOHCL = FAGMGGJEEDO.MLCJMJCOHCL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
			case 8u:
				FGJNLDPGLHB = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				ODKBLGEPPDD = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GEHDGIPELJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				OHEGDLLPADO.AddEntriesFrom(ref NJLELAOLJLP, ABFHHKLBCNI);
				break;
			case 50u:
				PKFEECJBHFF.AddEntriesFrom(ref NJLELAOLJLP, FCGHLLPDAJN);
				break;
			case 56u:
				MLCJMJCOHCL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FGJNLDPGLHB != 0)
		{
			num ^= FGJNLDPGLHB.GetHashCode();
		}
		if (ODKBLGEPPDD != 0)
		{
			num ^= ODKBLGEPPDD.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (GEHDGIPELJC != 0)
		{
			num ^= GEHDGIPELJC.GetHashCode();
		}
		num ^= OHEGDLLPADO.GetHashCode();
		num ^= PKFEECJBHFF.GetHashCode();
		if (MLCJMJCOHCL != 0)
		{
			num ^= MLCJMJCOHCL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HEKAMPMHNIM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FGJNLDPGLHB != FAGMGGJEEDO.FGJNLDPGLHB)
		{
			return false;
		}
		if (ODKBLGEPPDD != FAGMGGJEEDO.ODKBLGEPPDD)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (GEHDGIPELJC != FAGMGGJEEDO.GEHDGIPELJC)
		{
			return false;
		}
		if (!OHEGDLLPADO.Equals(FAGMGGJEEDO.OHEGDLLPADO))
		{
			return false;
		}
		if (!PKFEECJBHFF.Equals(FAGMGGJEEDO.PKFEECJBHFF))
		{
			return false;
		}
		if (MLCJMJCOHCL != FAGMGGJEEDO.MLCJMJCOHCL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HEKAMPMHNIM()
	{
	}
}
