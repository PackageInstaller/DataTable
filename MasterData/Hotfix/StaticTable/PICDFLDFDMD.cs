using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PICDFLDFDMD : FNJFJGIKAEC, IMessage<PICDFLDFDMD>, IMessage, IEquatable<PICDFLDFDMD>, IDeepCloneable<PICDFLDFDMD>
{
	private static readonly MessageParser<PICDFLDFDMD> MMNJJHHIGGP = new MessageParser<PICDFLDFDMD>(() => new PICDFLDFDMD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int EAMEOODFMNO = 3;

	private uint GFDDDFCJCNA;

	public const int EDACIBHIEPJ = 4;

	private uint MBGKLMICCGA;

	public const int KOGJGLGIDKI = 5;

	private string ENEBCIANFCF = "";

	public const int AAKELIMDDIN = 6;

	private static readonly FieldCodec<uint> PGLEODKPDLN = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> IICELPAOGHP = new RepeatedField<uint>();

	public const int NKHAEENHLIL = 7;

	private static readonly FieldCodec<string> OHKALPPCOPN = FieldCodec.ForString(58u);

	private readonly RepeatedField<string> OPOIPPDNAAI = new RepeatedField<string>();

	public const int CLHDEFBAEKH = 8;

	private static readonly FieldCodec<int> BOJBDGBJBPI = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> LCLKDIAPDKO = new RepeatedField<int>();

	public const int JPMLABCLOKF = 9;

	private uint JENIHMOJGPD;

	public const int LOEPJKFBBEK = 10;

	private uint IOJBJOEJPLO;

	public const int LKGMKNIKIDM = 11;

	private uint JOAILOFBCFE;

	public const int BENMKKLHAJA = 12;

	private static readonly MapField<uint, uint>.Codec NLAAPPJNPLH = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 98u);

	private readonly MapField<uint, uint> BKOAKNGFDAM = new MapField<uint, uint>();

	public const int HKDOMPLDFIC = 13;

	private uint JPLOHDEPKAA;

	public const int FHADELIJCME = 14;

	private string DCAMNLEBEPE = "";

	public const int KFPLNADKJAM = 15;

	private static readonly FieldCodec<uint> GLLLELOOOMJ = FieldCodec.ForUInt32(122u);

	private readonly RepeatedField<uint> KOBLLFFBJOG = new RepeatedField<uint>();

	public const int OBINEADKPKA = 16;

	private static readonly FieldCodec<uint> BIIOMBONHPJ = FieldCodec.ForUInt32(130u);

	private readonly RepeatedField<uint> EEPKKLFPLCJ = new RepeatedField<uint>();

	public const int KKMDNDKOAEL = 17;

	private static readonly FieldCodec<uint> AHGMENHNOMK = FieldCodec.ForUInt32(138u);

	private readonly RepeatedField<uint> FJKBCDMEPOK = new RepeatedField<uint>();

	public const int GIPBGDCGGBO = 18;

	private static readonly FieldCodec<uint> GLFNMJANJEH = FieldCodec.ForUInt32(146u);

	private readonly RepeatedField<uint> LKCLLCLOHLC = new RepeatedField<uint>();

	public const int GNLKJBIBEAI = 19;

	private uint CGAMBKHKLDH;

	public const int HPFGEEMGPKF = 20;

	private uint PJHPJIPKLCA;

	public const int JDMMKOLBMFL = 21;

	private uint HFHNODPGHDE;

	public const int HOCCLNOMPMO = 22;

	private uint BJKAGHIAIBN;

	public const int ICAHGPCNKPB = 23;

	private uint ACHEAHEDDPE;

	public const int CJNLEGMFGDP = 24;

	private uint JPJPLDFHDOD;

	public const int ANKODNFNJDM = 25;

	private static readonly FieldCodec<uint> LCPMABILNGD = FieldCodec.ForUInt32(202u);

	private readonly RepeatedField<uint> GBKIHNHHIHB = new RepeatedField<uint>();

	public const int FJECIJNMIBM = 26;

	private static readonly FieldCodec<uint> CHEGHEKGGIB = FieldCodec.ForUInt32(210u);

	private readonly RepeatedField<uint> FKJGCKBKEBO = new RepeatedField<uint>();

	public const int NCKMFFEFBEO = 27;

	private uint JDGDEJPOBDP;

	public const int LJLNGAEIEAK = 28;

	private static readonly FieldCodec<uint> GBHHBPFIIEN = FieldCodec.ForUInt32(226u);

	private readonly RepeatedField<uint> KKHNGLEJOOI = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<PICDFLDFDMD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneMapV2Reflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OKGPKENFCEK
	{
		get
		{
			return GFDDDFCJCNA;
		}
		set
		{
			GFDDDFCJCNA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BCGNDGLJCFK
	{
		get
		{
			return MBGKLMICCGA;
		}
		set
		{
			MBGKLMICCGA = value;
		}
	}

	[DebuggerNonUserCode]
	public string ABIJIJLIMGA
	{
		get
		{
			return ENEBCIANFCF;
		}
		set
		{
			ENEBCIANFCF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MKOKMPBBLPE => IICELPAOGHP;

	[DebuggerNonUserCode]
	public RepeatedField<string> FDCLACJBJDE => OPOIPPDNAAI;

	[DebuggerNonUserCode]
	public RepeatedField<int> PPGJJAKMMIK => LCLKDIAPDKO;

	[DebuggerNonUserCode]
	public uint POLDGGEANIE
	{
		get
		{
			return JENIHMOJGPD;
		}
		set
		{
			JENIHMOJGPD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PFEOKDNEJPA
	{
		get
		{
			return IOJBJOEJPLO;
		}
		set
		{
			IOJBJOEJPLO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AJCBGKMGHEE
	{
		get
		{
			return JOAILOFBCFE;
		}
		set
		{
			JOAILOFBCFE = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> GNILJBDEDME => BKOAKNGFDAM;

	[DebuggerNonUserCode]
	public uint BIGINJNKIPA
	{
		get
		{
			return JPLOHDEPKAA;
		}
		set
		{
			JPLOHDEPKAA = value;
		}
	}

	[DebuggerNonUserCode]
	public string ECLBOODFHGP
	{
		get
		{
			return DCAMNLEBEPE;
		}
		set
		{
			DCAMNLEBEPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> EECLMFDFDOC => KOBLLFFBJOG;

	[DebuggerNonUserCode]
	public RepeatedField<uint> CEIIOJGHBMB => EEPKKLFPLCJ;

	[DebuggerNonUserCode]
	public RepeatedField<uint> BFGDLCJNHGK => FJKBCDMEPOK;

	[DebuggerNonUserCode]
	public RepeatedField<uint> PHJPHGCKIGK => LKCLLCLOHLC;

	[DebuggerNonUserCode]
	public uint FPIEAHDBGEI
	{
		get
		{
			return CGAMBKHKLDH;
		}
		set
		{
			CGAMBKHKLDH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DCECGPGHFCB
	{
		get
		{
			return PJHPJIPKLCA;
		}
		set
		{
			PJHPJIPKLCA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ILJFCLGBOGI
	{
		get
		{
			return HFHNODPGHDE;
		}
		set
		{
			HFHNODPGHDE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HPOIKOOLFJJ
	{
		get
		{
			return BJKAGHIAIBN;
		}
		set
		{
			BJKAGHIAIBN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PBBPJBDJCIB
	{
		get
		{
			return ACHEAHEDDPE;
		}
		set
		{
			ACHEAHEDDPE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MEGPLJOHPLC
	{
		get
		{
			return JPJPLDFHDOD;
		}
		set
		{
			JPJPLDFHDOD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> DMPFGPIEFFO => GBKIHNHHIHB;

	[DebuggerNonUserCode]
	public RepeatedField<uint> JNBOGDBDDID => FKJGCKBKEBO;

	[DebuggerNonUserCode]
	public uint KPAOLLLBLIM
	{
		get
		{
			return JDGDEJPOBDP;
		}
		set
		{
			JDGDEJPOBDP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> DPOFEHALAEF => KKHNGLEJOOI;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint MFJPNGBHNLJ => OKGPKENFCEK;

	public uint APHNAKNEGED => BCGNDGLJCFK;

	public string HGEAHIDNJHG => ABIJIJLIMGA;

	public RepeatedField<uint> KFHCIHILFEL => MKOKMPBBLPE;

	public RepeatedField<string> OHCAABFLBFJ => FDCLACJBJDE;

	public RepeatedField<int> KMNKDHIKKGL => PPGJJAKMMIK;

	public uint BLHNHCCKMLG => POLDGGEANIE;

	public uint FIFOLDPAJGB => PFEOKDNEJPA;

	public uint PHOAAJHHDCI => AJCBGKMGHEE;

	public MapField<uint, uint> CBFMLKEPKCO => GNILJBDEDME;

	public uint MIBCGNGAJNJ => BIGINJNKIPA;

	public string JFANCLNHGPK => ECLBOODFHGP;

	public RepeatedField<uint> PGOHAJGIMDB => EECLMFDFDOC;

	public RepeatedField<uint> PGKEDALCCNF => CEIIOJGHBMB;

	public RepeatedField<uint> LNBMCAFOAIC => BFGDLCJNHGK;

	public RepeatedField<uint> MCEGILIONAJ => PHJPHGCKIGK;

	public uint ADEAGDPFAOB => FPIEAHDBGEI;

	public uint ELLMFFGFOGN => DCECGPGHFCB;

	public uint KMPMHMCEGPH => ILJFCLGBOGI;

	public uint CJLMFNODIAO => HPOIKOOLFJJ;

	public uint DPHGGMKBCFA => PBBPJBDJCIB;

	public uint KIDJJJFGLJE => MEGPLJOHPLC;

	public RepeatedField<uint> FEEOBGDGIIM => DMPFGPIEFFO;

	public RepeatedField<uint> KGFCOPPDAJH => JNBOGDBDDID;

	public uint DHIHKFOAFMN => KPAOLLLBLIM;

	public RepeatedField<uint> FEDMGPFACKG => DPOFEHALAEF;

	[DebuggerNonUserCode]
	public PICDFLDFDMD Clone()
	{
		return new PICDFLDFDMD(this);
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
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (OKGPKENFCEK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OKGPKENFCEK);
		}
		if (BCGNDGLJCFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BCGNDGLJCFK);
		}
		if (ABIJIJLIMGA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ABIJIJLIMGA);
		}
		num += IICELPAOGHP.CalculateSize(PGLEODKPDLN);
		num += OPOIPPDNAAI.CalculateSize(OHKALPPCOPN);
		num += LCLKDIAPDKO.CalculateSize(BOJBDGBJBPI);
		if (POLDGGEANIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(POLDGGEANIE);
		}
		if (PFEOKDNEJPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFEOKDNEJPA);
		}
		if (AJCBGKMGHEE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AJCBGKMGHEE);
		}
		num += BKOAKNGFDAM.CalculateSize(NLAAPPJNPLH);
		if (BIGINJNKIPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BIGINJNKIPA);
		}
		if (ECLBOODFHGP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ECLBOODFHGP);
		}
		num += KOBLLFFBJOG.CalculateSize(GLLLELOOOMJ);
		num += EEPKKLFPLCJ.CalculateSize(BIIOMBONHPJ);
		num += FJKBCDMEPOK.CalculateSize(AHGMENHNOMK);
		num += LKCLLCLOHLC.CalculateSize(GLFNMJANJEH);
		if (FPIEAHDBGEI != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FPIEAHDBGEI);
		}
		if (DCECGPGHFCB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DCECGPGHFCB);
		}
		if (ILJFCLGBOGI != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(ILJFCLGBOGI);
		}
		if (HPOIKOOLFJJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HPOIKOOLFJJ);
		}
		if (PBBPJBDJCIB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PBBPJBDJCIB);
		}
		if (MEGPLJOHPLC != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MEGPLJOHPLC);
		}
		num += GBKIHNHHIHB.CalculateSize(LCPMABILNGD);
		num += FKJGCKBKEBO.CalculateSize(CHEGHEKGGIB);
		if (KPAOLLLBLIM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KPAOLLLBLIM);
		}
		return num + KKHNGLEJOOI.CalculateSize(GBHHBPFIIEN);
	}

	[DebuggerNonUserCode]
	public PICDFLDFDMD()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PICDFLDFDMD);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (OKGPKENFCEK != 0)
		{
			num ^= OKGPKENFCEK.GetHashCode();
		}
		if (BCGNDGLJCFK != 0)
		{
			num ^= BCGNDGLJCFK.GetHashCode();
		}
		if (ABIJIJLIMGA.Length != 0)
		{
			num ^= ABIJIJLIMGA.GetHashCode();
		}
		num ^= IICELPAOGHP.GetHashCode();
		num ^= OPOIPPDNAAI.GetHashCode();
		num ^= LCLKDIAPDKO.GetHashCode();
		if (POLDGGEANIE != 0)
		{
			num ^= POLDGGEANIE.GetHashCode();
		}
		if (PFEOKDNEJPA != 0)
		{
			num ^= PFEOKDNEJPA.GetHashCode();
		}
		if (AJCBGKMGHEE != 0)
		{
			num ^= AJCBGKMGHEE.GetHashCode();
		}
		num ^= GNILJBDEDME.GetHashCode();
		if (BIGINJNKIPA != 0)
		{
			num ^= BIGINJNKIPA.GetHashCode();
		}
		if (ECLBOODFHGP.Length != 0)
		{
			num ^= ECLBOODFHGP.GetHashCode();
		}
		num ^= KOBLLFFBJOG.GetHashCode();
		num ^= EEPKKLFPLCJ.GetHashCode();
		num ^= FJKBCDMEPOK.GetHashCode();
		num ^= LKCLLCLOHLC.GetHashCode();
		if (FPIEAHDBGEI != 0)
		{
			num ^= FPIEAHDBGEI.GetHashCode();
		}
		if (DCECGPGHFCB != 0)
		{
			num ^= DCECGPGHFCB.GetHashCode();
		}
		if (ILJFCLGBOGI != 0)
		{
			num ^= ILJFCLGBOGI.GetHashCode();
		}
		if (HPOIKOOLFJJ != 0)
		{
			num ^= HPOIKOOLFJJ.GetHashCode();
		}
		if (PBBPJBDJCIB != 0)
		{
			num ^= PBBPJBDJCIB.GetHashCode();
		}
		if (MEGPLJOHPLC != 0)
		{
			num ^= MEGPLJOHPLC.GetHashCode();
		}
		num ^= GBKIHNHHIHB.GetHashCode();
		num ^= FKJGCKBKEBO.GetHashCode();
		if (KPAOLLLBLIM != 0)
		{
			num ^= KPAOLLLBLIM.GetHashCode();
		}
		return num ^ KKHNGLEJOOI.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (OKGPKENFCEK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OKGPKENFCEK);
		}
		if (BCGNDGLJCFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BCGNDGLJCFK);
		}
		if (ABIJIJLIMGA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(ABIJIJLIMGA);
		}
		IICELPAOGHP.WriteTo(PIDKCNDGKEF, PGLEODKPDLN);
		OPOIPPDNAAI.WriteTo(PIDKCNDGKEF, OHKALPPCOPN);
		LCLKDIAPDKO.WriteTo(PIDKCNDGKEF, BOJBDGBJBPI);
		if (POLDGGEANIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(POLDGGEANIE);
		}
		if (PFEOKDNEJPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(PFEOKDNEJPA);
		}
		if (AJCBGKMGHEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(AJCBGKMGHEE);
		}
		BKOAKNGFDAM.WriteTo(PIDKCNDGKEF, NLAAPPJNPLH);
		if (BIGINJNKIPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(BIGINJNKIPA);
		}
		if (ECLBOODFHGP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteString(ECLBOODFHGP);
		}
		KOBLLFFBJOG.WriteTo(PIDKCNDGKEF, GLLLELOOOMJ);
		EEPKKLFPLCJ.WriteTo(PIDKCNDGKEF, BIIOMBONHPJ);
		FJKBCDMEPOK.WriteTo(PIDKCNDGKEF, AHGMENHNOMK);
		LKCLLCLOHLC.WriteTo(PIDKCNDGKEF, GLFNMJANJEH);
		if (FPIEAHDBGEI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(FPIEAHDBGEI);
		}
		if (DCECGPGHFCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt32(DCECGPGHFCB);
		}
		if (ILJFCLGBOGI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteUInt32(ILJFCLGBOGI);
		}
		if (HPOIKOOLFJJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteUInt32(HPOIKOOLFJJ);
		}
		if (PBBPJBDJCIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 1);
			PIDKCNDGKEF.WriteUInt32(PBBPJBDJCIB);
		}
		if (MEGPLJOHPLC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteUInt32(MEGPLJOHPLC);
		}
		GBKIHNHHIHB.WriteTo(PIDKCNDGKEF, LCPMABILNGD);
		FKJGCKBKEBO.WriteTo(PIDKCNDGKEF, CHEGHEKGGIB);
		if (KPAOLLLBLIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(216, 1);
			PIDKCNDGKEF.WriteUInt32(KPAOLLLBLIM);
		}
		KKHNGLEJOOI.WriteTo(PIDKCNDGKEF, GBHHBPFIIEN);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PICDFLDFDMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.OKGPKENFCEK != 0)
		{
			OKGPKENFCEK = FAGMGGJEEDO.OKGPKENFCEK;
		}
		if (FAGMGGJEEDO.BCGNDGLJCFK != 0)
		{
			BCGNDGLJCFK = FAGMGGJEEDO.BCGNDGLJCFK;
		}
		if (FAGMGGJEEDO.ABIJIJLIMGA.Length != 0)
		{
			ABIJIJLIMGA = FAGMGGJEEDO.ABIJIJLIMGA;
		}
		IICELPAOGHP.Add(FAGMGGJEEDO.IICELPAOGHP);
		OPOIPPDNAAI.Add(FAGMGGJEEDO.OPOIPPDNAAI);
		LCLKDIAPDKO.Add(FAGMGGJEEDO.LCLKDIAPDKO);
		if (FAGMGGJEEDO.POLDGGEANIE != 0)
		{
			POLDGGEANIE = FAGMGGJEEDO.POLDGGEANIE;
		}
		if (FAGMGGJEEDO.PFEOKDNEJPA != 0)
		{
			PFEOKDNEJPA = FAGMGGJEEDO.PFEOKDNEJPA;
		}
		if (FAGMGGJEEDO.AJCBGKMGHEE != 0)
		{
			AJCBGKMGHEE = FAGMGGJEEDO.AJCBGKMGHEE;
		}
		BKOAKNGFDAM.Add(FAGMGGJEEDO.BKOAKNGFDAM);
		if (FAGMGGJEEDO.BIGINJNKIPA != 0)
		{
			BIGINJNKIPA = FAGMGGJEEDO.BIGINJNKIPA;
		}
		if (FAGMGGJEEDO.ECLBOODFHGP.Length != 0)
		{
			ECLBOODFHGP = FAGMGGJEEDO.ECLBOODFHGP;
		}
		KOBLLFFBJOG.Add(FAGMGGJEEDO.KOBLLFFBJOG);
		EEPKKLFPLCJ.Add(FAGMGGJEEDO.EEPKKLFPLCJ);
		FJKBCDMEPOK.Add(FAGMGGJEEDO.FJKBCDMEPOK);
		LKCLLCLOHLC.Add(FAGMGGJEEDO.LKCLLCLOHLC);
		if (FAGMGGJEEDO.FPIEAHDBGEI != 0)
		{
			FPIEAHDBGEI = FAGMGGJEEDO.FPIEAHDBGEI;
		}
		if (FAGMGGJEEDO.DCECGPGHFCB != 0)
		{
			DCECGPGHFCB = FAGMGGJEEDO.DCECGPGHFCB;
		}
		if (FAGMGGJEEDO.ILJFCLGBOGI != 0)
		{
			ILJFCLGBOGI = FAGMGGJEEDO.ILJFCLGBOGI;
		}
		if (FAGMGGJEEDO.HPOIKOOLFJJ != 0)
		{
			HPOIKOOLFJJ = FAGMGGJEEDO.HPOIKOOLFJJ;
		}
		if (FAGMGGJEEDO.PBBPJBDJCIB != 0)
		{
			PBBPJBDJCIB = FAGMGGJEEDO.PBBPJBDJCIB;
		}
		if (FAGMGGJEEDO.MEGPLJOHPLC != 0)
		{
			MEGPLJOHPLC = FAGMGGJEEDO.MEGPLJOHPLC;
		}
		GBKIHNHHIHB.Add(FAGMGGJEEDO.GBKIHNHHIHB);
		FKJGCKBKEBO.Add(FAGMGGJEEDO.FKJGCKBKEBO);
		if (FAGMGGJEEDO.KPAOLLLBLIM != 0)
		{
			KPAOLLLBLIM = FAGMGGJEEDO.KPAOLLLBLIM;
		}
		KKHNGLEJOOI.Add(FAGMGGJEEDO.KKHNGLEJOOI);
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
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 24u:
				OKGPKENFCEK = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BCGNDGLJCFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				ABIJIJLIMGA = NJLELAOLJLP.ReadString();
				break;
			case 48u:
			case 50u:
				IICELPAOGHP.AddEntriesFrom(NJLELAOLJLP, PGLEODKPDLN);
				break;
			case 58u:
				OPOIPPDNAAI.AddEntriesFrom(NJLELAOLJLP, OHKALPPCOPN);
				break;
			case 64u:
			case 66u:
				LCLKDIAPDKO.AddEntriesFrom(NJLELAOLJLP, BOJBDGBJBPI);
				break;
			case 72u:
				POLDGGEANIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				PFEOKDNEJPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				AJCBGKMGHEE = NJLELAOLJLP.ReadUInt32();
				break;
			case 98u:
				BKOAKNGFDAM.AddEntriesFrom(NJLELAOLJLP, NLAAPPJNPLH);
				break;
			case 104u:
				BIGINJNKIPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 114u:
				ECLBOODFHGP = NJLELAOLJLP.ReadString();
				break;
			case 120u:
			case 122u:
				KOBLLFFBJOG.AddEntriesFrom(NJLELAOLJLP, GLLLELOOOMJ);
				break;
			case 128u:
			case 130u:
				EEPKKLFPLCJ.AddEntriesFrom(NJLELAOLJLP, BIIOMBONHPJ);
				break;
			case 136u:
			case 138u:
				FJKBCDMEPOK.AddEntriesFrom(NJLELAOLJLP, AHGMENHNOMK);
				break;
			case 144u:
			case 146u:
				LKCLLCLOHLC.AddEntriesFrom(NJLELAOLJLP, GLFNMJANJEH);
				break;
			case 152u:
				FPIEAHDBGEI = NJLELAOLJLP.ReadUInt32();
				break;
			case 160u:
				DCECGPGHFCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 168u:
				ILJFCLGBOGI = NJLELAOLJLP.ReadUInt32();
				break;
			case 176u:
				HPOIKOOLFJJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 184u:
				PBBPJBDJCIB = NJLELAOLJLP.ReadUInt32();
				break;
			case 192u:
				MEGPLJOHPLC = NJLELAOLJLP.ReadUInt32();
				break;
			case 200u:
			case 202u:
				GBKIHNHHIHB.AddEntriesFrom(NJLELAOLJLP, LCPMABILNGD);
				break;
			case 208u:
			case 210u:
				FKJGCKBKEBO.AddEntriesFrom(NJLELAOLJLP, CHEGHEKGGIB);
				break;
			case 216u:
				KPAOLLLBLIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 224u:
			case 226u:
				KKHNGLEJOOI.AddEntriesFrom(NJLELAOLJLP, GBHHBPFIIEN);
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public PICDFLDFDMD(PICDFLDFDMD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		GFDDDFCJCNA = FAGMGGJEEDO.GFDDDFCJCNA;
		MBGKLMICCGA = FAGMGGJEEDO.MBGKLMICCGA;
		ENEBCIANFCF = FAGMGGJEEDO.ENEBCIANFCF;
		IICELPAOGHP = FAGMGGJEEDO.IICELPAOGHP.Clone();
		OPOIPPDNAAI = FAGMGGJEEDO.OPOIPPDNAAI.Clone();
		LCLKDIAPDKO = FAGMGGJEEDO.LCLKDIAPDKO.Clone();
		JENIHMOJGPD = FAGMGGJEEDO.JENIHMOJGPD;
		IOJBJOEJPLO = FAGMGGJEEDO.IOJBJOEJPLO;
		JOAILOFBCFE = FAGMGGJEEDO.JOAILOFBCFE;
		BKOAKNGFDAM = FAGMGGJEEDO.BKOAKNGFDAM.Clone();
		JPLOHDEPKAA = FAGMGGJEEDO.JPLOHDEPKAA;
		DCAMNLEBEPE = FAGMGGJEEDO.DCAMNLEBEPE;
		KOBLLFFBJOG = FAGMGGJEEDO.KOBLLFFBJOG.Clone();
		EEPKKLFPLCJ = FAGMGGJEEDO.EEPKKLFPLCJ.Clone();
		FJKBCDMEPOK = FAGMGGJEEDO.FJKBCDMEPOK.Clone();
		LKCLLCLOHLC = FAGMGGJEEDO.LKCLLCLOHLC.Clone();
		CGAMBKHKLDH = FAGMGGJEEDO.CGAMBKHKLDH;
		PJHPJIPKLCA = FAGMGGJEEDO.PJHPJIPKLCA;
		HFHNODPGHDE = FAGMGGJEEDO.HFHNODPGHDE;
		BJKAGHIAIBN = FAGMGGJEEDO.BJKAGHIAIBN;
		ACHEAHEDDPE = FAGMGGJEEDO.ACHEAHEDDPE;
		JPJPLDFHDOD = FAGMGGJEEDO.JPJPLDFHDOD;
		GBKIHNHHIHB = FAGMGGJEEDO.GBKIHNHHIHB.Clone();
		FKJGCKBKEBO = FAGMGGJEEDO.FKJGCKBKEBO.Clone();
		JDGDEJPOBDP = FAGMGGJEEDO.JDGDEJPOBDP;
		KKHNGLEJOOI = FAGMGGJEEDO.KKHNGLEJOOI.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(PICDFLDFDMD FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (OKGPKENFCEK != FAGMGGJEEDO.OKGPKENFCEK)
		{
			return false;
		}
		if (BCGNDGLJCFK != FAGMGGJEEDO.BCGNDGLJCFK)
		{
			return false;
		}
		if (ABIJIJLIMGA != FAGMGGJEEDO.ABIJIJLIMGA)
		{
			return false;
		}
		if (!IICELPAOGHP.Equals(FAGMGGJEEDO.IICELPAOGHP))
		{
			return false;
		}
		if (!OPOIPPDNAAI.Equals(FAGMGGJEEDO.OPOIPPDNAAI))
		{
			return false;
		}
		if (!LCLKDIAPDKO.Equals(FAGMGGJEEDO.LCLKDIAPDKO))
		{
			return false;
		}
		if (POLDGGEANIE != FAGMGGJEEDO.POLDGGEANIE)
		{
			return false;
		}
		if (PFEOKDNEJPA != FAGMGGJEEDO.PFEOKDNEJPA)
		{
			return false;
		}
		if (AJCBGKMGHEE != FAGMGGJEEDO.AJCBGKMGHEE)
		{
			return false;
		}
		if (!GNILJBDEDME.Equals(FAGMGGJEEDO.GNILJBDEDME))
		{
			return false;
		}
		if (BIGINJNKIPA != FAGMGGJEEDO.BIGINJNKIPA)
		{
			return false;
		}
		if (ECLBOODFHGP != FAGMGGJEEDO.ECLBOODFHGP)
		{
			return false;
		}
		if (!KOBLLFFBJOG.Equals(FAGMGGJEEDO.KOBLLFFBJOG))
		{
			return false;
		}
		if (!EEPKKLFPLCJ.Equals(FAGMGGJEEDO.EEPKKLFPLCJ))
		{
			return false;
		}
		if (!FJKBCDMEPOK.Equals(FAGMGGJEEDO.FJKBCDMEPOK))
		{
			return false;
		}
		if (!LKCLLCLOHLC.Equals(FAGMGGJEEDO.LKCLLCLOHLC))
		{
			return false;
		}
		if (FPIEAHDBGEI != FAGMGGJEEDO.FPIEAHDBGEI)
		{
			return false;
		}
		if (DCECGPGHFCB != FAGMGGJEEDO.DCECGPGHFCB)
		{
			return false;
		}
		if (ILJFCLGBOGI != FAGMGGJEEDO.ILJFCLGBOGI)
		{
			return false;
		}
		if (HPOIKOOLFJJ != FAGMGGJEEDO.HPOIKOOLFJJ)
		{
			return false;
		}
		if (PBBPJBDJCIB != FAGMGGJEEDO.PBBPJBDJCIB)
		{
			return false;
		}
		if (MEGPLJOHPLC != FAGMGGJEEDO.MEGPLJOHPLC)
		{
			return false;
		}
		if (!GBKIHNHHIHB.Equals(FAGMGGJEEDO.GBKIHNHHIHB))
		{
			return false;
		}
		if (!FKJGCKBKEBO.Equals(FAGMGGJEEDO.FKJGCKBKEBO))
		{
			return false;
		}
		if (KPAOLLLBLIM != FAGMGGJEEDO.KPAOLLLBLIM)
		{
			return false;
		}
		if (!KKHNGLEJOOI.Equals(FAGMGGJEEDO.KKHNGLEJOOI))
		{
			return false;
		}
		return true;
	}
}
