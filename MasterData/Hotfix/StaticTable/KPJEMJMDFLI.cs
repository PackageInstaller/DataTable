using System;
using System.Collections.Generic;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KPJEMJMDFLI : FNJFJGIKAEC, IMessage<KPJEMJMDFLI>, IMessage, IEquatable<KPJEMJMDFLI>, IDeepCloneable<KPJEMJMDFLI>, OCKHJIPBLAO
{
	private static readonly MessageParser<KPJEMJMDFLI> MMNJJHHIGGP = new MessageParser<KPJEMJMDFLI>(() => new KPJEMJMDFLI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CBDOLPMDMBL = 2;

	private static readonly FieldCodec<int> IAFPABLIJAL = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> FDMGNBGPNKB = new RepeatedField<int>();

	public const int ODCCCGEONCO = 3;

	private int FIAJMJGMLLA;

	public const int FEOFEBBCHEH = 4;

	private static readonly FieldCodec<int> CCKAOJOEBLI = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> HBOPBKMNLJF = new RepeatedField<int>();

	public const int PDBJNLLMIEJ = 5;

	private string NBDLEFPNOLO = "";

	public const int OHHEABLAPFD = 6;

	private uint EMMNMIOLNDP;

	public const int DNJFCCEFLGO = 7;

	private uint EMMHMAKDJEA;

	public const int LAHCDBMLJBM = 8;

	private string LPDAFDAOAMI = "";

	public const int EAJMOGFCABP = 9;

	private string CEKEJALABBM = "";

	public const int LBGGBHMKGHI = 10;

	private string NAEBAGANOAD = "";

	public const int LOAPCHLPMJK = 11;

	private bool PKHLIOOPDPP;

	public const int OGCDLGHGMAA = 12;

	private uint PNDGENDDOIF;

	public const int HDKKCEILLNL = 13;

	private int IFJGAIFMHNK;

	public const int IPKIDGMIJKB = 14;

	private static readonly FieldCodec<int> NKADLMDFDDE = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> BMOKIMMADHK = new RepeatedField<int>();

	public const int CEHGALPOAAL = 15;

	private static readonly FieldCodec<int> IJALEJLOKFH = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> EOHKEDAADBJ = new RepeatedField<int>();

	public const int IBNCLAFIJCG = 16;

	private uint CEAFEFOMCFI;

	public const int PIBCNCPMMDE = 17;

	private int KEMLDACHKHG;

	public const int LLMJCBECOLP = 18;

	private uint EMCFGGHMOND;

	public const int GKGIPIJMACH = 19;

	private int EMIIAGCCHDE;

	public const int JEDCPLNCKBD = 20;

	private static readonly FieldCodec<string> HOMPKFDCFDL = FieldCodec.ForString(162u);

	private readonly RepeatedField<string> NHEALOHNLMB = new RepeatedField<string>();

	public const int NHFOJFCFNHL = 21;

	private static readonly FieldCodec<uint> FPMIKPFFODH = FieldCodec.ForUInt32(170u);

	private readonly RepeatedField<uint> HILGKKOPBCO = new RepeatedField<uint>();

	public const int KOOOMJBLMED = 22;

	private bool AIEFDFJCPMG;

	public const int NHBAGJPNKGC = 23;

	private int CBPIAKECMDB;

	public const int LIFALDLKBFK = 24;

	private bool LNGLEKOEFMI;

	public const int GJFEMDGJDOC = 25;

	private string LKEBNBGFFAD = "";

	public const int GGOECJMOCLC = 26;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int FLFFMFDMDBA = 27;

	private string BJECEKJOOKB = "";

	public const int DBBHOBGIMOJ = 28;

	private static readonly FieldCodec<int> FKCGGMIHACH = FieldCodec.ForInt32(226u);

	private readonly RepeatedField<int> GFNOGBPDIND = new RepeatedField<int>();

	public const int EBBCMHICHKJ = 29;

	private bool LGKMCJPFMPB;

	public CCIFAPODFAG[] MIBGBLAJBDB;

	public IReadOnlyList<(uint orgSkillId, uint newSkill)> MCOKGEKAIMB;

	[DebuggerNonUserCode]
	public static MessageParser<KPJEMJMDFLI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleMirageReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> LNACJKKBFCK => FDMGNBGPNKB;

	[DebuggerNonUserCode]
	public int LGHJKLCIGEF
	{
		get
		{
			return FIAJMJGMLLA;
		}
		set
		{
			FIAJMJGMLLA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> GPCLGILBBBI => HBOPBKMNLJF;

	[DebuggerNonUserCode]
	public string BGEBAJOHELK
	{
		get
		{
			return NBDLEFPNOLO;
		}
		set
		{
			NBDLEFPNOLO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint LJFEFEOECKN
	{
		get
		{
			return EMMNMIOLNDP;
		}
		set
		{
			EMMNMIOLNDP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CNKAPIOBDKI
	{
		get
		{
			return EMMHMAKDJEA;
		}
		set
		{
			EMMHMAKDJEA = value;
		}
	}

	[DebuggerNonUserCode]
	public string BCDAAMMBFJM
	{
		get
		{
			return LPDAFDAOAMI;
		}
		set
		{
			LPDAFDAOAMI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IEHCKCNOMEL
	{
		get
		{
			return CEKEJALABBM;
		}
		set
		{
			CEKEJALABBM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NHCDPIHALLH
	{
		get
		{
			return NAEBAGANOAD;
		}
		set
		{
			NAEBAGANOAD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool JENNNLEINPI
	{
		get
		{
			return PKHLIOOPDPP;
		}
		set
		{
			PKHLIOOPDPP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IDIDKJODGIM
	{
		get
		{
			return PNDGENDDOIF;
		}
		set
		{
			PNDGENDDOIF = value;
		}
	}

	[DebuggerNonUserCode]
	public int MPBJAEGKGMM
	{
		get
		{
			return IFJGAIFMHNK;
		}
		set
		{
			IFJGAIFMHNK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> MCPHGCMPOFN => BMOKIMMADHK;

	[DebuggerNonUserCode]
	public RepeatedField<int> FKLIACPKNLC => EOHKEDAADBJ;

	[DebuggerNonUserCode]
	public uint EONDLMIEIPA
	{
		get
		{
			return CEAFEFOMCFI;
		}
		set
		{
			CEAFEFOMCFI = value;
		}
	}

	[DebuggerNonUserCode]
	public int AAPGHJOCPJI
	{
		get
		{
			return KEMLDACHKHG;
		}
		set
		{
			KEMLDACHKHG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BGNGHDPGLFL
	{
		get
		{
			return EMCFGGHMOND;
		}
		set
		{
			EMCFGGHMOND = value;
		}
	}

	[DebuggerNonUserCode]
	public int LPONIGMCBGN
	{
		get
		{
			return EMIIAGCCHDE;
		}
		set
		{
			EMIIAGCCHDE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> KMHFFMGDLDG => NHEALOHNLMB;

	[DebuggerNonUserCode]
	public RepeatedField<uint> AEOHPPHPLAM => HILGKKOPBCO;

	[DebuggerNonUserCode]
	public bool AEICEFFJCMP
	{
		get
		{
			return AIEFDFJCPMG;
		}
		set
		{
			AIEFDFJCPMG = value;
		}
	}

	[DebuggerNonUserCode]
	public int PGLFKGMIOIB
	{
		get
		{
			return CBPIAKECMDB;
		}
		set
		{
			CBPIAKECMDB = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IEHDNALLFLO
	{
		get
		{
			return LNGLEKOEFMI;
		}
		set
		{
			LNGLEKOEFMI = value;
		}
	}

	[DebuggerNonUserCode]
	public string FOBBAJEKPEC
	{
		get
		{
			return LKEBNBGFFAD;
		}
		set
		{
			LKEBNBGFFAD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public string NBAJHIOHHID
	{
		get
		{
			return BJECEKJOOKB;
		}
		set
		{
			BJECEKJOOKB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> HACKDJHHNMP => GFNOGBPDIND;

	[DebuggerNonUserCode]
	public bool DJNJNCHLCHK
	{
		get
		{
			return LGKMCJPFMPB;
		}
		set
		{
			LGKMCJPFMPB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<int> AIGDKNCFJMJ => LNACJKKBFCK;

	public int DAABOIGMBBD => LGHJKLCIGEF;

	public RepeatedField<int> PNBHJNPDBFH => GPCLGILBBBI;

	public string NBPIIGBKJGN => BGEBAJOHELK;

	public uint KBLJOMCHFNE => LJFEFEOECKN;

	public uint EOOJNLOIJMP => CNKAPIOBDKI;

	public string GKDONJAKHLE => BCDAAMMBFJM;

	public string EABDJBOAGML => IEHCKCNOMEL;

	public string PGKIMGPDJFO => NHCDPIHALLH;

	public bool NDICHCOIHLK => JENNNLEINPI;

	public uint BPFJLKNCMDP => IDIDKJODGIM;

	public int PBCGJLPNACG => MPBJAEGKGMM;

	public RepeatedField<int> BIIGIECKPHG => MCPHGCMPOFN;

	public RepeatedField<int> MFLCJNBNNMI => FKLIACPKNLC;

	public uint JCBPLPAGNLE => EONDLMIEIPA;

	public int GFBIPKAPBCG => AAPGHJOCPJI;

	public uint FEEFMPNHIOM => BGNGHDPGLFL;

	public int NLICOIEBJDC => LPONIGMCBGN;

	public RepeatedField<string> CFDFGBPFOFF => KMHFFMGDLDG;

	public RepeatedField<uint> NLMKMIBMCCH => AEOHPPHPLAM;

	public bool PKNELOHAIDL => AEICEFFJCMP;

	public int CANDAPLNOMJ => PGLFKGMIOIB;

	public bool NPKFEGFJDGB => IEHDNALLFLO;

	public string KBKLDCDEOBE => FOBBAJEKPEC;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string GECJANICDID => NBAJHIOHHID;

	public RepeatedField<int> FEKLPCDKDMD => HACKDJHHNMP;

	public bool KHAOJNNPBGE => DJNJNCHLCHK;

	[DebuggerNonUserCode]
	public KPJEMJMDFLI()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += FDMGNBGPNKB.CalculateSize(IAFPABLIJAL);
		if (LGHJKLCIGEF != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LGHJKLCIGEF);
		}
		num += HBOPBKMNLJF.CalculateSize(CCKAOJOEBLI);
		if (BGEBAJOHELK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BGEBAJOHELK);
		}
		if (LJFEFEOECKN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LJFEFEOECKN);
		}
		if (CNKAPIOBDKI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CNKAPIOBDKI);
		}
		if (BCDAAMMBFJM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BCDAAMMBFJM);
		}
		if (IEHCKCNOMEL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IEHCKCNOMEL);
		}
		if (NHCDPIHALLH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NHCDPIHALLH);
		}
		if (JENNNLEINPI)
		{
			num += 2;
		}
		if (IDIDKJODGIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDIDKJODGIM);
		}
		if (MPBJAEGKGMM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MPBJAEGKGMM);
		}
		num += BMOKIMMADHK.CalculateSize(NKADLMDFDDE);
		num += EOHKEDAADBJ.CalculateSize(IJALEJLOKFH);
		if (EONDLMIEIPA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(EONDLMIEIPA);
		}
		if (AAPGHJOCPJI != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AAPGHJOCPJI);
		}
		if (BGNGHDPGLFL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BGNGHDPGLFL);
		}
		if (LPONIGMCBGN != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LPONIGMCBGN);
		}
		num += NHEALOHNLMB.CalculateSize(HOMPKFDCFDL);
		num += HILGKKOPBCO.CalculateSize(FPMIKPFFODH);
		if (AEICEFFJCMP)
		{
			num += 3;
		}
		if (PGLFKGMIOIB != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PGLFKGMIOIB);
		}
		if (IEHDNALLFLO)
		{
			num += 3;
		}
		if (FOBBAJEKPEC.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(FOBBAJEKPEC);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (NBAJHIOHHID.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NBAJHIOHHID);
		}
		num += GFNOGBPDIND.CalculateSize(FKCGGMIHACH);
		if (DJNJNCHLCHK)
		{
			num += 3;
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public KPJEMJMDFLI Clone()
	{
		return new KPJEMJMDFLI(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
			case 18u:
				FDMGNBGPNKB.AddEntriesFrom(NJLELAOLJLP, IAFPABLIJAL);
				break;
			case 24u:
				LGHJKLCIGEF = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
			case 34u:
				HBOPBKMNLJF.AddEntriesFrom(NJLELAOLJLP, CCKAOJOEBLI);
				break;
			case 42u:
				BGEBAJOHELK = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				LJFEFEOECKN = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				CNKAPIOBDKI = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				BCDAAMMBFJM = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				IEHCKCNOMEL = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				NHCDPIHALLH = NJLELAOLJLP.ReadString();
				break;
			case 88u:
				JENNNLEINPI = NJLELAOLJLP.ReadBool();
				break;
			case 96u:
				IDIDKJODGIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				MPBJAEGKGMM = NJLELAOLJLP.ReadInt32();
				break;
			case 112u:
			case 114u:
				BMOKIMMADHK.AddEntriesFrom(NJLELAOLJLP, NKADLMDFDDE);
				break;
			case 120u:
			case 122u:
				EOHKEDAADBJ.AddEntriesFrom(NJLELAOLJLP, IJALEJLOKFH);
				break;
			case 128u:
				EONDLMIEIPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				AAPGHJOCPJI = NJLELAOLJLP.ReadInt32();
				break;
			case 144u:
				BGNGHDPGLFL = NJLELAOLJLP.ReadUInt32();
				break;
			case 152u:
				LPONIGMCBGN = NJLELAOLJLP.ReadInt32();
				break;
			case 162u:
				NHEALOHNLMB.AddEntriesFrom(NJLELAOLJLP, HOMPKFDCFDL);
				break;
			case 168u:
			case 170u:
				HILGKKOPBCO.AddEntriesFrom(NJLELAOLJLP, FPMIKPFFODH);
				break;
			case 176u:
				AEICEFFJCMP = NJLELAOLJLP.ReadBool();
				break;
			case 184u:
				PGLFKGMIOIB = NJLELAOLJLP.ReadInt32();
				break;
			case 192u:
				IEHDNALLFLO = NJLELAOLJLP.ReadBool();
				break;
			case 202u:
				FOBBAJEKPEC = NJLELAOLJLP.ReadString();
				break;
			case 210u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 218u:
				NBAJHIOHHID = NJLELAOLJLP.ReadString();
				break;
			case 224u:
			case 226u:
				GFNOGBPDIND.AddEntriesFrom(NJLELAOLJLP, FKCGGMIHACH);
				break;
			case 232u:
				DJNJNCHLCHK = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		FDMGNBGPNKB.WriteTo(PIDKCNDGKEF, IAFPABLIJAL);
		if (LGHJKLCIGEF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(LGHJKLCIGEF);
		}
		HBOPBKMNLJF.WriteTo(PIDKCNDGKEF, CCKAOJOEBLI);
		if (BGEBAJOHELK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(BGEBAJOHELK);
		}
		if (LJFEFEOECKN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LJFEFEOECKN);
		}
		if (CNKAPIOBDKI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(CNKAPIOBDKI);
		}
		if (BCDAAMMBFJM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(BCDAAMMBFJM);
		}
		if (IEHCKCNOMEL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(IEHCKCNOMEL);
		}
		if (NHCDPIHALLH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(NHCDPIHALLH);
		}
		if (JENNNLEINPI)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteBool(JENNNLEINPI);
		}
		if (IDIDKJODGIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(IDIDKJODGIM);
		}
		if (MPBJAEGKGMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteInt32(MPBJAEGKGMM);
		}
		BMOKIMMADHK.WriteTo(PIDKCNDGKEF, NKADLMDFDDE);
		EOHKEDAADBJ.WriteTo(PIDKCNDGKEF, IJALEJLOKFH);
		if (EONDLMIEIPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(EONDLMIEIPA);
		}
		if (AAPGHJOCPJI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteInt32(AAPGHJOCPJI);
		}
		if (BGNGHDPGLFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(BGNGHDPGLFL);
		}
		if (LPONIGMCBGN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteInt32(LPONIGMCBGN);
		}
		NHEALOHNLMB.WriteTo(PIDKCNDGKEF, HOMPKFDCFDL);
		HILGKKOPBCO.WriteTo(PIDKCNDGKEF, FPMIKPFFODH);
		if (AEICEFFJCMP)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteBool(AEICEFFJCMP);
		}
		if (PGLFKGMIOIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 1);
			PIDKCNDGKEF.WriteInt32(PGLFKGMIOIB);
		}
		if (IEHDNALLFLO)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteBool(IEHDNALLFLO);
		}
		if (FOBBAJEKPEC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(202, 1);
			PIDKCNDGKEF.WriteString(FOBBAJEKPEC);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(210, 1);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (NBAJHIOHHID.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(218, 1);
			PIDKCNDGKEF.WriteString(NBAJHIOHHID);
		}
		GFNOGBPDIND.WriteTo(PIDKCNDGKEF, FKCGGMIHACH);
		if (DJNJNCHLCHK)
		{
			PIDKCNDGKEF.WriteRawTag(232, 1);
			PIDKCNDGKEF.WriteBool(DJNJNCHLCHK);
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
		num ^= FDMGNBGPNKB.GetHashCode();
		if (LGHJKLCIGEF != 0)
		{
			num ^= LGHJKLCIGEF.GetHashCode();
		}
		num ^= HBOPBKMNLJF.GetHashCode();
		if (BGEBAJOHELK.Length != 0)
		{
			num ^= BGEBAJOHELK.GetHashCode();
		}
		if (LJFEFEOECKN != 0)
		{
			num ^= LJFEFEOECKN.GetHashCode();
		}
		if (CNKAPIOBDKI != 0)
		{
			num ^= CNKAPIOBDKI.GetHashCode();
		}
		if (BCDAAMMBFJM.Length != 0)
		{
			num ^= BCDAAMMBFJM.GetHashCode();
		}
		if (IEHCKCNOMEL.Length != 0)
		{
			num ^= IEHCKCNOMEL.GetHashCode();
		}
		if (NHCDPIHALLH.Length != 0)
		{
			num ^= NHCDPIHALLH.GetHashCode();
		}
		if (JENNNLEINPI)
		{
			num ^= JENNNLEINPI.GetHashCode();
		}
		if (IDIDKJODGIM != 0)
		{
			num ^= IDIDKJODGIM.GetHashCode();
		}
		if (MPBJAEGKGMM != 0)
		{
			num ^= MPBJAEGKGMM.GetHashCode();
		}
		num ^= BMOKIMMADHK.GetHashCode();
		num ^= EOHKEDAADBJ.GetHashCode();
		if (EONDLMIEIPA != 0)
		{
			num ^= EONDLMIEIPA.GetHashCode();
		}
		if (AAPGHJOCPJI != 0)
		{
			num ^= AAPGHJOCPJI.GetHashCode();
		}
		if (BGNGHDPGLFL != 0)
		{
			num ^= BGNGHDPGLFL.GetHashCode();
		}
		if (LPONIGMCBGN != 0)
		{
			num ^= LPONIGMCBGN.GetHashCode();
		}
		num ^= NHEALOHNLMB.GetHashCode();
		num ^= HILGKKOPBCO.GetHashCode();
		if (AEICEFFJCMP)
		{
			num ^= AEICEFFJCMP.GetHashCode();
		}
		if (PGLFKGMIOIB != 0)
		{
			num ^= PGLFKGMIOIB.GetHashCode();
		}
		if (IEHDNALLFLO)
		{
			num ^= IEHDNALLFLO.GetHashCode();
		}
		if (FOBBAJEKPEC.Length != 0)
		{
			num ^= FOBBAJEKPEC.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (NBAJHIOHHID.Length != 0)
		{
			num ^= NBAJHIOHHID.GetHashCode();
		}
		num ^= GFNOGBPDIND.GetHashCode();
		if (DJNJNCHLCHK)
		{
			num ^= DJNJNCHLCHK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KPJEMJMDFLI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		FDMGNBGPNKB.Add(FAGMGGJEEDO.FDMGNBGPNKB);
		if (FAGMGGJEEDO.LGHJKLCIGEF != 0)
		{
			LGHJKLCIGEF = FAGMGGJEEDO.LGHJKLCIGEF;
		}
		HBOPBKMNLJF.Add(FAGMGGJEEDO.HBOPBKMNLJF);
		if (FAGMGGJEEDO.BGEBAJOHELK.Length != 0)
		{
			BGEBAJOHELK = FAGMGGJEEDO.BGEBAJOHELK;
		}
		if (FAGMGGJEEDO.LJFEFEOECKN != 0)
		{
			LJFEFEOECKN = FAGMGGJEEDO.LJFEFEOECKN;
		}
		if (FAGMGGJEEDO.CNKAPIOBDKI != 0)
		{
			CNKAPIOBDKI = FAGMGGJEEDO.CNKAPIOBDKI;
		}
		if (FAGMGGJEEDO.BCDAAMMBFJM.Length != 0)
		{
			BCDAAMMBFJM = FAGMGGJEEDO.BCDAAMMBFJM;
		}
		if (FAGMGGJEEDO.IEHCKCNOMEL.Length != 0)
		{
			IEHCKCNOMEL = FAGMGGJEEDO.IEHCKCNOMEL;
		}
		if (FAGMGGJEEDO.NHCDPIHALLH.Length != 0)
		{
			NHCDPIHALLH = FAGMGGJEEDO.NHCDPIHALLH;
		}
		if (FAGMGGJEEDO.JENNNLEINPI)
		{
			JENNNLEINPI = FAGMGGJEEDO.JENNNLEINPI;
		}
		if (FAGMGGJEEDO.IDIDKJODGIM != 0)
		{
			IDIDKJODGIM = FAGMGGJEEDO.IDIDKJODGIM;
		}
		if (FAGMGGJEEDO.MPBJAEGKGMM != 0)
		{
			MPBJAEGKGMM = FAGMGGJEEDO.MPBJAEGKGMM;
		}
		BMOKIMMADHK.Add(FAGMGGJEEDO.BMOKIMMADHK);
		EOHKEDAADBJ.Add(FAGMGGJEEDO.EOHKEDAADBJ);
		if (FAGMGGJEEDO.EONDLMIEIPA != 0)
		{
			EONDLMIEIPA = FAGMGGJEEDO.EONDLMIEIPA;
		}
		if (FAGMGGJEEDO.AAPGHJOCPJI != 0)
		{
			AAPGHJOCPJI = FAGMGGJEEDO.AAPGHJOCPJI;
		}
		if (FAGMGGJEEDO.BGNGHDPGLFL != 0)
		{
			BGNGHDPGLFL = FAGMGGJEEDO.BGNGHDPGLFL;
		}
		if (FAGMGGJEEDO.LPONIGMCBGN != 0)
		{
			LPONIGMCBGN = FAGMGGJEEDO.LPONIGMCBGN;
		}
		NHEALOHNLMB.Add(FAGMGGJEEDO.NHEALOHNLMB);
		HILGKKOPBCO.Add(FAGMGGJEEDO.HILGKKOPBCO);
		if (FAGMGGJEEDO.AEICEFFJCMP)
		{
			AEICEFFJCMP = FAGMGGJEEDO.AEICEFFJCMP;
		}
		if (FAGMGGJEEDO.PGLFKGMIOIB != 0)
		{
			PGLFKGMIOIB = FAGMGGJEEDO.PGLFKGMIOIB;
		}
		if (FAGMGGJEEDO.IEHDNALLFLO)
		{
			IEHDNALLFLO = FAGMGGJEEDO.IEHDNALLFLO;
		}
		if (FAGMGGJEEDO.FOBBAJEKPEC.Length != 0)
		{
			FOBBAJEKPEC = FAGMGGJEEDO.FOBBAJEKPEC;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.NBAJHIOHHID.Length != 0)
		{
			NBAJHIOHHID = FAGMGGJEEDO.NBAJHIOHHID;
		}
		GFNOGBPDIND.Add(FAGMGGJEEDO.GFNOGBPDIND);
		if (FAGMGGJEEDO.DJNJNCHLCHK)
		{
			DJNJNCHLCHK = FAGMGGJEEDO.DJNJNCHLCHK;
		}
	}

	public void Init()
	{
		if (KMHFFMGDLDG.Length == 0)
		{
			MCOKGEKAIMB = Array.Empty<(uint, uint)>();
		}
		else
		{
			List<(uint, uint)> list = new List<(uint, uint)>();
			for (int i = 0; i < KMHFFMGDLDG.Length; i++)
			{
				if (string.IsNullOrEmpty(KMHFFMGDLDG[i]))
				{
					continue;
				}
				string[] array = KMHFFMGDLDG[i].Split(FOLNGIKNDAM.GLJPJKMCGDD);
				if (array.Length == 2 && uint.TryParse(array[0], out var result))
				{
					if (!string.IsNullOrEmpty(array[1]) && uint.TryParse(array[1], out var result2))
					{
						list.Add((result, result2));
					}
					else
					{
						list.Add((result, 0u));
					}
				}
				else
				{
					NKPCJIMOOLG.HCACLDKOOCC($"BattleMirage id:{BJHIGAPDGBP} 配置错误, 无法正确解析替换技能组:{KMHFFMGDLDG[i]}");
				}
			}
			MCOKGEKAIMB = list;
		}
		string[] array2 = BCDAAMMBFJM.Split(FOLNGIKNDAM.DLOCGCPIOLD);
		string[] array3 = (string.IsNullOrEmpty(IEHCKCNOMEL) ? null : IEHCKCNOMEL.Split(FOLNGIKNDAM.DLOCGCPIOLD));
		string[] array4 = (string.IsNullOrEmpty(NHCDPIHALLH) ? null : NHCDPIHALLH.Split(FOLNGIKNDAM.DLOCGCPIOLD));
		MIBGBLAJBDB = new CCIFAPODFAG[array2.Length];
		for (int j = 0; j < MIBGBLAJBDB.Length; j++)
		{
			if (!string.IsNullOrEmpty(array2[j]))
			{
				MIBGBLAJBDB[j] = new CCIFAPODFAG(array2[j].FGGNFGFHFCG(), (array4 != null) ? OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array4[j].BBIDCLOJABF()) : int.MaxValue, (array3 != null) ? OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array3[j].BBIDCLOJABF()) : int.MaxValue);
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KPJEMJMDFLI FAGMGGJEEDO)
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
		if (!FDMGNBGPNKB.Equals(FAGMGGJEEDO.FDMGNBGPNKB))
		{
			return false;
		}
		if (LGHJKLCIGEF != FAGMGGJEEDO.LGHJKLCIGEF)
		{
			return false;
		}
		if (!HBOPBKMNLJF.Equals(FAGMGGJEEDO.HBOPBKMNLJF))
		{
			return false;
		}
		if (BGEBAJOHELK != FAGMGGJEEDO.BGEBAJOHELK)
		{
			return false;
		}
		if (LJFEFEOECKN != FAGMGGJEEDO.LJFEFEOECKN)
		{
			return false;
		}
		if (CNKAPIOBDKI != FAGMGGJEEDO.CNKAPIOBDKI)
		{
			return false;
		}
		if (BCDAAMMBFJM != FAGMGGJEEDO.BCDAAMMBFJM)
		{
			return false;
		}
		if (IEHCKCNOMEL != FAGMGGJEEDO.IEHCKCNOMEL)
		{
			return false;
		}
		if (NHCDPIHALLH != FAGMGGJEEDO.NHCDPIHALLH)
		{
			return false;
		}
		if (JENNNLEINPI != FAGMGGJEEDO.JENNNLEINPI)
		{
			return false;
		}
		if (IDIDKJODGIM != FAGMGGJEEDO.IDIDKJODGIM)
		{
			return false;
		}
		if (MPBJAEGKGMM != FAGMGGJEEDO.MPBJAEGKGMM)
		{
			return false;
		}
		if (!BMOKIMMADHK.Equals(FAGMGGJEEDO.BMOKIMMADHK))
		{
			return false;
		}
		if (!EOHKEDAADBJ.Equals(FAGMGGJEEDO.EOHKEDAADBJ))
		{
			return false;
		}
		if (EONDLMIEIPA != FAGMGGJEEDO.EONDLMIEIPA)
		{
			return false;
		}
		if (AAPGHJOCPJI != FAGMGGJEEDO.AAPGHJOCPJI)
		{
			return false;
		}
		if (BGNGHDPGLFL != FAGMGGJEEDO.BGNGHDPGLFL)
		{
			return false;
		}
		if (LPONIGMCBGN != FAGMGGJEEDO.LPONIGMCBGN)
		{
			return false;
		}
		if (!NHEALOHNLMB.Equals(FAGMGGJEEDO.NHEALOHNLMB))
		{
			return false;
		}
		if (!HILGKKOPBCO.Equals(FAGMGGJEEDO.HILGKKOPBCO))
		{
			return false;
		}
		if (AEICEFFJCMP != FAGMGGJEEDO.AEICEFFJCMP)
		{
			return false;
		}
		if (PGLFKGMIOIB != FAGMGGJEEDO.PGLFKGMIOIB)
		{
			return false;
		}
		if (IEHDNALLFLO != FAGMGGJEEDO.IEHDNALLFLO)
		{
			return false;
		}
		if (FOBBAJEKPEC != FAGMGGJEEDO.FOBBAJEKPEC)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (NBAJHIOHHID != FAGMGGJEEDO.NBAJHIOHHID)
		{
			return false;
		}
		if (!GFNOGBPDIND.Equals(FAGMGGJEEDO.GFNOGBPDIND))
		{
			return false;
		}
		if (DJNJNCHLCHK != FAGMGGJEEDO.DJNJNCHLCHK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KPJEMJMDFLI);
	}

	[DebuggerNonUserCode]
	public KPJEMJMDFLI(KPJEMJMDFLI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FDMGNBGPNKB = FAGMGGJEEDO.FDMGNBGPNKB.Clone();
		FIAJMJGMLLA = FAGMGGJEEDO.FIAJMJGMLLA;
		HBOPBKMNLJF = FAGMGGJEEDO.HBOPBKMNLJF.Clone();
		NBDLEFPNOLO = FAGMGGJEEDO.NBDLEFPNOLO;
		EMMNMIOLNDP = FAGMGGJEEDO.EMMNMIOLNDP;
		EMMHMAKDJEA = FAGMGGJEEDO.EMMHMAKDJEA;
		LPDAFDAOAMI = FAGMGGJEEDO.LPDAFDAOAMI;
		CEKEJALABBM = FAGMGGJEEDO.CEKEJALABBM;
		NAEBAGANOAD = FAGMGGJEEDO.NAEBAGANOAD;
		PKHLIOOPDPP = FAGMGGJEEDO.PKHLIOOPDPP;
		PNDGENDDOIF = FAGMGGJEEDO.PNDGENDDOIF;
		IFJGAIFMHNK = FAGMGGJEEDO.IFJGAIFMHNK;
		BMOKIMMADHK = FAGMGGJEEDO.BMOKIMMADHK.Clone();
		EOHKEDAADBJ = FAGMGGJEEDO.EOHKEDAADBJ.Clone();
		CEAFEFOMCFI = FAGMGGJEEDO.CEAFEFOMCFI;
		KEMLDACHKHG = FAGMGGJEEDO.KEMLDACHKHG;
		EMCFGGHMOND = FAGMGGJEEDO.EMCFGGHMOND;
		EMIIAGCCHDE = FAGMGGJEEDO.EMIIAGCCHDE;
		NHEALOHNLMB = FAGMGGJEEDO.NHEALOHNLMB.Clone();
		HILGKKOPBCO = FAGMGGJEEDO.HILGKKOPBCO.Clone();
		AIEFDFJCPMG = FAGMGGJEEDO.AIEFDFJCPMG;
		CBPIAKECMDB = FAGMGGJEEDO.CBPIAKECMDB;
		LNGLEKOEFMI = FAGMGGJEEDO.LNGLEKOEFMI;
		LKEBNBGFFAD = FAGMGGJEEDO.LKEBNBGFFAD;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		BJECEKJOOKB = FAGMGGJEEDO.BJECEKJOOKB;
		GFNOGBPDIND = FAGMGGJEEDO.GFNOGBPDIND.Clone();
		LGKMCJPFMPB = FAGMGGJEEDO.LGKMCJPFMPB;
	}
}
