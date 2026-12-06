using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DFMGILOAGGB : FNJFJGIKAEC, IMessage<DFMGILOAGGB>, IMessage, IEquatable<DFMGILOAGGB>, IDeepCloneable<DFMGILOAGGB>, OCKHJIPBLAO
{
	public class CNEJBPHFPNK
	{
		public readonly uint[] GCKEFKJAOHM;

		public readonly StageSide KCEENDOOCAI;

		public readonly bool EIOPBCFAGLL;

		public readonly int CIBBNOEGKFJ;

		public readonly bool MDDNECDDMCN;

		public bool LMBKLCCNFBI;

		public List<uint> BFLLCDLCHMC = new List<uint>();

		public CNEJBPHFPNK(IReadOnlyList<string> FJOHFBDLKDH)
		{
			string[] array = FJOHFBDLKDH.get_Item(2).Split(COKJPKOKOMM.PEEMHCPJLHL);
			GCKEFKJAOHM = new uint[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				GCKEFKJAOHM[i] = uint.Parse(array[i]);
			}
			KCEENDOOCAI = (StageSide)int.Parse(FJOHFBDLKDH.get_Item(3));
			if (FJOHFBDLKDH.Count > 4)
			{
				EIOPBCFAGLL = bool.Parse(FJOHFBDLKDH.get_Item(4));
			}
			if (FJOHFBDLKDH.Count > 5 && int.Parse(FJOHFBDLKDH.get_Item(5)) > 0)
			{
				CIBBNOEGKFJ = int.Parse(FJOHFBDLKDH.get_Item(5));
			}
			else
			{
				CIBBNOEGKFJ = 1;
			}
			if (FJOHFBDLKDH.Count > 6 && bool.TryParse(FJOHFBDLKDH.get_Item(6), out MDDNECDDMCN))
			{
				MDDNECDDMCN = bool.Parse(FJOHFBDLKDH.get_Item(6));
			}
			else
			{
				MDDNECDDMCN = false;
			}
			if (FJOHFBDLKDH.Count >= 9 && bool.TryParse(FJOHFBDLKDH.get_Item(7), out LMBKLCCNFBI))
			{
				LMBKLCCNFBI = bool.Parse(FJOHFBDLKDH.get_Item(7));
				if (!LMBKLCCNFBI)
				{
					return;
				}
				string[] array2 = FJOHFBDLKDH.get_Item(8).Split(',');
				for (int j = 0; j < array2.Length; j++)
				{
					if (uint.TryParse(array2[j], out var result) && result != 0)
					{
						BFLLCDLCHMC.Add(result);
					}
				}
			}
			else
			{
				LMBKLCCNFBI = false;
			}
		}
	}

	public class EODDHELKLCD
	{
		public readonly int FMJKGAOODCI;

		public StageSide MFKKCNHBKHD;

		public bool INOEHLMMLNN;

		public bool DIGAFKDMPNA;

		public EODDHELKLCD(IReadOnlyList<string> FJOHFBDLKDH)
		{
			FMJKGAOODCI = int.Parse(FJOHFBDLKDH.get_Item(0));
			MFKKCNHBKHD = (StageSide)int.Parse(FJOHFBDLKDH.get_Item(1));
			if (FJOHFBDLKDH.Count > 2)
			{
				bool.TryParse(FJOHFBDLKDH.get_Item(2), out INOEHLMMLNN);
			}
			bool.TryParse(FJOHFBDLKDH.HEJGPLMDMNJ(3), out DIGAFKDMPNA);
		}
	}

	public class LJNEFEJACJI
	{
		public StageSide HFBJGJKLNEF;

		public int HOADIMEINEB;

		public int PEEDDDJEEAL;

		public bool ICDIDFLGFMF;

		public bool BAOFDEGNPFI;

		public LJNEFEJACJI(IReadOnlyList<string> FJOHFBDLKDH)
		{
			HFBJGJKLNEF = (StageSide)int.Parse(FJOHFBDLKDH.get_Item(0));
			HOADIMEINEB = int.Parse(FJOHFBDLKDH.get_Item(1));
			PEEDDDJEEAL = int.Parse(FJOHFBDLKDH.get_Item(2));
			ICDIDFLGFMF = bool.Parse(FJOHFBDLKDH.get_Item(3));
			BAOFDEGNPFI = bool.Parse(FJOHFBDLKDH.get_Item(4));
		}
	}

	public class INJCABFJJNK
	{
		public readonly int AJGDFBNPGAF;

		public StageSide AKJACCEHPMO;

		public bool LFPGCHEELEN;

		public List<int> MIMDKDEFFOL = new List<int>();

		public readonly int HJCMPJBKINN;

		public INJCABFJJNK(IReadOnlyList<string> FJOHFBDLKDH)
		{
			AJGDFBNPGAF = int.Parse(FJOHFBDLKDH.get_Item(0));
			if (FJOHFBDLKDH.Count > 1)
			{
				Enum.TryParse<StageSide>(FJOHFBDLKDH.get_Item(1), out AKJACCEHPMO);
			}
			if (FJOHFBDLKDH.Count > 3)
			{
				bool.TryParse(FJOHFBDLKDH.get_Item(2), out LFPGCHEELEN);
				string[] array = FJOHFBDLKDH.get_Item(3).Split(COKJPKOKOMM.PEEMHCPJLHL);
				for (int i = 0; i < array.Length; i++)
				{
					if (int.TryParse(array[i], out var result))
					{
						MIMDKDEFFOL.Add(result);
					}
				}
			}
			if (FJOHFBDLKDH.Count > 4)
			{
				int.TryParse(FJOHFBDLKDH.get_Item(4), out HJCMPJBKINN);
			}
		}
	}

	public class ADGAOBONHPD
	{
		public bool LIABENHJLED;

		public int ODMGIGKJGEP;

		public bool OKFPFHONPOK;

		public ADGAOBONHPD(IReadOnlyList<string> FJOHFBDLKDH, DFMGILOAGGB IECONOAPDCB)
		{
			LIABENHJLED = FJOHFBDLKDH.get_Item(0) == "1";
			ODMGIGKJGEP = int.Parse(FJOHFBDLKDH.get_Item(1));
			OKFPFHONPOK = IECONOAPDCB.OKFPFHONPOK;
		}
	}

	public class BBBLAIJNJMO
	{
		public int PBCHEPIKLDC;

		public DBKEPJJJOJM JMCGOIBCLEJ;

		public long BIGCKKGGCDM;

		public List<uint> OLMBNOGBEFL;

		public BBBLAIJNJMO(IReadOnlyList<string> FJOHFBDLKDH)
		{
			JMCGOIBCLEJ = (DBKEPJJJOJM)int.Parse(FJOHFBDLKDH.get_Item(0));
			PBCHEPIKLDC = int.Parse(FJOHFBDLKDH.get_Item(1));
			if (FJOHFBDLKDH.Count > 2)
			{
				string[] array = FJOHFBDLKDH.get_Item(2).Split(COKJPKOKOMM.PEEMHCPJLHL);
				foreach (string s in array)
				{
					OLMBNOGBEFL.Add(uint.Parse(s));
				}
			}
		}
	}

	public class EAOOFNCFBGP
	{
		[CompilerGenerated]
		private readonly uint NDILJHBGGPJ__BackingField;

		public uint[] LEEHDNDNNNK;

		public int IIBKEHMAMBA;

		public uint[] MIFIIPFBCBH;

		public float KNFNBBNAKGA;

		public uint ENHNGAJGAJD;

		public List<uint> LIGIIFIFDIL = new List<uint>();

		public List<int> DDIEFLDLOFC = new List<int>();

		public bool NLBCIOMDPGL;

		public bool HIJCFNFCGLI;

		public uint FMOLDHPPOGG
		{
			[CompilerGenerated]
			get
			{
				return NDILJHBGGPJ__BackingField;
			}
		}

		public EAOOFNCFBGP(IReadOnlyList<string> FJOHFBDLKDH)
		{
			string[] array = FJOHFBDLKDH.get_Item(2).Split(COKJPKOKOMM.PEEMHCPJLHL);
			NDILJHBGGPJ__BackingField = uint.Parse(FJOHFBDLKDH.get_Item(3));
			LEEHDNDNNNK = new uint[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				LEEHDNDNNNK[i] = uint.Parse(array[i]);
			}
			if (FJOHFBDLKDH.Count > 7)
			{
				string s = FJOHFBDLKDH.get_Item(7);
				IIBKEHMAMBA = int.Parse(s);
			}
			else
			{
				IIBKEHMAMBA = 0;
			}
			if (FJOHFBDLKDH.Count > 8 && FJOHFBDLKDH.get_Item(8) != "")
			{
				string[] array2 = FJOHFBDLKDH.get_Item(8).Split(COKJPKOKOMM.ELFKEBPIJPM);
				MIFIIPFBCBH = new uint[array2.Length];
				for (int j = 0; j < array2.Length; j++)
				{
					if (array2[j].Length > 0)
					{
						string[] array3 = array2[j].Split(COKJPKOKOMM.JCPGMGCIBNJ);
						MIFIIPFBCBH[j] = uint.Parse(array3[0]);
					}
				}
			}
			if (FJOHFBDLKDH.Count > 9)
			{
				KNFNBBNAKGA = float.Parse(FJOHFBDLKDH.get_Item(9));
			}
			if (FJOHFBDLKDH.Count > 10)
			{
				ENHNGAJGAJD = uint.Parse(FJOHFBDLKDH.get_Item(10));
			}
			if (FJOHFBDLKDH.Count > 11)
			{
				string[] array4 = FJOHFBDLKDH.get_Item(11).Split(COKJPKOKOMM.ELFKEBPIJPM);
				for (int k = 0; k < array4.Length - 1; k++)
				{
					string[] array5 = array4[k].Split(COKJPKOKOMM.JCPGMGCIBNJ);
					LIGIIFIFDIL.Add(uint.Parse(array5[0]));
					DDIEFLDLOFC.Add(int.Parse(array5[1]));
				}
			}
			if (FJOHFBDLKDH.Count > 12)
			{
				NLBCIOMDPGL = bool.Parse(FJOHFBDLKDH.get_Item(12));
			}
			if (FJOHFBDLKDH.Count > 13)
			{
				bool.TryParse(FJOHFBDLKDH.get_Item(13), out HIJCFNFCGLI);
			}
		}
	}

	public class IJGFILGHHKE
	{
		public int HOADIMEINEB;

		public int PEEDDDJEEAL;

		public DevelopProperty HINFGGMDMBI;

		public DevelopProperty JJKLDGKBLFO;

		public DJLMFOCJKDP EAKHOLINCCL;

		public bool EMGEGLHBNHA;

		public int PKEFNFBJPAN;

		public IJGFILGHHKE(IReadOnlyList<string> FJOHFBDLKDH)
		{
			HOADIMEINEB = int.Parse(FJOHFBDLKDH.get_Item(0));
			PEEDDDJEEAL = int.Parse(FJOHFBDLKDH.get_Item(1));
			if (!FJOHFBDLKDH.get_Item(2).FOAONKGEGFK(out HINFGGMDMBI))
			{
				NKPCJIMOOLG.HCACLDKOOCC("配置了无法转换的属性：" + FJOHFBDLKDH.get_Item(2));
			}
			if (!FJOHFBDLKDH.get_Item(3).FOAONKGEGFK(out JJKLDGKBLFO))
			{
				NKPCJIMOOLG.HCACLDKOOCC("配置了无法转换的max属性：" + FJOHFBDLKDH.get_Item(3));
			}
			EAKHOLINCCL = (DJLMFOCJKDP)Enum.Parse(typeof(DJLMFOCJKDP), FJOHFBDLKDH.get_Item(4));
			EMGEGLHBNHA = bool.Parse(FJOHFBDLKDH.get_Item(5));
			PKEFNFBJPAN = int.Parse(FJOHFBDLKDH.get_Item(6));
		}
	}

	private static readonly MessageParser<DFMGILOAGGB> MMNJJHHIGGP = new MessageParser<DFMGILOAGGB>(() => new DFMGILOAGGB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CKJKPHMKENL = 2;

	private string FINPCMKMKLL = "";

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int AMGKKNJMAGM = 4;

	private FDJIFDAOHGP JLJFIODDLKH;

	public const int KPKNHBOFNKJ = 5;

	private string ICBMAKDANBF = "";

	public const int AMOCCCIOJBP = 6;

	private static readonly FieldCodec<uint> OMHFPHMNNIJ = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> BHOMGNFOJEG = new RepeatedField<uint>();

	public const int NLFEIIDKOAM = 7;

	private uint ENLKCOECJGE;

	public const int BBNDEJANCFO = 8;

	private uint HDDKFCLKJNM;

	public const int CGFJNLJOGLE = 9;

	private uint AFHEJLGIDKB;

	public const int PKDFDIJEEFA = 10;

	private uint IONENONHGJA;

	public const int CCJCFAFDGNP = 11;

	private uint JJEAOMBBFED;

	public const int FLCMMDOJOFM = 12;

	private uint EMKNPOPMKFB;

	public const int KDCEPCEMAHD = 13;

	private uint CNBDGBODADF;

	public const int PFBFFGGLJOE = 14;

	private uint EFPHOKKELAP;

	public const int DILLOECJHDM = 15;

	private bool LDOINKDNOFL;

	public const int EBBBDCKNEPB = 16;

	private bool EGGECOOLBHL;

	private string[] DJMJMIPEAHI;

	private string[] KEOGLFDGCCE;

	private string[] MKHMKDPBGPF;

	private string[] IDMBFNCKFNG;

	private CNEJBPHFPNK ALDBLFEDPPI;

	private EODDHELKLCD BENJALHLBDI;

	private LJNEFEJACJI OBKPJMBLMEG;

	private INJCABFJJNK HJEAGMHLEOF;

	private ADGAOBONHPD GEEFOGKJCPJ;

	private BBBLAIJNJMO GDNFGFOINKC;

	private EAOOFNCFBGP HAMOCAHFBBA;

	private IJGFILGHHKE KALJAOAKINA;

	[DebuggerNonUserCode]
	public static MessageParser<DFMGILOAGGB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageTriggerReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string DGCFBCBINGI
	{
		get
		{
			return FINPCMKMKLL;
		}
		set
		{
			FINPCMKMKLL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public FDJIFDAOHGP OLGDGFKCDHD
	{
		get
		{
			return JLJFIODDLKH;
		}
		set
		{
			JLJFIODDLKH = value;
		}
	}

	[DebuggerNonUserCode]
	public string JJJJFNFNCAI
	{
		get
		{
			return ICBMAKDANBF;
		}
		set
		{
			ICBMAKDANBF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BLEEPHPJDJO => BHOMGNFOJEG;

	[DebuggerNonUserCode]
	public uint GOOADDEEPBN
	{
		get
		{
			return ENLKCOECJGE;
		}
		set
		{
			ENLKCOECJGE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IHBGFLCFFBE
	{
		get
		{
			return HDDKFCLKJNM;
		}
		set
		{
			HDDKFCLKJNM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ABJMHMEFHOE
	{
		get
		{
			return AFHEJLGIDKB;
		}
		set
		{
			AFHEJLGIDKB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JPKMGMKKPNJ
	{
		get
		{
			return IONENONHGJA;
		}
		set
		{
			IONENONHGJA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IKNMNCMPEJI
	{
		get
		{
			return JJEAOMBBFED;
		}
		set
		{
			JJEAOMBBFED = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HFEOELICIOG
	{
		get
		{
			return EMKNPOPMKFB;
		}
		set
		{
			EMKNPOPMKFB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LAGHKMHIECA
	{
		get
		{
			return CNBDGBODADF;
		}
		set
		{
			CNBDGBODADF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OMPBJDHFEMK
	{
		get
		{
			return EFPHOKKELAP;
		}
		set
		{
			EFPHOKKELAP = value;
		}
	}

	[DebuggerNonUserCode]
	public bool OKFPFHONPOK
	{
		get
		{
			return LDOINKDNOFL;
		}
		set
		{
			LDOINKDNOFL = value;
		}
	}

	[DebuggerNonUserCode]
	public bool BJAPCOKAJGG
	{
		get
		{
			return EGGECOOLBHL;
		}
		set
		{
			EGGECOOLBHL = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string KIDPEMJHJCE => DGCFBCBINGI;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public FDJIFDAOHGP GLOMABFJPLO => OLGDGFKCDHD;

	public string FJOHFBDLKDH => JJJJFNFNCAI;

	public RepeatedField<uint> JPNKHDOIHPA => BLEEPHPJDJO;

	public uint AOHEEJPIGDD => GOOADDEEPBN;

	public uint LEDPGDLPMLE => IHBGFLCFFBE;

	public uint JHFANBOIACB => ABJMHMEFHOE;

	public uint AFOBELIIOLN => JPKMGMKKPNJ;

	public uint MMPKIBMDAFH => IKNMNCMPEJI;

	public uint IBNIJNJPMBD => HFEOELICIOG;

	public uint FEPOFFPFKIF => LAGHKMHIECA;

	public uint ABABDMDPMLI => OMPBJDHFEMK;

	public bool BEKBHKEEILB => OKFPFHONPOK;

	public bool HEDGCHINCLJ => BJAPCOKAJGG;

	public IReadOnlyList<string> NKPBBGFOEFH => DJMJMIPEAHI ?? (DJMJMIPEAHI = JJJJFNFNCAI.Split(COKJPKOKOMM.DFEBEPMOKGM));

	public IReadOnlyList<string> BCGJLLCJOHL => KEOGLFDGCCE ?? (KEOGLFDGCCE = JJJJFNFNCAI.Split(COKJPKOKOMM.JCPGMGCIBNJ));

	public IReadOnlyList<string> AFADPPJJMNI => MKHMKDPBGPF ?? (MKHMKDPBGPF = JJJJFNFNCAI.Split(COKJPKOKOMM.PEEMHCPJLHL));

	public IReadOnlyList<string> MHINAGNKEMC => IDMBFNCKFNG ?? (IDMBFNCKFNG = JJJJFNFNCAI.Split(COKJPKOKOMM.ELFKEBPIJPM));

	public CNEJBPHFPNK NGALGFHAOEA => ALDBLFEDPPI ?? (ALDBLFEDPPI = new CNEJBPHFPNK(NKPBBGFOEFH));

	public EODDHELKLCD HAKEIMBMEJA => BENJALHLBDI ?? (BENJALHLBDI = new EODDHELKLCD(NKPBBGFOEFH));

	public LJNEFEJACJI MAGPHAHOPHH => OBKPJMBLMEG ?? (OBKPJMBLMEG = new LJNEFEJACJI(NKPBBGFOEFH));

	public INJCABFJJNK JELLIKMIEOH => HJEAGMHLEOF ?? (HJEAGMHLEOF = new INJCABFJJNK(MHINAGNKEMC));

	public ADGAOBONHPD JHMIBOOBGDB => GEEFOGKJCPJ ?? (GEEFOGKJCPJ = new ADGAOBONHPD(NKPBBGFOEFH, this));

	public BBBLAIJNJMO DINCLDJEIII => GDNFGFOINKC ?? (GDNFGFOINKC = new BBBLAIJNJMO(NKPBBGFOEFH));

	public EAOOFNCFBGP NPODFIPPNFM => HAMOCAHFBBA ?? (HAMOCAHFBBA = new EAOOFNCFBGP(NKPBBGFOEFH));

	public IJGFILGHHKE AFEAEICALOB => KALJAOAKINA ?? (KALJAOAKINA = new IJGFILGHHKE(AFADPPJJMNI));

	public void Init()
	{
	}

	[DebuggerNonUserCode]
	public DFMGILOAGGB Clone()
	{
		return new DFMGILOAGGB(this);
	}

	[DebuggerNonUserCode]
	public DFMGILOAGGB(DFMGILOAGGB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FINPCMKMKLL = FAGMGGJEEDO.FINPCMKMKLL;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		JLJFIODDLKH = FAGMGGJEEDO.JLJFIODDLKH;
		ICBMAKDANBF = FAGMGGJEEDO.ICBMAKDANBF;
		BHOMGNFOJEG = FAGMGGJEEDO.BHOMGNFOJEG.Clone();
		ENLKCOECJGE = FAGMGGJEEDO.ENLKCOECJGE;
		HDDKFCLKJNM = FAGMGGJEEDO.HDDKFCLKJNM;
		AFHEJLGIDKB = FAGMGGJEEDO.AFHEJLGIDKB;
		IONENONHGJA = FAGMGGJEEDO.IONENONHGJA;
		JJEAOMBBFED = FAGMGGJEEDO.JJEAOMBBFED;
		EMKNPOPMKFB = FAGMGGJEEDO.EMKNPOPMKFB;
		CNBDGBODADF = FAGMGGJEEDO.CNBDGBODADF;
		EFPHOKKELAP = FAGMGGJEEDO.EFPHOKKELAP;
		LDOINKDNOFL = FAGMGGJEEDO.LDOINKDNOFL;
		EGGECOOLBHL = FAGMGGJEEDO.EGGECOOLBHL;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (DGCFBCBINGI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(DGCFBCBINGI);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (OLGDGFKCDHD != FDJIFDAOHGP.StageStart)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteEnum((int)OLGDGFKCDHD);
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(JJJJFNFNCAI);
		}
		BHOMGNFOJEG.WriteTo(PIDKCNDGKEF, OMHFPHMNNIJ);
		if (GOOADDEEPBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(GOOADDEEPBN);
		}
		if (IHBGFLCFFBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(IHBGFLCFFBE);
		}
		if (ABJMHMEFHOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(ABJMHMEFHOE);
		}
		if (JPKMGMKKPNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(JPKMGMKKPNJ);
		}
		if (IKNMNCMPEJI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(IKNMNCMPEJI);
		}
		if (HFEOELICIOG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(HFEOELICIOG);
		}
		if (LAGHKMHIECA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(LAGHKMHIECA);
		}
		if (OMPBJDHFEMK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(OMPBJDHFEMK);
		}
		if (OKFPFHONPOK)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteBool(OKFPFHONPOK);
		}
		if (BJAPCOKAJGG)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteBool(BJAPCOKAJGG);
		}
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
				DGCFBCBINGI = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JLJFIODDLKH = (FDJIFDAOHGP)NJLELAOLJLP.ReadEnum();
				break;
			case 42u:
				JJJJFNFNCAI = NJLELAOLJLP.ReadString();
				break;
			case 48u:
			case 50u:
				BHOMGNFOJEG.AddEntriesFrom(NJLELAOLJLP, OMHFPHMNNIJ);
				break;
			case 56u:
				GOOADDEEPBN = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				IHBGFLCFFBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				ABJMHMEFHOE = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				JPKMGMKKPNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				IKNMNCMPEJI = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				HFEOELICIOG = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				LAGHKMHIECA = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				OMPBJDHFEMK = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				OKFPFHONPOK = NJLELAOLJLP.ReadBool();
				break;
			case 128u:
				BJAPCOKAJGG = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DFMGILOAGGB);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (DGCFBCBINGI.Length != 0)
		{
			num ^= DGCFBCBINGI.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (OLGDGFKCDHD != FDJIFDAOHGP.StageStart)
		{
			num ^= OLGDGFKCDHD.GetHashCode();
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			num ^= JJJJFNFNCAI.GetHashCode();
		}
		num ^= BHOMGNFOJEG.GetHashCode();
		if (GOOADDEEPBN != 0)
		{
			num ^= GOOADDEEPBN.GetHashCode();
		}
		if (IHBGFLCFFBE != 0)
		{
			num ^= IHBGFLCFFBE.GetHashCode();
		}
		if (ABJMHMEFHOE != 0)
		{
			num ^= ABJMHMEFHOE.GetHashCode();
		}
		if (JPKMGMKKPNJ != 0)
		{
			num ^= JPKMGMKKPNJ.GetHashCode();
		}
		if (IKNMNCMPEJI != 0)
		{
			num ^= IKNMNCMPEJI.GetHashCode();
		}
		if (HFEOELICIOG != 0)
		{
			num ^= HFEOELICIOG.GetHashCode();
		}
		if (LAGHKMHIECA != 0)
		{
			num ^= LAGHKMHIECA.GetHashCode();
		}
		if (OMPBJDHFEMK != 0)
		{
			num ^= OMPBJDHFEMK.GetHashCode();
		}
		if (OKFPFHONPOK)
		{
			num ^= OKFPFHONPOK.GetHashCode();
		}
		if (BJAPCOKAJGG)
		{
			num ^= BJAPCOKAJGG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DFMGILOAGGB()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DFMGILOAGGB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.DGCFBCBINGI.Length != 0)
			{
				DGCFBCBINGI = FAGMGGJEEDO.DGCFBCBINGI;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.OLGDGFKCDHD != FDJIFDAOHGP.StageStart)
			{
				OLGDGFKCDHD = FAGMGGJEEDO.OLGDGFKCDHD;
			}
			if (FAGMGGJEEDO.JJJJFNFNCAI.Length != 0)
			{
				JJJJFNFNCAI = FAGMGGJEEDO.JJJJFNFNCAI;
			}
			BHOMGNFOJEG.Add(FAGMGGJEEDO.BHOMGNFOJEG);
			if (FAGMGGJEEDO.GOOADDEEPBN != 0)
			{
				GOOADDEEPBN = FAGMGGJEEDO.GOOADDEEPBN;
			}
			if (FAGMGGJEEDO.IHBGFLCFFBE != 0)
			{
				IHBGFLCFFBE = FAGMGGJEEDO.IHBGFLCFFBE;
			}
			if (FAGMGGJEEDO.ABJMHMEFHOE != 0)
			{
				ABJMHMEFHOE = FAGMGGJEEDO.ABJMHMEFHOE;
			}
			if (FAGMGGJEEDO.JPKMGMKKPNJ != 0)
			{
				JPKMGMKKPNJ = FAGMGGJEEDO.JPKMGMKKPNJ;
			}
			if (FAGMGGJEEDO.IKNMNCMPEJI != 0)
			{
				IKNMNCMPEJI = FAGMGGJEEDO.IKNMNCMPEJI;
			}
			if (FAGMGGJEEDO.HFEOELICIOG != 0)
			{
				HFEOELICIOG = FAGMGGJEEDO.HFEOELICIOG;
			}
			if (FAGMGGJEEDO.LAGHKMHIECA != 0)
			{
				LAGHKMHIECA = FAGMGGJEEDO.LAGHKMHIECA;
			}
			if (FAGMGGJEEDO.OMPBJDHFEMK != 0)
			{
				OMPBJDHFEMK = FAGMGGJEEDO.OMPBJDHFEMK;
			}
			if (FAGMGGJEEDO.OKFPFHONPOK)
			{
				OKFPFHONPOK = FAGMGGJEEDO.OKFPFHONPOK;
			}
			if (FAGMGGJEEDO.BJAPCOKAJGG)
			{
				BJAPCOKAJGG = FAGMGGJEEDO.BJAPCOKAJGG;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (DGCFBCBINGI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DGCFBCBINGI);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (OLGDGFKCDHD != FDJIFDAOHGP.StageStart)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OLGDGFKCDHD);
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JJJJFNFNCAI);
		}
		num += BHOMGNFOJEG.CalculateSize(OMHFPHMNNIJ);
		if (GOOADDEEPBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GOOADDEEPBN);
		}
		if (IHBGFLCFFBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IHBGFLCFFBE);
		}
		if (ABJMHMEFHOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABJMHMEFHOE);
		}
		if (JPKMGMKKPNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPKMGMKKPNJ);
		}
		if (IKNMNCMPEJI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IKNMNCMPEJI);
		}
		if (HFEOELICIOG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFEOELICIOG);
		}
		if (LAGHKMHIECA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LAGHKMHIECA);
		}
		if (OMPBJDHFEMK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPBJDHFEMK);
		}
		if (OKFPFHONPOK)
		{
			num += 2;
		}
		if (BJAPCOKAJGG)
		{
			num += 3;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(DFMGILOAGGB FAGMGGJEEDO)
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
		if (DGCFBCBINGI != FAGMGGJEEDO.DGCFBCBINGI)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (OLGDGFKCDHD != FAGMGGJEEDO.OLGDGFKCDHD)
		{
			return false;
		}
		if (JJJJFNFNCAI != FAGMGGJEEDO.JJJJFNFNCAI)
		{
			return false;
		}
		if (!BHOMGNFOJEG.Equals(FAGMGGJEEDO.BHOMGNFOJEG))
		{
			return false;
		}
		if (GOOADDEEPBN != FAGMGGJEEDO.GOOADDEEPBN)
		{
			return false;
		}
		if (IHBGFLCFFBE != FAGMGGJEEDO.IHBGFLCFFBE)
		{
			return false;
		}
		if (ABJMHMEFHOE != FAGMGGJEEDO.ABJMHMEFHOE)
		{
			return false;
		}
		if (JPKMGMKKPNJ != FAGMGGJEEDO.JPKMGMKKPNJ)
		{
			return false;
		}
		if (IKNMNCMPEJI != FAGMGGJEEDO.IKNMNCMPEJI)
		{
			return false;
		}
		if (HFEOELICIOG != FAGMGGJEEDO.HFEOELICIOG)
		{
			return false;
		}
		if (LAGHKMHIECA != FAGMGGJEEDO.LAGHKMHIECA)
		{
			return false;
		}
		if (OMPBJDHFEMK != FAGMGGJEEDO.OMPBJDHFEMK)
		{
			return false;
		}
		if (OKFPFHONPOK != FAGMGGJEEDO.OKFPFHONPOK)
		{
			return false;
		}
		if (BJAPCOKAJGG != FAGMGGJEEDO.BJAPCOKAJGG)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
