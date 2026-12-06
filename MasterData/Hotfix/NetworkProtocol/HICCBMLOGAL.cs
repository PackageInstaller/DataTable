using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HICCBMLOGAL : IMessage<HICCBMLOGAL>, IMessage, IEquatable<HICCBMLOGAL>, IDeepCloneable<HICCBMLOGAL>, IBufferMessage
{
	private static readonly MessageParser<HICCBMLOGAL> MMNJJHHIGGP = new MessageParser<HICCBMLOGAL>(() => new HICCBMLOGAL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFFMBDJNKKP = 1;

	private uint EACCAJKCJAG;

	public const int KDLLBIIFKEC = 2;

	private static readonly FieldCodec<uint> KJPMOCAGAAE = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> OPIIMLCPDJH = new RepeatedField<uint>();

	public const int JOIPCCCJHID = 3;

	private static readonly FieldCodec<uint> DHHKJHFFIGP = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> MKADNOINLNO = new RepeatedField<uint>();

	public const int COFKGLEHPEH = 4;

	private static readonly FieldCodec<uint> HAEJLAEFNFH = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> LIOCFPFHMOA = new RepeatedField<uint>();

	public const int GBAELBBNPGG = 5;

	private static readonly FieldCodec<uint> MMLDNCCNIII = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> ANPDIPKPBFA = new RepeatedField<uint>();

	public const int AGEOBGDKLPA = 6;

	private MALOBHBEHJC POONGLEDIDD;

	public const int MINJPMKGGGL = 7;

	private uint HBBFKEKOAMH;

	public const int FDDGALPAHKL = 8;

	private uint GFAPEEAPOOB;

	public const int GGKFBHKANLA = 9;

	private uint ANIGEPFCIAD;

	public const int IGDFNKPADKF = 10;

	private uint PCAADHDGDDA;

	public const int MGOBGABJPAH = 11;

	private uint ECDFHGINCPC;

	public const int ODIHBMFBBNL = 12;

	private uint PDECAHLOMNK;

	public const int LFNPDFKPDBA = 13;

	private bool OEDOHKDHNIF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HICCBMLOGAL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(14);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> MHBLLJFFIAP => OPIIMLCPDJH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> BOFAOOABIFC => MKADNOINLNO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> ODMADNJLOCE => LIOCFPFHMOA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> PFPEJMICMDM => ANPDIPKPBFA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MALOBHBEHJC PEBPKMBEJLF
	{
		get
		{
			return POONGLEDIDD;
		}
		set
		{
			POONGLEDIDD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ENPHACLCEEP
	{
		get
		{
			return HBBFKEKOAMH;
		}
		set
		{
			HBBFKEKOAMH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DPBILHEMKIP
	{
		get
		{
			return GFAPEEAPOOB;
		}
		set
		{
			GFAPEEAPOOB = value;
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LOHGMHOMCDJ
	{
		get
		{
			return PCAADHDGDDA;
		}
		set
		{
			PCAADHDGDDA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LDGIGHCJCIM
	{
		get
		{
			return ECDFHGINCPC;
		}
		set
		{
			ECDFHGINCPC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HILNIGOPFKD
	{
		get
		{
			return PDECAHLOMNK;
		}
		set
		{
			PDECAHLOMNK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool PBHAMKOHBPO
	{
		get
		{
			return OEDOHKDHNIF;
		}
		set
		{
			OEDOHKDHNIF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		num += OPIIMLCPDJH.CalculateSize(KJPMOCAGAAE);
		num += MKADNOINLNO.CalculateSize(DHHKJHFFIGP);
		num += LIOCFPFHMOA.CalculateSize(HAEJLAEFNFH);
		num += ANPDIPKPBFA.CalculateSize(MMLDNCCNIII);
		if (POONGLEDIDD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PEBPKMBEJLF);
		}
		if (ENPHACLCEEP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ENPHACLCEEP);
		}
		if (DPBILHEMKIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DPBILHEMKIP);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (LOHGMHOMCDJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LOHGMHOMCDJ);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		if (HILNIGOPFKD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HILNIGOPFKD);
		}
		if (PBHAMKOHBPO)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HICCBMLOGAL Clone()
	{
		return new HICCBMLOGAL(this);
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
			case 8u:
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				OPIIMLCPDJH.AddEntriesFrom(ref NJLELAOLJLP, KJPMOCAGAAE);
				break;
			case 24u:
			case 26u:
				MKADNOINLNO.AddEntriesFrom(ref NJLELAOLJLP, DHHKJHFFIGP);
				break;
			case 32u:
			case 34u:
				LIOCFPFHMOA.AddEntriesFrom(ref NJLELAOLJLP, HAEJLAEFNFH);
				break;
			case 40u:
			case 42u:
				ANPDIPKPBFA.AddEntriesFrom(ref NJLELAOLJLP, MMLDNCCNIII);
				break;
			case 50u:
				if (POONGLEDIDD == null)
				{
					PEBPKMBEJLF = new MALOBHBEHJC();
				}
				NJLELAOLJLP.ReadMessage(PEBPKMBEJLF);
				break;
			case 56u:
				ENPHACLCEEP = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				DPBILHEMKIP = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				LOHGMHOMCDJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				HILNIGOPFKD = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				PBHAMKOHBPO = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HICCBMLOGAL()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HICCBMLOGAL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HICCBMLOGAL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NEHAAJCANMG != 0)
		{
			NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
		}
		OPIIMLCPDJH.Add(FAGMGGJEEDO.OPIIMLCPDJH);
		MKADNOINLNO.Add(FAGMGGJEEDO.MKADNOINLNO);
		LIOCFPFHMOA.Add(FAGMGGJEEDO.LIOCFPFHMOA);
		ANPDIPKPBFA.Add(FAGMGGJEEDO.ANPDIPKPBFA);
		if (FAGMGGJEEDO.POONGLEDIDD != null)
		{
			if (POONGLEDIDD == null)
			{
				PEBPKMBEJLF = new MALOBHBEHJC();
			}
			PEBPKMBEJLF.MergeFrom(FAGMGGJEEDO.PEBPKMBEJLF);
		}
		if (FAGMGGJEEDO.ENPHACLCEEP != 0)
		{
			ENPHACLCEEP = FAGMGGJEEDO.ENPHACLCEEP;
		}
		if (FAGMGGJEEDO.DPBILHEMKIP != 0)
		{
			DPBILHEMKIP = FAGMGGJEEDO.DPBILHEMKIP;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.LOHGMHOMCDJ != 0)
		{
			LOHGMHOMCDJ = FAGMGGJEEDO.LOHGMHOMCDJ;
		}
		if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
		{
			LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
		}
		if (FAGMGGJEEDO.HILNIGOPFKD != 0)
		{
			HILNIGOPFKD = FAGMGGJEEDO.HILNIGOPFKD;
		}
		if (FAGMGGJEEDO.PBHAMKOHBPO)
		{
			PBHAMKOHBPO = FAGMGGJEEDO.PBHAMKOHBPO;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		OPIIMLCPDJH.WriteTo(ref PIDKCNDGKEF, KJPMOCAGAAE);
		MKADNOINLNO.WriteTo(ref PIDKCNDGKEF, DHHKJHFFIGP);
		LIOCFPFHMOA.WriteTo(ref PIDKCNDGKEF, HAEJLAEFNFH);
		ANPDIPKPBFA.WriteTo(ref PIDKCNDGKEF, MMLDNCCNIII);
		if (POONGLEDIDD != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(PEBPKMBEJLF);
		}
		if (ENPHACLCEEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(ENPHACLCEEP);
		}
		if (DPBILHEMKIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(DPBILHEMKIP);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (LOHGMHOMCDJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(LOHGMHOMCDJ);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (HILNIGOPFKD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(HILNIGOPFKD);
		}
		if (PBHAMKOHBPO)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteBool(PBHAMKOHBPO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		num ^= OPIIMLCPDJH.GetHashCode();
		num ^= MKADNOINLNO.GetHashCode();
		num ^= LIOCFPFHMOA.GetHashCode();
		num ^= ANPDIPKPBFA.GetHashCode();
		if (POONGLEDIDD != null)
		{
			num ^= PEBPKMBEJLF.GetHashCode();
		}
		if (ENPHACLCEEP != 0)
		{
			num ^= ENPHACLCEEP.GetHashCode();
		}
		if (DPBILHEMKIP != 0)
		{
			num ^= DPBILHEMKIP.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (LOHGMHOMCDJ != 0)
		{
			num ^= LOHGMHOMCDJ.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (HILNIGOPFKD != 0)
		{
			num ^= HILNIGOPFKD.GetHashCode();
		}
		if (PBHAMKOHBPO)
		{
			num ^= PBHAMKOHBPO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HICCBMLOGAL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (!OPIIMLCPDJH.Equals(FAGMGGJEEDO.OPIIMLCPDJH))
		{
			return false;
		}
		if (!MKADNOINLNO.Equals(FAGMGGJEEDO.MKADNOINLNO))
		{
			return false;
		}
		if (!LIOCFPFHMOA.Equals(FAGMGGJEEDO.LIOCFPFHMOA))
		{
			return false;
		}
		if (!ANPDIPKPBFA.Equals(FAGMGGJEEDO.ANPDIPKPBFA))
		{
			return false;
		}
		if (!object.Equals(PEBPKMBEJLF, FAGMGGJEEDO.PEBPKMBEJLF))
		{
			return false;
		}
		if (ENPHACLCEEP != FAGMGGJEEDO.ENPHACLCEEP)
		{
			return false;
		}
		if (DPBILHEMKIP != FAGMGGJEEDO.DPBILHEMKIP)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (LOHGMHOMCDJ != FAGMGGJEEDO.LOHGMHOMCDJ)
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (HILNIGOPFKD != FAGMGGJEEDO.HILNIGOPFKD)
		{
			return false;
		}
		if (PBHAMKOHBPO != FAGMGGJEEDO.PBHAMKOHBPO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HICCBMLOGAL(HICCBMLOGAL FAGMGGJEEDO)
		: this()
	{
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		OPIIMLCPDJH = FAGMGGJEEDO.OPIIMLCPDJH.Clone();
		MKADNOINLNO = FAGMGGJEEDO.MKADNOINLNO.Clone();
		LIOCFPFHMOA = FAGMGGJEEDO.LIOCFPFHMOA.Clone();
		ANPDIPKPBFA = FAGMGGJEEDO.ANPDIPKPBFA.Clone();
		POONGLEDIDD = ((FAGMGGJEEDO.POONGLEDIDD != null) ? FAGMGGJEEDO.POONGLEDIDD.Clone() : null);
		HBBFKEKOAMH = FAGMGGJEEDO.HBBFKEKOAMH;
		GFAPEEAPOOB = FAGMGGJEEDO.GFAPEEAPOOB;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		PCAADHDGDDA = FAGMGGJEEDO.PCAADHDGDDA;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		PDECAHLOMNK = FAGMGGJEEDO.PDECAHLOMNK;
		OEDOHKDHNIF = FAGMGGJEEDO.OEDOHKDHNIF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
