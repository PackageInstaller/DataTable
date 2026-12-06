using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IPBKBCBBFKC : FNJFJGIKAEC, IMessage<IPBKBCBBFKC>, IMessage, IEquatable<IPBKBCBBFKC>, IDeepCloneable<IPBKBCBBFKC>
{
	private static readonly MessageParser<IPBKBCBBFKC> MMNJJHHIGGP = new MessageParser<IPBKBCBBFKC>(() => new IPBKBCBBFKC());

	public const int EHNAKONEFOC = 1;

	private uint OKPBJOFNPLG;

	public const int JACNCHLPEMB = 2;

	private static readonly FieldCodec<uint> MAHOKEHHKCM = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> MHNJDOPLIMP = new RepeatedField<uint>();

	public const int AMBKOCDCLHC = 3;

	private uint IHHPGDCNFIH;

	public const int LBKPAKLHGPE = 4;

	private JPKBLHJDOAI DPCNKBAFDHC;

	public const int PEAOCBGCKOM = 5;

	private JPKBLHJDOAI DBFAAFBPKBO;

	public const int DLJPHHIFAEM = 6;

	private uint CGDKPIPLKMF;

	public const int GFOGAHDNHPF = 7;

	private string KEFGIHMLPEN = "";

	public const int JKDIFLCEFCE = 8;

	private uint AJCAOLCPKLJ;

	public const int JHAEEGKHAMD = 9;

	private static readonly FieldCodec<double> FBDANGOPJIM = FieldCodec.ForDouble(74u);

	private readonly RepeatedField<double> PMIAKADMEGF = new RepeatedField<double>();

	public const int FLANIGFHHIB = 10;

	private static readonly FieldCodec<double> HFMJAIECCDH = FieldCodec.ForDouble(82u);

	private readonly RepeatedField<double> EAFPLJAHHEK = new RepeatedField<double>();

	public const int FMJALPGNMLO = 11;

	private uint JPHNKOKANNG;

	public const int BKLKHNPLBJN = 12;

	private static readonly MapField<uint, uint>.Codec HODJKKNCCPC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 98u);

	private readonly MapField<uint, uint> CGFFHJIADMH = new MapField<uint, uint>();

	public const int DPFDPANKCPK = 13;

	private static readonly MapField<uint, uint>.Codec KKELMGNGGEG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 106u);

	private readonly MapField<uint, uint> HJBDMFEPMLA = new MapField<uint, uint>();

	public const int HLJFNEHPPMM = 14;

	private static readonly FieldCodec<double> JLJJHNAIHNE = FieldCodec.ForDouble(114u);

	private readonly RepeatedField<double> KGJEBHJADNC = new RepeatedField<double>();

	public const int DCADEEJFFHE = 15;

	private static readonly FieldCodec<double> FGKJNNBLGKF = FieldCodec.ForDouble(122u);

	private readonly RepeatedField<double> EBBOMNENJGD = new RepeatedField<double>();

	public const int LCLLCGKHGAH = 16;

	private uint AOBJNHMIBJE;

	public const int GKLEFPDAHJP = 17;

	private static readonly FieldCodec<uint> PKHBKHGECBO = FieldCodec.ForUInt32(138u);

	private readonly RepeatedField<uint> LELHOJJAJGD = new RepeatedField<uint>();

	public const int AIBFOIPPLFK = 18;

	private static readonly FieldCodec<uint> EOBJIDBDNPH = FieldCodec.ForUInt32(146u);

	private readonly RepeatedField<uint> PJBDLGNKINI = new RepeatedField<uint>();

	public const int PNGDKODFLAH = 19;

	private static readonly FieldCodec<uint> NALIIOCJOIP = FieldCodec.ForUInt32(154u);

	private readonly RepeatedField<uint> OINJBJJDJCG = new RepeatedField<uint>();

	public const int LPGHOIHFOAP = 20;

	private static readonly FieldCodec<uint> MKIMDMBPBGG = FieldCodec.ForUInt32(162u);

	private readonly RepeatedField<uint> HEAGILOJCBB = new RepeatedField<uint>();

	public const int IHIAGJGHJJC = 21;

	private static readonly FieldCodec<uint> NICICGKHMAI = FieldCodec.ForUInt32(170u);

	private readonly RepeatedField<uint> PHKEDMHNPPO = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<IPBKBCBBFKC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyTaskNodeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OMLLHNECHED
	{
		get
		{
			return OKPBJOFNPLG;
		}
		set
		{
			OKPBJOFNPLG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NKJHPHCGMPI => MHNJDOPLIMP;

	[DebuggerNonUserCode]
	public uint BBANDAPNOLB
	{
		get
		{
			return IHHPGDCNFIH;
		}
		set
		{
			IHHPGDCNFIH = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BIIJHILKHBA
	{
		get
		{
			return DPCNKBAFDHC;
		}
		set
		{
			DPCNKBAFDHC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI KDCDFEHNMNA
	{
		get
		{
			return DBFAAFBPKBO;
		}
		set
		{
			DBFAAFBPKBO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IHAAMANEKNM
	{
		get
		{
			return CGDKPIPLKMF;
		}
		set
		{
			CGDKPIPLKMF = value;
		}
	}

	[DebuggerNonUserCode]
	public string EKAKCJAOLPC
	{
		get
		{
			return KEFGIHMLPEN;
		}
		set
		{
			KEFGIHMLPEN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint BDFOCHGIHLA
	{
		get
		{
			return AJCAOLCPKLJ;
		}
		set
		{
			AJCAOLCPKLJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> BNIGNOEECPP => PMIAKADMEGF;

	[DebuggerNonUserCode]
	public RepeatedField<double> JNEIKAAOKFK => EAFPLJAHHEK;

	[DebuggerNonUserCode]
	public uint HGIDIBJHFPF
	{
		get
		{
			return JPHNKOKANNG;
		}
		set
		{
			JPHNKOKANNG = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> PPELGCHPAEG => CGFFHJIADMH;

	[DebuggerNonUserCode]
	public MapField<uint, uint> IEJMHKIGCLA => HJBDMFEPMLA;

	[DebuggerNonUserCode]
	public RepeatedField<double> EMBLEKBBENA => KGJEBHJADNC;

	[DebuggerNonUserCode]
	public RepeatedField<double> HLOBBFGOMMH => EBBOMNENJGD;

	[DebuggerNonUserCode]
	public uint MOOACBLGAIH
	{
		get
		{
			return AOBJNHMIBJE;
		}
		set
		{
			AOBJNHMIBJE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BBJIKLEKMFH => LELHOJJAJGD;

	[DebuggerNonUserCode]
	public RepeatedField<uint> PJOLFINPEDA => PJBDLGNKINI;

	[DebuggerNonUserCode]
	public RepeatedField<uint> JAHCPDJAGCI => OINJBJJDJCG;

	[DebuggerNonUserCode]
	public RepeatedField<uint> GEDEDHHHCID => HEAGILOJCBB;

	[DebuggerNonUserCode]
	public RepeatedField<uint> FMMHPFGGFCO => PHKEDMHNPPO;

	public uint IFBNBJDBGCH => OMLLHNECHED;

	public RepeatedField<uint> HKJNMIBOJOJ => NKJHPHCGMPI;

	public uint BPNFFFEEKIF => BBANDAPNOLB;

	public JPKBLHJDOAI DDHPKJBACAD => BIIJHILKHBA;

	public JPKBLHJDOAI JOGGGNAOGMD => KDCDFEHNMNA;

	public uint MEOBLINMHAE => IHAAMANEKNM;

	public string GKDNIPBPBFM => EKAKCJAOLPC;

	public uint FDDMBOMMIPI => BDFOCHGIHLA;

	public RepeatedField<double> IIDJJJGGNBA => BNIGNOEECPP;

	public RepeatedField<double> ELOLGFLMBIA => JNEIKAAOKFK;

	public uint BEDHOIDMKDE => HGIDIBJHFPF;

	public MapField<uint, uint> LFKFLCEBIGO => PPELGCHPAEG;

	public MapField<uint, uint> INKFIDIJJPN => IEJMHKIGCLA;

	public RepeatedField<double> BLFDDNIKEBM => EMBLEKBBENA;

	public RepeatedField<double> JBGIGHGOMDM => HLOBBFGOMMH;

	public uint MADFBJAIEIK => MOOACBLGAIH;

	public RepeatedField<uint> KHNMMFIMMGG => BBJIKLEKMFH;

	public RepeatedField<uint> FEKELJGDPOM => PJOLFINPEDA;

	public RepeatedField<uint> LAAMOHIAJHF => JAHCPDJAGCI;

	public RepeatedField<uint> IHHDGGPIPKE => GEDEDHHHCID;

	public RepeatedField<uint> MKEBHFAAGCK => FMMHPFGGFCO;

	[DebuggerNonUserCode]
	public bool Equals(IPBKBCBBFKC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMLLHNECHED != FAGMGGJEEDO.OMLLHNECHED)
		{
			return false;
		}
		if (!MHNJDOPLIMP.Equals(FAGMGGJEEDO.MHNJDOPLIMP))
		{
			return false;
		}
		if (BBANDAPNOLB != FAGMGGJEEDO.BBANDAPNOLB)
		{
			return false;
		}
		if (!object.Equals(BIIJHILKHBA, FAGMGGJEEDO.BIIJHILKHBA))
		{
			return false;
		}
		if (!object.Equals(KDCDFEHNMNA, FAGMGGJEEDO.KDCDFEHNMNA))
		{
			return false;
		}
		if (IHAAMANEKNM != FAGMGGJEEDO.IHAAMANEKNM)
		{
			return false;
		}
		if (EKAKCJAOLPC != FAGMGGJEEDO.EKAKCJAOLPC)
		{
			return false;
		}
		if (BDFOCHGIHLA != FAGMGGJEEDO.BDFOCHGIHLA)
		{
			return false;
		}
		if (!PMIAKADMEGF.Equals(FAGMGGJEEDO.PMIAKADMEGF))
		{
			return false;
		}
		if (!EAFPLJAHHEK.Equals(FAGMGGJEEDO.EAFPLJAHHEK))
		{
			return false;
		}
		if (HGIDIBJHFPF != FAGMGGJEEDO.HGIDIBJHFPF)
		{
			return false;
		}
		if (!PPELGCHPAEG.Equals(FAGMGGJEEDO.PPELGCHPAEG))
		{
			return false;
		}
		if (!IEJMHKIGCLA.Equals(FAGMGGJEEDO.IEJMHKIGCLA))
		{
			return false;
		}
		if (!KGJEBHJADNC.Equals(FAGMGGJEEDO.KGJEBHJADNC))
		{
			return false;
		}
		if (!EBBOMNENJGD.Equals(FAGMGGJEEDO.EBBOMNENJGD))
		{
			return false;
		}
		if (MOOACBLGAIH != FAGMGGJEEDO.MOOACBLGAIH)
		{
			return false;
		}
		if (!LELHOJJAJGD.Equals(FAGMGGJEEDO.LELHOJJAJGD))
		{
			return false;
		}
		if (!PJBDLGNKINI.Equals(FAGMGGJEEDO.PJBDLGNKINI))
		{
			return false;
		}
		if (!OINJBJJDJCG.Equals(FAGMGGJEEDO.OINJBJJDJCG))
		{
			return false;
		}
		if (!HEAGILOJCBB.Equals(FAGMGGJEEDO.HEAGILOJCBB))
		{
			return false;
		}
		if (!PHKEDMHNPPO.Equals(FAGMGGJEEDO.PHKEDMHNPPO))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IPBKBCBBFKC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OMLLHNECHED != 0)
		{
			OMLLHNECHED = FAGMGGJEEDO.OMLLHNECHED;
		}
		MHNJDOPLIMP.Add(FAGMGGJEEDO.MHNJDOPLIMP);
		if (FAGMGGJEEDO.BBANDAPNOLB != 0)
		{
			BBANDAPNOLB = FAGMGGJEEDO.BBANDAPNOLB;
		}
		if (FAGMGGJEEDO.DPCNKBAFDHC != null)
		{
			if (DPCNKBAFDHC == null)
			{
				DPCNKBAFDHC = new JPKBLHJDOAI();
			}
			BIIJHILKHBA.MergeFrom(FAGMGGJEEDO.BIIJHILKHBA);
		}
		if (FAGMGGJEEDO.DBFAAFBPKBO != null)
		{
			if (DBFAAFBPKBO == null)
			{
				DBFAAFBPKBO = new JPKBLHJDOAI();
			}
			KDCDFEHNMNA.MergeFrom(FAGMGGJEEDO.KDCDFEHNMNA);
		}
		if (FAGMGGJEEDO.IHAAMANEKNM != 0)
		{
			IHAAMANEKNM = FAGMGGJEEDO.IHAAMANEKNM;
		}
		if (FAGMGGJEEDO.EKAKCJAOLPC.Length != 0)
		{
			EKAKCJAOLPC = FAGMGGJEEDO.EKAKCJAOLPC;
		}
		if (FAGMGGJEEDO.BDFOCHGIHLA != 0)
		{
			BDFOCHGIHLA = FAGMGGJEEDO.BDFOCHGIHLA;
		}
		PMIAKADMEGF.Add(FAGMGGJEEDO.PMIAKADMEGF);
		EAFPLJAHHEK.Add(FAGMGGJEEDO.EAFPLJAHHEK);
		if (FAGMGGJEEDO.HGIDIBJHFPF != 0)
		{
			HGIDIBJHFPF = FAGMGGJEEDO.HGIDIBJHFPF;
		}
		CGFFHJIADMH.Add(FAGMGGJEEDO.CGFFHJIADMH);
		HJBDMFEPMLA.Add(FAGMGGJEEDO.HJBDMFEPMLA);
		KGJEBHJADNC.Add(FAGMGGJEEDO.KGJEBHJADNC);
		EBBOMNENJGD.Add(FAGMGGJEEDO.EBBOMNENJGD);
		if (FAGMGGJEEDO.MOOACBLGAIH != 0)
		{
			MOOACBLGAIH = FAGMGGJEEDO.MOOACBLGAIH;
		}
		LELHOJJAJGD.Add(FAGMGGJEEDO.LELHOJJAJGD);
		PJBDLGNKINI.Add(FAGMGGJEEDO.PJBDLGNKINI);
		OINJBJJDJCG.Add(FAGMGGJEEDO.OINJBJJDJCG);
		HEAGILOJCBB.Add(FAGMGGJEEDO.HEAGILOJCBB);
		PHKEDMHNPPO.Add(FAGMGGJEEDO.PHKEDMHNPPO);
	}

	[DebuggerNonUserCode]
	public IPBKBCBBFKC()
	{
	}

	[DebuggerNonUserCode]
	public IPBKBCBBFKC Clone()
	{
		return new IPBKBCBBFKC(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OMLLHNECHED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMLLHNECHED);
		}
		MHNJDOPLIMP.WriteTo(PIDKCNDGKEF, MAHOKEHHKCM);
		if (BBANDAPNOLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BBANDAPNOLB);
		}
		if (DPCNKBAFDHC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(BIIJHILKHBA);
		}
		if (DBFAAFBPKBO != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(KDCDFEHNMNA);
		}
		if (IHAAMANEKNM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IHAAMANEKNM);
		}
		if (EKAKCJAOLPC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(EKAKCJAOLPC);
		}
		if (BDFOCHGIHLA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(BDFOCHGIHLA);
		}
		PMIAKADMEGF.WriteTo(PIDKCNDGKEF, FBDANGOPJIM);
		EAFPLJAHHEK.WriteTo(PIDKCNDGKEF, HFMJAIECCDH);
		if (HGIDIBJHFPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(HGIDIBJHFPF);
		}
		CGFFHJIADMH.WriteTo(PIDKCNDGKEF, HODJKKNCCPC);
		HJBDMFEPMLA.WriteTo(PIDKCNDGKEF, KKELMGNGGEG);
		KGJEBHJADNC.WriteTo(PIDKCNDGKEF, JLJJHNAIHNE);
		EBBOMNENJGD.WriteTo(PIDKCNDGKEF, FGKJNNBLGKF);
		if (MOOACBLGAIH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(MOOACBLGAIH);
		}
		LELHOJJAJGD.WriteTo(PIDKCNDGKEF, PKHBKHGECBO);
		PJBDLGNKINI.WriteTo(PIDKCNDGKEF, EOBJIDBDNPH);
		OINJBJJDJCG.WriteTo(PIDKCNDGKEF, NALIIOCJOIP);
		HEAGILOJCBB.WriteTo(PIDKCNDGKEF, MKIMDMBPBGG);
		PHKEDMHNPPO.WriteTo(PIDKCNDGKEF, NICICGKHMAI);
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
				OMLLHNECHED = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				MHNJDOPLIMP.AddEntriesFrom(NJLELAOLJLP, MAHOKEHHKCM);
				break;
			case 24u:
				BBANDAPNOLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (DPCNKBAFDHC == null)
				{
					DPCNKBAFDHC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DPCNKBAFDHC);
				break;
			case 42u:
				if (DBFAAFBPKBO == null)
				{
					DBFAAFBPKBO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DBFAAFBPKBO);
				break;
			case 48u:
				IHAAMANEKNM = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				EKAKCJAOLPC = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				BDFOCHGIHLA = NJLELAOLJLP.ReadUInt32();
				break;
			case 73u:
			case 74u:
				PMIAKADMEGF.AddEntriesFrom(NJLELAOLJLP, FBDANGOPJIM);
				break;
			case 81u:
			case 82u:
				EAFPLJAHHEK.AddEntriesFrom(NJLELAOLJLP, HFMJAIECCDH);
				break;
			case 88u:
				HGIDIBJHFPF = NJLELAOLJLP.ReadUInt32();
				break;
			case 98u:
				CGFFHJIADMH.AddEntriesFrom(NJLELAOLJLP, HODJKKNCCPC);
				break;
			case 106u:
				HJBDMFEPMLA.AddEntriesFrom(NJLELAOLJLP, KKELMGNGGEG);
				break;
			case 113u:
			case 114u:
				KGJEBHJADNC.AddEntriesFrom(NJLELAOLJLP, JLJJHNAIHNE);
				break;
			case 121u:
			case 122u:
				EBBOMNENJGD.AddEntriesFrom(NJLELAOLJLP, FGKJNNBLGKF);
				break;
			case 128u:
				MOOACBLGAIH = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
			case 138u:
				LELHOJJAJGD.AddEntriesFrom(NJLELAOLJLP, PKHBKHGECBO);
				break;
			case 144u:
			case 146u:
				PJBDLGNKINI.AddEntriesFrom(NJLELAOLJLP, EOBJIDBDNPH);
				break;
			case 152u:
			case 154u:
				OINJBJJDJCG.AddEntriesFrom(NJLELAOLJLP, NALIIOCJOIP);
				break;
			case 160u:
			case 162u:
				HEAGILOJCBB.AddEntriesFrom(NJLELAOLJLP, MKIMDMBPBGG);
				break;
			case 168u:
			case 170u:
				PHKEDMHNPPO.AddEntriesFrom(NJLELAOLJLP, NICICGKHMAI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public IPBKBCBBFKC(IPBKBCBBFKC FAGMGGJEEDO)
		: this()
	{
		OKPBJOFNPLG = FAGMGGJEEDO.OKPBJOFNPLG;
		MHNJDOPLIMP = FAGMGGJEEDO.MHNJDOPLIMP.Clone();
		IHHPGDCNFIH = FAGMGGJEEDO.IHHPGDCNFIH;
		BIIJHILKHBA = ((FAGMGGJEEDO.DPCNKBAFDHC != null) ? FAGMGGJEEDO.BIIJHILKHBA.Clone() : null);
		KDCDFEHNMNA = ((FAGMGGJEEDO.DBFAAFBPKBO != null) ? FAGMGGJEEDO.KDCDFEHNMNA.Clone() : null);
		CGDKPIPLKMF = FAGMGGJEEDO.CGDKPIPLKMF;
		KEFGIHMLPEN = FAGMGGJEEDO.KEFGIHMLPEN;
		AJCAOLCPKLJ = FAGMGGJEEDO.AJCAOLCPKLJ;
		PMIAKADMEGF = FAGMGGJEEDO.PMIAKADMEGF.Clone();
		EAFPLJAHHEK = FAGMGGJEEDO.EAFPLJAHHEK.Clone();
		JPHNKOKANNG = FAGMGGJEEDO.JPHNKOKANNG;
		CGFFHJIADMH = FAGMGGJEEDO.CGFFHJIADMH.Clone();
		HJBDMFEPMLA = FAGMGGJEEDO.HJBDMFEPMLA.Clone();
		KGJEBHJADNC = FAGMGGJEEDO.KGJEBHJADNC.Clone();
		EBBOMNENJGD = FAGMGGJEEDO.EBBOMNENJGD.Clone();
		AOBJNHMIBJE = FAGMGGJEEDO.AOBJNHMIBJE;
		LELHOJJAJGD = FAGMGGJEEDO.LELHOJJAJGD.Clone();
		PJBDLGNKINI = FAGMGGJEEDO.PJBDLGNKINI.Clone();
		OINJBJJDJCG = FAGMGGJEEDO.OINJBJJDJCG.Clone();
		HEAGILOJCBB = FAGMGGJEEDO.HEAGILOJCBB.Clone();
		PHKEDMHNPPO = FAGMGGJEEDO.PHKEDMHNPPO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OMLLHNECHED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMLLHNECHED);
		}
		num += MHNJDOPLIMP.CalculateSize(MAHOKEHHKCM);
		if (BBANDAPNOLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BBANDAPNOLB);
		}
		if (DPCNKBAFDHC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BIIJHILKHBA);
		}
		if (DBFAAFBPKBO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KDCDFEHNMNA);
		}
		if (IHAAMANEKNM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IHAAMANEKNM);
		}
		if (EKAKCJAOLPC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EKAKCJAOLPC);
		}
		if (BDFOCHGIHLA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BDFOCHGIHLA);
		}
		num += PMIAKADMEGF.CalculateSize(FBDANGOPJIM);
		num += EAFPLJAHHEK.CalculateSize(HFMJAIECCDH);
		if (HGIDIBJHFPF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGIDIBJHFPF);
		}
		num += CGFFHJIADMH.CalculateSize(HODJKKNCCPC);
		num += HJBDMFEPMLA.CalculateSize(KKELMGNGGEG);
		num += KGJEBHJADNC.CalculateSize(JLJJHNAIHNE);
		num += EBBOMNENJGD.CalculateSize(FGKJNNBLGKF);
		if (MOOACBLGAIH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MOOACBLGAIH);
		}
		num += LELHOJJAJGD.CalculateSize(PKHBKHGECBO);
		num += PJBDLGNKINI.CalculateSize(EOBJIDBDNPH);
		num += OINJBJJDJCG.CalculateSize(NALIIOCJOIP);
		num += HEAGILOJCBB.CalculateSize(MKIMDMBPBGG);
		return num + PHKEDMHNPPO.CalculateSize(NICICGKHMAI);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMLLHNECHED != 0)
		{
			num ^= OMLLHNECHED.GetHashCode();
		}
		num ^= MHNJDOPLIMP.GetHashCode();
		if (BBANDAPNOLB != 0)
		{
			num ^= BBANDAPNOLB.GetHashCode();
		}
		if (DPCNKBAFDHC != null)
		{
			num ^= BIIJHILKHBA.GetHashCode();
		}
		if (DBFAAFBPKBO != null)
		{
			num ^= KDCDFEHNMNA.GetHashCode();
		}
		if (IHAAMANEKNM != 0)
		{
			num ^= IHAAMANEKNM.GetHashCode();
		}
		if (EKAKCJAOLPC.Length != 0)
		{
			num ^= EKAKCJAOLPC.GetHashCode();
		}
		if (BDFOCHGIHLA != 0)
		{
			num ^= BDFOCHGIHLA.GetHashCode();
		}
		num ^= PMIAKADMEGF.GetHashCode();
		num ^= EAFPLJAHHEK.GetHashCode();
		if (HGIDIBJHFPF != 0)
		{
			num ^= HGIDIBJHFPF.GetHashCode();
		}
		num ^= PPELGCHPAEG.GetHashCode();
		num ^= IEJMHKIGCLA.GetHashCode();
		num ^= KGJEBHJADNC.GetHashCode();
		num ^= EBBOMNENJGD.GetHashCode();
		if (MOOACBLGAIH != 0)
		{
			num ^= MOOACBLGAIH.GetHashCode();
		}
		num ^= LELHOJJAJGD.GetHashCode();
		num ^= PJBDLGNKINI.GetHashCode();
		num ^= OINJBJJDJCG.GetHashCode();
		num ^= HEAGILOJCBB.GetHashCode();
		return num ^ PHKEDMHNPPO.GetHashCode();
	}

	public override long GetID()
	{
		return OMLLHNECHED;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IPBKBCBBFKC);
	}
}
