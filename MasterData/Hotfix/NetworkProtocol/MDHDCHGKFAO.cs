using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MDHDCHGKFAO : IMessage<MDHDCHGKFAO>, IMessage, IEquatable<MDHDCHGKFAO>, IDeepCloneable<MDHDCHGKFAO>, IBufferMessage
{
	private static readonly MessageParser<MDHDCHGKFAO> MMNJJHHIGGP = new MessageParser<MDHDCHGKFAO>(() => new MDHDCHGKFAO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GEKIDKDCIPL = 2;

	private LGMILHKLLEC EOALFNAECLJ;

	public const int IGEAAEOFHOB = 3;

	private KDLIPBGCCCA NJMCPAMMLML;

	public const int FNODPMBBJFL = 4;

	private static readonly FieldCodec<HDOGMOGJNHB> LNKNAKKBGCM = FieldCodec.ForMessage(34u, HDOGMOGJNHB.IDHIIDONIOL);

	private readonly RepeatedField<HDOGMOGJNHB> CJIANMPGLNO = new RepeatedField<HDOGMOGJNHB>();

	public const int CNFMCPKGINF = 5;

	private uint OBIJAFOEILH;

	public const int MHIDJFEILKH = 6;

	private static readonly MapField<uint, bool>.Codec IFCMKGPIBAK = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 50u);

	private readonly MapField<uint, bool> MKAAJFANEHK = new MapField<uint, bool>();

	public const int LPNIFPNICNF = 7;

	private uint IOGECOCCCDD;

	public const int KOIOAPDEELN = 15;

	private static readonly FieldCodec<EMNBFCMAIDN> LKLCNNPCFFP = FieldCodec.ForMessage(122u, EMNBFCMAIDN.IDHIIDONIOL);

	private readonly RepeatedField<EMNBFCMAIDN> HEOAPNBCCNK = new RepeatedField<EMNBFCMAIDN>();

	public const int NNKHCNFPIAN = 11;

	private uint EPOBJFCNDEF;

	public const int DGGGMMDLHCE = 12;

	private uint NONMHGHFFIC;

	public const int BAOPGGIHJAP = 13;

	private CONCICJNLAD KJMMOBHAHDE;

	public const int LBFBACJOLOO = 14;

	private int EPMGDCBPJHN;

	public const int AHKNDIPPLFA = 16;

	private static readonly FieldCodec<KNPAOLFBAAF> CJFMDJKPLKO = FieldCodec.ForMessage(130u, KNPAOLFBAAF.IDHIIDONIOL);

	private readonly RepeatedField<KNPAOLFBAAF> OKDEENAOLBP = new RepeatedField<KNPAOLFBAAF>();

	public const int KGCDJACMHPG = 18;

	private AKKPLCCMGEN FKPKNNIBPKH;

	public const int PAEFNNBEDPI = 19;

	private uint PKBDILILCKO;

	public const int JMEMKKKFDEH = 20;

	private bool EOFODPJAFJO;

	public const int AJCFFCEPGEP = 21;

	private static readonly FieldCodec<uint> DOHBIIDAADL = FieldCodec.ForUInt32(170u);

	private readonly RepeatedField<uint> BIMGDIKCJJA = new RepeatedField<uint>();

	public const int LOIFEAPPLMC = 22;

	private uint GLODKFLOMEM;

	public const int BKBCABEPLDI = 23;

	private uint FLGOGJLKNKH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MDHDCHGKFAO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LGMILHKLLEC IFFPPDILBLP
	{
		get
		{
			return EOALFNAECLJ;
		}
		set
		{
			EOALFNAECLJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KDLIPBGCCCA NGJBCMMILMM
	{
		get
		{
			return NJMCPAMMLML;
		}
		set
		{
			NJMCPAMMLML = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HDOGMOGJNHB> KKCNHFMMJPK => CJIANMPGLNO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NEPCGPHBDFO
	{
		get
		{
			return OBIJAFOEILH;
		}
		set
		{
			OBIJAFOEILH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> NMJMFMEOJBN => MKAAJFANEHK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CMNFIDONDJH
	{
		get
		{
			return IOGECOCCCDD;
		}
		set
		{
			IOGECOCCCDD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EMNBFCMAIDN> GOHHEKLMNHK => HEOAPNBCCNK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KJGPHDEPMHI
	{
		get
		{
			return EPOBJFCNDEF;
		}
		set
		{
			EPOBJFCNDEF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PCMMOEJPPCC
	{
		get
		{
			return NONMHGHFFIC;
		}
		set
		{
			NONMHGHFFIC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CONCICJNLAD KDLNPIECBIH
	{
		get
		{
			return KJMMOBHAHDE;
		}
		set
		{
			KJMMOBHAHDE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MCNINBCIEJH
	{
		get
		{
			return EPMGDCBPJHN;
		}
		set
		{
			EPMGDCBPJHN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<KNPAOLFBAAF> NJHLBGIDIPP => OKDEENAOLBP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AKKPLCCMGEN NEFLMLLJHBA
	{
		get
		{
			return FKPKNNIBPKH;
		}
		set
		{
			FKPKNNIBPKH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NHHLBCFPEJL
	{
		get
		{
			return PKBDILILCKO;
		}
		set
		{
			PKBDILILCKO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool KMALKBNLKLD
	{
		get
		{
			return EOFODPJAFJO;
		}
		set
		{
			EOFODPJAFJO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> GKCJNLFBDAG => BIMGDIKCJJA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KDOLMIIOMOB
	{
		get
		{
			return GLODKFLOMEM;
		}
		set
		{
			GLODKFLOMEM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PMIFFFKDEJO
	{
		get
		{
			return FLGOGJLKNKH;
		}
		set
		{
			FLGOGJLKNKH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MDHDCHGKFAO(MDHDCHGKFAO FAGMGGJEEDO)
		: this()
	{
		EOALFNAECLJ = ((FAGMGGJEEDO.EOALFNAECLJ != null) ? FAGMGGJEEDO.EOALFNAECLJ.Clone() : null);
		NJMCPAMMLML = ((FAGMGGJEEDO.NJMCPAMMLML != null) ? FAGMGGJEEDO.NJMCPAMMLML.Clone() : null);
		CJIANMPGLNO = FAGMGGJEEDO.CJIANMPGLNO.Clone();
		OBIJAFOEILH = FAGMGGJEEDO.OBIJAFOEILH;
		MKAAJFANEHK = FAGMGGJEEDO.MKAAJFANEHK.Clone();
		IOGECOCCCDD = FAGMGGJEEDO.IOGECOCCCDD;
		HEOAPNBCCNK = FAGMGGJEEDO.HEOAPNBCCNK.Clone();
		EPOBJFCNDEF = FAGMGGJEEDO.EPOBJFCNDEF;
		NONMHGHFFIC = FAGMGGJEEDO.NONMHGHFFIC;
		KJMMOBHAHDE = ((FAGMGGJEEDO.KJMMOBHAHDE != null) ? FAGMGGJEEDO.KJMMOBHAHDE.Clone() : null);
		EPMGDCBPJHN = FAGMGGJEEDO.EPMGDCBPJHN;
		OKDEENAOLBP = FAGMGGJEEDO.OKDEENAOLBP.Clone();
		FKPKNNIBPKH = FAGMGGJEEDO.FKPKNNIBPKH;
		PKBDILILCKO = FAGMGGJEEDO.PKBDILILCKO;
		EOFODPJAFJO = FAGMGGJEEDO.EOFODPJAFJO;
		BIMGDIKCJJA = FAGMGGJEEDO.BIMGDIKCJJA.Clone();
		GLODKFLOMEM = FAGMGGJEEDO.GLODKFLOMEM;
		FLGOGJLKNKH = FAGMGGJEEDO.FLGOGJLKNKH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MDHDCHGKFAO Clone()
	{
		return new MDHDCHGKFAO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EOALFNAECLJ != null)
		{
			num ^= IFFPPDILBLP.GetHashCode();
		}
		if (NJMCPAMMLML != null)
		{
			num ^= NGJBCMMILMM.GetHashCode();
		}
		num ^= CJIANMPGLNO.GetHashCode();
		if (NEPCGPHBDFO != 0)
		{
			num ^= NEPCGPHBDFO.GetHashCode();
		}
		num ^= NMJMFMEOJBN.GetHashCode();
		if (CMNFIDONDJH != 0)
		{
			num ^= CMNFIDONDJH.GetHashCode();
		}
		num ^= HEOAPNBCCNK.GetHashCode();
		if (KJGPHDEPMHI != 0)
		{
			num ^= KJGPHDEPMHI.GetHashCode();
		}
		if (PCMMOEJPPCC != 0)
		{
			num ^= PCMMOEJPPCC.GetHashCode();
		}
		if (KJMMOBHAHDE != null)
		{
			num ^= KDLNPIECBIH.GetHashCode();
		}
		if (MCNINBCIEJH != 0)
		{
			num ^= MCNINBCIEJH.GetHashCode();
		}
		num ^= OKDEENAOLBP.GetHashCode();
		if (NEFLMLLJHBA != AKKPLCCMGEN.ReceiveNone)
		{
			num ^= NEFLMLLJHBA.GetHashCode();
		}
		if (NHHLBCFPEJL != 0)
		{
			num ^= NHHLBCFPEJL.GetHashCode();
		}
		if (KMALKBNLKLD)
		{
			num ^= KMALKBNLKLD.GetHashCode();
		}
		num ^= BIMGDIKCJJA.GetHashCode();
		if (KDOLMIIOMOB != 0)
		{
			num ^= KDOLMIIOMOB.GetHashCode();
		}
		if (PMIFFFKDEJO != 0)
		{
			num ^= PMIFFFKDEJO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
			case 18u:
				if (EOALFNAECLJ == null)
				{
					IFFPPDILBLP = new LGMILHKLLEC();
				}
				NJLELAOLJLP.ReadMessage(IFFPPDILBLP);
				break;
			case 26u:
				if (NJMCPAMMLML == null)
				{
					NGJBCMMILMM = new KDLIPBGCCCA();
				}
				NJLELAOLJLP.ReadMessage(NGJBCMMILMM);
				break;
			case 34u:
				CJIANMPGLNO.AddEntriesFrom(ref NJLELAOLJLP, LNKNAKKBGCM);
				break;
			case 40u:
				NEPCGPHBDFO = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				MKAAJFANEHK.AddEntriesFrom(ref NJLELAOLJLP, IFCMKGPIBAK);
				break;
			case 56u:
				CMNFIDONDJH = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				KJGPHDEPMHI = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				PCMMOEJPPCC = NJLELAOLJLP.ReadUInt32();
				break;
			case 106u:
				if (KJMMOBHAHDE == null)
				{
					KDLNPIECBIH = new CONCICJNLAD();
				}
				NJLELAOLJLP.ReadMessage(KDLNPIECBIH);
				break;
			case 112u:
				MCNINBCIEJH = NJLELAOLJLP.ReadInt32();
				break;
			case 122u:
				HEOAPNBCCNK.AddEntriesFrom(ref NJLELAOLJLP, LKLCNNPCFFP);
				break;
			case 130u:
				OKDEENAOLBP.AddEntriesFrom(ref NJLELAOLJLP, CJFMDJKPLKO);
				break;
			case 144u:
				NEFLMLLJHBA = (AKKPLCCMGEN)NJLELAOLJLP.ReadEnum();
				break;
			case 152u:
				NHHLBCFPEJL = NJLELAOLJLP.ReadUInt32();
				break;
			case 160u:
				KMALKBNLKLD = NJLELAOLJLP.ReadBool();
				break;
			case 168u:
			case 170u:
				BIMGDIKCJJA.AddEntriesFrom(ref NJLELAOLJLP, DOHBIIDAADL);
				break;
			case 176u:
				KDOLMIIOMOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 184u:
				PMIFFFKDEJO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MDHDCHGKFAO()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MDHDCHGKFAO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EOALFNAECLJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(IFFPPDILBLP);
		}
		if (NJMCPAMMLML != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(NGJBCMMILMM);
		}
		CJIANMPGLNO.WriteTo(ref PIDKCNDGKEF, LNKNAKKBGCM);
		if (NEPCGPHBDFO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NEPCGPHBDFO);
		}
		MKAAJFANEHK.WriteTo(ref PIDKCNDGKEF, IFCMKGPIBAK);
		if (CMNFIDONDJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(CMNFIDONDJH);
		}
		if (KJGPHDEPMHI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(KJGPHDEPMHI);
		}
		if (PCMMOEJPPCC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(PCMMOEJPPCC);
		}
		if (KJMMOBHAHDE != null)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(KDLNPIECBIH);
		}
		if (MCNINBCIEJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteInt32(MCNINBCIEJH);
		}
		HEOAPNBCCNK.WriteTo(ref PIDKCNDGKEF, LKLCNNPCFFP);
		OKDEENAOLBP.WriteTo(ref PIDKCNDGKEF, CJFMDJKPLKO);
		if (NEFLMLLJHBA != AKKPLCCMGEN.ReceiveNone)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteEnum((int)NEFLMLLJHBA);
		}
		if (NHHLBCFPEJL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(NHHLBCFPEJL);
		}
		if (KMALKBNLKLD)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteBool(KMALKBNLKLD);
		}
		BIMGDIKCJJA.WriteTo(ref PIDKCNDGKEF, DOHBIIDAADL);
		if (KDOLMIIOMOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteUInt32(KDOLMIIOMOB);
		}
		if (PMIFFFKDEJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 1);
			PIDKCNDGKEF.WriteUInt32(PMIFFFKDEJO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MDHDCHGKFAO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EOALFNAECLJ != null)
		{
			if (EOALFNAECLJ == null)
			{
				IFFPPDILBLP = new LGMILHKLLEC();
			}
			IFFPPDILBLP.MergeFrom(FAGMGGJEEDO.IFFPPDILBLP);
		}
		if (FAGMGGJEEDO.NJMCPAMMLML != null)
		{
			if (NJMCPAMMLML == null)
			{
				NGJBCMMILMM = new KDLIPBGCCCA();
			}
			NGJBCMMILMM.MergeFrom(FAGMGGJEEDO.NGJBCMMILMM);
		}
		CJIANMPGLNO.Add(FAGMGGJEEDO.CJIANMPGLNO);
		if (FAGMGGJEEDO.NEPCGPHBDFO != 0)
		{
			NEPCGPHBDFO = FAGMGGJEEDO.NEPCGPHBDFO;
		}
		MKAAJFANEHK.Add(FAGMGGJEEDO.MKAAJFANEHK);
		if (FAGMGGJEEDO.CMNFIDONDJH != 0)
		{
			CMNFIDONDJH = FAGMGGJEEDO.CMNFIDONDJH;
		}
		HEOAPNBCCNK.Add(FAGMGGJEEDO.HEOAPNBCCNK);
		if (FAGMGGJEEDO.KJGPHDEPMHI != 0)
		{
			KJGPHDEPMHI = FAGMGGJEEDO.KJGPHDEPMHI;
		}
		if (FAGMGGJEEDO.PCMMOEJPPCC != 0)
		{
			PCMMOEJPPCC = FAGMGGJEEDO.PCMMOEJPPCC;
		}
		if (FAGMGGJEEDO.KJMMOBHAHDE != null)
		{
			if (KJMMOBHAHDE == null)
			{
				KDLNPIECBIH = new CONCICJNLAD();
			}
			KDLNPIECBIH.MergeFrom(FAGMGGJEEDO.KDLNPIECBIH);
		}
		if (FAGMGGJEEDO.MCNINBCIEJH != 0)
		{
			MCNINBCIEJH = FAGMGGJEEDO.MCNINBCIEJH;
		}
		OKDEENAOLBP.Add(FAGMGGJEEDO.OKDEENAOLBP);
		if (FAGMGGJEEDO.NEFLMLLJHBA != AKKPLCCMGEN.ReceiveNone)
		{
			NEFLMLLJHBA = FAGMGGJEEDO.NEFLMLLJHBA;
		}
		if (FAGMGGJEEDO.NHHLBCFPEJL != 0)
		{
			NHHLBCFPEJL = FAGMGGJEEDO.NHHLBCFPEJL;
		}
		if (FAGMGGJEEDO.KMALKBNLKLD)
		{
			KMALKBNLKLD = FAGMGGJEEDO.KMALKBNLKLD;
		}
		BIMGDIKCJJA.Add(FAGMGGJEEDO.BIMGDIKCJJA);
		if (FAGMGGJEEDO.KDOLMIIOMOB != 0)
		{
			KDOLMIIOMOB = FAGMGGJEEDO.KDOLMIIOMOB;
		}
		if (FAGMGGJEEDO.PMIFFFKDEJO != 0)
		{
			PMIFFFKDEJO = FAGMGGJEEDO.PMIFFFKDEJO;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EOALFNAECLJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IFFPPDILBLP);
		}
		if (NJMCPAMMLML != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NGJBCMMILMM);
		}
		num += CJIANMPGLNO.CalculateSize(LNKNAKKBGCM);
		if (NEPCGPHBDFO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEPCGPHBDFO);
		}
		num += MKAAJFANEHK.CalculateSize(IFCMKGPIBAK);
		if (CMNFIDONDJH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CMNFIDONDJH);
		}
		num += HEOAPNBCCNK.CalculateSize(LKLCNNPCFFP);
		if (KJGPHDEPMHI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJGPHDEPMHI);
		}
		if (PCMMOEJPPCC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PCMMOEJPPCC);
		}
		if (KJMMOBHAHDE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KDLNPIECBIH);
		}
		if (MCNINBCIEJH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MCNINBCIEJH);
		}
		num += OKDEENAOLBP.CalculateSize(CJFMDJKPLKO);
		if (NEFLMLLJHBA != AKKPLCCMGEN.ReceiveNone)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)NEFLMLLJHBA);
		}
		if (NHHLBCFPEJL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NHHLBCFPEJL);
		}
		if (KMALKBNLKLD)
		{
			num += 3;
		}
		num += BIMGDIKCJJA.CalculateSize(DOHBIIDAADL);
		if (KDOLMIIOMOB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KDOLMIIOMOB);
		}
		if (PMIFFFKDEJO != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PMIFFFKDEJO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MDHDCHGKFAO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(IFFPPDILBLP, FAGMGGJEEDO.IFFPPDILBLP))
		{
			return false;
		}
		if (!object.Equals(NGJBCMMILMM, FAGMGGJEEDO.NGJBCMMILMM))
		{
			return false;
		}
		if (!CJIANMPGLNO.Equals(FAGMGGJEEDO.CJIANMPGLNO))
		{
			return false;
		}
		if (NEPCGPHBDFO != FAGMGGJEEDO.NEPCGPHBDFO)
		{
			return false;
		}
		if (!NMJMFMEOJBN.Equals(FAGMGGJEEDO.NMJMFMEOJBN))
		{
			return false;
		}
		if (CMNFIDONDJH != FAGMGGJEEDO.CMNFIDONDJH)
		{
			return false;
		}
		if (!HEOAPNBCCNK.Equals(FAGMGGJEEDO.HEOAPNBCCNK))
		{
			return false;
		}
		if (KJGPHDEPMHI != FAGMGGJEEDO.KJGPHDEPMHI)
		{
			return false;
		}
		if (PCMMOEJPPCC != FAGMGGJEEDO.PCMMOEJPPCC)
		{
			return false;
		}
		if (!object.Equals(KDLNPIECBIH, FAGMGGJEEDO.KDLNPIECBIH))
		{
			return false;
		}
		if (MCNINBCIEJH != FAGMGGJEEDO.MCNINBCIEJH)
		{
			return false;
		}
		if (!OKDEENAOLBP.Equals(FAGMGGJEEDO.OKDEENAOLBP))
		{
			return false;
		}
		if (NEFLMLLJHBA != FAGMGGJEEDO.NEFLMLLJHBA)
		{
			return false;
		}
		if (NHHLBCFPEJL != FAGMGGJEEDO.NHHLBCFPEJL)
		{
			return false;
		}
		if (KMALKBNLKLD != FAGMGGJEEDO.KMALKBNLKLD)
		{
			return false;
		}
		if (!BIMGDIKCJJA.Equals(FAGMGGJEEDO.BIMGDIKCJJA))
		{
			return false;
		}
		if (KDOLMIIOMOB != FAGMGGJEEDO.KDOLMIIOMOB)
		{
			return false;
		}
		if (PMIFFFKDEJO != FAGMGGJEEDO.PMIFFFKDEJO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
