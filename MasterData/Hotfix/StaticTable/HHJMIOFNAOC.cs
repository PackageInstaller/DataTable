using System;
using System.Collections.Generic;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using UnityEngine;

public sealed class HHJMIOFNAOC : FNJFJGIKAEC, IMessage<HHJMIOFNAOC>, IMessage, IEquatable<HHJMIOFNAOC>, IDeepCloneable<HHJMIOFNAOC>, OCKHJIPBLAO
{
	private static readonly MessageParser<HHJMIOFNAOC> MMNJJHHIGGP = new MessageParser<HHJMIOFNAOC>(() => new HHJMIOFNAOC());

	public const int LKMFBFFEDAK = 1;

	private uint JIBLHLBHOCC;

	public const int BANAKEDLOEA = 2;

	private uint PLLLACDKHNI;

	public const int IDCLHKKPNFN = 3;

	private string MMCKDOJGLOM = "";

	public const int LIMEMMDHFFK = 4;

	private static readonly FieldCodec<uint> LADBLNHEDCA = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> KAIFPOMCAAG = new RepeatedField<uint>();

	public const int DFOHCCMONJH = 5;

	private string BHMBEAAONEP = "";

	public const int FKODAMMMGHC = 6;

	private uint DBICODHFAGN;

	public const int MAIEKFBPDGB = 7;

	private uint IFEJLHDOEMG;

	public const int LGGHMEGCALN = 8;

	private uint MJLALMLBKDN;

	public const int KCLEMAKBHCD = 9;

	private static readonly FieldCodec<uint> LHCCPOGLOCP = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> IPFANBABGOD = new RepeatedField<uint>();

	public const int JIIFLFHMCFN = 10;

	private static readonly FieldCodec<uint> BHMCCECEOEH = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> PPLKCLFECDM = new RepeatedField<uint>();

	public const int AMOCCCIOJBP = 11;

	private static readonly FieldCodec<uint> OMHFPHMNNIJ = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> BHOMGNFOJEG = new RepeatedField<uint>();

	public const int FFMIENFBHOD = 12;

	private static readonly FieldCodec<uint> FAIKPINKBEO = FieldCodec.ForUInt32(98u);

	private readonly RepeatedField<uint> NJLJPJFMFHC = new RepeatedField<uint>();

	public const int PIPIHIGOOKO = 13;

	private static readonly FieldCodec<uint> MDGGKJCNDAP = FieldCodec.ForUInt32(106u);

	private readonly RepeatedField<uint> KMHBADJJCNP = new RepeatedField<uint>();

	public const int ONMGOBHMNCP = 14;

	private uint NLCAHIFLOMP;

	public const int GOGLKIBACPI = 15;

	private string IAFGGPMPPDK = "";

	public const int OEEFLMIOMBE = 16;

	private string FABNBEOGPKC = "";

	public const int NCPFKBJALNJ = 17;

	private string JCMKBNIEHBO = "";

	public const int OPKOOLEKKKP = 18;

	private uint KNNBKOMCKIP;

	public const int DMACGAPFFMO = 19;

	private static readonly FieldCodec<uint> DONMGPAELNO = FieldCodec.ForUInt32(154u);

	private readonly RepeatedField<uint> BEHDIPPFBJD = new RepeatedField<uint>();

	public const int DNBEMJFHGLB = 20;

	private static readonly FieldCodec<uint> KBIEBBLEOHF = FieldCodec.ForUInt32(162u);

	private readonly RepeatedField<uint> EJNLGPOEKDO = new RepeatedField<uint>();

	public const int IAGGMJGEMEE = 21;

	private string JBNMFAGLDIC = "";

	public BFDPPIABBHH[] HAFFAOACKHP;

	public uint[] OKFNIAPOOCF;

	public uint[] JHIDBJMKECC;

	public uint[] AOGJKLHMMBF;

	public LMCGCNEBIEH[] MCFANOOPINK;

	public NAFDJLFBKBI[] PFOPKNPOBIA;

	[DebuggerNonUserCode]
	public static MessageParser<HHJMIOFNAOC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageConfigReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DMHCKOJOPNN
	{
		get
		{
			return PLLLACDKHNI;
		}
		set
		{
			PLLLACDKHNI = value;
		}
	}

	[DebuggerNonUserCode]
	public string GLMHEDCMLCJ
	{
		get
		{
			return MMCKDOJGLOM;
		}
		set
		{
			MMCKDOJGLOM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IHBBCFGAKCH => KAIFPOMCAAG;

	[DebuggerNonUserCode]
	public string NPGEEIGFPCI
	{
		get
		{
			return BHMBEAAONEP;
		}
		set
		{
			BHMBEAAONEP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint GOKDDDMLBPM
	{
		get
		{
			return DBICODHFAGN;
		}
		set
		{
			DBICODHFAGN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IHALPGJFIBF
	{
		get
		{
			return IFEJLHDOEMG;
		}
		set
		{
			IFEJLHDOEMG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> DOKNOCGBKBP => IPFANBABGOD;

	[DebuggerNonUserCode]
	public RepeatedField<uint> BFLLCDLCHMC => PPLKCLFECDM;

	[DebuggerNonUserCode]
	public RepeatedField<uint> BLEEPHPJDJO => BHOMGNFOJEG;

	[DebuggerNonUserCode]
	public RepeatedField<uint> BOGAIGNAOGD => NJLJPJFMFHC;

	[DebuggerNonUserCode]
	public RepeatedField<uint> KGCGOMHGGGG => KMHBADJJCNP;

	[DebuggerNonUserCode]
	public uint MKLLINAKHEB
	{
		get
		{
			return NLCAHIFLOMP;
		}
		set
		{
			NLCAHIFLOMP = value;
		}
	}

	[DebuggerNonUserCode]
	public string PGFLNFJDDEB
	{
		get
		{
			return IAFGGPMPPDK;
		}
		set
		{
			IAFGGPMPPDK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JJEKKNJLJCA
	{
		get
		{
			return FABNBEOGPKC;
		}
		set
		{
			FABNBEOGPKC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OEKBLFGBIFF
	{
		get
		{
			return JCMKBNIEHBO;
		}
		set
		{
			JCMKBNIEHBO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint DBDDOHAJMDM
	{
		get
		{
			return KNNBKOMCKIP;
		}
		set
		{
			KNNBKOMCKIP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IOANGMBJOMF => BEHDIPPFBJD;

	[DebuggerNonUserCode]
	public RepeatedField<uint> HMBAIKJEIPK => EJNLGPOEKDO;

	[DebuggerNonUserCode]
	public string NGDLLKAKAIO
	{
		get
		{
			return JBNMFAGLDIC;
		}
		set
		{
			JBNMFAGLDIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public uint IOEOPLEFHBJ => DMHCKOJOPNN;

	public string FHAKNGFCEGG => GLMHEDCMLCJ;

	public RepeatedField<uint> CJMNKOPNMGO => IHBBCFGAKCH;

	public string OMOOBBABGFC => NPGEEIGFPCI;

	public uint OMPBPFILLPK => GOKDDDMLBPM;

	public uint BMHPKCIODBM => IHALPGJFIBF;

	public uint DPDJMCJOHHP => OBABGIKACIM;

	public RepeatedField<uint> DKHBAMEPIEI => DOKNOCGBKBP;

	public RepeatedField<uint> CDNOHFPDDCA => BFLLCDLCHMC;

	public RepeatedField<uint> JPNKHDOIHPA => BLEEPHPJDJO;

	public RepeatedField<uint> EBIHFGPCHBM => BOGAIGNAOGD;

	public RepeatedField<uint> LKBKJBOPILJ => KGCGOMHGGGG;

	public uint PFOFHMAADMG => MKLLINAKHEB;

	public string OMCIMOPLPBL => PGFLNFJDDEB;

	public string KFOBCNJNDJP => JJEKKNJLJCA;

	public string JBPELAOAONE => OEKBLFGBIFF;

	public uint PGLPJFJLDIN => DBDDOHAJMDM;

	public RepeatedField<uint> ODPJICIGGMP => IOANGMBJOMF;

	public RepeatedField<uint> PLPJIDFANEB => HMBAIKJEIPK;

	public string LHANPFPKDAI => NGDLLKAKAIO;

	[DebuggerNonUserCode]
	public HHJMIOFNAOC Clone()
	{
		return new HHJMIOFNAOC(this);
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DMHCKOJOPNN = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				GLMHEDCMLCJ = NJLELAOLJLP.ReadString();
				break;
			case 32u:
			case 34u:
				KAIFPOMCAAG.AddEntriesFrom(NJLELAOLJLP, LADBLNHEDCA);
				break;
			case 42u:
				NPGEEIGFPCI = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				GOKDDDMLBPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				IHALPGJFIBF = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
			case 74u:
				IPFANBABGOD.AddEntriesFrom(NJLELAOLJLP, LHCCPOGLOCP);
				break;
			case 80u:
			case 82u:
				PPLKCLFECDM.AddEntriesFrom(NJLELAOLJLP, BHMCCECEOEH);
				break;
			case 88u:
			case 90u:
				BHOMGNFOJEG.AddEntriesFrom(NJLELAOLJLP, OMHFPHMNNIJ);
				break;
			case 96u:
			case 98u:
				NJLJPJFMFHC.AddEntriesFrom(NJLELAOLJLP, FAIKPINKBEO);
				break;
			case 104u:
			case 106u:
				KMHBADJJCNP.AddEntriesFrom(NJLELAOLJLP, MDGGKJCNDAP);
				break;
			case 112u:
				MKLLINAKHEB = NJLELAOLJLP.ReadUInt32();
				break;
			case 122u:
				PGFLNFJDDEB = NJLELAOLJLP.ReadString();
				break;
			case 130u:
				JJEKKNJLJCA = NJLELAOLJLP.ReadString();
				break;
			case 138u:
				OEKBLFGBIFF = NJLELAOLJLP.ReadString();
				break;
			case 144u:
				DBDDOHAJMDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 152u:
			case 154u:
				BEHDIPPFBJD.AddEntriesFrom(NJLELAOLJLP, DONMGPAELNO);
				break;
			case 160u:
			case 162u:
				EJNLGPOEKDO.AddEntriesFrom(NJLELAOLJLP, KBIEBBLEOHF);
				break;
			case 170u:
				NGDLLKAKAIO = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (DMHCKOJOPNN != 0)
		{
			num ^= DMHCKOJOPNN.GetHashCode();
		}
		if (GLMHEDCMLCJ.Length != 0)
		{
			num ^= GLMHEDCMLCJ.GetHashCode();
		}
		num ^= KAIFPOMCAAG.GetHashCode();
		if (NPGEEIGFPCI.Length != 0)
		{
			num ^= NPGEEIGFPCI.GetHashCode();
		}
		if (GOKDDDMLBPM != 0)
		{
			num ^= GOKDDDMLBPM.GetHashCode();
		}
		if (IHALPGJFIBF != 0)
		{
			num ^= IHALPGJFIBF.GetHashCode();
		}
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		num ^= IPFANBABGOD.GetHashCode();
		num ^= PPLKCLFECDM.GetHashCode();
		num ^= BHOMGNFOJEG.GetHashCode();
		num ^= NJLJPJFMFHC.GetHashCode();
		num ^= KMHBADJJCNP.GetHashCode();
		if (MKLLINAKHEB != 0)
		{
			num ^= MKLLINAKHEB.GetHashCode();
		}
		if (PGFLNFJDDEB.Length != 0)
		{
			num ^= PGFLNFJDDEB.GetHashCode();
		}
		if (JJEKKNJLJCA.Length != 0)
		{
			num ^= JJEKKNJLJCA.GetHashCode();
		}
		if (OEKBLFGBIFF.Length != 0)
		{
			num ^= OEKBLFGBIFF.GetHashCode();
		}
		if (DBDDOHAJMDM != 0)
		{
			num ^= DBDDOHAJMDM.GetHashCode();
		}
		num ^= BEHDIPPFBJD.GetHashCode();
		num ^= EJNLGPOEKDO.GetHashCode();
		if (NGDLLKAKAIO.Length != 0)
		{
			num ^= NGDLLKAKAIO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HHJMIOFNAOC()
	{
	}

	private uint[] IBPBABDIAHO(string IMJEPJKHLDA, char GBOMNDDCBDD)
	{
		string[] array = IMJEPJKHLDA.Split(GBOMNDDCBDD);
		List<uint> list = new List<uint>();
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (uint.TryParse(array2[i], out var result))
			{
				list.Add(result);
			}
		}
		return list.ToArray();
	}

	public override long GetID()
	{
		return GICFPAGICGE;
	}

	[DebuggerNonUserCode]
	public bool Equals(HHJMIOFNAOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (DMHCKOJOPNN != FAGMGGJEEDO.DMHCKOJOPNN)
		{
			return false;
		}
		if (GLMHEDCMLCJ != FAGMGGJEEDO.GLMHEDCMLCJ)
		{
			return false;
		}
		if (!KAIFPOMCAAG.Equals(FAGMGGJEEDO.KAIFPOMCAAG))
		{
			return false;
		}
		if (NPGEEIGFPCI != FAGMGGJEEDO.NPGEEIGFPCI)
		{
			return false;
		}
		if (GOKDDDMLBPM != FAGMGGJEEDO.GOKDDDMLBPM)
		{
			return false;
		}
		if (IHALPGJFIBF != FAGMGGJEEDO.IHALPGJFIBF)
		{
			return false;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (!IPFANBABGOD.Equals(FAGMGGJEEDO.IPFANBABGOD))
		{
			return false;
		}
		if (!PPLKCLFECDM.Equals(FAGMGGJEEDO.PPLKCLFECDM))
		{
			return false;
		}
		if (!BHOMGNFOJEG.Equals(FAGMGGJEEDO.BHOMGNFOJEG))
		{
			return false;
		}
		if (!NJLJPJFMFHC.Equals(FAGMGGJEEDO.NJLJPJFMFHC))
		{
			return false;
		}
		if (!KMHBADJJCNP.Equals(FAGMGGJEEDO.KMHBADJJCNP))
		{
			return false;
		}
		if (MKLLINAKHEB != FAGMGGJEEDO.MKLLINAKHEB)
		{
			return false;
		}
		if (PGFLNFJDDEB != FAGMGGJEEDO.PGFLNFJDDEB)
		{
			return false;
		}
		if (JJEKKNJLJCA != FAGMGGJEEDO.JJEKKNJLJCA)
		{
			return false;
		}
		if (OEKBLFGBIFF != FAGMGGJEEDO.OEKBLFGBIFF)
		{
			return false;
		}
		if (DBDDOHAJMDM != FAGMGGJEEDO.DBDDOHAJMDM)
		{
			return false;
		}
		if (!BEHDIPPFBJD.Equals(FAGMGGJEEDO.BEHDIPPFBJD))
		{
			return false;
		}
		if (!EJNLGPOEKDO.Equals(FAGMGGJEEDO.EJNLGPOEKDO))
		{
			return false;
		}
		if (NGDLLKAKAIO != FAGMGGJEEDO.NGDLLKAKAIO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (DMHCKOJOPNN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMHCKOJOPNN);
		}
		if (GLMHEDCMLCJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GLMHEDCMLCJ);
		}
		num += KAIFPOMCAAG.CalculateSize(LADBLNHEDCA);
		if (NPGEEIGFPCI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NPGEEIGFPCI);
		}
		if (GOKDDDMLBPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GOKDDDMLBPM);
		}
		if (IHALPGJFIBF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IHALPGJFIBF);
		}
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		num += IPFANBABGOD.CalculateSize(LHCCPOGLOCP);
		num += PPLKCLFECDM.CalculateSize(BHMCCECEOEH);
		num += BHOMGNFOJEG.CalculateSize(OMHFPHMNNIJ);
		num += NJLJPJFMFHC.CalculateSize(FAIKPINKBEO);
		num += KMHBADJJCNP.CalculateSize(MDGGKJCNDAP);
		if (MKLLINAKHEB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MKLLINAKHEB);
		}
		if (PGFLNFJDDEB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PGFLNFJDDEB);
		}
		if (JJEKKNJLJCA.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(JJEKKNJLJCA);
		}
		if (OEKBLFGBIFF.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(OEKBLFGBIFF);
		}
		if (DBDDOHAJMDM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DBDDOHAJMDM);
		}
		num += BEHDIPPFBJD.CalculateSize(DONMGPAELNO);
		num += EJNLGPOEKDO.CalculateSize(KBIEBBLEOHF);
		if (NGDLLKAKAIO.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NGDLLKAKAIO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HHJMIOFNAOC(HHJMIOFNAOC FAGMGGJEEDO)
		: this()
	{
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		PLLLACDKHNI = FAGMGGJEEDO.PLLLACDKHNI;
		MMCKDOJGLOM = FAGMGGJEEDO.MMCKDOJGLOM;
		KAIFPOMCAAG = FAGMGGJEEDO.KAIFPOMCAAG.Clone();
		BHMBEAAONEP = FAGMGGJEEDO.BHMBEAAONEP;
		DBICODHFAGN = FAGMGGJEEDO.DBICODHFAGN;
		IFEJLHDOEMG = FAGMGGJEEDO.IFEJLHDOEMG;
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		IPFANBABGOD = FAGMGGJEEDO.IPFANBABGOD.Clone();
		PPLKCLFECDM = FAGMGGJEEDO.PPLKCLFECDM.Clone();
		BHOMGNFOJEG = FAGMGGJEEDO.BHOMGNFOJEG.Clone();
		NJLJPJFMFHC = FAGMGGJEEDO.NJLJPJFMFHC.Clone();
		KMHBADJJCNP = FAGMGGJEEDO.KMHBADJJCNP.Clone();
		NLCAHIFLOMP = FAGMGGJEEDO.NLCAHIFLOMP;
		IAFGGPMPPDK = FAGMGGJEEDO.IAFGGPMPPDK;
		FABNBEOGPKC = FAGMGGJEEDO.FABNBEOGPKC;
		JCMKBNIEHBO = FAGMGGJEEDO.JCMKBNIEHBO;
		KNNBKOMCKIP = FAGMGGJEEDO.KNNBKOMCKIP;
		BEHDIPPFBJD = FAGMGGJEEDO.BEHDIPPFBJD.Clone();
		EJNLGPOEKDO = FAGMGGJEEDO.EJNLGPOEKDO.Clone();
		JBNMFAGLDIC = FAGMGGJEEDO.JBNMFAGLDIC;
	}

	public void Init()
	{
		string[] array = OMOOBBABGFC.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		HAFFAOACKHP = new BFDPPIABBHH[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			HAFFAOACKHP[i] = new BFDPPIABBHH(array[i]);
		}
		string[] array2 = JBPELAOAONE.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		AOGJKLHMMBF = ((array2.Length != 0) ? IBPBABDIAHO(array2[0], ',') : new uint[0]);
		JHIDBJMKECC = ((array2.Length > 1) ? IBPBABDIAHO(array2[1], ',') : new uint[0]);
		OKFNIAPOOCF = ((array2.Length > 2) ? IBPBABDIAHO(array2[2], ',') : new uint[0]);
		string[] array3 = GLMHEDCMLCJ.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		MCFANOOPINK = new LMCGCNEBIEH[array3.Length];
		for (int j = 0; j < array3.Length; j++)
		{
			MCFANOOPINK[j] = new LMCGCNEBIEH(array3[j]);
		}
		string[] array4 = KFOBCNJNDJP.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		List<NAFDJLFBKBI> list = new List<NAFDJLFBKBI>(array4.Length);
		for (int k = 0; k < array4.Length; k++)
		{
			if (string.IsNullOrEmpty(array4[k]))
			{
				continue;
			}
			string[] array5 = array4[k].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
			if (!int.TryParse(array5[0], out var result))
			{
				NKPCJIMOOLG.HCACLDKOOCC("无法解析的出生点数据 " + KFOBCNJNDJP);
				continue;
			}
			string text = array5[1];
			if (text.DMILCPDEDKK("(") && text.DIANHIPDKNF(")"))
			{
				text = text.Substring(1, text.Length - 2);
			}
			string[] array6 = text.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			Vector3 mAFGBGEHLBJ = new Vector3(float.Parse(array6[0]), float.Parse(array6[1]), float.Parse(array6[2]));
			if (!int.TryParse(array5[2], out var result2))
			{
				NKPCJIMOOLG.HCACLDKOOCC("无法解析人形数据 " + KFOBCNJNDJP);
				continue;
			}
			if (!int.TryParse(array5[3], out var result3))
			{
				NKPCJIMOOLG.HCACLDKOOCC("无法解析预设类型 " + KFOBCNJNDJP);
				continue;
			}
			int result4 = 0;
			if (array5.Length > 4 && !int.TryParse(array5[4], out result4))
			{
				NKPCJIMOOLG.HCACLDKOOCC("无法解析强制上阵预设人形数据 " + KFOBCNJNDJP);
			}
			list.Add(new NAFDJLFBKBI
			{
				MAFGBGEHLBJ = mAFGBGEHLBJ,
				ADGAEJOCILH = result,
				GLMHFKJLMDP = result2,
				KPJGNNOMFAE = result3,
				BPCOPLDPNMF = result4
			});
		}
		PFOPKNPOBIA = list.ToArray();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HHJMIOFNAOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.DMHCKOJOPNN != 0)
			{
				DMHCKOJOPNN = FAGMGGJEEDO.DMHCKOJOPNN;
			}
			if (FAGMGGJEEDO.GLMHEDCMLCJ.Length != 0)
			{
				GLMHEDCMLCJ = FAGMGGJEEDO.GLMHEDCMLCJ;
			}
			KAIFPOMCAAG.Add(FAGMGGJEEDO.KAIFPOMCAAG);
			if (FAGMGGJEEDO.NPGEEIGFPCI.Length != 0)
			{
				NPGEEIGFPCI = FAGMGGJEEDO.NPGEEIGFPCI;
			}
			if (FAGMGGJEEDO.GOKDDDMLBPM != 0)
			{
				GOKDDDMLBPM = FAGMGGJEEDO.GOKDDDMLBPM;
			}
			if (FAGMGGJEEDO.IHALPGJFIBF != 0)
			{
				IHALPGJFIBF = FAGMGGJEEDO.IHALPGJFIBF;
			}
			if (FAGMGGJEEDO.OBABGIKACIM != 0)
			{
				OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
			}
			IPFANBABGOD.Add(FAGMGGJEEDO.IPFANBABGOD);
			PPLKCLFECDM.Add(FAGMGGJEEDO.PPLKCLFECDM);
			BHOMGNFOJEG.Add(FAGMGGJEEDO.BHOMGNFOJEG);
			NJLJPJFMFHC.Add(FAGMGGJEEDO.NJLJPJFMFHC);
			KMHBADJJCNP.Add(FAGMGGJEEDO.KMHBADJJCNP);
			if (FAGMGGJEEDO.MKLLINAKHEB != 0)
			{
				MKLLINAKHEB = FAGMGGJEEDO.MKLLINAKHEB;
			}
			if (FAGMGGJEEDO.PGFLNFJDDEB.Length != 0)
			{
				PGFLNFJDDEB = FAGMGGJEEDO.PGFLNFJDDEB;
			}
			if (FAGMGGJEEDO.JJEKKNJLJCA.Length != 0)
			{
				JJEKKNJLJCA = FAGMGGJEEDO.JJEKKNJLJCA;
			}
			if (FAGMGGJEEDO.OEKBLFGBIFF.Length != 0)
			{
				OEKBLFGBIFF = FAGMGGJEEDO.OEKBLFGBIFF;
			}
			if (FAGMGGJEEDO.DBDDOHAJMDM != 0)
			{
				DBDDOHAJMDM = FAGMGGJEEDO.DBDDOHAJMDM;
			}
			BEHDIPPFBJD.Add(FAGMGGJEEDO.BEHDIPPFBJD);
			EJNLGPOEKDO.Add(FAGMGGJEEDO.EJNLGPOEKDO);
			if (FAGMGGJEEDO.NGDLLKAKAIO.Length != 0)
			{
				NGDLLKAKAIO = FAGMGGJEEDO.NGDLLKAKAIO;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HHJMIOFNAOC);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (DMHCKOJOPNN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DMHCKOJOPNN);
		}
		if (GLMHEDCMLCJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(GLMHEDCMLCJ);
		}
		KAIFPOMCAAG.WriteTo(PIDKCNDGKEF, LADBLNHEDCA);
		if (NPGEEIGFPCI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(NPGEEIGFPCI);
		}
		if (GOKDDDMLBPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GOKDDDMLBPM);
		}
		if (IHALPGJFIBF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(IHALPGJFIBF);
		}
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		IPFANBABGOD.WriteTo(PIDKCNDGKEF, LHCCPOGLOCP);
		PPLKCLFECDM.WriteTo(PIDKCNDGKEF, BHMCCECEOEH);
		BHOMGNFOJEG.WriteTo(PIDKCNDGKEF, OMHFPHMNNIJ);
		NJLJPJFMFHC.WriteTo(PIDKCNDGKEF, FAIKPINKBEO);
		KMHBADJJCNP.WriteTo(PIDKCNDGKEF, MDGGKJCNDAP);
		if (MKLLINAKHEB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(MKLLINAKHEB);
		}
		if (PGFLNFJDDEB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteString(PGFLNFJDDEB);
		}
		if (JJEKKNJLJCA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteString(JJEKKNJLJCA);
		}
		if (OEKBLFGBIFF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteString(OEKBLFGBIFF);
		}
		if (DBDDOHAJMDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(DBDDOHAJMDM);
		}
		BEHDIPPFBJD.WriteTo(PIDKCNDGKEF, DONMGPAELNO);
		EJNLGPOEKDO.WriteTo(PIDKCNDGKEF, KBIEBBLEOHF);
		if (NGDLLKAKAIO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(170, 1);
			PIDKCNDGKEF.WriteString(NGDLLKAKAIO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
