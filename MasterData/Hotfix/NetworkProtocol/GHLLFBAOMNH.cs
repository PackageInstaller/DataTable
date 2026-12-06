using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GHLLFBAOMNH : IMessage<GHLLFBAOMNH>, IMessage, IEquatable<GHLLFBAOMNH>, IDeepCloneable<GHLLFBAOMNH>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class OGKJDOJLCLG
	{
		public enum HPEOFIGBNDL
		{
			[OriginalName("None")]
			None,
			[OriginalName("StepA")]
			StepA,
			[OriginalName("StepB")]
			StepB,
			[OriginalName("StepC")]
			StepC
		}
	}

	private static readonly MessageParser<GHLLFBAOMNH> MMNJJHHIGGP = new MessageParser<GHLLFBAOMNH>(() => new GHLLFBAOMNH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PNOFBLHLOIM = 1;

	private OGKJDOJLCLG.HPEOFIGBNDL ENGLNJNNAOJ;

	public const int EBPKCGOHPKD = 2;

	private uint ADIGBNCLOPB;

	public const int FJBKHLDDEHP = 3;

	private uint LMGEFNHHCJA;

	public const int CNFMCPKGINF = 4;

	private uint OBIJAFOEILH;

	public const int LCJFKGFDHCO = 10;

	private static readonly FieldCodec<CKLBEDHILPO> JEMAMFOBCKE = FieldCodec.ForMessage(82u, CKLBEDHILPO.IDHIIDONIOL);

	private readonly RepeatedField<CKLBEDHILPO> IIBBFPHKPCJ = new RepeatedField<CKLBEDHILPO>();

	public const int NIGACBDJIEP = 11;

	private static readonly MapField<uint, bool>.Codec BJHIBBCEMCN = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 90u);

	private readonly MapField<uint, bool> DODCDCFGKPP = new MapField<uint, bool>();

	public const int CMBGPNMCGCK = 12;

	private uint NPFFFBFLNNH;

	public const int PCEPILDPCCE = 13;

	private static readonly MapField<uint, InheritProperty>.Codec GCDJBPMEGBA = new MapField<uint, InheritProperty>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, InheritProperty.Parser), 106u);

	private readonly MapField<uint, InheritProperty> JDGAFPGDOAI = new MapField<uint, InheritProperty>();

	public const int HCHPCINJDPK = 20;

	private bool FEGKONOIHCC;

	public const int LEPBFKAOGGE = 21;

	private static readonly MapField<uint, bool>.Codec LAJDGJKGEDJ = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 170u);

	private readonly MapField<uint, bool> NEEGLHBOCND = new MapField<uint, bool>();

	public const int HJGKBLKHGLH = 22;

	private static readonly FieldCodec<CKLBEDHILPO> NFKEOAHBGBH = FieldCodec.ForMessage(178u, CKLBEDHILPO.IDHIIDONIOL);

	private readonly RepeatedField<CKLBEDHILPO> LBFEFJKDAJO = new RepeatedField<CKLBEDHILPO>();

	public const int AFJOHBCGMJP = 23;

	private static readonly FieldCodec<uint> MNNLPIMFOPO = FieldCodec.ForUInt32(186u);

	private readonly RepeatedField<uint> MLFABJDPCFA = new RepeatedField<uint>();

	public const int KAFBDLMJLLN = 24;

	private uint ABGJEOEKIEF;

	public const int BMPBIGCHANH = 25;

	private static readonly FieldCodec<uint> DBNHJGGCGOL = FieldCodec.ForUInt32(202u);

	private readonly RepeatedField<uint> JAIDNFCDFBB = new RepeatedField<uint>();

	public const int OELKMGECGCM = 26;

	private uint HGCCHEENDFL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GHLLFBAOMNH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OGKJDOJLCLG.HPEOFIGBNDL OFCHBADIANN
	{
		get
		{
			return ENGLNJNNAOJ;
		}
		set
		{
			ENGLNJNNAOJ = value;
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HKAFINEKHHO
	{
		get
		{
			return LMGEFNHHCJA;
		}
		set
		{
			LMGEFNHHCJA = value;
		}
	}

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CKLBEDHILPO> CJLLCMPJOJC => IIBBFPHKPCJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> DFGPMAOKLKF => DODCDCFGKPP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JAOCCBIECPE
	{
		get
		{
			return NPFFFBFLNNH;
		}
		set
		{
			NPFFFBFLNNH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, InheritProperty> IMFNALHEDLN => JDGAFPGDOAI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool KCIKKJFBJMB
	{
		get
		{
			return FEGKONOIHCC;
		}
		set
		{
			FEGKONOIHCC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> FKAGOEDJEBM => NEEGLHBOCND;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CKLBEDHILPO> HADKIFKBBBP => LBFEFJKDAJO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> AIBLKKOHGJM => MLFABJDPCFA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CCHBCDFCMOL
	{
		get
		{
			return ABGJEOEKIEF;
		}
		set
		{
			ABGJEOEKIEF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> EEOBAGKFGJN => JAIDNFCDFBB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FODPHACEBMM
	{
		get
		{
			return HGCCHEENDFL;
		}
		set
		{
			HGCCHEENDFL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OFCHBADIANN != OGKJDOJLCLG.HPEOFIGBNDL.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
		}
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		if (HKAFINEKHHO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HKAFINEKHHO);
		}
		if (NEPCGPHBDFO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEPCGPHBDFO);
		}
		num += IIBBFPHKPCJ.CalculateSize(JEMAMFOBCKE);
		num += DODCDCFGKPP.CalculateSize(BJHIBBCEMCN);
		if (JAOCCBIECPE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JAOCCBIECPE);
		}
		num += JDGAFPGDOAI.CalculateSize(GCDJBPMEGBA);
		if (KCIKKJFBJMB)
		{
			num += 3;
		}
		num += NEEGLHBOCND.CalculateSize(LAJDGJKGEDJ);
		num += LBFEFJKDAJO.CalculateSize(NFKEOAHBGBH);
		num += MLFABJDPCFA.CalculateSize(MNNLPIMFOPO);
		if (CCHBCDFCMOL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CCHBCDFCMOL);
		}
		num += JAIDNFCDFBB.CalculateSize(DBNHJGGCGOL);
		if (FODPHACEBMM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FODPHACEBMM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OFCHBADIANN != OGKJDOJLCLG.HPEOFIGBNDL.None)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		if (HKAFINEKHHO != 0)
		{
			num ^= HKAFINEKHHO.GetHashCode();
		}
		if (NEPCGPHBDFO != 0)
		{
			num ^= NEPCGPHBDFO.GetHashCode();
		}
		num ^= IIBBFPHKPCJ.GetHashCode();
		num ^= DFGPMAOKLKF.GetHashCode();
		if (JAOCCBIECPE != 0)
		{
			num ^= JAOCCBIECPE.GetHashCode();
		}
		num ^= IMFNALHEDLN.GetHashCode();
		if (KCIKKJFBJMB)
		{
			num ^= KCIKKJFBJMB.GetHashCode();
		}
		num ^= FKAGOEDJEBM.GetHashCode();
		num ^= LBFEFJKDAJO.GetHashCode();
		num ^= MLFABJDPCFA.GetHashCode();
		if (CCHBCDFCMOL != 0)
		{
			num ^= CCHBCDFCMOL.GetHashCode();
		}
		num ^= JAIDNFCDFBB.GetHashCode();
		if (FODPHACEBMM != 0)
		{
			num ^= FODPHACEBMM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHLLFBAOMNH(GHLLFBAOMNH FAGMGGJEEDO)
		: this()
	{
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		LMGEFNHHCJA = FAGMGGJEEDO.LMGEFNHHCJA;
		OBIJAFOEILH = FAGMGGJEEDO.OBIJAFOEILH;
		IIBBFPHKPCJ = FAGMGGJEEDO.IIBBFPHKPCJ.Clone();
		DODCDCFGKPP = FAGMGGJEEDO.DODCDCFGKPP.Clone();
		NPFFFBFLNNH = FAGMGGJEEDO.NPFFFBFLNNH;
		JDGAFPGDOAI = FAGMGGJEEDO.JDGAFPGDOAI.Clone();
		FEGKONOIHCC = FAGMGGJEEDO.FEGKONOIHCC;
		NEEGLHBOCND = FAGMGGJEEDO.NEEGLHBOCND.Clone();
		LBFEFJKDAJO = FAGMGGJEEDO.LBFEFJKDAJO.Clone();
		MLFABJDPCFA = FAGMGGJEEDO.MLFABJDPCFA.Clone();
		ABGJEOEKIEF = FAGMGGJEEDO.ABGJEOEKIEF;
		JAIDNFCDFBB = FAGMGGJEEDO.JAIDNFCDFBB.Clone();
		HGCCHEENDFL = FAGMGGJEEDO.HGCCHEENDFL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHLLFBAOMNH Clone()
	{
		return new GHLLFBAOMNH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHLLFBAOMNH()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GHLLFBAOMNH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (HKAFINEKHHO != FAGMGGJEEDO.HKAFINEKHHO)
		{
			return false;
		}
		if (NEPCGPHBDFO != FAGMGGJEEDO.NEPCGPHBDFO)
		{
			return false;
		}
		if (!IIBBFPHKPCJ.Equals(FAGMGGJEEDO.IIBBFPHKPCJ))
		{
			return false;
		}
		if (!DFGPMAOKLKF.Equals(FAGMGGJEEDO.DFGPMAOKLKF))
		{
			return false;
		}
		if (JAOCCBIECPE != FAGMGGJEEDO.JAOCCBIECPE)
		{
			return false;
		}
		if (!IMFNALHEDLN.Equals(FAGMGGJEEDO.IMFNALHEDLN))
		{
			return false;
		}
		if (KCIKKJFBJMB != FAGMGGJEEDO.KCIKKJFBJMB)
		{
			return false;
		}
		if (!FKAGOEDJEBM.Equals(FAGMGGJEEDO.FKAGOEDJEBM))
		{
			return false;
		}
		if (!LBFEFJKDAJO.Equals(FAGMGGJEEDO.LBFEFJKDAJO))
		{
			return false;
		}
		if (!MLFABJDPCFA.Equals(FAGMGGJEEDO.MLFABJDPCFA))
		{
			return false;
		}
		if (CCHBCDFCMOL != FAGMGGJEEDO.CCHBCDFCMOL)
		{
			return false;
		}
		if (!JAIDNFCDFBB.Equals(FAGMGGJEEDO.JAIDNFCDFBB))
		{
			return false;
		}
		if (FODPHACEBMM != FAGMGGJEEDO.FODPHACEBMM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				OFCHBADIANN = (OGKJDOJLCLG.HPEOFIGBNDL)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HKAFINEKHHO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NEPCGPHBDFO = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				IIBBFPHKPCJ.AddEntriesFrom(ref NJLELAOLJLP, JEMAMFOBCKE);
				break;
			case 90u:
				DODCDCFGKPP.AddEntriesFrom(ref NJLELAOLJLP, BJHIBBCEMCN);
				break;
			case 96u:
				JAOCCBIECPE = NJLELAOLJLP.ReadUInt32();
				break;
			case 106u:
				JDGAFPGDOAI.AddEntriesFrom(ref NJLELAOLJLP, GCDJBPMEGBA);
				break;
			case 160u:
				KCIKKJFBJMB = NJLELAOLJLP.ReadBool();
				break;
			case 170u:
				NEEGLHBOCND.AddEntriesFrom(ref NJLELAOLJLP, LAJDGJKGEDJ);
				break;
			case 178u:
				LBFEFJKDAJO.AddEntriesFrom(ref NJLELAOLJLP, NFKEOAHBGBH);
				break;
			case 184u:
			case 186u:
				MLFABJDPCFA.AddEntriesFrom(ref NJLELAOLJLP, MNNLPIMFOPO);
				break;
			case 192u:
				CCHBCDFCMOL = NJLELAOLJLP.ReadUInt32();
				break;
			case 200u:
			case 202u:
				JAIDNFCDFBB.AddEntriesFrom(ref NJLELAOLJLP, DBNHJGGCGOL);
				break;
			case 208u:
				FODPHACEBMM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OFCHBADIANN != OGKJDOJLCLG.HPEOFIGBNDL.None)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
		}
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		if (HKAFINEKHHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HKAFINEKHHO);
		}
		if (NEPCGPHBDFO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NEPCGPHBDFO);
		}
		IIBBFPHKPCJ.WriteTo(ref PIDKCNDGKEF, JEMAMFOBCKE);
		DODCDCFGKPP.WriteTo(ref PIDKCNDGKEF, BJHIBBCEMCN);
		if (JAOCCBIECPE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(JAOCCBIECPE);
		}
		JDGAFPGDOAI.WriteTo(ref PIDKCNDGKEF, GCDJBPMEGBA);
		if (KCIKKJFBJMB)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteBool(KCIKKJFBJMB);
		}
		NEEGLHBOCND.WriteTo(ref PIDKCNDGKEF, LAJDGJKGEDJ);
		LBFEFJKDAJO.WriteTo(ref PIDKCNDGKEF, NFKEOAHBGBH);
		MLFABJDPCFA.WriteTo(ref PIDKCNDGKEF, MNNLPIMFOPO);
		if (CCHBCDFCMOL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteUInt32(CCHBCDFCMOL);
		}
		JAIDNFCDFBB.WriteTo(ref PIDKCNDGKEF, DBNHJGGCGOL);
		if (FODPHACEBMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(208, 1);
			PIDKCNDGKEF.WriteUInt32(FODPHACEBMM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GHLLFBAOMNH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OFCHBADIANN != OGKJDOJLCLG.HPEOFIGBNDL.None)
			{
				OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
			}
			if (FAGMGGJEEDO.PFINJNBFBFG != 0)
			{
				PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
			}
			if (FAGMGGJEEDO.HKAFINEKHHO != 0)
			{
				HKAFINEKHHO = FAGMGGJEEDO.HKAFINEKHHO;
			}
			if (FAGMGGJEEDO.NEPCGPHBDFO != 0)
			{
				NEPCGPHBDFO = FAGMGGJEEDO.NEPCGPHBDFO;
			}
			IIBBFPHKPCJ.Add(FAGMGGJEEDO.IIBBFPHKPCJ);
			DODCDCFGKPP.Add(FAGMGGJEEDO.DODCDCFGKPP);
			if (FAGMGGJEEDO.JAOCCBIECPE != 0)
			{
				JAOCCBIECPE = FAGMGGJEEDO.JAOCCBIECPE;
			}
			JDGAFPGDOAI.Add(FAGMGGJEEDO.JDGAFPGDOAI);
			if (FAGMGGJEEDO.KCIKKJFBJMB)
			{
				KCIKKJFBJMB = FAGMGGJEEDO.KCIKKJFBJMB;
			}
			NEEGLHBOCND.Add(FAGMGGJEEDO.NEEGLHBOCND);
			LBFEFJKDAJO.Add(FAGMGGJEEDO.LBFEFJKDAJO);
			MLFABJDPCFA.Add(FAGMGGJEEDO.MLFABJDPCFA);
			if (FAGMGGJEEDO.CCHBCDFCMOL != 0)
			{
				CCHBCDFCMOL = FAGMGGJEEDO.CCHBCDFCMOL;
			}
			JAIDNFCDFBB.Add(FAGMGGJEEDO.JAIDNFCDFBB);
			if (FAGMGGJEEDO.FODPHACEBMM != 0)
			{
				FODPHACEBMM = FAGMGGJEEDO.FODPHACEBMM;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GHLLFBAOMNH);
	}
}
