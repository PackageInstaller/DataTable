using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DAFODEMNADM : IMessage<DAFODEMNADM>, IMessage, IEquatable<DAFODEMNADM>, IDeepCloneable<DAFODEMNADM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DAFODEMNADM> MMNJJHHIGGP = new MessageParser<DAFODEMNADM>(() => new DAFODEMNADM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KOIOAPDEELN = 1;

	private static readonly FieldCodec<EMNBFCMAIDN> LKLCNNPCFFP = FieldCodec.ForMessage(10u, EMNBFCMAIDN.IDHIIDONIOL);

	private readonly RepeatedField<EMNBFCMAIDN> HEOAPNBCCNK = new RepeatedField<EMNBFCMAIDN>();

	public const int JLAFGKIPNHP = 2;

	private long MBJOGHCHKED;

	public const int JEGADOOBOKO = 3;

	private static readonly MapField<long, EKGCDJIBGHF>.Codec JILNPHHEAGE = new MapField<long, EKGCDJIBGHF>.Codec(FieldCodec.ForInt64(8u, 0L), FieldCodec.ForMessage(18u, EKGCDJIBGHF.IDHIIDONIOL), 26u);

	private readonly MapField<long, EKGCDJIBGHF> NIGDEKJCPHG = new MapField<long, EKGCDJIBGHF>();

	public const int LAJALFJENKH = 4;

	private KDLIPBGCCCA PIHDDFKBLJN;

	public const int MHIDJFEILKH = 5;

	private static readonly MapField<uint, bool>.Codec IFCMKGPIBAK = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 42u);

	private readonly MapField<uint, bool> MKAAJFANEHK = new MapField<uint, bool>();

	public const int LPNIFPNICNF = 6;

	private uint IOGECOCCCDD;

	public const int GBKEJMLPIBH = 8;

	private uint NKGHIACJMGP;

	public const int EEMOOONGJBC = 9;

	private FPMMHDAJLHK FEIAOKGIDAA;

	public const int BAOPGGIHJAP = 10;

	private CONCICJNLAD KJMMOBHAHDE;

	public const int NNKHCNFPIAN = 11;

	private uint EPOBJFCNDEF;

	public const int KIOFDNGCKJC = 12;

	private uint PCIDMODDMFH;

	public const int DGGGMMDLHCE = 13;

	private uint NONMHGHFFIC;

	public const int LBFBACJOLOO = 14;

	private uint EPMGDCBPJHN;

	public const int KGCDJACMHPG = 16;

	private AKKPLCCMGEN FKPKNNIBPKH;

	public const int JMEMKKKFDEH = 17;

	private bool EOFODPJAFJO;

	public const int PAEFNNBEDPI = 18;

	private uint PKBDILILCKO;

	public const int AJCFFCEPGEP = 19;

	private static readonly FieldCodec<uint> DOHBIIDAADL = FieldCodec.ForUInt32(154u);

	private readonly RepeatedField<uint> BIMGDIKCJJA = new RepeatedField<uint>();

	public const int LOIFEAPPLMC = 20;

	private uint GLODKFLOMEM;

	public const int BKBCABEPLDI = 21;

	private uint FLGOGJLKNKH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DAFODEMNADM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EMNBFCMAIDN> GOHHEKLMNHK => HEOAPNBCCNK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GFLPPDNFHOG
	{
		get
		{
			return MBJOGHCHKED;
		}
		set
		{
			MBJOGHCHKED = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<long, EKGCDJIBGHF> LKOLGBFGPFJ => NIGDEKJCPHG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KDLIPBGCCCA IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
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
	public uint BANNNGIHCKD
	{
		get
		{
			return NKGHIACJMGP;
		}
		set
		{
			NKGHIACJMGP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FPMMHDAJLHK GMPFBICOKCG
	{
		get
		{
			return FEIAOKGIDAA;
		}
		set
		{
			FEIAOKGIDAA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MDKGIOCKMEP
	{
		get
		{
			return PCIDMODDMFH;
		}
		set
		{
			PCIDMODDMFH = value;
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
	public uint MCNINBCIEJH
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public int CalculateSize()
	{
		int num = 0;
		num += HEOAPNBCCNK.CalculateSize(LKLCNNPCFFP);
		if (GFLPPDNFHOG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GFLPPDNFHOG);
		}
		num += NIGDEKJCPHG.CalculateSize(JILNPHHEAGE);
		if (PIHDDFKBLJN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IILPPJKCLIO);
		}
		num += MKAAJFANEHK.CalculateSize(IFCMKGPIBAK);
		if (CMNFIDONDJH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CMNFIDONDJH);
		}
		if (BANNNGIHCKD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BANNNGIHCKD);
		}
		if (FEIAOKGIDAA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GMPFBICOKCG);
		}
		if (KJMMOBHAHDE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KDLNPIECBIH);
		}
		if (KJGPHDEPMHI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJGPHDEPMHI);
		}
		if (MDKGIOCKMEP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MDKGIOCKMEP);
		}
		if (PCMMOEJPPCC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PCMMOEJPPCC);
		}
		if (MCNINBCIEJH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCNINBCIEJH);
		}
		if (NEFLMLLJHBA != AKKPLCCMGEN.ReceiveNone)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)NEFLMLLJHBA);
		}
		if (KMALKBNLKLD)
		{
			num += 3;
		}
		if (NHHLBCFPEJL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NHHLBCFPEJL);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DAFODEMNADM);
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
			case 10u:
				HEOAPNBCCNK.AddEntriesFrom(ref NJLELAOLJLP, LKLCNNPCFFP);
				break;
			case 16u:
				GFLPPDNFHOG = NJLELAOLJLP.ReadInt64();
				break;
			case 26u:
				NIGDEKJCPHG.AddEntriesFrom(ref NJLELAOLJLP, JILNPHHEAGE);
				break;
			case 34u:
				if (PIHDDFKBLJN == null)
				{
					IILPPJKCLIO = new KDLIPBGCCCA();
				}
				NJLELAOLJLP.ReadMessage(IILPPJKCLIO);
				break;
			case 42u:
				MKAAJFANEHK.AddEntriesFrom(ref NJLELAOLJLP, IFCMKGPIBAK);
				break;
			case 48u:
				CMNFIDONDJH = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				BANNNGIHCKD = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				if (FEIAOKGIDAA == null)
				{
					GMPFBICOKCG = new FPMMHDAJLHK();
				}
				NJLELAOLJLP.ReadMessage(GMPFBICOKCG);
				break;
			case 82u:
				if (KJMMOBHAHDE == null)
				{
					KDLNPIECBIH = new CONCICJNLAD();
				}
				NJLELAOLJLP.ReadMessage(KDLNPIECBIH);
				break;
			case 88u:
				KJGPHDEPMHI = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				MDKGIOCKMEP = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				PCMMOEJPPCC = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				MCNINBCIEJH = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				NEFLMLLJHBA = (AKKPLCCMGEN)NJLELAOLJLP.ReadEnum();
				break;
			case 136u:
				KMALKBNLKLD = NJLELAOLJLP.ReadBool();
				break;
			case 144u:
				NHHLBCFPEJL = NJLELAOLJLP.ReadUInt32();
				break;
			case 152u:
			case 154u:
				BIMGDIKCJJA.AddEntriesFrom(ref NJLELAOLJLP, DOHBIIDAADL);
				break;
			case 160u:
				KDOLMIIOMOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 168u:
				PMIFFFKDEJO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DAFODEMNADM(DAFODEMNADM FAGMGGJEEDO)
		: this()
	{
		HEOAPNBCCNK = FAGMGGJEEDO.HEOAPNBCCNK.Clone();
		MBJOGHCHKED = FAGMGGJEEDO.MBJOGHCHKED;
		NIGDEKJCPHG = FAGMGGJEEDO.NIGDEKJCPHG.Clone();
		PIHDDFKBLJN = ((FAGMGGJEEDO.PIHDDFKBLJN != null) ? FAGMGGJEEDO.PIHDDFKBLJN.Clone() : null);
		MKAAJFANEHK = FAGMGGJEEDO.MKAAJFANEHK.Clone();
		IOGECOCCCDD = FAGMGGJEEDO.IOGECOCCCDD;
		NKGHIACJMGP = FAGMGGJEEDO.NKGHIACJMGP;
		FEIAOKGIDAA = ((FAGMGGJEEDO.FEIAOKGIDAA != null) ? FAGMGGJEEDO.FEIAOKGIDAA.Clone() : null);
		KJMMOBHAHDE = ((FAGMGGJEEDO.KJMMOBHAHDE != null) ? FAGMGGJEEDO.KJMMOBHAHDE.Clone() : null);
		EPOBJFCNDEF = FAGMGGJEEDO.EPOBJFCNDEF;
		PCIDMODDMFH = FAGMGGJEEDO.PCIDMODDMFH;
		NONMHGHFFIC = FAGMGGJEEDO.NONMHGHFFIC;
		EPMGDCBPJHN = FAGMGGJEEDO.EPMGDCBPJHN;
		FKPKNNIBPKH = FAGMGGJEEDO.FKPKNNIBPKH;
		EOFODPJAFJO = FAGMGGJEEDO.EOFODPJAFJO;
		PKBDILILCKO = FAGMGGJEEDO.PKBDILILCKO;
		BIMGDIKCJJA = FAGMGGJEEDO.BIMGDIKCJJA.Clone();
		GLODKFLOMEM = FAGMGGJEEDO.GLODKFLOMEM;
		FLGOGJLKNKH = FAGMGGJEEDO.FLGOGJLKNKH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DAFODEMNADM Clone()
	{
		return new DAFODEMNADM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DAFODEMNADM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		HEOAPNBCCNK.Add(FAGMGGJEEDO.HEOAPNBCCNK);
		if (FAGMGGJEEDO.GFLPPDNFHOG != 0L)
		{
			GFLPPDNFHOG = FAGMGGJEEDO.GFLPPDNFHOG;
		}
		NIGDEKJCPHG.Add(FAGMGGJEEDO.NIGDEKJCPHG);
		if (FAGMGGJEEDO.PIHDDFKBLJN != null)
		{
			if (PIHDDFKBLJN == null)
			{
				IILPPJKCLIO = new KDLIPBGCCCA();
			}
			IILPPJKCLIO.MergeFrom(FAGMGGJEEDO.IILPPJKCLIO);
		}
		MKAAJFANEHK.Add(FAGMGGJEEDO.MKAAJFANEHK);
		if (FAGMGGJEEDO.CMNFIDONDJH != 0)
		{
			CMNFIDONDJH = FAGMGGJEEDO.CMNFIDONDJH;
		}
		if (FAGMGGJEEDO.BANNNGIHCKD != 0)
		{
			BANNNGIHCKD = FAGMGGJEEDO.BANNNGIHCKD;
		}
		if (FAGMGGJEEDO.FEIAOKGIDAA != null)
		{
			if (FEIAOKGIDAA == null)
			{
				GMPFBICOKCG = new FPMMHDAJLHK();
			}
			GMPFBICOKCG.MergeFrom(FAGMGGJEEDO.GMPFBICOKCG);
		}
		if (FAGMGGJEEDO.KJMMOBHAHDE != null)
		{
			if (KJMMOBHAHDE == null)
			{
				KDLNPIECBIH = new CONCICJNLAD();
			}
			KDLNPIECBIH.MergeFrom(FAGMGGJEEDO.KDLNPIECBIH);
		}
		if (FAGMGGJEEDO.KJGPHDEPMHI != 0)
		{
			KJGPHDEPMHI = FAGMGGJEEDO.KJGPHDEPMHI;
		}
		if (FAGMGGJEEDO.MDKGIOCKMEP != 0)
		{
			MDKGIOCKMEP = FAGMGGJEEDO.MDKGIOCKMEP;
		}
		if (FAGMGGJEEDO.PCMMOEJPPCC != 0)
		{
			PCMMOEJPPCC = FAGMGGJEEDO.PCMMOEJPPCC;
		}
		if (FAGMGGJEEDO.MCNINBCIEJH != 0)
		{
			MCNINBCIEJH = FAGMGGJEEDO.MCNINBCIEJH;
		}
		if (FAGMGGJEEDO.NEFLMLLJHBA != AKKPLCCMGEN.ReceiveNone)
		{
			NEFLMLLJHBA = FAGMGGJEEDO.NEFLMLLJHBA;
		}
		if (FAGMGGJEEDO.KMALKBNLKLD)
		{
			KMALKBNLKLD = FAGMGGJEEDO.KMALKBNLKLD;
		}
		if (FAGMGGJEEDO.NHHLBCFPEJL != 0)
		{
			NHHLBCFPEJL = FAGMGGJEEDO.NHHLBCFPEJL;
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
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HEOAPNBCCNK.GetHashCode();
		if (GFLPPDNFHOG != 0L)
		{
			num ^= GFLPPDNFHOG.GetHashCode();
		}
		num ^= LKOLGBFGPFJ.GetHashCode();
		if (PIHDDFKBLJN != null)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		num ^= NMJMFMEOJBN.GetHashCode();
		if (CMNFIDONDJH != 0)
		{
			num ^= CMNFIDONDJH.GetHashCode();
		}
		if (BANNNGIHCKD != 0)
		{
			num ^= BANNNGIHCKD.GetHashCode();
		}
		if (FEIAOKGIDAA != null)
		{
			num ^= GMPFBICOKCG.GetHashCode();
		}
		if (KJMMOBHAHDE != null)
		{
			num ^= KDLNPIECBIH.GetHashCode();
		}
		if (KJGPHDEPMHI != 0)
		{
			num ^= KJGPHDEPMHI.GetHashCode();
		}
		if (MDKGIOCKMEP != 0)
		{
			num ^= MDKGIOCKMEP.GetHashCode();
		}
		if (PCMMOEJPPCC != 0)
		{
			num ^= PCMMOEJPPCC.GetHashCode();
		}
		if (MCNINBCIEJH != 0)
		{
			num ^= MCNINBCIEJH.GetHashCode();
		}
		if (NEFLMLLJHBA != AKKPLCCMGEN.ReceiveNone)
		{
			num ^= NEFLMLLJHBA.GetHashCode();
		}
		if (KMALKBNLKLD)
		{
			num ^= KMALKBNLKLD.GetHashCode();
		}
		if (NHHLBCFPEJL != 0)
		{
			num ^= NHHLBCFPEJL.GetHashCode();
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
	public DAFODEMNADM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DAFODEMNADM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HEOAPNBCCNK.Equals(FAGMGGJEEDO.HEOAPNBCCNK))
		{
			return false;
		}
		if (GFLPPDNFHOG != FAGMGGJEEDO.GFLPPDNFHOG)
		{
			return false;
		}
		if (!LKOLGBFGPFJ.Equals(FAGMGGJEEDO.LKOLGBFGPFJ))
		{
			return false;
		}
		if (!object.Equals(IILPPJKCLIO, FAGMGGJEEDO.IILPPJKCLIO))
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
		if (BANNNGIHCKD != FAGMGGJEEDO.BANNNGIHCKD)
		{
			return false;
		}
		if (!object.Equals(GMPFBICOKCG, FAGMGGJEEDO.GMPFBICOKCG))
		{
			return false;
		}
		if (!object.Equals(KDLNPIECBIH, FAGMGGJEEDO.KDLNPIECBIH))
		{
			return false;
		}
		if (KJGPHDEPMHI != FAGMGGJEEDO.KJGPHDEPMHI)
		{
			return false;
		}
		if (MDKGIOCKMEP != FAGMGGJEEDO.MDKGIOCKMEP)
		{
			return false;
		}
		if (PCMMOEJPPCC != FAGMGGJEEDO.PCMMOEJPPCC)
		{
			return false;
		}
		if (MCNINBCIEJH != FAGMGGJEEDO.MCNINBCIEJH)
		{
			return false;
		}
		if (NEFLMLLJHBA != FAGMGGJEEDO.NEFLMLLJHBA)
		{
			return false;
		}
		if (KMALKBNLKLD != FAGMGGJEEDO.KMALKBNLKLD)
		{
			return false;
		}
		if (NHHLBCFPEJL != FAGMGGJEEDO.NHHLBCFPEJL)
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

	public uint KGGCAEPMFHB()
	{
		return 11506u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		HEOAPNBCCNK.WriteTo(ref PIDKCNDGKEF, LKLCNNPCFFP);
		if (GFLPPDNFHOG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(GFLPPDNFHOG);
		}
		NIGDEKJCPHG.WriteTo(ref PIDKCNDGKEF, JILNPHHEAGE);
		if (PIHDDFKBLJN != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(IILPPJKCLIO);
		}
		MKAAJFANEHK.WriteTo(ref PIDKCNDGKEF, IFCMKGPIBAK);
		if (CMNFIDONDJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CMNFIDONDJH);
		}
		if (BANNNGIHCKD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(BANNNGIHCKD);
		}
		if (FEIAOKGIDAA != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(GMPFBICOKCG);
		}
		if (KJMMOBHAHDE != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(KDLNPIECBIH);
		}
		if (KJGPHDEPMHI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(KJGPHDEPMHI);
		}
		if (MDKGIOCKMEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(MDKGIOCKMEP);
		}
		if (PCMMOEJPPCC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(PCMMOEJPPCC);
		}
		if (MCNINBCIEJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(MCNINBCIEJH);
		}
		if (NEFLMLLJHBA != AKKPLCCMGEN.ReceiveNone)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteEnum((int)NEFLMLLJHBA);
		}
		if (KMALKBNLKLD)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteBool(KMALKBNLKLD);
		}
		if (NHHLBCFPEJL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(NHHLBCFPEJL);
		}
		BIMGDIKCJJA.WriteTo(ref PIDKCNDGKEF, DOHBIIDAADL);
		if (KDOLMIIOMOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt32(KDOLMIIOMOB);
		}
		if (PMIFFFKDEJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteUInt32(PMIFFFKDEJO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
