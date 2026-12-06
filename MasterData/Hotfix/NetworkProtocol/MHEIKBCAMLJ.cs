using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MHEIKBCAMLJ : IMessage<MHEIKBCAMLJ>, IMessage, IEquatable<MHEIKBCAMLJ>, IDeepCloneable<MHEIKBCAMLJ>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class FMMNGLBJBIB
	{
		public enum ADBEDBBBBNB
		{
			[OriginalName("None")]
			None,
			[OriginalName("StepA")]
			StepA,
			[OriginalName("StepB")]
			StepB,
			[OriginalName("Final")]
			Final
		}
	}

	private static readonly MessageParser<MHEIKBCAMLJ> MMNJJHHIGGP = new MessageParser<MHEIKBCAMLJ>(() => new MHEIKBCAMLJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ANACHCILDNM = 5;

	private static readonly MapField<uint, uint>.Codec KAGGEEMJOIJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> MNBMGEJHOKP = new MapField<uint, uint>();

	public const int HIMLOJGCOLN = 16;

	private EKFLFDGIBAD DJBCPDKEIJP;

	public const int FFOOOMJMCIH = 10;

	private static readonly FieldCodec<uint> PCNKBJBCHBH = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> JFPAFIAMLCJ = new RepeatedField<uint>();

	public const int GGHBAOLOMIO = 20;

	private static readonly FieldCodec<uint> KNHBLCMOJHF = FieldCodec.ForUInt32(162u);

	private readonly RepeatedField<uint> NEGHPIFHMJD = new RepeatedField<uint>();

	public const int GCCDPAPKPMF = 22;

	private static readonly MapField<uint, uint>.Codec IEILMFJBGCK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 178u);

	private readonly MapField<uint, uint> JKGJLAMNAPC = new MapField<uint, uint>();

	public const int MBHMHOAELKP = 23;

	private bool KNHJPDDBLMJ;

	public const int IFMPHJGCJCN = 24;

	private bool BJLHILDNFDC;

	public const int NIGFLBAMLCM = 26;

	private uint IHNABFGCNPL;

	public const int EKEDFPJIHCF = 27;

	private bool NPBJGAMOAIK;

	public const int CNFMCPKGINF = 3;

	private uint OBIJAFOEILH;

	public const int HOKNFLKLABA = 13;

	private uint CDOOENILAEC;

	public const int EBPKCGOHPKD = 1;

	private uint ADIGBNCLOPB;

	public const int MMBJPADDAAN = 2;

	private uint JCLIPHBEHAN;

	public const int FLHGIINBKLA = 17;

	private MPGAGMAKMGJ BBCDNNHEONE;

	public const int JMJIEENIPAB = 18;

	private uint AHIEAJLLHHD;

	public const int GJOMJDOCIDA = 21;

	private static readonly MapField<uint, uint>.Codec ENKCNJGCNMN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 170u);

	private readonly MapField<uint, uint> OKFPLKAKKAL = new MapField<uint, uint>();

	public const int KDHJGDLHCMD = 25;

	private static readonly MapField<uint, JGDOJLGJDMC>.Codec AIEFMGHPEPG = new MapField<uint, JGDOJLGJDMC>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JGDOJLGJDMC.IDHIIDONIOL), 202u);

	private readonly MapField<uint, JGDOJLGJDMC> OIKPPHOBLIO = new MapField<uint, JGDOJLGJDMC>();

	public const int MEMAIFLBBKF = 28;

	private bool KGKGACKEJHA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MHEIKBCAMLJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> PNBGKBJECFF => MNBMGEJHOKP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public EKFLFDGIBAD HIOFFGAEMLO
	{
		get
		{
			return DJBCPDKEIJP;
		}
		set
		{
			DJBCPDKEIJP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public RepeatedField<uint> FDKLJEDEHJB => JFPAFIAMLCJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public RepeatedField<uint> INBKEADFBPG => NEGHPIFHMJD;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> JBKOIPPEGJK => JKGJLAMNAPC;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IOKFGCPHJBB
	{
		get
		{
			return KNHJPDDBLMJ;
		}
		set
		{
			KNHJPDDBLMJ = value;
		}
	}

	[Obsolete]
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool FFJAIMBMGHP
	{
		get
		{
			return BJLHILDNFDC;
		}
		set
		{
			BJLHILDNFDC = value;
		}
	}

	[DebuggerNonUserCode]
	[Obsolete]
	[GeneratedCode("protoc", null)]
	public uint KPAELCFHEHL
	{
		get
		{
			return IHNABFGCNPL;
		}
		set
		{
			IHNABFGCNPL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public bool CEHGPFNEJNJ
	{
		get
		{
			return NPBJGAMOAIK;
		}
		set
		{
			NPBJGAMOAIK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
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

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IPHIFCGCLKC
	{
		get
		{
			return CDOOENILAEC;
		}
		set
		{
			CDOOENILAEC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MDKKOGGBLHG
	{
		get
		{
			return JCLIPHBEHAN;
		}
		set
		{
			JCLIPHBEHAN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MPGAGMAKMGJ ALGMICAGLAA
	{
		get
		{
			return BBCDNNHEONE;
		}
		set
		{
			BBCDNNHEONE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DPEBJNOEHDP
	{
		get
		{
			return AHIEAJLLHHD;
		}
		set
		{
			AHIEAJLLHHD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> AODFIDFMEDH => OKFPLKAKKAL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, JGDOJLGJDMC> EJCIGBMOKHF => OIKPPHOBLIO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool EIODCFPPAHE
	{
		get
		{
			return KGKGACKEJHA;
		}
		set
		{
			KGKGACKEJHA = value;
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
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MDKKOGGBLHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NEPCGPHBDFO = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				MNBMGEJHOKP.AddEntriesFrom(ref NJLELAOLJLP, KAGGEEMJOIJ);
				break;
			case 80u:
			case 82u:
				JFPAFIAMLCJ.AddEntriesFrom(ref NJLELAOLJLP, PCNKBJBCHBH);
				break;
			case 104u:
				IPHIFCGCLKC = NJLELAOLJLP.ReadUInt32();
				break;
			case 130u:
				if (DJBCPDKEIJP == null)
				{
					HIOFFGAEMLO = new EKFLFDGIBAD();
				}
				NJLELAOLJLP.ReadMessage(HIOFFGAEMLO);
				break;
			case 138u:
				if (BBCDNNHEONE == null)
				{
					ALGMICAGLAA = new MPGAGMAKMGJ();
				}
				NJLELAOLJLP.ReadMessage(ALGMICAGLAA);
				break;
			case 144u:
				DPEBJNOEHDP = NJLELAOLJLP.ReadUInt32();
				break;
			case 160u:
			case 162u:
				NEGHPIFHMJD.AddEntriesFrom(ref NJLELAOLJLP, KNHBLCMOJHF);
				break;
			case 170u:
				OKFPLKAKKAL.AddEntriesFrom(ref NJLELAOLJLP, ENKCNJGCNMN);
				break;
			case 178u:
				JKGJLAMNAPC.AddEntriesFrom(ref NJLELAOLJLP, IEILMFJBGCK);
				break;
			case 184u:
				IOKFGCPHJBB = NJLELAOLJLP.ReadBool();
				break;
			case 192u:
				FFJAIMBMGHP = NJLELAOLJLP.ReadBool();
				break;
			case 202u:
				OIKPPHOBLIO.AddEntriesFrom(ref NJLELAOLJLP, AIEFMGHPEPG);
				break;
			case 208u:
				KPAELCFHEHL = NJLELAOLJLP.ReadUInt32();
				break;
			case 216u:
				CEHGPFNEJNJ = NJLELAOLJLP.ReadBool();
				break;
			case 224u:
				EIODCFPPAHE = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MHEIKBCAMLJ Clone()
	{
		return new MHEIKBCAMLJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MHEIKBCAMLJ()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MHEIKBCAMLJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		MNBMGEJHOKP.Add(FAGMGGJEEDO.MNBMGEJHOKP);
		if (FAGMGGJEEDO.DJBCPDKEIJP != null)
		{
			if (DJBCPDKEIJP == null)
			{
				HIOFFGAEMLO = new EKFLFDGIBAD();
			}
			HIOFFGAEMLO.MergeFrom(FAGMGGJEEDO.HIOFFGAEMLO);
		}
		JFPAFIAMLCJ.Add(FAGMGGJEEDO.JFPAFIAMLCJ);
		NEGHPIFHMJD.Add(FAGMGGJEEDO.NEGHPIFHMJD);
		JKGJLAMNAPC.Add(FAGMGGJEEDO.JKGJLAMNAPC);
		if (FAGMGGJEEDO.IOKFGCPHJBB)
		{
			IOKFGCPHJBB = FAGMGGJEEDO.IOKFGCPHJBB;
		}
		if (FAGMGGJEEDO.FFJAIMBMGHP)
		{
			FFJAIMBMGHP = FAGMGGJEEDO.FFJAIMBMGHP;
		}
		if (FAGMGGJEEDO.KPAELCFHEHL != 0)
		{
			KPAELCFHEHL = FAGMGGJEEDO.KPAELCFHEHL;
		}
		if (FAGMGGJEEDO.CEHGPFNEJNJ)
		{
			CEHGPFNEJNJ = FAGMGGJEEDO.CEHGPFNEJNJ;
		}
		if (FAGMGGJEEDO.NEPCGPHBDFO != 0)
		{
			NEPCGPHBDFO = FAGMGGJEEDO.NEPCGPHBDFO;
		}
		if (FAGMGGJEEDO.IPHIFCGCLKC != 0)
		{
			IPHIFCGCLKC = FAGMGGJEEDO.IPHIFCGCLKC;
		}
		if (FAGMGGJEEDO.PFINJNBFBFG != 0)
		{
			PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
		}
		if (FAGMGGJEEDO.MDKKOGGBLHG != 0)
		{
			MDKKOGGBLHG = FAGMGGJEEDO.MDKKOGGBLHG;
		}
		if (FAGMGGJEEDO.BBCDNNHEONE != null)
		{
			if (BBCDNNHEONE == null)
			{
				ALGMICAGLAA = new MPGAGMAKMGJ();
			}
			ALGMICAGLAA.MergeFrom(FAGMGGJEEDO.ALGMICAGLAA);
		}
		if (FAGMGGJEEDO.DPEBJNOEHDP != 0)
		{
			DPEBJNOEHDP = FAGMGGJEEDO.DPEBJNOEHDP;
		}
		OKFPLKAKKAL.Add(FAGMGGJEEDO.OKFPLKAKKAL);
		OIKPPHOBLIO.Add(FAGMGGJEEDO.OIKPPHOBLIO);
		if (FAGMGGJEEDO.EIODCFPPAHE)
		{
			EIODCFPPAHE = FAGMGGJEEDO.EIODCFPPAHE;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MHEIKBCAMLJ(MHEIKBCAMLJ FAGMGGJEEDO)
		: this()
	{
		MNBMGEJHOKP = FAGMGGJEEDO.MNBMGEJHOKP.Clone();
		DJBCPDKEIJP = ((FAGMGGJEEDO.DJBCPDKEIJP != null) ? FAGMGGJEEDO.DJBCPDKEIJP.Clone() : null);
		JFPAFIAMLCJ = FAGMGGJEEDO.JFPAFIAMLCJ.Clone();
		NEGHPIFHMJD = FAGMGGJEEDO.NEGHPIFHMJD.Clone();
		JKGJLAMNAPC = FAGMGGJEEDO.JKGJLAMNAPC.Clone();
		KNHJPDDBLMJ = FAGMGGJEEDO.KNHJPDDBLMJ;
		BJLHILDNFDC = FAGMGGJEEDO.BJLHILDNFDC;
		IHNABFGCNPL = FAGMGGJEEDO.IHNABFGCNPL;
		NPBJGAMOAIK = FAGMGGJEEDO.NPBJGAMOAIK;
		OBIJAFOEILH = FAGMGGJEEDO.OBIJAFOEILH;
		CDOOENILAEC = FAGMGGJEEDO.CDOOENILAEC;
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		JCLIPHBEHAN = FAGMGGJEEDO.JCLIPHBEHAN;
		BBCDNNHEONE = ((FAGMGGJEEDO.BBCDNNHEONE != null) ? FAGMGGJEEDO.BBCDNNHEONE.Clone() : null);
		AHIEAJLLHHD = FAGMGGJEEDO.AHIEAJLLHHD;
		OKFPLKAKKAL = FAGMGGJEEDO.OKFPLKAKKAL.Clone();
		OIKPPHOBLIO = FAGMGGJEEDO.OIKPPHOBLIO.Clone();
		KGKGACKEJHA = FAGMGGJEEDO.KGKGACKEJHA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += MNBMGEJHOKP.CalculateSize(KAGGEEMJOIJ);
		if (DJBCPDKEIJP != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HIOFFGAEMLO);
		}
		num += JFPAFIAMLCJ.CalculateSize(PCNKBJBCHBH);
		num += NEGHPIFHMJD.CalculateSize(KNHBLCMOJHF);
		num += JKGJLAMNAPC.CalculateSize(IEILMFJBGCK);
		if (IOKFGCPHJBB)
		{
			num += 3;
		}
		if (FFJAIMBMGHP)
		{
			num += 3;
		}
		if (KPAELCFHEHL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KPAELCFHEHL);
		}
		if (CEHGPFNEJNJ)
		{
			num += 3;
		}
		if (NEPCGPHBDFO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEPCGPHBDFO);
		}
		if (IPHIFCGCLKC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IPHIFCGCLKC);
		}
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		if (MDKKOGGBLHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MDKKOGGBLHG);
		}
		if (BBCDNNHEONE != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ALGMICAGLAA);
		}
		if (DPEBJNOEHDP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DPEBJNOEHDP);
		}
		num += OKFPLKAKKAL.CalculateSize(ENKCNJGCNMN);
		num += OIKPPHOBLIO.CalculateSize(AIEFMGHPEPG);
		if (EIODCFPPAHE)
		{
			num += 3;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MHEIKBCAMLJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MHEIKBCAMLJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!PNBGKBJECFF.Equals(FAGMGGJEEDO.PNBGKBJECFF))
		{
			return false;
		}
		if (!object.Equals(HIOFFGAEMLO, FAGMGGJEEDO.HIOFFGAEMLO))
		{
			return false;
		}
		if (!JFPAFIAMLCJ.Equals(FAGMGGJEEDO.JFPAFIAMLCJ))
		{
			return false;
		}
		if (!NEGHPIFHMJD.Equals(FAGMGGJEEDO.NEGHPIFHMJD))
		{
			return false;
		}
		if (!JBKOIPPEGJK.Equals(FAGMGGJEEDO.JBKOIPPEGJK))
		{
			return false;
		}
		if (IOKFGCPHJBB != FAGMGGJEEDO.IOKFGCPHJBB)
		{
			return false;
		}
		if (FFJAIMBMGHP != FAGMGGJEEDO.FFJAIMBMGHP)
		{
			return false;
		}
		if (KPAELCFHEHL != FAGMGGJEEDO.KPAELCFHEHL)
		{
			return false;
		}
		if (CEHGPFNEJNJ != FAGMGGJEEDO.CEHGPFNEJNJ)
		{
			return false;
		}
		if (NEPCGPHBDFO != FAGMGGJEEDO.NEPCGPHBDFO)
		{
			return false;
		}
		if (IPHIFCGCLKC != FAGMGGJEEDO.IPHIFCGCLKC)
		{
			return false;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (MDKKOGGBLHG != FAGMGGJEEDO.MDKKOGGBLHG)
		{
			return false;
		}
		if (!object.Equals(ALGMICAGLAA, FAGMGGJEEDO.ALGMICAGLAA))
		{
			return false;
		}
		if (DPEBJNOEHDP != FAGMGGJEEDO.DPEBJNOEHDP)
		{
			return false;
		}
		if (!AODFIDFMEDH.Equals(FAGMGGJEEDO.AODFIDFMEDH))
		{
			return false;
		}
		if (!EJCIGBMOKHF.Equals(FAGMGGJEEDO.EJCIGBMOKHF))
		{
			return false;
		}
		if (EIODCFPPAHE != FAGMGGJEEDO.EIODCFPPAHE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		if (MDKKOGGBLHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MDKKOGGBLHG);
		}
		if (NEPCGPHBDFO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NEPCGPHBDFO);
		}
		MNBMGEJHOKP.WriteTo(ref PIDKCNDGKEF, KAGGEEMJOIJ);
		JFPAFIAMLCJ.WriteTo(ref PIDKCNDGKEF, PCNKBJBCHBH);
		if (IPHIFCGCLKC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(IPHIFCGCLKC);
		}
		if (DJBCPDKEIJP != null)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteMessage(HIOFFGAEMLO);
		}
		if (BBCDNNHEONE != null)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteMessage(ALGMICAGLAA);
		}
		if (DPEBJNOEHDP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(DPEBJNOEHDP);
		}
		NEGHPIFHMJD.WriteTo(ref PIDKCNDGKEF, KNHBLCMOJHF);
		OKFPLKAKKAL.WriteTo(ref PIDKCNDGKEF, ENKCNJGCNMN);
		JKGJLAMNAPC.WriteTo(ref PIDKCNDGKEF, IEILMFJBGCK);
		if (IOKFGCPHJBB)
		{
			PIDKCNDGKEF.WriteRawTag(184, 1);
			PIDKCNDGKEF.WriteBool(IOKFGCPHJBB);
		}
		if (FFJAIMBMGHP)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteBool(FFJAIMBMGHP);
		}
		OIKPPHOBLIO.WriteTo(ref PIDKCNDGKEF, AIEFMGHPEPG);
		if (KPAELCFHEHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(208, 1);
			PIDKCNDGKEF.WriteUInt32(KPAELCFHEHL);
		}
		if (CEHGPFNEJNJ)
		{
			PIDKCNDGKEF.WriteRawTag(216, 1);
			PIDKCNDGKEF.WriteBool(CEHGPFNEJNJ);
		}
		if (EIODCFPPAHE)
		{
			PIDKCNDGKEF.WriteRawTag(224, 1);
			PIDKCNDGKEF.WriteBool(EIODCFPPAHE);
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
		num ^= PNBGKBJECFF.GetHashCode();
		if (DJBCPDKEIJP != null)
		{
			num ^= HIOFFGAEMLO.GetHashCode();
		}
		num ^= JFPAFIAMLCJ.GetHashCode();
		num ^= NEGHPIFHMJD.GetHashCode();
		num ^= JBKOIPPEGJK.GetHashCode();
		if (IOKFGCPHJBB)
		{
			num ^= IOKFGCPHJBB.GetHashCode();
		}
		if (FFJAIMBMGHP)
		{
			num ^= FFJAIMBMGHP.GetHashCode();
		}
		if (KPAELCFHEHL != 0)
		{
			num ^= KPAELCFHEHL.GetHashCode();
		}
		if (CEHGPFNEJNJ)
		{
			num ^= CEHGPFNEJNJ.GetHashCode();
		}
		if (NEPCGPHBDFO != 0)
		{
			num ^= NEPCGPHBDFO.GetHashCode();
		}
		if (IPHIFCGCLKC != 0)
		{
			num ^= IPHIFCGCLKC.GetHashCode();
		}
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		if (MDKKOGGBLHG != 0)
		{
			num ^= MDKKOGGBLHG.GetHashCode();
		}
		if (BBCDNNHEONE != null)
		{
			num ^= ALGMICAGLAA.GetHashCode();
		}
		if (DPEBJNOEHDP != 0)
		{
			num ^= DPEBJNOEHDP.GetHashCode();
		}
		num ^= AODFIDFMEDH.GetHashCode();
		num ^= EJCIGBMOKHF.GetHashCode();
		if (EIODCFPPAHE)
		{
			num ^= EIODCFPPAHE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
