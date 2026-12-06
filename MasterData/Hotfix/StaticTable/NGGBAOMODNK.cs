using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NGGBAOMODNK : FNJFJGIKAEC, IMessage<NGGBAOMODNK>, IMessage, IEquatable<NGGBAOMODNK>, IDeepCloneable<NGGBAOMODNK>
{
	private static readonly MessageParser<NGGBAOMODNK> MMNJJHHIGGP = new MessageParser<NGGBAOMODNK>(() => new NGGBAOMODNK());

	public const int CJHHJHPEPHH = 1;

	private uint FLFKPGGMLOK;

	public const int KFMPMPKEFNC = 2;

	private JPKBLHJDOAI MFCDAAJJPHK;

	public const int JGKBHAKBJMN = 3;

	private string FMMDEHMPHJL = "";

	public const int EDLHDJFIMJM = 4;

	private string LMCJOOJGLKE = "";

	public const int AHDANHEDOIG = 5;

	private uint ACHIJLKOEGO;

	public const int LGLBKFJPBAP = 6;

	private string GLNJPLCDJGA = "";

	public const int PCDHPNAEKEE = 7;

	private JPKBLHJDOAI AOBDOCIFLBC;

	public const int IHCLEOELIKL = 8;

	private uint ANIDFGNEFEE;

	public const int BAOFJNFEGHL = 9;

	private string OMOLEDINION = "";

	public const int PNFCLNOFEFE = 10;

	private uint LCIIEOMKFBK;

	public const int APIEEDLDCHE = 11;

	private uint CFKGPDKNMIA;

	public const int PDPKJPAGOLJ = 12;

	private uint KCPDGKKHLAH;

	public const int OLJBIAPFKBN = 13;

	private static readonly FieldCodec<double> IHLLNEEAKPH = FieldCodec.ForDouble(106u);

	private readonly RepeatedField<double> BJBOCDKNOON = new RepeatedField<double>();

	public const int DCADEEJFFHE = 14;

	private static readonly FieldCodec<double> FGKJNNBLGKF = FieldCodec.ForDouble(114u);

	private readonly RepeatedField<double> EBBOMNENJGD = new RepeatedField<double>();

	public const int JJIINJBMMIG = 15;

	private static readonly FieldCodec<double> PNKJCFEDNKF = FieldCodec.ForDouble(122u);

	private readonly RepeatedField<double> KABADDEFOEH = new RepeatedField<double>();

	public const int FFADALLOPFH = 16;

	private static readonly FieldCodec<double> FDHMKMJCNNG = FieldCodec.ForDouble(130u);

	private readonly RepeatedField<double> BFKIJFPFLLB = new RepeatedField<double>();

	public const int GAFALKGGHFP = 17;

	private static readonly FieldCodec<double> AOFHADAMNLA = FieldCodec.ForDouble(138u);

	private readonly RepeatedField<double> JDACHDBEELA = new RepeatedField<double>();

	public const int MBKKFEMCHOB = 18;

	private static readonly FieldCodec<double> FHKKBMJAOEI = FieldCodec.ForDouble(146u);

	private readonly RepeatedField<double> GLCHIDCLJDP = new RepeatedField<double>();

	public const int DGFDCLGIKLC = 19;

	private bool FAEKCGMAMMM;

	public const int BKPHLGDFPCH = 20;

	private uint MJJOHABAGBH;

	public const int ACJOIOJCNFI = 21;

	private static readonly MapField<uint, uint>.Codec OKIJNAADGFM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 170u);

	private readonly MapField<uint, uint> OHHNPFCDMGA = new MapField<uint, uint>();

	public const int NNDEKGPDMNM = 22;

	private static readonly FieldCodec<uint> FNLOHABGHKD = FieldCodec.ForUInt32(178u);

	private readonly RepeatedField<uint> LLNHPOHNMHI = new RepeatedField<uint>();

	public const int HFKFMHHMMPH = 23;

	private uint GNFGHOOJEPG;

	public const int EANLNIGLGGD = 24;

	private static readonly MapField<uint, uint>.Codec BDONNKDPLJN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 194u);

	private readonly MapField<uint, uint> CDCJGLHLDCP = new MapField<uint, uint>();

	public const int ELHAFGEBHMN = 25;

	private string HDAKFCIBANN = "";

	public const int NFDGDIEBDKP = 26;

	private string CDKFCHADLHF = "";

	public const int GJOOOOHIJGF = 27;

	private string DIOCDCBMFFJ = "";

	public const int NODKEBIAFBN = 28;

	private uint JJNCLOAACHO;

	public const int GDPOFOGLFPH = 29;

	private static readonly FieldCodec<uint> ACFGFBMIMOD = FieldCodec.ForUInt32(234u);

	private readonly RepeatedField<uint> NFCCEIBLLDJ = new RepeatedField<uint>();

	public const int PFJPGHPFFHH = 30;

	private static readonly FieldCodec<uint> IAMCBGAJPDF = FieldCodec.ForUInt32(242u);

	private readonly RepeatedField<uint> BFBJHCJNLOA = new RepeatedField<uint>();

	public const int GFNODEGNJCJ = 31;

	private bool OLHFBPCFOMG;

	public const int BHCLMDKFLFN = 32;

	private uint CPBBMKAPCPK;

	public const int FPEJACCIBLC = 33;

	private uint EOHGHDLGIOO;

	public const int FEDKFINGNGA = 34;

	private static readonly MapField<uint, uint>.Codec AGOHKLEOOMJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 274u);

	private readonly MapField<uint, uint> HINHGHNOHPM = new MapField<uint, uint>();

	public const int BBHMIEGIAFI = 35;

	private string BCANMBGBBKM = "";

	public const int NDNNEBJDKJH = 36;

	private string BCDDFFEFHHP = "";

	[DebuggerNonUserCode]
	public static MessageParser<NGGBAOMODNK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyRoomReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint EJOEJOKBFHH
	{
		get
		{
			return FLFKPGGMLOK;
		}
		set
		{
			FLFKPGGMLOK = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI FCHEDIPLFHF
	{
		get
		{
			return MFCDAAJJPHK;
		}
		set
		{
			MFCDAAJJPHK = value;
		}
	}

	[DebuggerNonUserCode]
	public string IKGHEPLOJJD
	{
		get
		{
			return FMMDEHMPHJL;
		}
		set
		{
			FMMDEHMPHJL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MFGAFBHMMLE
	{
		get
		{
			return LMCJOOJGLKE;
		}
		set
		{
			LMCJOOJGLKE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OFDHGCNOHGB
	{
		get
		{
			return ACHIJLKOEGO;
		}
		set
		{
			ACHIJLKOEGO = value;
		}
	}

	[DebuggerNonUserCode]
	public string HGJHAIHFNCG
	{
		get
		{
			return GLNJPLCDJGA;
		}
		set
		{
			GLNJPLCDJGA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI PKJBICCJOJB
	{
		get
		{
			return AOBDOCIFLBC;
		}
		set
		{
			AOBDOCIFLBC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KEHLGFEKBOO
	{
		get
		{
			return ANIDFGNEFEE;
		}
		set
		{
			ANIDFGNEFEE = value;
		}
	}

	[DebuggerNonUserCode]
	public string FDMMMLOOKJA
	{
		get
		{
			return OMOLEDINION;
		}
		set
		{
			OMOLEDINION = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint EIOGAFCGGAF
	{
		get
		{
			return LCIIEOMKFBK;
		}
		set
		{
			LCIIEOMKFBK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MFFJBBCMHMP
	{
		get
		{
			return CFKGPDKNMIA;
		}
		set
		{
			CFKGPDKNMIA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PGKOOJBMJHA
	{
		get
		{
			return KCPDGKKHLAH;
		}
		set
		{
			KCPDGKKHLAH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> JDGAIIGCKAL => BJBOCDKNOON;

	[DebuggerNonUserCode]
	public RepeatedField<double> HLOBBFGOMMH => EBBOMNENJGD;

	[DebuggerNonUserCode]
	public RepeatedField<double> NFKDCJBKGPI => KABADDEFOEH;

	[DebuggerNonUserCode]
	public RepeatedField<double> FKDFJLILEJC => BFKIJFPFLLB;

	[DebuggerNonUserCode]
	public RepeatedField<double> BGCMKGPJNMB => JDACHDBEELA;

	[DebuggerNonUserCode]
	public RepeatedField<double> LBHJNIGACMD => GLCHIDCLJDP;

	[DebuggerNonUserCode]
	public bool NDOHFEGLJOC
	{
		get
		{
			return FAEKCGMAMMM;
		}
		set
		{
			FAEKCGMAMMM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LBMALCOBPLO
	{
		get
		{
			return MJJOHABAGBH;
		}
		set
		{
			MJJOHABAGBH = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> JINKPHMFNAN => OHHNPFCDMGA;

	[DebuggerNonUserCode]
	public RepeatedField<uint> GILGJJHPFCJ => LLNHPOHNMHI;

	[DebuggerNonUserCode]
	public uint OIDDFECALCO
	{
		get
		{
			return GNFGHOOJEPG;
		}
		set
		{
			GNFGHOOJEPG = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> PLPGPKCOGJD => CDCJGLHLDCP;

	[DebuggerNonUserCode]
	public string FENDOIMFOOO
	{
		get
		{
			return HDAKFCIBANN;
		}
		set
		{
			HDAKFCIBANN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HACBKNBFMDA
	{
		get
		{
			return CDKFCHADLHF;
		}
		set
		{
			CDKFCHADLHF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DOJOKOPDCHB
	{
		get
		{
			return DIOCDCBMFFJ;
		}
		set
		{
			DIOCDCBMFFJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IJMNGNHBMDB
	{
		get
		{
			return JJNCLOAACHO;
		}
		set
		{
			JJNCLOAACHO = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> GNPHAKCILKK => NFCCEIBLLDJ;

	[DebuggerNonUserCode]
	public RepeatedField<uint> FOGOGCONKCM => BFBJHCJNLOA;

	[DebuggerNonUserCode]
	public bool MCOOHJBHDHF
	{
		get
		{
			return OLHFBPCFOMG;
		}
		set
		{
			OLHFBPCFOMG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LBIGEOLBBBN
	{
		get
		{
			return CPBBMKAPCPK;
		}
		set
		{
			CPBBMKAPCPK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OJAHEOBOIMB
	{
		get
		{
			return EOHGHDLGIOO;
		}
		set
		{
			EOHGHDLGIOO = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> MIKKICOBCNJ => HINHGHNOHPM;

	[DebuggerNonUserCode]
	public string BJMDCOHFDMB
	{
		get
		{
			return BCANMBGBBKM;
		}
		set
		{
			BCANMBGBBKM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IJLBPGMEDBN
	{
		get
		{
			return BCDDFFEFHHP;
		}
		set
		{
			BCDDFFEFHHP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint FDKMFJFIDEI => EJOEJOKBFHH;

	public JPKBLHJDOAI NAIMIILIFKG => FCHEDIPLFHF;

	public string PFGMONFJDKJ => IKGHEPLOJJD;

	public string NIKMMFHKBNH => MFGAFBHMMLE;

	public uint DJGPIFCAILJ => OFDHGCNOHGB;

	public string PHEBPOJAIEO => HGJHAIHFNCG;

	public JPKBLHJDOAI BBILIMOGFHN => PKJBICCJOJB;

	public uint FADLBIIFFMP => KEHLGFEKBOO;

	public string OEGJDFJDCED => FDMMMLOOKJA;

	public uint PKIOIDKPECP => EIOGAFCGGAF;

	public uint LIHMGAABBDM => MFFJBBCMHMP;

	public uint LMGOLJPLKGK => PGKOOJBMJHA;

	public RepeatedField<double> OFGOLHHNPDF => JDGAIIGCKAL;

	public RepeatedField<double> JBGIGHGOMDM => HLOBBFGOMMH;

	public RepeatedField<double> NBGEMHEBIJO => NFKDCJBKGPI;

	public RepeatedField<double> AFIFDOPFHNK => FKDFJLILEJC;

	public RepeatedField<double> FMNCLJGECCK => BGCMKGPJNMB;

	public RepeatedField<double> KCDMFODMNHC => LBHJNIGACMD;

	public bool KAMOOMIPGHD => NDOHFEGLJOC;

	public uint DOOMPPCCIDO => LBMALCOBPLO;

	public MapField<uint, uint> HJIEKEMOAPE => JINKPHMFNAN;

	public RepeatedField<uint> MCONCPEANFL => GILGJJHPFCJ;

	public uint LJAAFBOIPLJ => OIDDFECALCO;

	public MapField<uint, uint> NHKBCFJDOIE => PLPGPKCOGJD;

	public string OALJEBFEIHF => FENDOIMFOOO;

	public string JLOJGFJFHBM => HACBKNBFMDA;

	public string PNJMIMJCBGI => DOJOKOPDCHB;

	public uint ADAEPDPEJBB => IJMNGNHBMDB;

	public RepeatedField<uint> KKFGALGFNKB => GNPHAKCILKK;

	public RepeatedField<uint> POIPBNFNMDK => FOGOGCONKCM;

	public bool BOEKBKKKMDD => MCOOHJBHDHF;

	public uint HONGFOKOCBH => LBIGEOLBBBN;

	public uint JHDMDHAHHCG => OJAHEOBOIMB;

	public MapField<uint, uint> IECHCJGBKOD => MIKKICOBCNJ;

	public string NBLFANHBDJI => BJMDCOHFDMB;

	public string IKPNDIKOGIO => IJLBPGMEDBN;

	public override long GetID()
	{
		return EJOEJOKBFHH;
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
				EJOEJOKBFHH = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (MFCDAAJJPHK == null)
				{
					MFCDAAJJPHK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MFCDAAJJPHK);
				break;
			case 26u:
				IKGHEPLOJJD = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				MFGAFBHMMLE = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				OFDHGCNOHGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				HGJHAIHFNCG = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				if (AOBDOCIFLBC == null)
				{
					AOBDOCIFLBC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(AOBDOCIFLBC);
				break;
			case 64u:
				KEHLGFEKBOO = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				FDMMMLOOKJA = NJLELAOLJLP.ReadString();
				break;
			case 80u:
				EIOGAFCGGAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				MFFJBBCMHMP = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				PGKOOJBMJHA = NJLELAOLJLP.ReadUInt32();
				break;
			case 105u:
			case 106u:
				BJBOCDKNOON.AddEntriesFrom(NJLELAOLJLP, IHLLNEEAKPH);
				break;
			case 113u:
			case 114u:
				EBBOMNENJGD.AddEntriesFrom(NJLELAOLJLP, FGKJNNBLGKF);
				break;
			case 121u:
			case 122u:
				KABADDEFOEH.AddEntriesFrom(NJLELAOLJLP, PNKJCFEDNKF);
				break;
			case 129u:
			case 130u:
				BFKIJFPFLLB.AddEntriesFrom(NJLELAOLJLP, FDHMKMJCNNG);
				break;
			case 137u:
			case 138u:
				JDACHDBEELA.AddEntriesFrom(NJLELAOLJLP, AOFHADAMNLA);
				break;
			case 145u:
			case 146u:
				GLCHIDCLJDP.AddEntriesFrom(NJLELAOLJLP, FHKKBMJAOEI);
				break;
			case 152u:
				NDOHFEGLJOC = NJLELAOLJLP.ReadBool();
				break;
			case 160u:
				LBMALCOBPLO = NJLELAOLJLP.ReadUInt32();
				break;
			case 170u:
				OHHNPFCDMGA.AddEntriesFrom(NJLELAOLJLP, OKIJNAADGFM);
				break;
			case 176u:
			case 178u:
				LLNHPOHNMHI.AddEntriesFrom(NJLELAOLJLP, FNLOHABGHKD);
				break;
			case 184u:
				OIDDFECALCO = NJLELAOLJLP.ReadUInt32();
				break;
			case 194u:
				CDCJGLHLDCP.AddEntriesFrom(NJLELAOLJLP, BDONNKDPLJN);
				break;
			case 202u:
				FENDOIMFOOO = NJLELAOLJLP.ReadString();
				break;
			case 210u:
				HACBKNBFMDA = NJLELAOLJLP.ReadString();
				break;
			case 218u:
				DOJOKOPDCHB = NJLELAOLJLP.ReadString();
				break;
			case 224u:
				IJMNGNHBMDB = NJLELAOLJLP.ReadUInt32();
				break;
			case 232u:
			case 234u:
				NFCCEIBLLDJ.AddEntriesFrom(NJLELAOLJLP, ACFGFBMIMOD);
				break;
			case 240u:
			case 242u:
				BFBJHCJNLOA.AddEntriesFrom(NJLELAOLJLP, IAMCBGAJPDF);
				break;
			case 248u:
				MCOOHJBHDHF = NJLELAOLJLP.ReadBool();
				break;
			case 256u:
				LBIGEOLBBBN = NJLELAOLJLP.ReadUInt32();
				break;
			case 264u:
				OJAHEOBOIMB = NJLELAOLJLP.ReadUInt32();
				break;
			case 274u:
				HINHGHNOHPM.AddEntriesFrom(NJLELAOLJLP, AGOHKLEOOMJ);
				break;
			case 282u:
				BJMDCOHFDMB = NJLELAOLJLP.ReadString();
				break;
			case 290u:
				IJLBPGMEDBN = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NGGBAOMODNK);
	}

	[DebuggerNonUserCode]
	public NGGBAOMODNK()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EJOEJOKBFHH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJOEJOKBFHH);
		}
		if (MFCDAAJJPHK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FCHEDIPLFHF);
		}
		if (IKGHEPLOJJD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IKGHEPLOJJD);
		}
		if (MFGAFBHMMLE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MFGAFBHMMLE);
		}
		if (OFDHGCNOHGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OFDHGCNOHGB);
		}
		if (HGJHAIHFNCG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HGJHAIHFNCG);
		}
		if (AOBDOCIFLBC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PKJBICCJOJB);
		}
		if (KEHLGFEKBOO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KEHLGFEKBOO);
		}
		if (FDMMMLOOKJA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FDMMMLOOKJA);
		}
		if (EIOGAFCGGAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EIOGAFCGGAF);
		}
		if (MFFJBBCMHMP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFFJBBCMHMP);
		}
		if (PGKOOJBMJHA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PGKOOJBMJHA);
		}
		num += BJBOCDKNOON.CalculateSize(IHLLNEEAKPH);
		num += EBBOMNENJGD.CalculateSize(FGKJNNBLGKF);
		num += KABADDEFOEH.CalculateSize(PNKJCFEDNKF);
		num += BFKIJFPFLLB.CalculateSize(FDHMKMJCNNG);
		num += JDACHDBEELA.CalculateSize(AOFHADAMNLA);
		num += GLCHIDCLJDP.CalculateSize(FHKKBMJAOEI);
		if (NDOHFEGLJOC)
		{
			num += 3;
		}
		if (LBMALCOBPLO != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LBMALCOBPLO);
		}
		num += OHHNPFCDMGA.CalculateSize(OKIJNAADGFM);
		num += LLNHPOHNMHI.CalculateSize(FNLOHABGHKD);
		if (OIDDFECALCO != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(OIDDFECALCO);
		}
		num += CDCJGLHLDCP.CalculateSize(BDONNKDPLJN);
		if (FENDOIMFOOO.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(FENDOIMFOOO);
		}
		if (HACBKNBFMDA.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(HACBKNBFMDA);
		}
		if (DOJOKOPDCHB.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DOJOKOPDCHB);
		}
		if (IJMNGNHBMDB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(IJMNGNHBMDB);
		}
		num += NFCCEIBLLDJ.CalculateSize(ACFGFBMIMOD);
		num += BFBJHCJNLOA.CalculateSize(IAMCBGAJPDF);
		if (MCOOHJBHDHF)
		{
			num += 3;
		}
		if (LBIGEOLBBBN != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LBIGEOLBBBN);
		}
		if (OJAHEOBOIMB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(OJAHEOBOIMB);
		}
		num += HINHGHNOHPM.CalculateSize(AGOHKLEOOMJ);
		if (BJMDCOHFDMB.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BJMDCOHFDMB);
		}
		if (IJLBPGMEDBN.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(IJLBPGMEDBN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NGGBAOMODNK Clone()
	{
		return new NGGBAOMODNK(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(NGGBAOMODNK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EJOEJOKBFHH != FAGMGGJEEDO.EJOEJOKBFHH)
		{
			return false;
		}
		if (!object.Equals(FCHEDIPLFHF, FAGMGGJEEDO.FCHEDIPLFHF))
		{
			return false;
		}
		if (IKGHEPLOJJD != FAGMGGJEEDO.IKGHEPLOJJD)
		{
			return false;
		}
		if (MFGAFBHMMLE != FAGMGGJEEDO.MFGAFBHMMLE)
		{
			return false;
		}
		if (OFDHGCNOHGB != FAGMGGJEEDO.OFDHGCNOHGB)
		{
			return false;
		}
		if (HGJHAIHFNCG != FAGMGGJEEDO.HGJHAIHFNCG)
		{
			return false;
		}
		if (!object.Equals(PKJBICCJOJB, FAGMGGJEEDO.PKJBICCJOJB))
		{
			return false;
		}
		if (KEHLGFEKBOO != FAGMGGJEEDO.KEHLGFEKBOO)
		{
			return false;
		}
		if (FDMMMLOOKJA != FAGMGGJEEDO.FDMMMLOOKJA)
		{
			return false;
		}
		if (EIOGAFCGGAF != FAGMGGJEEDO.EIOGAFCGGAF)
		{
			return false;
		}
		if (MFFJBBCMHMP != FAGMGGJEEDO.MFFJBBCMHMP)
		{
			return false;
		}
		if (PGKOOJBMJHA != FAGMGGJEEDO.PGKOOJBMJHA)
		{
			return false;
		}
		if (!BJBOCDKNOON.Equals(FAGMGGJEEDO.BJBOCDKNOON))
		{
			return false;
		}
		if (!EBBOMNENJGD.Equals(FAGMGGJEEDO.EBBOMNENJGD))
		{
			return false;
		}
		if (!KABADDEFOEH.Equals(FAGMGGJEEDO.KABADDEFOEH))
		{
			return false;
		}
		if (!BFKIJFPFLLB.Equals(FAGMGGJEEDO.BFKIJFPFLLB))
		{
			return false;
		}
		if (!JDACHDBEELA.Equals(FAGMGGJEEDO.JDACHDBEELA))
		{
			return false;
		}
		if (!GLCHIDCLJDP.Equals(FAGMGGJEEDO.GLCHIDCLJDP))
		{
			return false;
		}
		if (NDOHFEGLJOC != FAGMGGJEEDO.NDOHFEGLJOC)
		{
			return false;
		}
		if (LBMALCOBPLO != FAGMGGJEEDO.LBMALCOBPLO)
		{
			return false;
		}
		if (!JINKPHMFNAN.Equals(FAGMGGJEEDO.JINKPHMFNAN))
		{
			return false;
		}
		if (!LLNHPOHNMHI.Equals(FAGMGGJEEDO.LLNHPOHNMHI))
		{
			return false;
		}
		if (OIDDFECALCO != FAGMGGJEEDO.OIDDFECALCO)
		{
			return false;
		}
		if (!PLPGPKCOGJD.Equals(FAGMGGJEEDO.PLPGPKCOGJD))
		{
			return false;
		}
		if (FENDOIMFOOO != FAGMGGJEEDO.FENDOIMFOOO)
		{
			return false;
		}
		if (HACBKNBFMDA != FAGMGGJEEDO.HACBKNBFMDA)
		{
			return false;
		}
		if (DOJOKOPDCHB != FAGMGGJEEDO.DOJOKOPDCHB)
		{
			return false;
		}
		if (IJMNGNHBMDB != FAGMGGJEEDO.IJMNGNHBMDB)
		{
			return false;
		}
		if (!NFCCEIBLLDJ.Equals(FAGMGGJEEDO.NFCCEIBLLDJ))
		{
			return false;
		}
		if (!BFBJHCJNLOA.Equals(FAGMGGJEEDO.BFBJHCJNLOA))
		{
			return false;
		}
		if (MCOOHJBHDHF != FAGMGGJEEDO.MCOOHJBHDHF)
		{
			return false;
		}
		if (LBIGEOLBBBN != FAGMGGJEEDO.LBIGEOLBBBN)
		{
			return false;
		}
		if (OJAHEOBOIMB != FAGMGGJEEDO.OJAHEOBOIMB)
		{
			return false;
		}
		if (!MIKKICOBCNJ.Equals(FAGMGGJEEDO.MIKKICOBCNJ))
		{
			return false;
		}
		if (BJMDCOHFDMB != FAGMGGJEEDO.BJMDCOHFDMB)
		{
			return false;
		}
		if (IJLBPGMEDBN != FAGMGGJEEDO.IJLBPGMEDBN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EJOEJOKBFHH != 0)
		{
			num ^= EJOEJOKBFHH.GetHashCode();
		}
		if (MFCDAAJJPHK != null)
		{
			num ^= FCHEDIPLFHF.GetHashCode();
		}
		if (IKGHEPLOJJD.Length != 0)
		{
			num ^= IKGHEPLOJJD.GetHashCode();
		}
		if (MFGAFBHMMLE.Length != 0)
		{
			num ^= MFGAFBHMMLE.GetHashCode();
		}
		if (OFDHGCNOHGB != 0)
		{
			num ^= OFDHGCNOHGB.GetHashCode();
		}
		if (HGJHAIHFNCG.Length != 0)
		{
			num ^= HGJHAIHFNCG.GetHashCode();
		}
		if (AOBDOCIFLBC != null)
		{
			num ^= PKJBICCJOJB.GetHashCode();
		}
		if (KEHLGFEKBOO != 0)
		{
			num ^= KEHLGFEKBOO.GetHashCode();
		}
		if (FDMMMLOOKJA.Length != 0)
		{
			num ^= FDMMMLOOKJA.GetHashCode();
		}
		if (EIOGAFCGGAF != 0)
		{
			num ^= EIOGAFCGGAF.GetHashCode();
		}
		if (MFFJBBCMHMP != 0)
		{
			num ^= MFFJBBCMHMP.GetHashCode();
		}
		if (PGKOOJBMJHA != 0)
		{
			num ^= PGKOOJBMJHA.GetHashCode();
		}
		num ^= BJBOCDKNOON.GetHashCode();
		num ^= EBBOMNENJGD.GetHashCode();
		num ^= KABADDEFOEH.GetHashCode();
		num ^= BFKIJFPFLLB.GetHashCode();
		num ^= JDACHDBEELA.GetHashCode();
		num ^= GLCHIDCLJDP.GetHashCode();
		if (NDOHFEGLJOC)
		{
			num ^= NDOHFEGLJOC.GetHashCode();
		}
		if (LBMALCOBPLO != 0)
		{
			num ^= LBMALCOBPLO.GetHashCode();
		}
		num ^= JINKPHMFNAN.GetHashCode();
		num ^= LLNHPOHNMHI.GetHashCode();
		if (OIDDFECALCO != 0)
		{
			num ^= OIDDFECALCO.GetHashCode();
		}
		num ^= PLPGPKCOGJD.GetHashCode();
		if (FENDOIMFOOO.Length != 0)
		{
			num ^= FENDOIMFOOO.GetHashCode();
		}
		if (HACBKNBFMDA.Length != 0)
		{
			num ^= HACBKNBFMDA.GetHashCode();
		}
		if (DOJOKOPDCHB.Length != 0)
		{
			num ^= DOJOKOPDCHB.GetHashCode();
		}
		if (IJMNGNHBMDB != 0)
		{
			num ^= IJMNGNHBMDB.GetHashCode();
		}
		num ^= NFCCEIBLLDJ.GetHashCode();
		num ^= BFBJHCJNLOA.GetHashCode();
		if (MCOOHJBHDHF)
		{
			num ^= MCOOHJBHDHF.GetHashCode();
		}
		if (LBIGEOLBBBN != 0)
		{
			num ^= LBIGEOLBBBN.GetHashCode();
		}
		if (OJAHEOBOIMB != 0)
		{
			num ^= OJAHEOBOIMB.GetHashCode();
		}
		num ^= MIKKICOBCNJ.GetHashCode();
		if (BJMDCOHFDMB.Length != 0)
		{
			num ^= BJMDCOHFDMB.GetHashCode();
		}
		if (IJLBPGMEDBN.Length != 0)
		{
			num ^= IJLBPGMEDBN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EJOEJOKBFHH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EJOEJOKBFHH);
		}
		if (MFCDAAJJPHK != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(FCHEDIPLFHF);
		}
		if (IKGHEPLOJJD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(IKGHEPLOJJD);
		}
		if (MFGAFBHMMLE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(MFGAFBHMMLE);
		}
		if (OFDHGCNOHGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OFDHGCNOHGB);
		}
		if (HGJHAIHFNCG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(HGJHAIHFNCG);
		}
		if (AOBDOCIFLBC != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(PKJBICCJOJB);
		}
		if (KEHLGFEKBOO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(KEHLGFEKBOO);
		}
		if (FDMMMLOOKJA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(FDMMMLOOKJA);
		}
		if (EIOGAFCGGAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(EIOGAFCGGAF);
		}
		if (MFFJBBCMHMP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(MFFJBBCMHMP);
		}
		if (PGKOOJBMJHA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(PGKOOJBMJHA);
		}
		BJBOCDKNOON.WriteTo(PIDKCNDGKEF, IHLLNEEAKPH);
		EBBOMNENJGD.WriteTo(PIDKCNDGKEF, FGKJNNBLGKF);
		KABADDEFOEH.WriteTo(PIDKCNDGKEF, PNKJCFEDNKF);
		BFKIJFPFLLB.WriteTo(PIDKCNDGKEF, FDHMKMJCNNG);
		JDACHDBEELA.WriteTo(PIDKCNDGKEF, AOFHADAMNLA);
		GLCHIDCLJDP.WriteTo(PIDKCNDGKEF, FHKKBMJAOEI);
		if (NDOHFEGLJOC)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteBool(NDOHFEGLJOC);
		}
		if (LBMALCOBPLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt32(LBMALCOBPLO);
		}
		OHHNPFCDMGA.WriteTo(PIDKCNDGKEF, OKIJNAADGFM);
		LLNHPOHNMHI.WriteTo(PIDKCNDGKEF, FNLOHABGHKD);
		if (OIDDFECALCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 1);
			PIDKCNDGKEF.WriteUInt32(OIDDFECALCO);
		}
		CDCJGLHLDCP.WriteTo(PIDKCNDGKEF, BDONNKDPLJN);
		if (FENDOIMFOOO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(202, 1);
			PIDKCNDGKEF.WriteString(FENDOIMFOOO);
		}
		if (HACBKNBFMDA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(210, 1);
			PIDKCNDGKEF.WriteString(HACBKNBFMDA);
		}
		if (DOJOKOPDCHB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(218, 1);
			PIDKCNDGKEF.WriteString(DOJOKOPDCHB);
		}
		if (IJMNGNHBMDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(224, 1);
			PIDKCNDGKEF.WriteUInt32(IJMNGNHBMDB);
		}
		NFCCEIBLLDJ.WriteTo(PIDKCNDGKEF, ACFGFBMIMOD);
		BFBJHCJNLOA.WriteTo(PIDKCNDGKEF, IAMCBGAJPDF);
		if (MCOOHJBHDHF)
		{
			PIDKCNDGKEF.WriteRawTag(248, 1);
			PIDKCNDGKEF.WriteBool(MCOOHJBHDHF);
		}
		if (LBIGEOLBBBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 2);
			PIDKCNDGKEF.WriteUInt32(LBIGEOLBBBN);
		}
		if (OJAHEOBOIMB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 2);
			PIDKCNDGKEF.WriteUInt32(OJAHEOBOIMB);
		}
		HINHGHNOHPM.WriteTo(PIDKCNDGKEF, AGOHKLEOOMJ);
		if (BJMDCOHFDMB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(154, 2);
			PIDKCNDGKEF.WriteString(BJMDCOHFDMB);
		}
		if (IJLBPGMEDBN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(162, 2);
			PIDKCNDGKEF.WriteString(IJLBPGMEDBN);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NGGBAOMODNK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EJOEJOKBFHH != 0)
		{
			EJOEJOKBFHH = FAGMGGJEEDO.EJOEJOKBFHH;
		}
		if (FAGMGGJEEDO.MFCDAAJJPHK != null)
		{
			if (MFCDAAJJPHK == null)
			{
				MFCDAAJJPHK = new JPKBLHJDOAI();
			}
			FCHEDIPLFHF.MergeFrom(FAGMGGJEEDO.FCHEDIPLFHF);
		}
		if (FAGMGGJEEDO.IKGHEPLOJJD.Length != 0)
		{
			IKGHEPLOJJD = FAGMGGJEEDO.IKGHEPLOJJD;
		}
		if (FAGMGGJEEDO.MFGAFBHMMLE.Length != 0)
		{
			MFGAFBHMMLE = FAGMGGJEEDO.MFGAFBHMMLE;
		}
		if (FAGMGGJEEDO.OFDHGCNOHGB != 0)
		{
			OFDHGCNOHGB = FAGMGGJEEDO.OFDHGCNOHGB;
		}
		if (FAGMGGJEEDO.HGJHAIHFNCG.Length != 0)
		{
			HGJHAIHFNCG = FAGMGGJEEDO.HGJHAIHFNCG;
		}
		if (FAGMGGJEEDO.AOBDOCIFLBC != null)
		{
			if (AOBDOCIFLBC == null)
			{
				AOBDOCIFLBC = new JPKBLHJDOAI();
			}
			PKJBICCJOJB.MergeFrom(FAGMGGJEEDO.PKJBICCJOJB);
		}
		if (FAGMGGJEEDO.KEHLGFEKBOO != 0)
		{
			KEHLGFEKBOO = FAGMGGJEEDO.KEHLGFEKBOO;
		}
		if (FAGMGGJEEDO.FDMMMLOOKJA.Length != 0)
		{
			FDMMMLOOKJA = FAGMGGJEEDO.FDMMMLOOKJA;
		}
		if (FAGMGGJEEDO.EIOGAFCGGAF != 0)
		{
			EIOGAFCGGAF = FAGMGGJEEDO.EIOGAFCGGAF;
		}
		if (FAGMGGJEEDO.MFFJBBCMHMP != 0)
		{
			MFFJBBCMHMP = FAGMGGJEEDO.MFFJBBCMHMP;
		}
		if (FAGMGGJEEDO.PGKOOJBMJHA != 0)
		{
			PGKOOJBMJHA = FAGMGGJEEDO.PGKOOJBMJHA;
		}
		BJBOCDKNOON.Add(FAGMGGJEEDO.BJBOCDKNOON);
		EBBOMNENJGD.Add(FAGMGGJEEDO.EBBOMNENJGD);
		KABADDEFOEH.Add(FAGMGGJEEDO.KABADDEFOEH);
		BFKIJFPFLLB.Add(FAGMGGJEEDO.BFKIJFPFLLB);
		JDACHDBEELA.Add(FAGMGGJEEDO.JDACHDBEELA);
		GLCHIDCLJDP.Add(FAGMGGJEEDO.GLCHIDCLJDP);
		if (FAGMGGJEEDO.NDOHFEGLJOC)
		{
			NDOHFEGLJOC = FAGMGGJEEDO.NDOHFEGLJOC;
		}
		if (FAGMGGJEEDO.LBMALCOBPLO != 0)
		{
			LBMALCOBPLO = FAGMGGJEEDO.LBMALCOBPLO;
		}
		OHHNPFCDMGA.Add(FAGMGGJEEDO.OHHNPFCDMGA);
		LLNHPOHNMHI.Add(FAGMGGJEEDO.LLNHPOHNMHI);
		if (FAGMGGJEEDO.OIDDFECALCO != 0)
		{
			OIDDFECALCO = FAGMGGJEEDO.OIDDFECALCO;
		}
		CDCJGLHLDCP.Add(FAGMGGJEEDO.CDCJGLHLDCP);
		if (FAGMGGJEEDO.FENDOIMFOOO.Length != 0)
		{
			FENDOIMFOOO = FAGMGGJEEDO.FENDOIMFOOO;
		}
		if (FAGMGGJEEDO.HACBKNBFMDA.Length != 0)
		{
			HACBKNBFMDA = FAGMGGJEEDO.HACBKNBFMDA;
		}
		if (FAGMGGJEEDO.DOJOKOPDCHB.Length != 0)
		{
			DOJOKOPDCHB = FAGMGGJEEDO.DOJOKOPDCHB;
		}
		if (FAGMGGJEEDO.IJMNGNHBMDB != 0)
		{
			IJMNGNHBMDB = FAGMGGJEEDO.IJMNGNHBMDB;
		}
		NFCCEIBLLDJ.Add(FAGMGGJEEDO.NFCCEIBLLDJ);
		BFBJHCJNLOA.Add(FAGMGGJEEDO.BFBJHCJNLOA);
		if (FAGMGGJEEDO.MCOOHJBHDHF)
		{
			MCOOHJBHDHF = FAGMGGJEEDO.MCOOHJBHDHF;
		}
		if (FAGMGGJEEDO.LBIGEOLBBBN != 0)
		{
			LBIGEOLBBBN = FAGMGGJEEDO.LBIGEOLBBBN;
		}
		if (FAGMGGJEEDO.OJAHEOBOIMB != 0)
		{
			OJAHEOBOIMB = FAGMGGJEEDO.OJAHEOBOIMB;
		}
		HINHGHNOHPM.Add(FAGMGGJEEDO.HINHGHNOHPM);
		if (FAGMGGJEEDO.BJMDCOHFDMB.Length != 0)
		{
			BJMDCOHFDMB = FAGMGGJEEDO.BJMDCOHFDMB;
		}
		if (FAGMGGJEEDO.IJLBPGMEDBN.Length != 0)
		{
			IJLBPGMEDBN = FAGMGGJEEDO.IJLBPGMEDBN;
		}
	}

	[DebuggerNonUserCode]
	public NGGBAOMODNK(NGGBAOMODNK FAGMGGJEEDO)
		: this()
	{
		FLFKPGGMLOK = FAGMGGJEEDO.FLFKPGGMLOK;
		FCHEDIPLFHF = ((FAGMGGJEEDO.MFCDAAJJPHK != null) ? FAGMGGJEEDO.FCHEDIPLFHF.Clone() : null);
		FMMDEHMPHJL = FAGMGGJEEDO.FMMDEHMPHJL;
		LMCJOOJGLKE = FAGMGGJEEDO.LMCJOOJGLKE;
		ACHIJLKOEGO = FAGMGGJEEDO.ACHIJLKOEGO;
		GLNJPLCDJGA = FAGMGGJEEDO.GLNJPLCDJGA;
		PKJBICCJOJB = ((FAGMGGJEEDO.AOBDOCIFLBC != null) ? FAGMGGJEEDO.PKJBICCJOJB.Clone() : null);
		ANIDFGNEFEE = FAGMGGJEEDO.ANIDFGNEFEE;
		OMOLEDINION = FAGMGGJEEDO.OMOLEDINION;
		LCIIEOMKFBK = FAGMGGJEEDO.LCIIEOMKFBK;
		CFKGPDKNMIA = FAGMGGJEEDO.CFKGPDKNMIA;
		KCPDGKKHLAH = FAGMGGJEEDO.KCPDGKKHLAH;
		BJBOCDKNOON = FAGMGGJEEDO.BJBOCDKNOON.Clone();
		EBBOMNENJGD = FAGMGGJEEDO.EBBOMNENJGD.Clone();
		KABADDEFOEH = FAGMGGJEEDO.KABADDEFOEH.Clone();
		BFKIJFPFLLB = FAGMGGJEEDO.BFKIJFPFLLB.Clone();
		JDACHDBEELA = FAGMGGJEEDO.JDACHDBEELA.Clone();
		GLCHIDCLJDP = FAGMGGJEEDO.GLCHIDCLJDP.Clone();
		FAEKCGMAMMM = FAGMGGJEEDO.FAEKCGMAMMM;
		MJJOHABAGBH = FAGMGGJEEDO.MJJOHABAGBH;
		OHHNPFCDMGA = FAGMGGJEEDO.OHHNPFCDMGA.Clone();
		LLNHPOHNMHI = FAGMGGJEEDO.LLNHPOHNMHI.Clone();
		GNFGHOOJEPG = FAGMGGJEEDO.GNFGHOOJEPG;
		CDCJGLHLDCP = FAGMGGJEEDO.CDCJGLHLDCP.Clone();
		HDAKFCIBANN = FAGMGGJEEDO.HDAKFCIBANN;
		CDKFCHADLHF = FAGMGGJEEDO.CDKFCHADLHF;
		DIOCDCBMFFJ = FAGMGGJEEDO.DIOCDCBMFFJ;
		JJNCLOAACHO = FAGMGGJEEDO.JJNCLOAACHO;
		NFCCEIBLLDJ = FAGMGGJEEDO.NFCCEIBLLDJ.Clone();
		BFBJHCJNLOA = FAGMGGJEEDO.BFBJHCJNLOA.Clone();
		OLHFBPCFOMG = FAGMGGJEEDO.OLHFBPCFOMG;
		CPBBMKAPCPK = FAGMGGJEEDO.CPBBMKAPCPK;
		EOHGHDLGIOO = FAGMGGJEEDO.EOHGHDLGIOO;
		HINHGHNOHPM = FAGMGGJEEDO.HINHGHNOHPM.Clone();
		BCANMBGBBKM = FAGMGGJEEDO.BCANMBGBBKM;
		BCDDFFEFHHP = FAGMGGJEEDO.BCDDFFEFHHP;
	}
}
