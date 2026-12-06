using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using CommonFrameWork;
using GF2.Data;
using Google.Protobuf.Collections;
using LogEngine;
using Sirenix.Utilities;
using UnityEngine;

public class EOICOPLMKAL : CFMFBPGFFMN
{
	public enum PJKOHEKBGBE
	{
		None,
		Regular,
		Max
	}

	public class KEMLMCIDHHN
	{
		public class BNFBENOEGHM
		{
			[CompilerGenerated]
			private readonly uint EGCDHJPHLHD__BackingField;

			[CompilerGenerated]
			private readonly HLOLDIMHKNO HKAEKHFBNMN__BackingField;

			[CompilerGenerated]
			private readonly uint BPCEFIJDMDB__BackingField;

			[CompilerGenerated]
			private uint DGHLBEJKFBB__BackingField;

			private KCBJJCNFAHO EHMMGIGBLBP;

			public uint NCJEBBJBGDG
			{
				[CompilerGenerated]
				get
				{
					return EGCDHJPHLHD__BackingField;
				}
			}

			public HLOLDIMHKNO DFFBDLFEJMK
			{
				[CompilerGenerated]
				get
				{
					return HKAEKHFBNMN__BackingField;
				}
			}

			public uint OCGKIPODAEB
			{
				[CompilerGenerated]
				get
				{
					return BPCEFIJDMDB__BackingField;
				}
			}

			public uint OGHMGIMNKIL
			{
				[CompilerGenerated]
				get
				{
					return DGHLBEJKFBB__BackingField;
				}
				[CompilerGenerated]
				private set
				{
					DGHLBEJKFBB__BackingField = value;
				}
			}

			public KCBJJCNFAHO BMPNJPBGDOI => EHMMGIGBLBP;

			public void LHKOAIGNHNO()
			{
				uint iMBDBDFDNLH = Singleton<BKOLMKMKCJA>.Instance.IBHMCIPOBGC(DHBLIJOFKJI.CounterSystemGunExamine, NCJEBBJBGDG);
				OGHMGIMNKIL = iMBDBDFDNLH;
				DAICJNFOHJJ();
			}

			public void DAICJNFOHJJ()
			{
				if (Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.GunExamine, NCJEBBJBGDG))
				{
					if (Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.GunExamine, NCJEBBJBGDG))
					{
						EHMMGIGBLBP = KCBJJCNFAHO.Recived;
					}
					else
					{
						EHMMGIGBLBP = KCBJJCNFAHO.Completed;
					}
				}
				else
				{
					EHMMGIGBLBP = ((DFFBDLFEJMK.HDJGHIGNODI == 0) ? KCBJJCNFAHO.UnCompleted : KCBJJCNFAHO.UnCompletedJump);
				}
			}

			public BNFBENOEGHM(uint HNPMAKOFEGO)
			{
				EGCDHJPHLHD__BackingField = HNPMAKOFEGO;
				HKAEKHFBNMN__BackingField = LKPKEOCIFAI.HMBFEIMKDHC.GetDataById(HNPMAKOFEGO);
				BPCEFIJDMDB__BackingField = DFFBDLFEJMK.HBKAGACFDJP;
				uint iMBDBDFDNLH = Singleton<BKOLMKMKCJA>.Instance.IBHMCIPOBGC(DHBLIJOFKJI.CounterSystemGunExamine, HNPMAKOFEGO);
				OGHMGIMNKIL = iMBDBDFDNLH;
				DAICJNFOHJJ();
			}
		}

		public enum KCBJJCNFAHO
		{
			Completed,
			UnCompleted,
			UnCompletedJump,
			Recived
		}

		[CompilerGenerated]
		private readonly uint KBJKMABMGCE__BackingField;

		[CompilerGenerated]
		private uint FHFLKJAGFBA__BackingField;

		[CompilerGenerated]
		private readonly uint APCKOJLLCPD__BackingField;

		private Dictionary<uint, BNFBENOEGHM> FLHOMOCPDEF;

		public uint OMPKIALFHKL
		{
			[CompilerGenerated]
			get
			{
				return KBJKMABMGCE__BackingField;
			}
		}

		public uint GGJLNEFJKAD
		{
			[CompilerGenerated]
			get
			{
				return FHFLKJAGFBA__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				FHFLKJAGFBA__BackingField = value;
			}
		}

		public uint CCHPDBMHBCK
		{
			[CompilerGenerated]
			get
			{
				return APCKOJLLCPD__BackingField;
			}
		}

		public Dictionary<uint, BNFBENOEGHM> PBIIDPDPKDC => FLHOMOCPDEF;

		public bool EDLALKJILIH => Singleton<JIOGEJPBIEP>.Instance.CLLAIBHOJJE(39u, OMPKIALFHKL);

		public KEMLMCIDHHN(uint GLMHFKJLMDP)
		{
			KBJKMABMGCE__BackingField = GLMHFKJLMDP;
			FLHOMOCPDEF = new Dictionary<uint, BNFBENOEGHM>();
			LOPNPFGODGH dataById = LKPKEOCIFAI.FPFGPIKFEON.GetDataById(GLMHFKJLMDP, ignoreEmpty: true);
			GGJLNEFJKAD = 0u;
			if (dataById == null)
			{
				return;
			}
			APCKOJLLCPD__BackingField = (uint)dataById.BJHIGAPDGBP.Length;
			foreach (uint item in dataById.BJHIGAPDGBP)
			{
				BNFBENOEGHM bNFBENOEGHM = new BNFBENOEGHM(item);
				FLHOMOCPDEF.Add(item, bNFBENOEGHM);
				if (bNFBENOEGHM.BMPNJPBGDOI == KCBJJCNFAHO.Recived)
				{
					GGJLNEFJKAD++;
				}
			}
		}

		public void GBBNMGLJJOP(uint HNPMAKOFEGO = 0u)
		{
			if (HNPMAKOFEGO != 0)
			{
				FLHOMOCPDEF.TryGetValue(HNPMAKOFEGO, out var value);
				value?.LHKOAIGNHNO();
			}
			GGJLNEFJKAD = 0u;
			foreach (KeyValuePair<uint, BNFBENOEGHM> item in FLHOMOCPDEF)
			{
				if (item.Value.BMPNJPBGDOI == KCBJJCNFAHO.Recived)
				{
					GGJLNEFJKAD++;
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class DBJHHBGDOIO
	{
		public uint curRank;

		internal bool DJEJKGOLPMD(CCLIEPEBJPB w)
		{
			return w.IILPPJKCLIO == curRank;
		}

		public DBJHHBGDOIO()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public CEAEFDODDFO DHANAGEHHOM;

	private readonly HashSet<uint> NHOIOIDPKAC = new HashSet<uint>();

	public uint FEGMKKCANKK;

	[CompilerGenerated]
	private uint HBNGALHJDGK__BackingField;

	[CompilerGenerated]
	private uint GNMICDEMIJD__BackingField;

	[CompilerGenerated]
	private KIFDANJGOBA GPFMPELDLEI__BackingField;

	private LANKALIJOAG[] MAHKFLKFMCE;

	public CCLIEPEBJPB EDCIGNLFJCC;

	public RepeatedField<uint> EHNCEAEADKO;

	private Dictionary<string, int> PBJHEIAPHJL = new Dictionary<string, int>();

	public List<uint> OLMGEKNINHE;

	public List<uint> IHIJPLFHJGK;

	public List<uint> CBCDDJHNDOK;

	public List<uint> AEHAKNLFPPL;

	public List<uint> OKGFFDBFBKB;

	private EGOFILAPJBI CJNCMDPELML;

	public EGOFILAPJBI DBJLGPHOJAF;

	private int KMPPEKBICHL;

	private uint CKDIADFJJIF;

	private long MBBPEFCLGGF;

	private uint NPFCCNHDNBH;

	private uint ELEMHOENJLE;

	private uint KMJAHKBNOBD;

	private uint FMGGPLGDOIP;

	private float IFGJEBEPEMB;

	private int HIAFPBLCMJC;

	private int BEPFGDCGKBG;

	private uint FJEELKCBLCA;

	public List<HOOKCBGHHLC> ALACNBEDHAP;

	public List<uint> IEFJPJLPHOC;

	public const uint KFLLONOMGDG = 90909u;

	private ushort LPMMADHLIMH;

	private ushort EKFGPEHEPBM;

	private ushort BFFMPNHFAPA;

	private ushort PKEKCLOCIPL;

	private PCODPEIDJAH MJIOEDAMNJH;

	private NJEACMNLNFB EHJNLCPJHGB;

	private CALCBGMAOGP CBGECLFFMLH;

	private CALCBGMAOGP DINAPPCPLFG;

	private CALCBGMAOGP GHLIIODGLFI;

	private CLHFHGJABNF OCJNBDBKOED;

	private PropertyData OOCMKFLBDCB;

	private DNBMAADLBOI LDKOMDPEJEA;

	private List<EGOFILAPJBI> LNHHKHOKLMH;

	private DNGADFMMIEE JKEABADGLAF;

	private SortedDictionary<uint, int> DBJNAJKENGE;

	public bool LMGOANJLDEI;

	private uint GMLINCINJON;

	public bool FNOGFDGBOBN;

	private Dictionary<string, long> GEMDENNBHCM = new Dictionary<string, long>();

	private readonly RepeatedField<uint> EPJNIIICNEB = new RepeatedField<uint>();

	private EEEDIEHKNPC JGJMBALAEIA;

	private static Dictionary<uint, Dictionary<uint, uint>> HBJALGHKPPL = new Dictionary<uint, Dictionary<uint, uint>>();

	public static uint FBHEEOEHFJD;

	private KEMLMCIDHHN AGEEOOJKGOB;

	[CompilerGenerated]
	private bool LOEIKIDMCCD__BackingField;

	private uint ELMNJGNNBFF;

	private MMDDCGIIIPI JKCODFEMCNK;

	[CompilerGenerated]
	private DKNLBJLDEBP NBANJMIBIOE__BackingField;

	[CompilerGenerated]
	private bool LEGMJDMLLEN__BackingField;

	public bool AFJBHENALFN
	{
		get
		{
			if (DHANAGEHHOM != null)
			{
				return DHANAGEHHOM.PMBNHFBBLDJ == long.MaxValue;
			}
			return true;
		}
	}

	public bool OGDPLLNIDOE
	{
		get
		{
			for (int i = 0; i < MAFGGLOJCLL.Count; i++)
			{
				uint num = MAFGGLOJCLL[i];
				LMJGDLHMDPO dataById = LKPKEOCIFAI.DMMDEAKOMFH.GetDataById(num);
				if (dataById == null)
				{
					return true;
				}
				if (!Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(dataById.BJHIGAPDGBP))
				{
					return true;
				}
			}
			return DHANAGEHHOM == null;
		}
	}

	public uint LNAPAONAFNB
	{
		get
		{
			if (PBAAJKLCKNC != null)
			{
				return PBAAJKLCKNC.NNHEGEKGOAH;
			}
			return 1u;
		}
	}

	public bool EKFOOBMPJBP => CBLHHMLLKCE == PAIIBDGGDDO;

	public bool AIFENDEHCOM => CBLHHMLLKCE < PAIIBDGGDDO;

	public uint PAIIBDGGDDO
	{
		get
		{
			uint level = Singleton<AccountNetCmdHandler>.Instance.GetLevel();
			return LKPKEOCIFAI.PCCIAPPBHLG.GetDataById(level).MNGMKIDOFDP;
		}
	}

	public bool JDIGKDIDPMG => CBLHHMLLKCE == LKPKEOCIFAI.NFHGNKKDPII.ELODJGDGFKM;

	public uint LDGIGHCJCIM => DHANAGEHHOM.LDGIGHCJCIM;

	public uint HHBDKMMJLOC
	{
		[CompilerGenerated]
		get
		{
			return HBNGALHJDGK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HBNGALHJDGK__BackingField = value;
		}
	}

	public uint BBKPEHMALGK
	{
		[CompilerGenerated]
		get
		{
			return GNMICDEMIJD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GNMICDEMIJD__BackingField = value;
		}
	}

	public KIFDANJGOBA AEEJHNPJICI
	{
		[CompilerGenerated]
		get
		{
			return GPFMPELDLEI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GPFMPELDLEI__BackingField = value;
		}
	}

	public int ACMNOOINFAD => MAHKFLKFMCE.Length;

	public uint HOHEFNPLCLH
	{
		get
		{
			if (DHANAGEHHOM != null)
			{
				return DHANAGEHHOM.HOHEFNPLCLH;
			}
			return GOPBIHCCKAD.GNENGMCHKGN;
		}
	}

	public long HBOMEDFIFIM
	{
		get
		{
			if (GOOJKACKHMK == null)
			{
				return 0L;
			}
			return GOOJKACKHMK.CMJCEJMNODO;
		}
	}

	public long JOLNIOJHOIK => GOPBIHCCKAD.FBCJAAKEGHB;

	public virtual CCLIEPEBJPB GOOJKACKHMK
	{
		get
		{
			if (EDCIGNLFJCC != null)
			{
				return EDCIGNLFJCC;
			}
			CCLIEPEBJPB cCLIEPEBJPB = null;
			if (DHANAGEHHOM != null)
			{
				cCLIEPEBJPB = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(DHANAGEHHOM.HOHEFNPLCLH);
			}
			if (cCLIEPEBJPB == null)
			{
				cCLIEPEBJPB = new CCLIEPEBJPB(GOPBIHCCKAD.GNENGMCHKGN);
			}
			EDCIGNLFJCC = cCLIEPEBJPB;
			return cCLIEPEBJPB;
		}
	}

	public List<string> DKPNHFEDJEF
	{
		get
		{
			if (PBJHEIAPHJL == null || PBJHEIAPHJL.Count <= 0)
			{
				return null;
			}
			List<string> list = new List<string>();
			list.AddRange(PBJHEIAPHJL.Keys.ToArray());
			list.Sort((string a1, string a2) =>
			{
				DOJMNCEFIOO dOJMNCEFIOO = HOMJKCMHFCE.JPIJOIMLAHE(a1);
				DOJMNCEFIOO dOJMNCEFIOO2 = HOMJKCMHFCE.JPIJOIMLAHE(a2);
				return (dOJMNCEFIOO.CJNEODFGAGP >= dOJMNCEFIOO2.CJNEODFGAGP) ? 1 : (-1);
			});
			return list;
		}
	}

	public long BJHIGAPDGBP => IHCHOJFOAAJ;

	public long IHCHOJFOAAJ => OMPKIALFHKL;

	public uint JONOLPJOCKG => DHANAGEHHOM.BOFNDDFNGMD;

	public uint OMPKIALFHKL
	{
		get
		{
			if (BDFCKFKNCJN || MJIOEDAMNJH == null)
			{
				return DHANAGEHHOM.BJHIGAPDGBP;
			}
			return MJIOEDAMNJH.BJHIGAPDGBP;
		}
	}

	public int ABJMLBBDLJF
	{
		get
		{
			if (DHANAGEHHOM == null)
			{
				return (int)OMPKIALFHKL;
			}
			if (DHANAGEHHOM.LBPJFICJPJO == MEIMFDABNLB.Preset)
			{
				return (int)LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(DHANAGEHHOM.BJHIGAPDGBP).PMFHNCIIDAG;
			}
			return (int)DHANAGEHHOM.BJHIGAPDGBP;
		}
	}

	public int CMJCEJMNODO => (int)DINAPPCPLFG.IHCHOJFOAAJ;

	public ushort AGGPHIGDBLI
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public ushort LLAAIHEOMDD
	{
		get
		{
			if (DHANAGEHHOM != null)
			{
				return (ushort)DHANAGEHHOM.GEHDGIPELJC;
			}
			return 0;
		}
	}

	public long EBPECFDFKJL => DHANAGEHHOM.PMBNHFBBLDJ;

	public long NLKBPFLGKGM => DKPKAKAEJLO.MCCCOHMANDK(DHANAGEHHOM.PMBNHFBBLDJ);

	public uint GEHDGIPELJC => MFEDIPDEJIO;

	public uint MFEDIPDEJIO
	{
		get
		{
			if (DHANAGEHHOM == null)
			{
				return OMPKIALFHKL;
			}
			uint num = OMPKIALFHKL;
			if (DHANAGEHHOM.LBPJFICJPJO == MEIMFDABNLB.Preset)
			{
				num = (uint)ABJMLBBDLJF;
			}
			return LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num).MFEDIPDEJIO;
		}
	}

	public PCODPEIDJAH KHPNDKKKENF => GOPBIHCCKAD;

	public uint BAIDNFJACHE => (uint)(LKPKEOCIFAI.NCDFMABLNEI.GetDataById(MFEDIPDEJIO).BJHIGAPDGBP.Length - 1);

	public uint MIGNINMBJFH
	{
		get
		{
			MBEIEKLCEJE dataById = LKPKEOCIFAI.NCDFMABLNEI.GetDataById(MFEDIPDEJIO);
			ushort num = LLAAIHEOMDD;
			uint result = 0u;
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count && i <= num; i++)
			{
				result = dataById.BJHIGAPDGBP[i];
			}
			return result;
		}
	}

	public uint KKEKLOFIBOE => MFEDIPDEJIO * 100 + LLAAIHEOMDD + 1;

	public INANBOKMMBD AIKMAMJMDAH => LKPKEOCIFAI.FGIBHMGMGCN.GetDataById(KKEKLOFIBOE);

	public ushort CBLHHMLLKCE => JJDBINEHHEK;

	public ushort JJDBINEHHEK
	{
		get
		{
			if (DHANAGEHHOM != null)
			{
				return (ushort)DHANAGEHHOM.CBLHHMLLKCE;
			}
			return 1;
		}
		set
		{
			DHANAGEHHOM.CBLHHMLLKCE = value;
		}
	}

	public uint MCKNCEFNPOP
	{
		get
		{
			if (DHANAGEHHOM != null)
			{
				return DHANAGEHHOM.PMLLHAMHPFL;
			}
			return 0u;
		}
	}

	public EGOFILAPJBI PBAAJKLCKNC
	{
		get
		{
			if (CJNCMDPELML == null)
			{
				CJNCMDPELML = LNHHKHOKLMH.get_Item(0);
				DBJLGPHOJAF = LNHHKHOKLMH.get_Item(1);
			}
			return CJNCMDPELML;
		}
		set
		{
			CJNCMDPELML = value;
		}
	}

	public int LLHOLOLDGHL => GOPBIHCCKAD.LLHOLOLDGHL;

	public int IHEAEIAIEAK
	{
		get
		{
			if (KMPPEKBICHL == 0)
			{
				if (BDFCKFKNCJN)
				{
					KMPPEKBICHL = Singleton<JPNCPBHPNLA>.Instance.GLOAPAPKPAK((int)DHANAGEHHOM.BJHIGAPDGBP);
				}
				else
				{
					KMPPEKBICHL = Singleton<JPNCPBHPNLA>.Instance.ECDCOJJMMFD(this);
				}
			}
			return KMPPEKBICHL;
		}
	}

	public uint BOHJCMEPBHO
	{
		get
		{
			if (CKDIADFJJIF != 0)
			{
				return CKDIADFJJIF;
			}
			if (DHANAGEHHOM == null)
			{
				return KHPNDKKKENF.LOOJIMMPAKK;
			}
			return DHANAGEHHOM.LMDNLBCMGBO;
		}
	}

	public uint GFMMNANMONN
	{
		get
		{
			if (DHANAGEHHOM == null)
			{
				return KHPNDKKKENF.LOOJIMMPAKK;
			}
			return DHANAGEHHOM.LMDNLBCMGBO;
		}
	}

	public long DHHOFLAJEIH => MBBPEFCLGGF;

	public uint HALJHAMNNMJ
	{
		get
		{
			return NPFCCNHDNBH;
		}
		set
		{
			NPFCCNHDNBH = value;
		}
	}

	public string PEFJLLLDJBI
	{
		get
		{
			if (DHANAGEHHOM != null)
			{
				return LKPKEOCIFAI.CJPJOENAHLN.GetDataById(BOHJCMEPBHO).CLPIBAHMDDP;
			}
			return MJIOEDAMNJH.CLPIBAHMDDP;
		}
	}

	public int PEMGFIPJFAB => KHPNDKKKENF.HJIJGILHCFN;

	public int GDCHGKKPJEF => Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(KHPNDKKKENF.NHLFKPJDCCJ, MDNIILLFDAD: false, 0L);

	public FAKFJMABKGD FDBLAOJAMAK => Singleton<CBKFICBBIIB>.Instance.KDHIFBBHDKO((uint)BJHIGAPDGBP);

	public string DDPHOIPCKLG
	{
		get
		{
			if (DHANAGEHHOM != null && BHPPBAAOGMK != 0)
			{
				return LKPKEOCIFAI.CJPJOENAHLN.GetDataById(BHPPBAAOGMK).CLPIBAHMDDP;
			}
			return LKPKEOCIFAI.BFDPMJGGGML.GetDataById(FFHKAFDGNAD.EIAGDLKHAPI)?.AEMIODFJKKJ;
		}
	}

	public uint LMABCNEDGMP => OCJNBDBKOED.EIAGDLKHAPI;

	public uint BEJIKOBJLAP
	{
		get
		{
			return ELEMHOENJLE;
		}
		set
		{
			ELEMHOENJLE = value;
		}
	}

	public bool GNKJFBGFCPH => BJHIGAPDGBP == Singleton<CBKFICBBIIB>.Instance.EBDAJHPEPAB;

	public uint BHPPBAAOGMK
	{
		get
		{
			if (Singleton<CBKFICBBIIB>.Instance.BCCCNDPPDIA)
			{
				return HALJHAMNNMJ;
			}
			if (DHANAGEHHOM == null)
			{
				return KHPNDKKKENF.LOOJIMMPAKK;
			}
			return FDBLAOJAMAK.FEPEGPBNILB;
		}
		set
		{
			FDBLAOJAMAK.FEPEGPBNILB = value;
		}
	}

	public unsafe uint DECHLBKEAOK
	{
		get
		{
			if (KMJAHKBNOBD == 0)
			{
				if (DHANAGEHHOM == null)
				{
					KMJAHKBNOBD = KHPNDKKKENF.LOOJIMMPAKK;
				}
				else
				{
					KMJAHKBNOBD = DHANAGEHHOM.LMDNLBCMGBO;
				}
			}
			return KMJAHKBNOBD;
		}
		set
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (short)(*(int*)(nint)/*Error near IL_0003: Stack underflow*/);
			/*Error near IL_0004: stloc 1 (out-of-bounds)*/;
			/*Error near IL_0005: Invalid branch target*/;
		}
	}

	public uint GPACFMHGKKJ
	{
		get
		{
			if (FMGGPLGDOIP == 0)
			{
				if (DHANAGEHHOM == null)
				{
					FMGGPLGDOIP = 0u;
				}
				else
				{
					FMGGPLGDOIP = DHANAGEHHOM.HJAMBANEMFE;
				}
			}
			bool flag = true;
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(DECHLBKEAOK);
			if (dataById != null && dataById.NINIOLIDBLO == 1)
			{
				Dictionary<uint, uint> dictionary = dataById.CLNBDIDKEEM(FMGGPLGDOIP);
				if (dictionary == null)
				{
					return 0u;
				}
				foreach (KeyValuePair<uint, uint> item in dictionary)
				{
					OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item.Value);
					if (dataById2 != null && Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)dataById2.PAPJDGEPNMB, item.Value) == 0)
					{
						flag = false;
						break;
					}
				}
			}
			if (!flag)
			{
				return 0u;
			}
			return FMGGPLGDOIP;
		}
		set
		{
			FMGGPLGDOIP = value;
		}
	}

	public string EEFEMGFCFOM => LKPKEOCIFAI.CJPJOENAHLN.GetDataById(DECHLBKEAOK)?.CLPIBAHMDDP;

	public RepeatedField<uint> MAFGGLOJCLL => MJIOEDAMNJH.MAFGGLOJCLL;

	public float HPJDIGOAOFI => IFGJEBEPEMB;

	public int EGLBIPDGBJL => HIAFPBLCMJC;

	public int EIBILALLMAF => IHEAEIAIEAK;

	public uint OKPIFHHGFAN
	{
		get
		{
			return FJEELKCBLCA;
		}
		set
		{
			FJEELKCBLCA = value;
		}
	}

	public bool BDFCKFKNCJN
	{
		get
		{
			if (DHANAGEHHOM != null)
			{
				return DHANAGEHHOM.LBPJFICJPJO == MEIMFDABNLB.Preset;
			}
			return false;
		}
	}

	[Obsolete]
	public uint BGNGHDPGLFL
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((/*Error near IL_0003: Stack underflow*/ & /*Error near IL_0003: Stack underflow*/) > /*Error near IL_0003: ldloc 3 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0007: Stack underflow*// /*Error near IL_0007: Stack underflow*/;
			/*Error near IL_0007: Unknown opcode: 0xAB*/;
		}
	}

	public uint MNJGHFIMECB
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((/*Error near IL_0003: Stack underflow*/ & /*Error near IL_0003: Stack underflow*/) > /*Error near IL_0003: ldloc 3 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0007: Stack underflow*// /*Error near IL_0007: Stack underflow*/;
			/*Error near IL_0007: Unknown opcode: 0xAB*/;
		}
	}

	public uint HFGLBPFJAHK => MJIOEDAMNJH.APFFONCBFJO;

	public HOOKCBGHHLC DMJJIOJFMPI => LKPKEOCIFAI.LIHJCAMGELB.GetDataById(GOPBIHCCKAD.KOPGIMBDJJB);

	public ushort KMGLAHDJCPE => LPMMADHLIMH;

	public ushort GFJHJBADJHA => EKFGPEHEPBM;

	public ushort IDHEENPHIPG => BFFMPNHFAPA;

	public ushort JGKIEKJLMLO => PKEKCLOCIPL;

	public PCODPEIDJAH GOPBIHCCKAD => MJIOEDAMNJH;

	public NJEACMNLNFB DCPCDICHGDB
	{
		get
		{
			if (EHJNLCPJHGB == null)
			{
				EHJNLCPJHGB = LKPKEOCIFAI.POFLOCECNIK.GetDataById(GOPBIHCCKAD.NLICOIEBJDC);
			}
			return EHJNLCPJHGB;
		}
	}

	public CALCBGMAOGP JPLCOFKAPIB => CBGECLFFMLH;

	public CALCBGMAOGP FOLLPLOIJGF => DINAPPCPLFG;

	public CALCBGMAOGP LIIJHLBOPAA => GHLIIODGLFI;

	public CLHFHGJABNF FFHKAFDGNAD => OCJNBDBKOED;

	public PropertyData DPNCMFODMNA => OOCMKFLBDCB;

	public DNBMAADLBOI EMHAHDNBGBO => LDKOMDPEJEA;

	public DNGADFMMIEE GNJKHHNHNDO
	{
		get
		{
			if (JKEABADGLAF != null)
			{
				return JKEABADGLAF;
			}
			if (DHANAGEHHOM != null)
			{
				if (DHANAGEHHOM.LBPJFICJPJO == MEIMFDABNLB.Preset || DHANAGEHHOM.LBPJFICJPJO == MEIMFDABNLB.Split)
				{
					return null;
				}
				if (Singleton<JPNCPBHPNLA>.Instance.LDMMHBGKLHF(DHANAGEHHOM.BJHIGAPDGBP) && Singleton<JPNCPBHPNLA>.Instance.GDJKHEBFJDJ.TryGetValue(DHANAGEHHOM.BJHIGAPDGBP, out var value))
				{
					EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(value.JKBGNCMFHPC);
					if (eOICOPLMKAL != null)
					{
						return eOICOPLMKAL.GNJKHHNHNDO;
					}
				}
				if (DHANAGEHHOM.GNJKHHNHNDO != null)
				{
					return DHANAGEHHOM.GNJKHHNHNDO;
				}
			}
			return null;
		}
	}

	public int BNJPMGIEEAE => Singleton<EEDEOLNDCFF>.Instance.HDOACDLEGAK(MJIOEDAMNJH.NHLFKPJDCCJ)?.KPLBBCMGMKJ ?? 0;

	public int BMCIKHDAEFI => 999;

	public uint EKEDGBOKPNL => DHANAGEHHOM.MMINIJCHMDB;

	public bool ONEEIDFCMPI => DHANAGEHHOM.LHNPJIGPEJM;

	public uint LOHGMHOMCDJ
	{
		get
		{
			if (DHANAGEHHOM == null)
			{
				return 0u;
			}
			uint num = 0u;
			if (DHANAGEHHOM.EGJNBIMCHIK == null)
			{
				num = 0u;
			}
			else if (DHANAGEHHOM.EGJNBIMCHIK.Count == 0)
			{
				num = 0u;
			}
			else
			{
				for (int i = 0; i < DHANAGEHHOM.EGJNBIMCHIK.Count; i++)
				{
					byte[] bytes = BitConverter.GetBytes(DHANAGEHHOM.EGJNBIMCHIK[i]);
					for (int j = 0; j < bytes.Length; j++)
					{
						if (bytes[j] == 1)
						{
							num++;
						}
					}
				}
			}
			Debug.Log($"~~~~TalentPoint,TalentUnLock中为1的有：{num}");
			if (DHANAGEHHOM.LHNPJIGPEJM)
			{
				num++;
			}
			return num;
		}
	}

	public uint LFHHNPJNCFB
	{
		get
		{
			if (GMLINCINJON == 0)
			{
				GMLINCINJON = DHANAGEHHOM.CBLHHMLLKCE;
			}
			return GMLINCINJON;
		}
		set
		{
			GMLINCINJON = value;
		}
	}

	public Dictionary<string, long> DHPJANICKGE => GEMDENNBHCM;

	public uint OCKHIGMCDLE
	{
		get
		{
			if (DHANAGEHHOM == null || GNJKHHNHNDO == null || DHANAGEHHOM.LBPJFICJPJO == MEIMFDABNLB.Preset || DHANAGEHHOM.LBPJFICJPJO == MEIMFDABNLB.Split)
			{
				return 0u;
			}
			return GNJKHHNHNDO.IKFEJIEOGIP;
		}
	}

	public uint PKLJKBOAJFE
	{
		get
		{
			if (CKFLHHDEGKC())
			{
				return LKPKEOCIFAI.EKOLJCJLCJM.BFPNCIIGAGC;
			}
			return 0u;
		}
	}

	private EEEDIEHKNPC EEEDIEHKNPC
	{
		get
		{
			if (JGJMBALAEIA == null)
			{
				LMAOLOGNHKC();
			}
			return JGJMBALAEIA;
		}
	}

	public long PIGLACPFJPI
	{
		get
		{
			if (GNJKHHNHNDO == null)
			{
				return 0L;
			}
			return LKPKEOCIFAI.MFEEFNBBFCJ.GetDataById(GNJKHHNHNDO.IKFEJIEOGIP).LKNJKFEHDPF;
		}
	}

	public static uint KFNCBFBNPHH
	{
		get
		{
			if (FBHEEOEHFJD == 0)
			{
				long count = LKPKEOCIFAI.MFEEFNBBFCJ.Count;
				FBHEEOEHFJD = LKPKEOCIFAI.MFEEFNBBFCJ.GetDataById(count).LKNJKFEHDPF;
			}
			return FBHEEOEHFJD;
		}
	}

	public KEMLMCIDHHN ELDEJPJCNJA
	{
		get
		{
			if (AGEEOOJKGOB == null)
			{
				AGEEOOJKGOB = new KEMLMCIDHHN(OMPKIALFHKL);
			}
			return AGEEOOJKGOB;
		}
	}

	public FBMAHOJBHKD.NAHPBEBEEFN NBFBMMFLOMP
	{
		get
		{
			if (ELDEJPJCNJA.GGJLNEFJKAD < ELDEJPJCNJA.CCHPDBMHBCK || !ELDEJPJCNJA.EDLALKJILIH)
			{
				return FBMAHOJBHKD.NAHPBEBEEFN.Assessing;
			}
			return FBMAHOJBHKD.NAHPBEBEEFN.Assessed;
		}
	}

	public bool LCDIABMMHJG
	{
		[CompilerGenerated]
		get
		{
			return LOEIKIDMCCD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LOEIKIDMCCD__BackingField = value;
		}
	}

	public uint DDNGCNFMGGI
	{
		get
		{
			if (ELMNJGNNBFF != 0)
			{
				return ELMNJGNNBFF;
			}
			foreach (MMDDCGIIIPI item in LKPKEOCIFAI.MGMJMPKDCNE.GetList())
			{
				if (item.MJBCLIGOCKL.Contains(OMPKIALFHKL))
				{
					ELMNJGNNBFF = item.IHCHOJFOAAJ;
					JKCODFEMCNK = item;
					break;
				}
			}
			return ELMNJGNNBFF;
		}
	}

	public MMDDCGIIIPI GBKKCIIIALI
	{
		get
		{
			if (JKCODFEMCNK != null)
			{
				return JKCODFEMCNK;
			}
			return LKPKEOCIFAI.MGMJMPKDCNE.GetDataById(DDNGCNFMGGI);
		}
	}

	public DKNLBJLDEBP DKNLBJLDEBP
	{
		[CompilerGenerated]
		get
		{
			return NBANJMIBIOE__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			NBANJMIBIOE__BackingField = value;
		}
	}

	public bool JFCJJOCOLOD
	{
		[CompilerGenerated]
		get
		{
			return LEGMJDMLLEN__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			LEGMJDMLLEN__BackingField = value;
		}
	}

	public void LANJBONMIKL(List<CCLIEPEBJPB> LKFDPPBGDAJ)
	{
		foreach (CCLIEPEBJPB item in LKFDPPBGDAJ)
		{
			item.IMCIKEHDNIM = false;
		}
	}

	public void HHKNNFPFNDA()
	{
		if (ALACNBEDHAP == null)
		{
			ALACNBEDHAP = new List<HOOKCBGHHLC>();
		}
		ALACNBEDHAP.Clear();
		if (MJIOEDAMNJH.ODBKPMEJLCO.Length > 0)
		{
			for (int i = 0; i < MJIOEDAMNJH.ODBKPMEJLCO.Length; i++)
			{
				ALACNBEDHAP.Add(LKPKEOCIFAI.LIHJCAMGELB.GetDataById(MJIOEDAMNJH.ODBKPMEJLCO[i]));
			}
		}
		IEFJPJLPHOC = new List<uint>();
		if (DHANAGEHHOM == null)
		{
			return;
		}
		RepeatedField<uint> repeatedField = new RepeatedField<uint>();
		repeatedField.AddRange(DHANAGEHHOM.IPBAKPFEIOL);
		repeatedField.AddRange(DHANAGEHHOM.FIBMEDLEBAH);
		foreach (uint item in repeatedField)
		{
			if (item != 0 && LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(item) != null)
			{
				IEFJPJLPHOC.Add(item);
			}
		}
	}

	public static NJEACMNLNFB OFFPMOOCPEH(uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP == 0)
		{
			return null;
		}
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			return null;
		}
		return LKPKEOCIFAI.POFLOCECNIK.GetDataById(dataById.NLICOIEBJDC);
	}

	public int CKMLGFHCJMH(string LOFOELMBDBM)
	{
		int num = 0;
		if (PKLJKBOAJFE != 0)
		{
			num += DHCBOKOAOOE.ILBMMLIJCGI(PKLJKBOAJFE, LOFOELMBDBM);
		}
		return num;
	}

	public override string ToString()
	{
		return $"GunId:{OMPKIALFHKL}   TryOnClothedId:{CKDIADFJJIF}    costume:{BOHJCMEPBHO}    Frame:{Time.frameCount}";
	}

	public void PGNHOGKAKNK()
	{
		if (FGLKPJPEMMP())
		{
			PBAAJKLCKNC = LNHHKHOKLMH.get_Item(LNHHKHOKLMH.Count - 1);
			DBJLGPHOJAF = LNHHKHOKLMH.get_Item(LNHHKHOKLMH.Count - 1);
			return;
		}
		if (DHANAGEHHOM == null)
		{
			CJNCMDPELML = LNHHKHOKLMH.get_Item(0);
			DBJLGPHOJAF = LNHHKHOKLMH.get_Item(1);
			return;
		}
		foreach (EGOFILAPJBI item in LNHHKHOKLMH)
		{
			if (item.MJIONNECADD == MCKNCEFNPOP)
			{
				PBAAJKLCKNC = item;
			}
			if (item.MJIONNECADD == MCKNCEFNPOP + 1)
			{
				DBJLGPHOJAF = item;
			}
		}
	}

	public long GGCFLAHOPGJ(string LOFOELMBDBM)
	{
		return OEEGBEFOKPK(LOFOELMBDBM) - LPANPIIOGMG(LOFOELMBDBM);
	}

	public int FGDKKHBLFHF()
	{
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.GundetailWeaponpart))
		{
			return Singleton<JPNCPBHPNLA>.Instance.ELOHFPJBFPL(this);
		}
		return 0;
	}

	public static string GADCCEIEKJH(uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP == 0)
		{
			return null;
		}
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		string text = "";
		if (dataById.EIPACHJHJPO.Length <= 0)
		{
			return text;
		}
		string text2 = HOMJKCMHFCE.OEFJKLGKDEC(45028);
		try
		{
			text2 = Regex.Unescape(text2);
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
		}
		for (int i = 0; i < dataById.EIPACHJHJPO.Length; i++)
		{
			uint num = dataById.EIPACHJHJPO[i];
			HCOKJAMAEON dataById2 = LKPKEOCIFAI.ADJPMAEFCKE.GetDataById(num);
			text = ((i <= 0) ? dataById2.LOFOELMBDBM.EFBNCCHMFCE : (text + text2 + dataById2.LOFOELMBDBM.EFBNCCHMFCE));
		}
		return text;
	}

	public EOICOPLMKAL PKBKGFGNFBL(uint CCHKHABFNNM)
	{
		BLOJHAHFPEI(CCHKHABFNNM);
		EHNCEAEADKO = new RepeatedField<uint>();
		BILNHPINHNF();
		return KJFKOMLDANH();
	}

	public int DCCDNKGNOIJ(string PAPJDGEPNMB)
	{
		if (string.IsNullOrEmpty(PAPJDGEPNMB))
		{
			LoggerHelper.Error("DevelopProperty name is null!");
			return 0;
		}
		if (!PAPJDGEPNMB.FOAONKGEGFK(out var EFKLPICPEEE))
		{
			return 0;
		}
		return AICGPHNKEJF(DHCBOKOAOOE.ONEGOLPDFIB(EFKLPICPEEE));
	}

	public int JBNODCAIOMJ(string PAPJDGEPNMB)
	{
		if (string.IsNullOrEmpty(PAPJDGEPNMB))
		{
			return 0;
		}
		if (!PAPJDGEPNMB.FOAONKGEGFK(out var EFKLPICPEEE))
		{
			return 0;
		}
		return IAAJAGNGFAG(DHCBOKOAOOE.ONEGOLPDFIB(EFKLPICPEEE));
	}

	public int FGJMPFNBILL()
	{
		if (!Singleton<LIKELBFEHGG>.Instance.MAEHBIDPLCO(OMPKIALFHKL))
		{
			return 0;
		}
		return 1;
	}

	public EEEDIEHKNPC HHIIIPLDFID(int GOJJPBGKNNK)
	{
		List<uint> list = new List<uint>();
		if (DHANAGEHHOM != null)
		{
			list.AddRange(DHANAGEHHOM.IPBAKPFEIOL);
			list.AddRange(DHANAGEHHOM.FIBMEDLEBAH);
		}
		return new EEEDIEHKNPC((uint)(MFEDIPDEJIO * 100 + GOJJPBGKNNK + 1), list, StageSide.Player1, 0L);
	}

	public static EOICOPLMKAL LKGMMCOEACJ(uint GLMHFKJLMDP, uint EICKOKPLAJM = 0u)
	{
		EOICOPLMKAL eOICOPLMKAL = new EOICOPLMKAL();
		PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(GLMHFKJLMDP);
		if (pCODPEIDJAH == null)
		{
			LoggerHelper.Error($"空的枪表格数据: {GLMHFKJLMDP}");
			LoggerHelper.Error("含有空的枪表格数据!!!换号登录，否则会有各种问题！！！先把这个问题修了，再看后续的BUG");
			return null;
		}
		eOICOPLMKAL.MJIOEDAMNJH = pCODPEIDJAH;
		CEAEFDODDFO cEAEFDODDFO = FICHKCGLLOA(pCODPEIDJAH, EICKOKPLAJM);
		if (cEAEFDODDFO?.JPDMBBLKAOK?.CNJPLDLMLKO == null || cEAEFDODDFO.JPDMBBLKAOK.CNJPLDLMLKO.MCGAGLHLLPG == 0)
		{
			LoggerHelper.Error($"构造人形默认武器失败: gunId={GLMHFKJLMDP}, weaponId={EICKOKPLAJM}");
			return null;
		}
		eOICOPLMKAL.DHANAGEHHOM = cEAEFDODDFO;
		eOICOPLMKAL.EDCIGNLFJCC = new CCLIEPEBJPB(cEAEFDODDFO.JPDMBBLKAOK);
		CALCBGMAOGP dataById = LKPKEOCIFAI.ILDJINFKIDL.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			Debug.LogError($"空的枪Template表格数据数据: {GLMHFKJLMDP}");
		}
		eOICOPLMKAL.GHLIIODGLFI = dataById;
		CLHFHGJABNF oCJNBDBKOED = HOMJKCMHFCE.PJCFELKGNKN(GLMHFKJLMDP);
		eOICOPLMKAL.OCJNBDBKOED = oCJNBDBKOED;
		PropertyData dataById2 = LKPKEOCIFAI.HKCMNDLFBLG.GetDataById(pCODPEIDJAH.FOFDDIEMHCJ);
		eOICOPLMKAL.OOCMKFLBDCB = dataById2;
		OOEDOMCFFAM oOEDOMCFFAM = HOMJKCMHFCE.IOBCAFADCGJ(cEAEFDODDFO.LMDNLBCMGBO);
		if (oOEDOMCFFAM != null)
		{
			eOICOPLMKAL.MBBPEFCLGGF = oOEDOMCFFAM.DHHOFLAJEIH;
		}
		else
		{
			LoggerHelper.Error($"找不到制服数据！ costum id = {cEAEFDODDFO.LMDNLBCMGBO}");
		}
		eOICOPLMKAL.BILNHPINHNF();
		eOICOPLMKAL.OCIFMMLLGIF(Singleton<MAIACLPCDLN>.Instance.ICIEBHFAEHN);
		return eOICOPLMKAL.KJFKOMLDANH();
	}

	public double CNPCAGGMAIK(string LOFOELMBDBM)
	{
		DevelopProperty aDDHGEFIMJO = LOFOELMBDBM.FGGNFGFHFCG();
		int num = JGDIIDIGJPP(LOFOELMBDBM);
		double num2 = 0.0;
		for (int i = 0; i <= 7; i++)
		{
			FJEPCMPIFJH fJEPCMPIFJH = HOALGCOJFGI(i);
			if (fJEPCMPIFJH != null)
			{
				num2 += (double)DHCBOKOAOOE.ILBMMLIJCGI(fJEPCMPIFJH.FOFDDIEMHCJ, LOFOELMBDBM);
			}
		}
		int num3 = PPABBJACPFG(LOFOELMBDBM, FFOBODMGLFO: false);
		if (!HOMJKCMHFCE.FFGJHANDLLH(aDDHGEFIMJO))
		{
			num2 += (double)num3 * ((double)num / 1000.0);
		}
		return num2;
	}

	public int CDLMNFNJMLL(string LOFOELMBDBM)
	{
		DevelopProperty pAPJDGEPNMB = DHCBOKOAOOE.ONEGOLPDFIB(LOFOELMBDBM);
		int num = 0;
		foreach (uint item in FHMDMEONBPO())
		{
			num += DHCBOKOAOOE.DBCGCFFKLEO(item, pAPJDGEPNMB);
		}
		return num;
	}

	public void OJKBDANOAGH(uint CHNGIMPJNKH)
	{
		DHANAGEHHOM.HOHEFNPLCLH = CHNGIMPJNKH;
		EDCIGNLFJCC = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(CHNGIMPJNKH);
	}

	public static EOICOPLMKAL PBCOECDDLNF(uint GLMHFKJLMDP, uint MIGNINMBJFH, List<uint> FGJIMDMJBCA)
	{
		EOICOPLMKAL eOICOPLMKAL = new EOICOPLMKAL();
		try
		{
			PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(GLMHFKJLMDP);
			if (pCODPEIDJAH == null)
			{
				LoggerHelper.Error($"空的枪表格数据: {GLMHFKJLMDP}");
				LoggerHelper.Error("含有空的枪表格数据!!!换号登录，否则会有各种问题！！！先把这个问题修了，再看后续的BUG");
			}
			eOICOPLMKAL.MJIOEDAMNJH = pCODPEIDJAH;
			eOICOPLMKAL.DHANAGEHHOM = new CEAEFDODDFO();
			eOICOPLMKAL.DHANAGEHHOM.CBLHHMLLKCE = 1u;
			eOICOPLMKAL.DHANAGEHHOM.GEHDGIPELJC = JJIHCAPFEHO.NJGGFEKFFDH(MIGNINMBJFH);
			for (int i = 0; i < 3; i++)
			{
				if (eOICOPLMKAL.DHANAGEHHOM.IPBAKPFEIOL.Count <= i)
				{
					eOICOPLMKAL.DHANAGEHHOM.IPBAKPFEIOL.Add(0u);
				}
				if (i < FGJIMDMJBCA.Count)
				{
					eOICOPLMKAL.DHANAGEHHOM.IPBAKPFEIOL[i] = FGJIMDMJBCA.get_Item(i);
				}
			}
			for (int j = 0; j < 3; j++)
			{
				if (eOICOPLMKAL.DHANAGEHHOM.FMJKKLNJBLA.Count <= j)
				{
					eOICOPLMKAL.DHANAGEHHOM.FMJKKLNJBLA.Add(0u);
				}
				if (j + 3 < FGJIMDMJBCA.Count)
				{
					eOICOPLMKAL.DHANAGEHHOM.FMJKKLNJBLA[j] = FGJIMDMJBCA.get_Item(j + 3);
				}
			}
			for (int k = 0; k < 3; k++)
			{
				if (eOICOPLMKAL.DHANAGEHHOM.FIBMEDLEBAH.Count <= k)
				{
					eOICOPLMKAL.DHANAGEHHOM.FIBMEDLEBAH.Add(0u);
				}
			}
			uint num = pCODPEIDJAH.FBCJAAKEGHB;
			eOICOPLMKAL.DHANAGEHHOM.HOHEFNPLCLH = 0u;
			CEAEFDODDFO.HDOKLJCEFMP.FBMMGAMDBOK fBMMGAMDBOK = new CEAEFDODDFO.HDOKLJCEFMP.FBMMGAMDBOK();
			PBFKEBDAPEC pBFKEBDAPEC = (fBMMGAMDBOK.CNJPLDLMLKO = new PBFKEBDAPEC());
			RepeatedField<KJJMGKGAOAK> repeatedField = new RepeatedField<KJJMGKGAOAK>();
			int num2 = (int)LKPKEOCIFAI.DGINJBPBGEM.GetDataById(num).FOMIPFAAFGC;
			for (int l = 0; l < num2; l++)
			{
				KJJMGKGAOAK kJJMGKGAOAK = new KJJMGKGAOAK();
				kJJMGKGAOAK.BJHIGAPDGBP = (uint)l;
				repeatedField.Add(kJJMGKGAOAK);
			}
			fBMMGAMDBOK.GLDDEPGHLOH.AddRange(repeatedField);
			pBFKEBDAPEC.ABNCCEFKMDP = 1u;
			pBFKEBDAPEC.MCGAGLHLLPG = num;
			pBFKEBDAPEC.CBLHHMLLKCE = 1u;
			eOICOPLMKAL.DHANAGEHHOM.JPDMBBLKAOK = fBMMGAMDBOK;
			eOICOPLMKAL.EDCIGNLFJCC = new CCLIEPEBJPB(eOICOPLMKAL.DHANAGEHHOM.JPDMBBLKAOK);
			CALCBGMAOGP dataById = LKPKEOCIFAI.ILDJINFKIDL.GetDataById(GLMHFKJLMDP);
			if (dataById == null)
			{
				Debug.LogError($"空的枪Template表格数据数据: {GLMHFKJLMDP}");
			}
			eOICOPLMKAL.GHLIIODGLFI = dataById;
			CLHFHGJABNF oCJNBDBKOED = HOMJKCMHFCE.PJCFELKGNKN(GLMHFKJLMDP);
			eOICOPLMKAL.OCJNBDBKOED = oCJNBDBKOED;
			PropertyData dataById2 = LKPKEOCIFAI.HKCMNDLFBLG.GetDataById(pCODPEIDJAH.FOFDDIEMHCJ);
			eOICOPLMKAL.OOCMKFLBDCB = dataById2;
			eOICOPLMKAL.BILNHPINHNF();
			eOICOPLMKAL.OCIFMMLLGIF(Singleton<MAIACLPCDLN>.Instance.ICIEBHFAEHN);
			eOICOPLMKAL.KJFKOMLDANH();
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
		}
		return eOICOPLMKAL;
	}

	[CompilerGenerated]
	internal static bool FPMHLCHFNML(ref List<uint> MGMADPLCEBH, IList<uint> BFODNEJDBMF, IList<uint> MOJCEOKPOOF)
	{
		bool flag = true;
		if (flag)
		{
			bool flag2 = false;
			foreach (uint item in BFODNEJDBMF)
			{
				flag2 |= MGMADPLCEBH.Remove(item);
			}
			if (flag2 && MOJCEOKPOOF.Count != 0)
			{
				MGMADPLCEBH.Add(MOJCEOKPOOF.get_Item(0));
			}
		}
		return flag;
	}

	public bool CKFLHHDEGKC()
	{
		if (DHANAGEHHOM != null && GNJKHHNHNDO != null)
		{
			return GNJKHHNHNDO.HJHIMCMNHJD;
		}
		return false;
	}

	public int PPABBJACPFG(string PAPJDGEPNMB, bool FFOBODMGLFO = true)
	{
		if (FFOBODMGLFO)
		{
			return GFFPOHINLFE(PAPJDGEPNMB);
		}
		DevelopProperty developProperty = PAPJDGEPNMB.FGGNFGFHFCG();
		int num = EMNGFGABKBF(PAPJDGEPNMB);
		int num2 = OEGJEPCBFEE(PAPJDGEPNMB);
		int num3 = MCJFPEAMKBF(PAPJDGEPNMB);
		int num4 = NPCMEKANPEN(PAPJDGEPNMB);
		int num5 = MNFGFOGAECP(PAPJDGEPNMB);
		int num6 = FONICOJICOM(PAPJDGEPNMB);
		int num7 = CKMLGFHCJMH(PAPJDGEPNMB);
		int num8 = IDCFOFEGMJM(PAPJDGEPNMB);
		int num9 = FEOBPLPBGOM(PAPJDGEPNMB);
		int num10 = AECLPIFOEGN(PAPJDGEPNMB);
		int num11 = LLLBBOFHFDG(PAPJDGEPNMB);
		int num12 = GFMath.CeilToInt(num + num2 + num5 + num3 + num4 + num6 + num7 + num8 + num9 + num10 + num11);
		DHBOADAMEPN dataById = LKPKEOCIFAI.JOAPJHAPEFF.GetDataById((long)developProperty);
		if (dataById.OIPKEAMLJCO != 0)
		{
			num12 += PPABBJACPFG((DevelopProperty)dataById.OIPKEAMLJCO);
		}
		return Math.Max(0, num12);
	}

	public double GLBANJBACJC(string LOFOELMBDBM, int DFPCHKLPDKP = 2)
	{
		DevelopProperty aDDHGEFIMJO = LOFOELMBDBM.FGGNFGFHFCG();
		int num = GOOJKACKHMK?.EGCAKKKNNMH(LOFOELMBDBM.FGGNFGFHFCG()) ?? 0;
		int num2 = PPABBJACPFG(LOFOELMBDBM, FFOBODMGLFO: false);
		int num3 = GOOJKACKHMK?.GIFCFGDCLDM(LOFOELMBDBM) ?? 0;
		if (HOMJKCMHFCE.FFGJHANDLLH(aDDHGEFIMJO))
		{
			return num3;
		}
		double value = (double)num + (double)num2 * ((double)num3 / 1000.0);
		return double.Parse(Math.Round(value, DFPCHKLPDKP).ToString("F2"));
	}

	public int NPCMEKANPEN(string LOFOELMBDBM)
	{
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			LoggerHelper.Error("DevelopProperty name is null!");
			return 0;
		}
		if (!LOFOELMBDBM.FOAONKGEGFK(out var EFKLPICPEEE))
		{
			return 0;
		}
		return AICGPHNKEJF(EFKLPICPEEE);
	}

	public string DDMOCHKDFJL(uint CMIJCFHPPEM, uint LHGKAOAFCJL)
	{
		List<uint> list = new List<uint>();
		list.AddRange(DHANAGEHHOM.IPBAKPFEIOL);
		list.AddRange(DHANAGEHHOM.FIBMEDLEBAH);
		if (!list.Contains(LHGKAOAFCJL))
		{
			list.Add(LHGKAOAFCJL);
		}
		EEEDIEHKNPC hEPFGNFKAMD = new EEEDIEHKNPC(KKEKLOFIBOE, list, StageSide.Player1, 0L);
		return JGDNDCLHBNO(CMIJCFHPPEM, null, hEPFGNFKAMD, KKEKLOFIBOE);
	}

	public int PONHAEPLMIH(bool EFHMLPBLBNG = true)
	{
		int num = MIHIKCOOMJK(EFHMLPBLBNG);
		if (EFHMLPBLBNG && num == 0)
		{
			uint num2 = Singleton<JPNCPBHPNLA>.Instance.AGPMGLLMNCA(OMPKIALFHKL);
			if (num2 != 0 && Singleton<JPNCPBHPNLA>.Instance.BPIBNCCDKOJ(num2))
			{
				EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num2);
				num += eOICOPLMKAL.MIHIKCOOMJK(EFHMLPBLBNG);
			}
		}
		return num;
	}

	public void JAPFGJIMLEF()
	{
		KKLAAACDPCL(out OLMGEKNINHE, JNBGDIEACLI: true);
		KKLAAACDPCL(out AEHAKNLFPPL, JNBGDIEACLI: false);
		LHPKOLANOMD();
		HHKNNFPFNDA();
	}

	public EEEDIEHKNPC BCCLFDEEDJE(uint CMIJCFHPPEM)
	{
		uint value = 0u;
		if (!HBJALGHKPPL.TryGetValue(OMPKIALFHKL, out var value2))
		{
			value2 = new Dictionary<uint, uint>();
			HBJALGHKPPL.Add(OMPKIALFHKL, value2);
		}
		if (!value2.TryGetValue(CMIJCFHPPEM, out value))
		{
			foreach (uint item in LKPKEOCIFAI.NCDFMABLNEI.GetDataById(ABJMLBBDLJF).BJHIGAPDGBP)
			{
				if (LKPKEOCIFAI.FGIBHMGMGCN.GetDataById(item).DOBLPHAOLEE.Contains(CMIJCFHPPEM))
				{
					value = item;
					value2.Add(CMIJCFHPPEM, value);
					break;
				}
			}
		}
		if (value == 0)
		{
			return null;
		}
		List<uint> list = new List<uint>();
		if (DHANAGEHHOM != null)
		{
			list.AddRange(DHANAGEHHOM.IPBAKPFEIOL);
			list.AddRange(DHANAGEHHOM.FIBMEDLEBAH);
		}
		return new EEEDIEHKNPC(value, list, StageSide.Player1, 0L);
	}

	public static string JGDNDCLHBNO(uint CMIJCFHPPEM, string AHNGDJFGGCL = null, EEEDIEHKNPC HEPFGNFKAMD = null, uint LNEABCGEHLO = 0u, int FHHHHHIMABG = 0)
	{
		HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(CMIJCFHPPEM);
		if (dataById == null)
		{
			return null;
		}
		HEPFGNFKAMD = HEPFGNFKAMD ?? new EEEDIEHKNPC(0u, null, StageSide.Player1, 0L, FHHHHHIMABG);
		List<EEEDIEHKNPC.BuffDetailInfo> list = EMDELMPLBIE(CMIJCFHPPEM, HEPFGNFKAMD);
		string format = "<keyword={1}>{0}</keyword>";
		List<string> list2 = new List<string>();
		foreach (EEEDIEHKNPC.BuffDetailInfo item in list)
		{
			string arg = Convert.ToBase64String(CIGNDCKJLMF.EEILOPOLBKL(item));
			list2.Add(string.Format(format, item.Name, arg));
		}
		if (AHNGDJFGGCL == null)
		{
			AHNGDJFGGCL = JPKBLHJDOAI.MEKONCAOKFG(dataById.AOGICOKKCMM(new HOOKCBGHHLC.EFINDNGGCDC(0, (int)JJIHCAPFEHO.NJGGFEKFFDH(LNEABCGEHLO))));
		}
		string result = "";
		try
		{
			string format2 = AHNGDJFGGCL;
			object[] args = list2.ToArray();
			result = string.Format(format2, args);
		}
		catch (Exception value)
		{
			Debug.LogError($"策划测试用:出错SkillId: {CMIJCFHPPEM} descStr {AHNGDJFGGCL} result长度 {list2.Count}");
			Console.WriteLine(value);
		}
		return result;
	}

	public int MNFGFOGAECP(string LOFOELMBDBM, bool GFFCHNPBJLJ = true)
	{
		return GOOJKACKHMK?.AIJJMFELFJM(LOFOELMBDBM, GFFCHNPBJLJ) ?? 0;
	}

	public int FDPKDKHNCGL(string PAPJDGEPNMB)
	{
		DevelopProperty aDDHGEFIMJO = PAPJDGEPNMB.FGGNFGFHFCG();
		int num = OEGJEPCBFEE(PAPJDGEPNMB);
		int num2 = PPABBJACPFG(PAPJDGEPNMB, FFOBODMGLFO: false);
		int num3 = OLJAOBPNKHO(PAPJDGEPNMB);
		if (HOMJKCMHFCE.FFGJHANDLLH(aDDHGEFIMJO))
		{
			return num3;
		}
		return num + GFMath.CeilToInt((float)num2 * ((float)num3 / 1000f));
	}

	public void GPKABFLEGDK()
	{
		if (Singleton<CBKFICBBIIB>.Instance.BCCCNDPPDIA)
		{
			HALJHAMNNMJ = Singleton<CBKFICBBIIB>.Instance.HALJHAMNNMJ;
		}
		else
		{
			HALJHAMNNMJ = 0u;
		}
	}

	public void BLOJHAHFPEI(uint CCHKHABFNNM)
	{
		MJIOEDAMNJH = HOMJKCMHFCE.JCJLGIDCOMG(CCHKHABFNNM);
		GHLIIODGLFI = LKPKEOCIFAI.ILDJINFKIDL.GetDataById(CCHKHABFNNM);
		OCJNBDBKOED = HOMJKCMHFCE.PJCFELKGNKN(CCHKHABFNNM);
		if (MJIOEDAMNJH == null)
		{
			Debug.LogError("空的枪表格数据: " + CCHKHABFNNM);
			Debug.LogError("含有空的枪表格数据!!!换号登录，否则会有各种问题！！！先把这个问题修了，再看后续的BUG");
		}
		if (GHLIIODGLFI == null)
		{
			Debug.LogError("空的枪Template表格数据数据: " + CCHKHABFNNM);
		}
		OOCMKFLBDCB = LKPKEOCIFAI.HKCMNDLFBLG.GetDataById(GOPBIHCCKAD.FOFDDIEMHCJ);
	}

	public double JIIKBAPOIFN(string PAPJDGEPNMB, int DFPCHKLPDKP = 2)
	{
		DevelopProperty aDDHGEFIMJO = PAPJDGEPNMB.FGGNFGFHFCG();
		int num = CKMLGFHCJMH(PAPJDGEPNMB);
		int num2 = PPABBJACPFG(PAPJDGEPNMB, FFOBODMGLFO: false);
		int num3 = LAJLGCGFELC(PAPJDGEPNMB);
		if (HOMJKCMHFCE.FFGJHANDLLH(aDDHGEFIMJO))
		{
			return num3;
		}
		double value = (float)num + (float)num2 * ((float)num3 / 1000f);
		return double.Parse(Math.Round(value, DFPCHKLPDKP).ToString("F2"));
	}

	public int FEOBPLPBGOM(string PAPJDGEPNMB)
	{
		return PAPJDGEPNMB.FGGNFGFHFCG() switch
		{
			DevelopProperty.None => (int)(DKNLBJLDEBP?.ACIDIDMFOPP() ?? 0), 
			DevelopProperty.Pow => (int)(DKNLBJLDEBP?.IEEJHGJENCK ?? 0), 
			DevelopProperty.MaxHp => (int)(DKNLBJLDEBP?.BNOFCKIMCJC ?? 0), 
			DevelopProperty.ShieldArmor => (int)(DKNLBJLDEBP?.LAPBEBDGPHM ?? 0), 
			_ => 0, 
		};
	}

	private static void OOLCPMKFNDC(RepeatedField<uint> FBKEOILLGCB, ref CEAEFDODDFO DHANAGEHHOM)
	{
		foreach (uint item in FBKEOILLGCB)
		{
			MGLKIEKFGIE dataById = LKPKEOCIFAI.LCONOMEHDLD.GetDataById(item, ignoreEmpty: true);
			uint num = ((dataById != null && dataById.MEHKCJEJPLI?.Length > 0) ? dataById.MEHKCJEJPLI[0] : 0u);
			uint num2 = 0u;
			JALGLMNONBI jALGLMNONBI = JALGLMNONBI.Init;
			if (num != 0)
			{
				jALGLMNONBI = (JALGLMNONBI)LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(num).KJIHEGPIOPH;
			}
			else
			{
				IEPGDGCJACI dataById2 = LKPKEOCIFAI.NLAODJBMLNK.GetDataById(item, ignoreEmpty: true);
				if (dataById2 == null)
				{
					LoggerHelper.Error($"通过技能id:{item}查找不到对应的talentId");
				}
				num = dataById2?.JFIFEFPEBFB ?? 0;
				num2 = dataById2?.JJDBINEHHEK ?? 0;
				jALGLMNONBI = JALGLMNONBI.Sp;
			}
			switch (jALGLMNONBI)
			{
			case JALGLMNONBI.Sp:
				DHANAGEHHOM.FMJKKLNJBLA.Add(num);
				DHANAGEHHOM.LPFHIBEHGEA = ((num2 > DHANAGEHHOM.LPFHIBEHGEA) ? num2 : DHANAGEHHOM.LPFHIBEHGEA);
				break;
			case JALGLMNONBI.Private:
				DHANAGEHHOM.IPBAKPFEIOL.Add(num);
				break;
			case JALGLMNONBI.Public:
				DHANAGEHHOM.FIBMEDLEBAH.Add(num);
				DHANAGEHHOM.MICIAEFKDCO.Add(0uL);
				break;
			case JALGLMNONBI.Love:
				DHANAGEHHOM.NEBNEDNGIJN.Add(num);
				DHANAGEHHOM.LMKMLHHMKJL.Add(0uL);
				break;
			}
		}
		uint gLMHFKJLMDP = DHANAGEHHOM.BJHIGAPDGBP;
		uint num3 = IJNGNNBCAON.FHLGKOHFGIG(gLMHFKJLMDP);
		RepeatedField<uint> repeatedField = DHANAGEHHOM.FIBMEDLEBAH;
		if (repeatedField.Count < num3)
		{
			while (repeatedField.Count < num3)
			{
				repeatedField.Add(0u);
				DHANAGEHHOM.MICIAEFKDCO.Add(0uL);
			}
		}
		uint num4 = IJNGNNBCAON.CJIPPFFLPJI(gLMHFKJLMDP);
		RepeatedField<uint> repeatedField2 = DHANAGEHHOM.FMJKKLNJBLA;
		if (repeatedField2.Count < num4)
		{
			while (repeatedField2.Count < num4)
			{
				repeatedField2.Add(0u);
			}
		}
		uint num5 = IJNGNNBCAON.DNALLICIIMN(gLMHFKJLMDP);
		RepeatedField<uint> repeatedField3 = DHANAGEHHOM.IPBAKPFEIOL;
		if (repeatedField3.Count < num5)
		{
			while (repeatedField3.Count < num5)
			{
				repeatedField3.Add(0u);
			}
		}
		uint num6 = IJNGNNBCAON.DBNMCIINBBO(gLMHFKJLMDP);
		RepeatedField<uint> repeatedField4 = DHANAGEHHOM.NEBNEDNGIJN;
		if (repeatedField4.Count < num6)
		{
			while (repeatedField4.Count < num6)
			{
				DHANAGEHHOM.NEBNEDNGIJN.Add(0u);
				DHANAGEHHOM.LMKMLHHMKJL.Add(0uL);
			}
		}
	}

	public unsafe void KPJMPKBBDDP(uint NLCJHAFHLMG)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (short)(*(int*)(nint)/*Error near IL_0003: Stack underflow*/);
		/*Error near IL_0004: stloc 1 (out-of-bounds)*/;
		/*Error near IL_0005: Invalid branch target*/;
	}

	public int LAJLGCGFELC(string LOFOELMBDBM)
	{
		DevelopProperty pAPJDGEPNMB = DHCBOKOAOOE.ONEGOLPDFIB(LOFOELMBDBM);
		int num = 0;
		if (PKLJKBOAJFE != 0)
		{
			num += DHCBOKOAOOE.DBCGCFFKLEO(PKLJKBOAJFE, pAPJDGEPNMB);
		}
		return num;
	}

	public int GFFPOHINLFE(string PAPJDGEPNMB)
	{
		DevelopProperty developProperty = PAPJDGEPNMB.FGGNFGFHFCG();
		int num = 0;
		int num2 = NHGMCPFEDDG(PAPJDGEPNMB);
		int num3 = OLJAOBPNKHO(PAPJDGEPNMB);
		int num4 = JBNODCAIOMJ(PAPJDGEPNMB);
		int num5 = DCCDNKGNOIJ(PAPJDGEPNMB);
		int num6 = BEADGDEAFPM(PAPJDGEPNMB);
		int num7 = CDLMNFNJMLL(PAPJDGEPNMB);
		int num8 = LAJLGCGFELC(PAPJDGEPNMB);
		int num9 = IJFKJADKNMF(PAPJDGEPNMB);
		int num10 = JGDIIDIGJPP(PAPJDGEPNMB);
		int num11 = KGBNDOJLJPJ(PAPJDGEPNMB);
		num = GFMath.CeilToInt(num2 + num3 + num4 + num5 + num6 + num7 + num8 + num9 + num10 + num11);
		if (HOMJKCMHFCE.FFGJHANDLLH(developProperty))
		{
			return num;
		}
		int num12 = EMNGFGABKBF(PAPJDGEPNMB);
		int num13 = OEGJEPCBFEE(PAPJDGEPNMB);
		int num14 = MCJFPEAMKBF(PAPJDGEPNMB);
		int num15 = NPCMEKANPEN(PAPJDGEPNMB);
		int num16 = MNFGFOGAECP(PAPJDGEPNMB);
		int num17 = FONICOJICOM(PAPJDGEPNMB);
		int num18 = CKMLGFHCJMH(PAPJDGEPNMB);
		int num19 = IDCFOFEGMJM(PAPJDGEPNMB);
		int num20 = FEOBPLPBGOM(PAPJDGEPNMB);
		int num21 = AECLPIFOEGN(PAPJDGEPNMB);
		int num22 = LLLBBOFHFDG(PAPJDGEPNMB);
		int num23 = GFMath.CeilToInt((float)GFMath.CeilToInt(num12 + num13 + num16 + num14 + num15 + num17 + num18 + num19 + num20 + num21 + num22) * (1f + (float)num / 1000f));
		num23 += NBDALDHOBCH(PAPJDGEPNMB);
		DHBOADAMEPN dataById = LKPKEOCIFAI.JOAPJHAPEFF.GetDataById((long)developProperty);
		if (dataById.OIPKEAMLJCO != 0)
		{
			num23 += GFFPOHINLFE(((DevelopProperty)dataById.OIPKEAMLJCO).OCIGKCMKFJN());
		}
		return Math.Max(0, num23);
	}

	public int GPFHFJHECAP(string PAPJDGEPNMB, int JJDBINEHHEK)
	{
		int result = 0;
		if (string.IsNullOrEmpty(PAPJDGEPNMB))
		{
			return 0;
		}
		if (PAPJDGEPNMB.FOAONKGEGFK(out var EFKLPICPEEE))
		{
			result = KJPIAEMBNHH.FFIDHACCMIF((int)IHCHOJFOAAJ, JJDBINEHHEK, EFKLPICPEEE);
		}
		return result;
	}

	public bool FEJOJPBJBDC(uint DFAPJMAHEKF)
	{
		if (BKNGDPLPPCJ.FEAMHEABEDL(DFAPJMAHEKF))
		{
			bool flag = false;
			foreach (uint item in CBCDDJHNDOK)
			{
				if (item / 100 == DFAPJMAHEKF / 100)
				{
					flag = true;
					if (DFAPJMAHEKF >= item)
					{
						return true;
					}
				}
			}
			return !flag;
		}
		foreach (uint item2 in AEHAKNLFPPL)
		{
			if (item2 / 100 == DFAPJMAHEKF / 100 && DFAPJMAHEKF >= item2)
			{
				return true;
			}
		}
		return false;
	}

	public int JDEEKEHDEKM()
	{
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.GunClassUpdate))
		{
			return 0;
		}
		if (LLAAIHEOMDD == BAIDNFJACHE)
		{
			return 0;
		}
		uint num = MFEDIPDEJIO * 100 + LLAAIHEOMDD + 2;
		uint num2 = LKPKEOCIFAI.FGIBHMGMGCN.GetDataById(num).KLPGOPFMEAN;
		if (Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(GOPBIHCCKAD.NHLFKPJDCCJ, MDNIILLFDAD: false, 0L) < num2 || num2 == 0)
		{
			return 0;
		}
		return 1;
	}

	public HOOKCBGHHLC EAIOBPAIJHJ(uint IHCHOJFOAAJ, uint MGGLMBMIOLE)
	{
		long num = ECBELBBALGC(IHCHOJFOAAJ, MGGLMBMIOLE).AFOODPIFHKD[0];
		HOOKCBGHHLC hOOKCBGHHLC = LKPKEOCIFAI.FHDAGNCLMFK(num);
		if (hOOKCBGHHLC == null)
		{
			LoggerHelper.Error("未知的技能id：" + num);
		}
		return hOOKCBGHHLC;
	}

	public int BPFDPPBPPJO(string PAPJDGEPNMB, int JJDBINEHHEK)
	{
		int num = GPFHFJHECAP(PAPJDGEPNMB, JJDBINEHHEK);
		int num2 = GOOJKACKHMK.DCAFDCDJAIG(PAPJDGEPNMB, (int)GOOJKACKHMK.CBLHHMLLKCE);
		int num3 = MCJFPEAMKBF(PAPJDGEPNMB);
		int val = GFMath.CeilToInt(num + num2 + num3);
		return Math.Max(0, val);
	}

	public void JBJDOJKKFHL(bool LBOHAHPMCJI = true)
	{
		if (LBOHAHPMCJI)
		{
			Singleton<JPNCPBHPNLA>.Instance.CPNCBLNIBIJ();
		}
		KMPPEKBICHL = 0;
	}

	public int BEADGDEAFPM(string LOFOELMBDBM, bool GFFCHNPBJLJ = true)
	{
		DevelopProperty developProperty = HOMJKCMHFCE.NJFDELLOGCM(LOFOELMBDBM);
		if (developProperty == DevelopProperty.None)
		{
			return 0;
		}
		return GOOJKACKHMK?.AIJJMFELFJM(developProperty, GFFCHNPBJLJ) ?? 0;
	}

	public static EOICOPLMKAL HDKOLHJFODF(JABKANNGELA HPAIIEKCBNN)
	{
		EOICOPLMKAL eOICOPLMKAL = new EOICOPLMKAL();
		uint num = HPAIIEKCBNN.OMPKIALFHKL;
		PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(num);
		if (pCODPEIDJAH == null)
		{
			LoggerHelper.Error($"空的枪表格数据: {num}");
			LoggerHelper.Error("含有空的枪表格数据!!!换号登录，否则会有各种问题！！！先把这个问题修了，再看后续的BUG");
		}
		eOICOPLMKAL.MJIOEDAMNJH = pCODPEIDJAH;
		CEAEFDODDFO cEAEFDODDFO = (eOICOPLMKAL.DHANAGEHHOM = LNJAOOBOCCM(HPAIIEKCBNN));
		eOICOPLMKAL.EDCIGNLFJCC = new CCLIEPEBJPB(cEAEFDODDFO.JPDMBBLKAOK);
		eOICOPLMKAL.EDCIGNLFJCC.KOPEKKOAHAD = HPAIIEKCBNN.OMPKIALFHKL;
		CALCBGMAOGP dataById = LKPKEOCIFAI.ILDJINFKIDL.GetDataById(num);
		if (dataById == null)
		{
			Debug.LogError($"空的枪Template表格数据数据: {num}");
		}
		eOICOPLMKAL.GHLIIODGLFI = dataById;
		CLHFHGJABNF oCJNBDBKOED = HOMJKCMHFCE.PJCFELKGNKN(num);
		eOICOPLMKAL.OCJNBDBKOED = oCJNBDBKOED;
		PropertyData dataById2 = LKPKEOCIFAI.HKCMNDLFBLG.GetDataById(pCODPEIDJAH.FOFDDIEMHCJ);
		eOICOPLMKAL.OOCMKFLBDCB = dataById2;
		OOEDOMCFFAM oOEDOMCFFAM = HOMJKCMHFCE.IOBCAFADCGJ(cEAEFDODDFO.LMDNLBCMGBO);
		if (oOEDOMCFFAM != null)
		{
			eOICOPLMKAL.MBBPEFCLGGF = oOEDOMCFFAM.DHHOFLAJEIH;
		}
		else
		{
			LoggerHelper.Error($"找不到制服数据！ costum id = {cEAEFDODDFO.LMDNLBCMGBO}");
		}
		eOICOPLMKAL.BILNHPINHNF();
		eOICOPLMKAL.OCIFMMLLGIF(Singleton<MAIACLPCDLN>.Instance.ICIEBHFAEHN);
		eOICOPLMKAL.KJFKOMLDANH();
		if (HPAIIEKCBNN.DKNLBJLDEBP != null)
		{
			eOICOPLMKAL.DKNLBJLDEBP = DKNLBJLDEBP.CFNAOEAFCEB(HPAIIEKCBNN.DKNLBJLDEBP);
		}
		return eOICOPLMKAL;
	}

	public bool LFGAFNDPIEP()
	{
		if (DHANAGEHHOM != null && GNJKHHNHNDO != null)
		{
			return GNJKHHNHNDO.IKFEJIEOGIP >= LKPKEOCIFAI.EKOLJCJLCJM.NNGJKGLBDDL;
		}
		return false;
	}

	private List<uint> FHMDMEONBPO()
	{
		List<uint> list = new List<uint>();
		for (int i = 0; i < OCKHIGMCDLE; i++)
		{
			EBOKHIFNPPP dataById = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(i + 1);
			if (dataById != null && dataById.FKHILEHKBOL != 0)
			{
				uint item = dataById.FKHILEHKBOL + OMPKIALFHKL * 10;
				list.Add(item);
			}
		}
		return list;
	}

	public int ICCAINALIOJ(string PAPJDGEPNMB)
	{
		DevelopProperty aDDHGEFIMJO = PAPJDGEPNMB.FGGNFGFHFCG();
		int num = MCJFPEAMKBF(PAPJDGEPNMB);
		int num2 = PPABBJACPFG(PAPJDGEPNMB, FFOBODMGLFO: false);
		int num3 = JBNODCAIOMJ(PAPJDGEPNMB) + NPCMEKANPEN(PAPJDGEPNMB);
		if (HOMJKCMHFCE.FFGJHANDLLH(aDDHGEFIMJO))
		{
			return num3;
		}
		return num + GFMath.CeilToInt((float)num2 * ((float)num3 / 1000f));
	}

	public void MCGCJJOGBIO(uint GOLBJICPKEE)
	{
		FNOGFDGBOBN = true;
		HHBDKMMJLOC = DHANAGEHHOM.LDGIGHCJCIM;
		DHANAGEHHOM.LDGIGHCJCIM = GOLBJICPKEE;
		PKBKGFGNFBL(DHANAGEHHOM);
	}

	public bool FDHPJIIIGOO()
	{
		if (AFJBHENALFN)
		{
			return false;
		}
		return Singleton<JPNCPBHPNLA>.Instance.AEHJFOBNOHA(GOPBIHCCKAD.BJHIGAPDGBP, GOOJKACKHMK.CMJCEJMNODO, OEKIKHICBGH: false);
	}

	public int IAAJAGNGFAG(DevelopProperty ADDHGEFIMJO)
	{
		if (DHANAGEHHOM == null)
		{
			return 0;
		}
		int num = 0;
		List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		Singleton<IPOOJMGOLIE>.Instance.KCMHOKAIIHA(DHANAGEHHOM, list);
		if (list != null)
		{
			foreach (uint item in list)
			{
				num += DHCBOKOAOOE.DBCGCFFKLEO(item, ADDHGEFIMJO);
			}
		}
		uint num2 = Singleton<IPOOJMGOLIE>.Instance.NHGIEOEPDCM(DHANAGEHHOM);
		if (num2 != 0)
		{
			num += DHCBOKOAOOE.DBCGCFFKLEO(num2, ADDHGEFIMJO);
		}
		global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
		return num;
	}

	public int NBDALDHOBCH(string PAPJDGEPNMB)
	{
		if (DHANAGEHHOM == null)
		{
			return 0;
		}
		List<PropertyData> list = new List<PropertyData>();
		List<MLHMJKAIMIH> list2 = LKPKEOCIFAI.GKAMLPIDIHB.GetList();
		bool flag = EHNCEAEADKO != null;
		foreach (MLHMJKAIMIH item in list2)
		{
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(item.BJHIGAPDGBP);
			if (flag)
			{
				if (EHNCEAEADKO.Contains(item.BJHIGAPDGBP))
				{
					list.Add(LKPKEOCIFAI.HKCMNDLFBLG.GetDataById(item.NNIDHDKGFFG));
				}
			}
			else if (oJKLJBHFLLF.IGAHIEELFOG > 0)
			{
				list.Add(LKPKEOCIFAI.HKCMNDLFBLG.GetDataById(item.NNIDHDKGFFG));
			}
		}
		int num = 0;
		switch (PAPJDGEPNMB.FGGNFGFHFCG())
		{
		case DevelopProperty.Pow:
			foreach (PropertyData item2 in list)
			{
				num += item2.all_add_pow;
			}
			break;
		case DevelopProperty.MaxHp:
			foreach (PropertyData item3 in list)
			{
				num += item3.all_add_max_hp;
			}
			break;
		case DevelopProperty.ShieldArmor:
			foreach (PropertyData item4 in list)
			{
				num += item4.all_add_shield_armor;
			}
			break;
		}
		return num;
	}

	public void OCIFMMLLGIF(uint MDAAMANINBM)
	{
		BBKPEHMALGK = MDAAMANINBM;
		if (BBKPEHMALGK != 0)
		{
			AEEJHNPJICI = LKPKEOCIFAI.MLHEFHLGCJD.GetDataById(BBKPEHMALGK);
		}
	}

	public double OPFDDMJLHHH(string PAPJDGEPNMB, int DFPCHKLPDKP = 2)
	{
		DevelopProperty aDDHGEFIMJO = PAPJDGEPNMB.FGGNFGFHFCG();
		int num = FONICOJICOM(PAPJDGEPNMB);
		int num2 = PPABBJACPFG(PAPJDGEPNMB, FFOBODMGLFO: false);
		int num3 = CDLMNFNJMLL(PAPJDGEPNMB);
		if (HOMJKCMHFCE.FFGJHANDLLH(aDDHGEFIMJO))
		{
			return num3;
		}
		double value = (float)num + (float)num2 * ((float)num3 / 1000f);
		return double.Parse(Math.Round(value, DFPCHKLPDKP).ToString("F2"));
	}

	private static CEAEFDODDFO FICHKCGLLOA(PCODPEIDJAH KHPNDKKKENF, uint MPFHHMDJHBO = 0u)
	{
		uint num = KHPNDKKKENF.IHCHOJFOAAJ;
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
		if (eOICOPLMKAL == null)
		{
			eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.JDDCMJIBDFD(num);
		}
		CEAEFDODDFO cEAEFDODDFO = ((eOICOPLMKAL?.DHANAGEHHOM != null) ? new CEAEFDODDFO(eOICOPLMKAL.DHANAGEHHOM) : new CEAEFDODDFO());
		if (cEAEFDODDFO.BJHIGAPDGBP == 0)
		{
			cEAEFDODDFO.BJHIGAPDGBP = num;
		}
		if (cEAEFDODDFO.CBLHHMLLKCE == 0)
		{
			cEAEFDODDFO.CBLHHMLLKCE = 1u;
		}
		if (cEAEFDODDFO.GEHDGIPELJC == 0)
		{
			cEAEFDODDFO.GEHDGIPELJC = KHPNDKKKENF.JCNMFBDICCF;
		}
		if (cEAEFDODDFO.LMDNLBCMGBO == 0)
		{
			cEAEFDODDFO.LMDNLBCMGBO = KHPNDKKKENF.OKKOOLHAJIJ;
		}
		if (cEAEFDODDFO.PMLLHAMHPFL == 0)
		{
			cEAEFDODDFO.PMLLHAMHPFL = KHPNDKKKENF.JCNMFBDICCF;
		}
		cEAEFDODDFO.MICIAEFKDCO.Clear();
		for (int i = 0; i < cEAEFDODDFO.FIBMEDLEBAH.Count; i++)
		{
			cEAEFDODDFO.FIBMEDLEBAH[i] = 0u;
		}
		for (int j = 0; j < cEAEFDODDFO.FMJKKLNJBLA.Count; j++)
		{
			cEAEFDODDFO.FMJKKLNJBLA[j] = 0u;
		}
		for (int k = 0; k < cEAEFDODDFO.IPBAKPFEIOL.Count; k++)
		{
			cEAEFDODDFO.IPBAKPFEIOL[k] = 0u;
		}
		uint num2 = KHPNDKKKENF.FBCJAAKEGHB;
		cEAEFDODDFO.HOHEFNPLCLH = 0u;
		CEAEFDODDFO.HDOKLJCEFMP.FBMMGAMDBOK fBMMGAMDBOK = new CEAEFDODDFO.HDOKLJCEFMP.FBMMGAMDBOK();
		PBFKEBDAPEC pBFKEBDAPEC = (fBMMGAMDBOK.CNJPLDLMLKO = new PBFKEBDAPEC());
		RepeatedField<KJJMGKGAOAK> repeatedField = new RepeatedField<KJJMGKGAOAK>();
		int num3 = (int)LKPKEOCIFAI.DGINJBPBGEM.GetDataById(num2).FOMIPFAAFGC;
		for (int l = 0; l < num3; l++)
		{
			KJJMGKGAOAK kJJMGKGAOAK = new KJJMGKGAOAK();
			kJJMGKGAOAK.BJHIGAPDGBP = (uint)l;
			repeatedField.Add(kJJMGKGAOAK);
		}
		DKNLBJLDEBP dKNLBJLDEBP = eOICOPLMKAL?.DKNLBJLDEBP;
		if (dKNLBJLDEBP != null)
		{
			FFEFCPKIPME fFEFCPKIPME = new FFEFCPKIPME();
			fFEFCPKIPME.CMPPNBJHLLP = dKNLBJLDEBP.PMIPILNEJPJ;
			for (int m = 0; m < DKNLBJLDEBP.LNBMLOJGDML; m++)
			{
				fFEFCPKIPME.DKDMEJBBMDG.Add(0uL);
			}
			fFEFCPKIPME.FMKFMEAFALO = dKNLBJLDEBP.FMKFMEAFALO;
			cEAEFDODDFO.ENEBFIJHPAE.Clear();
			cEAEFDODDFO.ENEBFIJHPAE.Add(fFEFCPKIPME);
		}
		fBMMGAMDBOK.GLDDEPGHLOH.AddRange(repeatedField);
		pBFKEBDAPEC.ABNCCEFKMDP = 1u;
		pBFKEBDAPEC.MCGAGLHLLPG = num2;
		pBFKEBDAPEC.CBLHHMLLKCE = 1u;
		cEAEFDODDFO.JPDMBBLKAOK = fBMMGAMDBOK;
		return cEAEFDODDFO;
	}

	public void OLHGCOAIJDH(uint NLCJHAFHLMG)
	{
		BHPPBAAOGMK = NLCJHAFHLMG;
		if (NLCJHAFHLMG == 0)
		{
			BEJIKOBJLAP = LMABCNEDGMP;
			return;
		}
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(NLCJHAFHLMG);
		BEJIKOBJLAP = dataById.MMLHFJHBGHG;
	}

	public int KBJPAALKACI()
	{
		int num = Singleton<KOBBPNOHLFJ>.Instance.DELHDAAOGJI(HOHEFNPLCLH, OMPKIALFHKL);
		int num2 = 0;
		if (GOOJKACKHMK != null)
		{
			num2 = GOOJKACKHMK.INEPFMGLALK();
		}
		return num + num2;
	}

	public int LIICKMIAAHB()
	{
		if (!Singleton<KDNAIFILDIH>.Instance.CKDGJMKGPNL(OMPKIALFHKL))
		{
			return 0;
		}
		return 1;
	}

	public int PMEIFOANBLD(string LOFOELMBDBM)
	{
		if (PBJHEIAPHJL == null || !PBJHEIAPHJL.ContainsKey(LOFOELMBDBM))
		{
			return 0;
		}
		return PBJHEIAPHJL.get_Item(LOFOELMBDBM);
	}

	public int IJFKJADKNMF(string PAPJDGEPNMB)
	{
		int result = 0;
		if (DHANAGEHHOM != null && DHANAGEHHOM.LBPJFICJPJO == MEIMFDABNLB.None)
		{
			DevelopProperty aDDHGEFIMJO = DHCBOKOAOOE.ONEGOLPDFIB(DCPCDICHGDB.KDOFGHLOOCC.ToLower() + "_" + PAPJDGEPNMB);
			result = JGBCACJPGAJ(aDDHGEFIMJO);
		}
		return result;
	}

	public List<uint> FFLLGJCCHOO(uint CMIJCFHPPEM)
	{
		List<uint> list = new List<uint>();
		foreach (uint item in OKGFFDBFBKB)
		{
			if (item / 100 == CMIJCFHPPEM / 100)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public int AFKFDHMCLKL(string PAPJDGEPNMB)
	{
		DevelopProperty aDDHGEFIMJO = PAPJDGEPNMB.FGGNFGFHFCG();
		int num = EMNGFGABKBF(PAPJDGEPNMB);
		int num2 = PPABBJACPFG(PAPJDGEPNMB, FFOBODMGLFO: false);
		int num3 = NHGMCPFEDDG(PAPJDGEPNMB);
		if (HOMJKCMHFCE.FFGJHANDLLH(aDDHGEFIMJO))
		{
			return num3;
		}
		return num + GFMath.CeilToInt((float)num2 * ((float)num3 / 1000f));
	}

	public int AECLPIFOEGN(string LOFOELMBDBM)
	{
		int num = 0;
		for (int i = 0; i <= 7; i++)
		{
			FJEPCMPIFJH fJEPCMPIFJH = HOALGCOJFGI(i);
			if (fJEPCMPIFJH != null)
			{
				num += DHCBOKOAOOE.ILBMMLIJCGI(fJEPCMPIFJH.FOFDDIEMHCJ, LOFOELMBDBM);
			}
		}
		return num;
	}

	public EOICOPLMKAL PKBKGFGNFBL(CEAEFDODDFO AHIMLLJCLLP, bool FLFEPEIKMCB = false)
	{
		DHANAGEHHOM = AHIMLLJCLLP;
		if (MJIOEDAMNJH == null)
		{
			BLOJHAHFPEI((uint)ABJMLBBDLJF);
			BILNHPINHNF();
		}
		if (DHANAGEHHOM.LMDNLBCMGBO == 0)
		{
			CBGECLFFMLH = LKPKEOCIFAI.BLIPAEEMCPF(MJIOEDAMNJH.DGPPOOEPCPP);
			MBBPEFCLGGF = CBGECLFFMLH.DMNKAJIIKHO;
		}
		else
		{
			OOEDOMCFFAM oOEDOMCFFAM = HOMJKCMHFCE.IOBCAFADCGJ(DHANAGEHHOM.LMDNLBCMGBO);
			if (oOEDOMCFFAM != null)
			{
				MBBPEFCLGGF = oOEDOMCFFAM.DHHOFLAJEIH;
			}
			else
			{
				LoggerHelper.Error("找不到制服数据！ costum id = " + DHANAGEHHOM.LMDNLBCMGBO);
			}
		}
		if (DHANAGEHHOM.JPDMBBLKAOK != null)
		{
			EDCIGNLFJCC = new CCLIEPEBJPB(DHANAGEHHOM.JPDMBBLKAOK);
			BBKPEHMALGK = DHANAGEHHOM.JPDMBBLKAOK.ICIEBHFAEHN;
			if (BBKPEHMALGK != 0)
			{
				AEEJHNPJICI = LKPKEOCIFAI.MLHEFHLGCJD.GetDataById(BBKPEHMALGK);
			}
			EHNCEAEADKO = DHANAGEHHOM.JPDMBBLKAOK.MEKILAIFELI;
		}
		JKEABADGLAF = AHIMLLJCLLP.GNJKHHNHNDO;
		JFCJJOCOLOD = DHANAGEHHOM.JPDMBBLKAOK != null;
		return KJFKOMLDANH();
	}

	public void PIIIILFOBAM(uint HNPMAKOFEGO)
	{
		ELDEJPJCNJA.GBBNMGLJJOP(HNPMAKOFEGO);
	}

	public uint LPLECHGMALC(int HIBJHKBGELE)
	{
		if (DHANAGEHHOM == null)
		{
			return 0u;
		}
		return (uint)((DHANAGEHHOM.PKNGOHMNAHM >> HIBJHKBGELE * 8) & 0xFF);
	}

	public void BCFBMJAAEDE()
	{
		IHIJPLFHJGK = new List<uint>();
		if (DHANAGEHHOM == null)
		{
			return;
		}
		MBEIEKLCEJE dataById = LKPKEOCIFAI.NCDFMABLNEI.GetDataById(MFEDIPDEJIO);
		if (dataById == null)
		{
			return;
		}
		int num = (int)DHANAGEHHOM.GEHDGIPELJC;
		if (num < 0 || num >= dataById.BJHIGAPDGBP.Count)
		{
			return;
		}
		INANBOKMMBD dataById2 = LKPKEOCIFAI.FGIBHMGMGCN.GetDataById(dataById.BJHIGAPDGBP[num]);
		if (dataById2 == null)
		{
			return;
		}
		foreach (uint item in dataById2.FPONAHCDOLJ)
		{
			IHIJPLFHJGK.Add(item);
		}
	}

	public void GIENHLDGGNP()
	{
		DHANAGEHHOM.LHNPJIGPEJM = true;
	}

	public LKPNLJGDFAE ECBELBBALGC(uint IHCHOJFOAAJ, uint MGGLMBMIOLE)
	{
		return LKPKEOCIFAI.DHEFIGIJJIA.GetDataById(IHCHOJFOAAJ + MGGLMBMIOLE);
	}

	public int IDCFOFEGMJM(string PAPJDGEPNMB)
	{
		int result = 0;
		if (DHANAGEHHOM != null && DHANAGEHHOM.LBPJFICJPJO == MEIMFDABNLB.None)
		{
			string text = DCPCDICHGDB.KDOFGHLOOCC.ToLower();
			text = text + "_" + PAPJDGEPNMB;
			result = EDAFLPPPNCF(text);
		}
		return result;
	}

	public IReadOnlyCollection<uint> KJGNOBCAPLE()
	{
		return Singleton<IPOOJMGOLIE>.Instance.MBJDAAGONPL(OMPKIALFHKL)?.MJBDNLBMIKG();
	}

	public int LLLBBOFHFDG(string LOFOELMBDBM)
	{
		List<uint> list = GGIJFLAKKLC();
		int num = 0;
		foreach (uint item in list)
		{
			num += DHCBOKOAOOE.ILBMMLIJCGI(item, LOFOELMBDBM);
		}
		return num;
	}

	public void AFNFGDEDMIL()
	{
		foreach (KeyValuePair<uint, KEMLMCIDHHN.BNFBENOEGHM> item in ELDEJPJCNJA.PBIIDPDPKDC)
		{
			item.Value?.LHKOAIGNHNO();
			item.Value?.DAICJNFOHJJ();
		}
		ELDEJPJCNJA.GBBNMGLJJOP();
	}

	public int CNGDLJMNBHD()
	{
		if (Singleton<IPOOJMGOLIE>.Instance.OBOKDBGKPAL(OMPKIALFHKL))
		{
			return 1;
		}
		return Singleton<IPOOJMGOLIE>.Instance.FNEFIGIFGAO(OMPKIALFHKL);
	}

	public void AGCFMMANJAI(uint NLCJHAFHLMG)
	{
		if (DHANAGEHHOM != null)
		{
			DHANAGEHHOM.LMDNLBCMGBO = NLCJHAFHLMG;
		}
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(NLCJHAFHLMG);
		if (dataById != null)
		{
			MBBPEFCLGGF = dataById.MMLHFJHBGHG;
		}
	}

	public void PNLAEMLGJOB(DKNLBJLDEBP ADPCOMBJHDC)
	{
		if (ADPCOMBJHDC != null)
		{
			DKNLBJLDEBP = DKNLBJLDEBP.CFNAOEAFCEB(ADPCOMBJHDC);
		}
	}

	private int EDAFLPPPNCF(string LOFOELMBDBM)
	{
		if (BBKPEHMALGK == 0)
		{
			return 0;
		}
		return DHCBOKOAOOE.ILBMMLIJCGI(AEEJHNPJICI.EFKLPICPEEE, LOFOELMBDBM);
	}

	public int NHGMCPFEDDG(string PAPJDGEPNMB)
	{
		uint dGPPOOEPCPP = OMPKIALFHKL;
		if (DHANAGEHHOM != null && DHANAGEHHOM.LBPJFICJPJO == MEIMFDABNLB.Preset)
		{
			dGPPOOEPCPP = (uint)ABJMLBBDLJF;
		}
		return KJPIAEMBNHH.FFIDHACCMIF((int)dGPPOOEPCPP, JJDBINEHHEK, DHCBOKOAOOE.ONEGOLPDFIB(PAPJDGEPNMB));
	}

	public void KLEHIPDKGHC()
	{
		CBCDDJHNDOK = new List<uint>();
		if (DHANAGEHHOM == null)
		{
			return;
		}
		MBEIEKLCEJE dataById = LKPKEOCIFAI.NCDFMABLNEI.GetDataById(MFEDIPDEJIO);
		if (dataById == null)
		{
			return;
		}
		uint num = MFEDIPDEJIO * 100 + (uint)dataById.BJHIGAPDGBP.Count;
		INANBOKMMBD dataById2 = LKPKEOCIFAI.FGIBHMGMGCN.GetDataById(num);
		if (dataById2 == null)
		{
			return;
		}
		foreach (uint item in dataById2.ACFKDCHBLPH)
		{
			CBCDDJHNDOK.Add(item);
		}
	}

	public void KKLAAACDPCL(out List<uint> FBKEOILLGCB, bool JNBGDIEACLI)
	{
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		MBEIEKLCEJE dataById = LKPKEOCIFAI.NCDFMABLNEI.GetDataById(MFEDIPDEJIO);
		uint num = 0u;
		if (DHANAGEHHOM != null)
		{
			num = DHANAGEHHOM.GEHDGIPELJC;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count && !((i > num) & JNBGDIEACLI); i++)
		{
			uint num2 = dataById.BJHIGAPDGBP[i];
			foreach (uint item in LKPKEOCIFAI.FGIBHMGMGCN.GetDataById(num2).FNNPJGIMHLK)
			{
				if (item != 90909)
				{
					uint key = item / 100;
					if (!dictionary.ContainsKey(key))
					{
						dictionary.set_Item(key, item);
					}
					else if (dictionary.get_Item(key) < item)
					{
						dictionary.set_Item(key, item);
					}
				}
			}
		}
		FBKEOILLGCB = new List<uint>();
		List<uint> list = new List<uint>();
		FBKEOILLGCB.Add(MJIOEDAMNJH.AGOHCPGMALE);
		foreach (uint value in dictionary.Values)
		{
			FBKEOILLGCB.Add(value);
		}
		list = AIKMAMJMDAH.LPHICCKHLFC.ToList();
		CDCJFDIKBEF(ref FBKEOILLGCB, ref list);
		FBKEOILLGCB.Sort((uint a, uint b) =>
		{
			GCBPHKHPKBE dataById2 = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(a, ignoreEmpty: true);
			GCBPHKHPKBE dataById3 = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(b, ignoreEmpty: true);
			int num3 = (dataById2?.OMFMEJFDJAP ?? 0).CompareTo(dataById3?.OMFMEJFDJAP ?? 0);
			return (num3 == 0) ? (dataById2?.BJHIGAPDGBP ?? 0).CompareTo(dataById3?.BJHIGAPDGBP ?? 0) : num3;
		});
	}

	public string AGIJELEGHFM(uint CMIJCFHPPEM, string AHNGDJFGGCL = null, EEEDIEHKNPC HEPFGNFKAMD = null)
	{
		if (HEPFGNFKAMD == null)
		{
			HEPFGNFKAMD = EEEDIEHKNPC;
		}
		return JGDNDCLHBNO(CMIJCFHPPEM, AHNGDJFGGCL, HEPFGNFKAMD, KKEKLOFIBOE);
	}

	public int OLJAOBPNKHO(string LOFOELMBDBM)
	{
		int num = 0;
		if (LNHHKHOKLMH.Count > 0)
		{
			for (int i = 0; i < LNHHKHOKLMH.Count; i++)
			{
				if (LNHHKHOKLMH.get_Item(i).MJIONNECADD <= MCKNCEFNPOP)
				{
					num += DHCBOKOAOOE.DBCGCFFKLEO(LNHHKHOKLMH.get_Item(i).FOFDDIEMHCJ, DHCBOKOAOOE.ONEGOLPDFIB(LOFOELMBDBM));
				}
			}
		}
		return num;
	}

	public int AICGPHNKEJF(DevelopProperty ADDHGEFIMJO)
	{
		if (DHANAGEHHOM == null)
		{
			return 0;
		}
		int num = 0;
		CEAEFDODDFO dHANAGEHHOM = DHANAGEHHOM;
		if (dHANAGEHHOM != null && dHANAGEHHOM.IPBAKPFEIOL?.Count > 0)
		{
			foreach (uint item in DHANAGEHHOM.IPBAKPFEIOL)
			{
				if (item != 0)
				{
					NDODIDCKCDK dataById = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(item);
					if (dataById != null)
					{
						num += DHCBOKOAOOE.DBCGCFFKLEO(dataById.NJAPFKJDJBP, ADDHGEFIMJO);
					}
				}
			}
		}
		if (DHANAGEHHOM?.JPDMBBLKAOK?.ABBLKNDPPEL != null)
		{
			Dictionary<ulong, PBABGDFGAPJ> dictionary = new Dictionary<ulong, PBABGDFGAPJ>();
			foreach (BLKGNMKEDLH item2 in DHANAGEHHOM.JPDMBBLKAOK.ABBLKNDPPEL)
			{
				if (!dictionary.ContainsKey(item2.BJHIGAPDGBP))
				{
					dictionary.set_Item(item2.BJHIGAPDGBP, new PBABGDFGAPJ(item2));
				}
			}
			CEAEFDODDFO dHANAGEHHOM2 = DHANAGEHHOM;
			if (dHANAGEHHOM2 != null && dHANAGEHHOM2.MICIAEFKDCO?.Count > 0)
			{
				foreach (ulong item3 in DHANAGEHHOM.MICIAEFKDCO)
				{
					if (item3 == 0L)
					{
						continue;
					}
					PBABGDFGAPJ pBABGDFGAPJ = null;
					if (dictionary.TryGetValue(item3, out var value))
					{
						pBABGDFGAPJ = value;
					}
					if (pBABGDFGAPJ != null)
					{
						NDODIDCKCDK nDODIDCKCDK = pBABGDFGAPJ.GBPEAPADEMG;
						if ((nDODIDCKCDK == null || nDODIDCKCDK.KJIHEGPIOPH != 4) && pBABGDFGAPJ.ABJOPOGLIHG.TryGetValue((uint)ADDHGEFIMJO, out var value2))
						{
							num += (int)value2.IDAHIFJIBNO;
						}
					}
				}
			}
		}
		else
		{
			CEAEFDODDFO dHANAGEHHOM3 = DHANAGEHHOM;
			if (dHANAGEHHOM3 != null && dHANAGEHHOM3.MICIAEFKDCO?.Count > 0)
			{
				foreach (ulong item4 in DHANAGEHHOM.MICIAEFKDCO)
				{
					if (item4 == 0L)
					{
						continue;
					}
					PBABGDFGAPJ pBABGDFGAPJ2 = null;
					pBABGDFGAPJ2 = Singleton<IPOOJMGOLIE>.Instance.HDMNIKBALDO(item4);
					if (pBABGDFGAPJ2 != null)
					{
						NDODIDCKCDK nDODIDCKCDK2 = pBABGDFGAPJ2.GBPEAPADEMG;
						if ((nDODIDCKCDK2 == null || nDODIDCKCDK2.KJIHEGPIOPH != 4) && pBABGDFGAPJ2.ABJOPOGLIHG.TryGetValue((uint)ADDHGEFIMJO, out var value3))
						{
							num += (int)value3.IDAHIFJIBNO;
						}
					}
				}
			}
		}
		CEAEFDODDFO dHANAGEHHOM4 = DHANAGEHHOM;
		if (dHANAGEHHOM4 != null && dHANAGEHHOM4.LMKMLHHMKJL?.Count > 0)
		{
			foreach (uint item5 in DHANAGEHHOM.NEBNEDNGIJN)
			{
				if (item5 != 0)
				{
					PBABGDFGAPJ pBABGDFGAPJ3 = new PBABGDFGAPJ((uint)CMJCEJMNODO, item5, 0uL, 0uL);
					bool flag = IPOOJMGOLIE.BJDADCIAGOI(item5, (uint)CMJCEJMNODO);
					if (pBABGDFGAPJ3.ABJOPOGLIHG.TryGetValue((uint)ADDHGEFIMJO, out var value4))
					{
						float num2 = (flag ? Singleton<IPOOJMGOLIE>.Instance.KGFHPDHBDJB(GNJKHHNHNDO.IKFEJIEOGIP) : 0f);
						num += (int)Mathf.Ceil((float)(value4.IDAHIFJIBNO * (1.0 + (double)num2)));
					}
				}
			}
		}
		return num;
	}

	public PJKOHEKBGBE JMHBABDFIPA()
	{
		if (!CKFLHHDEGKC())
		{
			return PJKOHEKBGBE.None;
		}
		if (LFGAFNDPIEP())
		{
			return PJKOHEKBGBE.Max;
		}
		return PJKOHEKBGBE.Regular;
	}

	public void BKNFIGPOANP(long DONIJOKCEHD, uint JJDBINEHHEK, RepeatedField<uint> KOIJJDKOLDK)
	{
		if (DHANAGEHHOM == null)
		{
			LoggerHelper.Error("mGun is null!");
			return;
		}
		for (int i = 0; i < KOIJJDKOLDK.Count; i++)
		{
			if (DHANAGEHHOM.EGJNBIMCHIK.Count < i + 1)
			{
				DHANAGEHHOM.EGJNBIMCHIK.Add(KOIJJDKOLDK[i]);
			}
			else
			{
				DHANAGEHHOM.EGJNBIMCHIK[i] = KOIJJDKOLDK[i];
			}
		}
		JBJDOJKKFHL();
	}

	private static CEAEFDODDFO LNJAOOBOCCM(JABKANNGELA HPAIIEKCBNN)
	{
		uint num = HPAIIEKCBNN.OMPKIALFHKL;
		ulong num2 = HPAIIEKCBNN.PPPBHNNFAHA;
		CEAEFDODDFO AHIMLLJCLLP = new CEAEFDODDFO(Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num).DHANAGEHHOM);
		HPAIIEKCBNN.OMHNLCOCOFA(ref AHIMLLJCLLP);
		AHIMLLJCLLP.HOHEFNPLCLH = (uint)num2;
		CCLIEPEBJPB cCLIEPEBJPB = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(num2);
		CEAEFDODDFO.HDOKLJCEFMP.FBMMGAMDBOK fBMMGAMDBOK = new CEAEFDODDFO.HDOKLJCEFMP.FBMMGAMDBOK();
		uint[] array = PIAMOEKPHLM();
		foreach (uint item in array)
		{
			fBMMGAMDBOK.MEKILAIFELI.Add(item);
		}
		PBFKEBDAPEC iMBDBDFDNLH = new PBFKEBDAPEC(cCLIEPEBJPB.LNFLJEKNLOI);
		fBMMGAMDBOK.CNJPLDLMLKO = iMBDBDFDNLH;
		RepeatedField<KJJMGKGAOAK> repeatedField = new RepeatedField<KJJMGKGAOAK>();
		cCLIEPEBJPB.LNFLJEKNLOI.OEEAOPBCIIO();
		int count = cCLIEPEBJPB.LNFLJEKNLOI.PPBLDKLONID.Count;
		fBMMGAMDBOK.CNJPLDLMLKO.PPBLDKLONID.Clear();
		for (int j = 0; j < count; j++)
		{
			PBFKEBDAPEC.MEEAHAPGCOC.AEONHCKOBJB aEONHCKOBJB = cCLIEPEBJPB.LNFLJEKNLOI.PPBLDKLONID[j];
			uint num3 = (uint)HPAIIEKCBNN.AEIKFFFPJMO(j);
			fBMMGAMDBOK.CNJPLDLMLKO.PPBLDKLONID.Add(new PBFKEBDAPEC.MEEAHAPGCOC.AEONHCKOBJB
			{
				BJHIGAPDGBP = num3,
				PPELAJBDGDG = aEONHCKOBJB.PPELAJBDGDG
			});
			if (num3 == 0)
			{
				KJJMGKGAOAK kJJMGKGAOAK = new KJJMGKGAOAK();
				kJJMGKGAOAK.BJHIGAPDGBP = (uint)j;
				repeatedField.Add(kJJMGKGAOAK);
			}
			else
			{
				PACDLCIAFCK pACDLCIAFCK = Singleton<IDIKFEAIMIJ>.Instance.MHIEAHFDHOL(num3);
				repeatedField.Add(pACDLCIAFCK.EELAGPJBHLE);
			}
		}
		fBMMGAMDBOK.GLDDEPGHLOH.AddRange(repeatedField);
		RepeatedField<BLKGNMKEDLH> repeatedField2 = new RepeatedField<BLKGNMKEDLH>();
		for (int k = 0; k < AHIMLLJCLLP.FIBMEDLEBAH.Count; k++)
		{
			uint iMBDBDFDNLH2 = AHIMLLJCLLP.FIBMEDLEBAH[k];
			ulong num4 = AHIMLLJCLLP.MICIAEFKDCO[k];
			if (num4 != 0L)
			{
				PBABGDFGAPJ pBABGDFGAPJ = Singleton<IPOOJMGOLIE>.Instance.HDMNIKBALDO(num4);
				if (pBABGDFGAPJ != null)
				{
					BLKGNMKEDLH item2 = new BLKGNMKEDLH
					{
						BJHIGAPDGBP = num4,
						MCGAGLHLLPG = iMBDBDFDNLH2,
						OMPKIALFHKL = num,
						MGCIMBFOPEC = pBABGDFGAPJ.EEKIPHJHNOP,
						GMAAODLDPNI = pBABGDFGAPJ.INKLLJLDMCA
					};
					repeatedField2.Add(item2);
				}
			}
		}
		fBMMGAMDBOK.ABBLKNDPPEL.AddRange(repeatedField2);
		uint iHCHOJFOAAJ = ((HPAIIEKCBNN.GKFKBKOLDIF != 0) ? HPAIIEKCBNN.GKFKBKOLDIF : Singleton<CHBCOICEBKF>.Instance.LKMOLMMJKFB);
		ALFOOBAFOFO aLFOOBAFOFO = Singleton<CHBCOICEBKF>.Instance.DMGLCPKIPOI((int)iHCHOJFOAAJ);
		fBMMGAMDBOK.KGIGFIKLNDJ.Clear();
		foreach (uint item3 in aLFOOBAFOFO.FIIBMIKDFLK)
		{
			GFPDJEOLCMC gFPDJEOLCMC = Singleton<CDKEAIBCBLG>.Instance.HOELKAKAAKO(item3);
			if (gFPDJEOLCMC != null)
			{
				DJLMPMPJEBI dJLMPMPJEBI = gFPDJEOLCMC.BMHDJIOLBML();
				fBMMGAMDBOK.KGIGFIKLNDJ.Add(dJLMPMPJEBI.IHCHOJFOAAJ);
			}
		}
		AHIMLLJCLLP.JPDMBBLKAOK = fBMMGAMDBOK;
		return AHIMLLJCLLP;
	}

	public void HNOOPCAGNLB()
	{
		LMGOANJLDEI = false;
		FNOGFDGBOBN = false;
		HHBDKMMJLOC = DHANAGEHHOM.LDGIGHCJCIM;
		GMLINCINJON = DHANAGEHHOM.CBLHHMLLKCE;
	}

	public uint LGNLJKNIPJI(uint CMIJCFHPPEM)
	{
		if (OKGFFDBFBKB.Contains(CMIJCFHPPEM))
		{
			return CMIJCFHPPEM;
		}
		uint num = CMIJCFHPPEM / 100;
		DEHPPKFGHFD dataById = LKPKEOCIFAI.IIPFHIKAMBB.GetDataById(num);
		if (dataById == null)
		{
			return CMIJCFHPPEM;
		}
		uint num2 = GOCNELDKFBM(CMIJCFHPPEM, dataById.CBBBOANKEJM, dataById.BMELCJGLLJJ);
		if (num2 == CMIJCFHPPEM)
		{
			num2 = GOCNELDKFBM(CMIJCFHPPEM, dataById.BOMHCDPMJLP, dataById.BLINAFAIFGH);
		}
		if (num2 == CMIJCFHPPEM)
		{
			num2 = GOCNELDKFBM(CMIJCFHPPEM, dataById.INACFAIKMOG, dataById.PLNOIHCLDIL);
		}
		if (num2 == CMIJCFHPPEM)
		{
			num2 = GOCNELDKFBM(CMIJCFHPPEM, dataById.NAGELPLIGDI, dataById.FAHOCGENOMC);
		}
		return num2;
	}

	public int HNGMECCDHMO(DevelopProperty ADDHGEFIMJO)
	{
		int num = 0;
		for (int i = 0; i <= 7; i++)
		{
			FJEPCMPIFJH fJEPCMPIFJH = HOALGCOJFGI(i);
			if (fJEPCMPIFJH != null)
			{
				num += DHCBOKOAOOE.DBCGCFFKLEO(fJEPCMPIFJH.FOFDDIEMHCJ, ADDHGEFIMJO);
			}
		}
		return num;
	}

	private static uint[] PIAMOEKPHLM()
	{
		List<uint> list = new List<uint>();
		foreach (MLHMJKAIMIH item in LKPKEOCIFAI.GKAMLPIDIHB.GetList())
		{
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(item.BJHIGAPDGBP);
			if (oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG > 0)
			{
				list.Add(item.BJHIGAPDGBP);
			}
		}
		return list.ToArray();
	}

	public static string DFDDMHJFPDN(uint CMIJCFHPPEM, string AHNGDJFGGCL, EEEDIEHKNPC HEPFGNFKAMD)
	{
		List<EEEDIEHKNPC.BuffDetailInfo> list = EMDELMPLBIE(CMIJCFHPPEM, HEPFGNFKAMD);
		string format = "<keyword={1}>{0}</keyword>";
		List<string> list2 = new List<string>();
		foreach (EEEDIEHKNPC.BuffDetailInfo item in list)
		{
			string arg = Convert.ToBase64String(CIGNDCKJLMF.EEILOPOLBKL(item));
			list2.Add(string.Format(format, item.Name, arg));
		}
		string text = "";
		try
		{
			object[] args = list2.ToArray();
			return string.Format(AHNGDJFGGCL, args);
		}
		catch (Exception value)
		{
			Debug.LogError($"策划测试用:出错SkillId: {CMIJCFHPPEM} descStr {AHNGDJFGGCL} result长度 {list2.Count}");
			Console.WriteLine(value);
			throw;
		}
	}

	public int MCJFPEAMKBF(string LOFOELMBDBM)
	{
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			LoggerHelper.Error("DevelopProperty name is null!");
			return 0;
		}
		if (!LOFOELMBDBM.FOAONKGEGFK(out var EFKLPICPEEE))
		{
			return 0;
		}
		return IAAJAGNGFAG(EFKLPICPEEE);
	}

	public bool FGLKPJPEMMP()
	{
		if (DHANAGEHHOM == null)
		{
			return false;
		}
		return MCKNCEFNPOP >= LNHHKHOKLMH.Count;
	}

	public void MFCOPDGEHDM(uint MGGLMBMIOLE)
	{
		LMGOANJLDEI = true;
		GMLINCINJON = DHANAGEHHOM.CBLHHMLLKCE;
		DHANAGEHHOM.CBLHHMLLKCE = MGGLMBMIOLE;
		PKBKGFGNFBL(DHANAGEHHOM);
	}

	public int OMBIPLFMOCA(DevelopProperty NKDPKJDDACC)
	{
		return KHBJNHJKCIF(NKDPKJDDACC, MCKNCEFNPOP);
	}

	[CompilerGenerated]
	internal static uint GOCNELDKFBM(uint EALJPMDJMNK, IList<uint> BFODNEJDBMF, IList<uint> MOJCEOKPOOF)
	{
		for (int i = 0; i < BFODNEJDBMF.Count; i++)
		{
			uint num = BFODNEJDBMF.get_Item(i);
			if (EALJPMDJMNK == num)
			{
				return MOJCEOKPOOF.get_Item(i);
			}
		}
		return EALJPMDJMNK;
	}

	private void KAFLJBGJMBD()
	{
		GEMDENNBHCM.set_Item(DevelopProperty.MaxHp.ToString(), (long)NFNNKCKKJDE);
		GEMDENNBHCM.set_Item(DevelopProperty.MaxAp.ToString(), (long)DICLMIEBCOP);
		GEMDENNBHCM.set_Item(DevelopProperty.Crit.ToString(), (long)GMGGBKPAOGC);
		GEMDENNBHCM.set_Item(DevelopProperty.Hit.ToString(), (long)KAELDLNJCEL);
		GEMDENNBHCM.set_Item(DevelopProperty.Pow.ToString(), (long)GGBMHHEBOIN);
		GEMDENNBHCM.set_Item(DevelopProperty.Dodge.ToString(), (long)BNMPHOJGPMO);
		GEMDENNBHCM.set_Item(DevelopProperty.CritMult.ToString(), (long)GEPLPIBLAAI);
	}

	public int KHBJNHJKCIF(DevelopProperty NKDPKJDDACC, uint HAGOIFBMGNE)
	{
		if (LNHHKHOKLMH.Count <= 0)
		{
			return 0;
		}
		int num = 0;
		foreach (EGOFILAPJBI item in LNHHKHOKLMH)
		{
			if (item.MJIONNECADD <= HAGOIFBMGNE)
			{
				num += DHCBOKOAOOE.DBCGCFFKLEO(item.FOFDDIEMHCJ, NKDPKJDDACC);
			}
		}
		return num;
	}

	private void BILNHPINHNF()
	{
		if (LNHHKHOKLMH == null)
		{
			LNHHKHOKLMH = new List<EGOFILAPJBI>();
		}
		LNHHKHOKLMH.Clear();
		uint num = GOPBIHCCKAD.NEEHONMEEJE;
		foreach (uint item in LKPKEOCIFAI.NGFAJPHFKHK.GetDataById(num).BJHIGAPDGBP)
		{
			EGOFILAPJBI dataById = LKPKEOCIFAI.IBLFLNPPHKJ.GetDataById(item);
			LNHHKHOKLMH.Add(dataById);
		}
	}

	public int PPJABHBNJBH(string PAPJDGEPNMB)
	{
		DevelopProperty aDDHGEFIMJO = PAPJDGEPNMB.FGGNFGFHFCG();
		int num = IDCFOFEGMJM(PAPJDGEPNMB);
		int num2 = PPABBJACPFG(PAPJDGEPNMB, FFOBODMGLFO: false);
		int num3 = IJFKJADKNMF(PAPJDGEPNMB);
		if (HOMJKCMHFCE.FFGJHANDLLH(aDDHGEFIMJO))
		{
			return num3;
		}
		return num + GFMath.CeilToInt((float)num2 * ((float)num3 / 1000f));
	}

	public LANKALIJOAG BIGGIMEEJMH(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= MAHKFLKFMCE.Length)
		{
			return null;
		}
		return MAHKFLKFMCE[JFDBEBMJNEE];
	}

	public long LPANPIIOGMG(string LOFOELMBDBM)
	{
		if (!GEMDENNBHCM.ContainsKey(LOFOELMBDBM))
		{
			return 0L;
		}
		return GEMDENNBHCM.get_Item(LOFOELMBDBM);
	}

	public void FJMDHKENMKH(CEAEFDODDFO AHIMLLJCLLP)
	{
		if (AHIMLLJCLLP == null)
		{
			return;
		}
		int num = (int)AHIMLLJCLLP.KPCCCBGCKFH;
		if (AHIMLLJCLLP.ENEBFIJHPAE != null && AHIMLLJCLLP.ENEBFIJHPAE.Count > num)
		{
			FFEFCPKIPME pMGFDNOICDB = AHIMLLJCLLP.ENEBFIJHPAE[num];
			FJMDHKENMKH(pMGFDNOICDB);
			if (AHIMLLJCLLP.JPDMBBLKAOK != null)
			{
				DKNLBJLDEBP.OPPBBJJBKJM(AHIMLLJCLLP.JPDMBBLKAOK.AMMJLLGNEGC);
			}
		}
	}

	public static EOICOPLMKAL PGNLCLGAJCO(uint HMMPHJEOEGO)
	{
		EOICOPLMKAL eOICOPLMKAL = new EOICOPLMKAL();
		HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(HMMPHJEOEGO);
		uint num = dataById.PMFHNCIIDAG;
		PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(num);
		if (pCODPEIDJAH == null)
		{
			LoggerHelper.Error($"空的枪表格数据: {num}");
			LoggerHelper.Error("含有空的枪表格数据!!!换号登录，否则会有各种问题！！！先把这个问题修了，再看后续的BUG");
		}
		eOICOPLMKAL.MJIOEDAMNJH = pCODPEIDJAH;
		CEAEFDODDFO cEAEFDODDFO = (eOICOPLMKAL.DHANAGEHHOM = LOHOCGNLGNH(dataById, pCODPEIDJAH));
		eOICOPLMKAL.EDCIGNLFJCC = new CCLIEPEBJPB(cEAEFDODDFO.JPDMBBLKAOK);
		CALCBGMAOGP dataById2 = LKPKEOCIFAI.ILDJINFKIDL.GetDataById(num);
		if (dataById2 == null)
		{
			Debug.LogError($"空的枪Template表格数据数据: {num}");
		}
		eOICOPLMKAL.GHLIIODGLFI = dataById2;
		CLHFHGJABNF oCJNBDBKOED = HOMJKCMHFCE.PJCFELKGNKN(num);
		eOICOPLMKAL.OCJNBDBKOED = oCJNBDBKOED;
		PropertyData dataById3 = LKPKEOCIFAI.HKCMNDLFBLG.GetDataById(pCODPEIDJAH.FOFDDIEMHCJ);
		eOICOPLMKAL.OOCMKFLBDCB = dataById3;
		OOEDOMCFFAM oOEDOMCFFAM = HOMJKCMHFCE.IOBCAFADCGJ(cEAEFDODDFO.LMDNLBCMGBO);
		if (oOEDOMCFFAM != null)
		{
			eOICOPLMKAL.MBBPEFCLGGF = oOEDOMCFFAM.DHHOFLAJEIH;
		}
		else
		{
			LoggerHelper.Error($"找不到制服数据！ costum id = {cEAEFDODDFO.LMDNLBCMGBO}");
		}
		eOICOPLMKAL.BILNHPINHNF();
		return eOICOPLMKAL.KJFKOMLDANH();
	}

	public int EAALDKLEFNH(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE > 0 && JFDBEBMJNEE < 4)
		{
			JFDBEBMJNEE--;
		}
		return JFDBEBMJNEE;
	}

	public double JFFAFHOJIEA(string PAPJDGEPNMB, int DFPCHKLPDKP = 2)
	{
		DevelopProperty aDDHGEFIMJO = PAPJDGEPNMB.FGGNFGFHFCG();
		int num = NPCMEKANPEN(PAPJDGEPNMB);
		int num2 = PPABBJACPFG(PAPJDGEPNMB, FFOBODMGLFO: false);
		int num3 = DCCDNKGNOIJ(PAPJDGEPNMB);
		if (HOMJKCMHFCE.FFGJHANDLLH(aDDHGEFIMJO))
		{
			return num3;
		}
		double value = (double)num + (double)num2 * ((double)num3 / 1000.0);
		return double.Parse(Math.Round(value, DFPCHKLPDKP).ToString("F2"));
	}

	public int DPOAEBIKCOC(string LOFOELMBDBM)
	{
		DevelopProperty aDDHGEFIMJO = LOFOELMBDBM.FGGNFGFHFCG();
		int num = MNFGFOGAECP(LOFOELMBDBM, GFFCHNPBJLJ: false);
		int num2 = PPABBJACPFG(LOFOELMBDBM, FFOBODMGLFO: false);
		int num3 = BEADGDEAFPM(LOFOELMBDBM, GFFCHNPBJLJ: false);
		if (HOMJKCMHFCE.FFGJHANDLLH(aDDHGEFIMJO))
		{
			return num3;
		}
		return num + GFMath.CeilToInt((float)num2 * ((float)num3 / 1000f));
	}

	public virtual List<uint> GGIJFLAKKLC()
	{
		IGPFNNLGMIN.GLKMFILFADO.Clear();
		if (JFCJJOCOLOD)
		{
			if (DHANAGEHHOM.JPDMBBLKAOK?.KGIGFIKLNDJ != null)
			{
				foreach (uint item in DHANAGEHHOM.JPDMBBLKAOK.KGIGFIKLNDJ)
				{
					DJLMPMPJEBI dataById = LKPKEOCIFAI.BNJMKFADMKO.GetDataById(item);
					IGPFNNLGMIN.GLKMFILFADO.Add(dataById.FOFDDIEMHCJ);
				}
			}
		}
		else
		{
			foreach (uint item2 in Singleton<CHBCOICEBKF>.Instance.DMGLCPKIPOI((int)Singleton<CHBCOICEBKF>.Instance.LKMOLMMJKFB).FIIBMIKDFLK)
			{
				GFPDJEOLCMC gFPDJEOLCMC = Singleton<CDKEAIBCBLG>.Instance.HOELKAKAAKO(item2);
				if (gFPDJEOLCMC != null)
				{
					DJLMPMPJEBI dJLMPMPJEBI = gFPDJEOLCMC.BMHDJIOLBML();
					IGPFNNLGMIN.GLKMFILFADO.Add(dJLMPMPJEBI.FOFDDIEMHCJ);
				}
			}
		}
		return IGPFNNLGMIN.GLKMFILFADO;
	}

	public double BCCMAHHPIFK(string PAPJDGEPNMB, int DFPCHKLPDKP = 2)
	{
		DevelopProperty aDDHGEFIMJO = PAPJDGEPNMB.FGGNFGFHFCG();
		int num = OEGJEPCBFEE(PAPJDGEPNMB);
		int num2 = PPABBJACPFG(PAPJDGEPNMB, FFOBODMGLFO: false);
		int num3 = OLJAOBPNKHO(PAPJDGEPNMB);
		if (HOMJKCMHFCE.FFGJHANDLLH(aDDHGEFIMJO))
		{
			return num3;
		}
		double value = (float)num + (float)num2 * ((float)num3 / 1000f);
		return double.Parse(Math.Round(value, DFPCHKLPDKP).ToString("F2"));
	}

	private static CEAEFDODDFO LOHOCGNLGNH(HAGAKAADOFL MGDLEBMHPKN, PCODPEIDJAH KHPNDKKKENF)
	{
		CEAEFDODDFO DHANAGEHHOM = new CEAEFDODDFO();
		DHANAGEHHOM.LBPJFICJPJO = MEIMFDABNLB.Preset;
		DHANAGEHHOM.BJHIGAPDGBP = MGDLEBMHPKN.IHCHOJFOAAJ;
		DHANAGEHHOM.CBLHHMLLKCE = MGDLEBMHPKN.CBLHHMLLKCE;
		OOLCPMKFNDC(MGDLEBMHPKN.NBIMFGMFIPK, ref DHANAGEHHOM);
		if (MGDLEBMHPKN.DMNKAJIIKHO == 1)
		{
			DHANAGEHHOM.LMDNLBCMGBO = ((MGDLEBMHPKN.NFNNCOGKONI == 0) ? KHPNDKKKENF.LOOJIMMPAKK : MGDLEBMHPKN.NFNNCOGKONI);
			DHANAGEHHOM.GEHDGIPELJC = MGDLEBMHPKN.MFEDIPDEJIO;
			DHANAGEHHOM.HOHEFNPLCLH = 1u;
			DHANAGEHHOM.PMLLHAMHPFL = 1u;
			uint iMBDBDFDNLH = ((MGDLEBMHPKN.FBCJAAKEGHB == 0) ? KHPNDKKKENF.FBCJAAKEGHB : MGDLEBMHPKN.FBCJAAKEGHB);
			CEAEFDODDFO.HDOKLJCEFMP.FBMMGAMDBOK fBMMGAMDBOK = new CEAEFDODDFO.HDOKLJCEFMP.FBMMGAMDBOK();
			PBFKEBDAPEC pBFKEBDAPEC = new PBFKEBDAPEC();
			pBFKEBDAPEC.BJHIGAPDGBP = 1u;
			pBFKEBDAPEC.MCGAGLHLLPG = iMBDBDFDNLH;
			pBFKEBDAPEC.CBLHHMLLKCE = MGDLEBMHPKN.DBPAPJMNOAH;
			pBFKEBDAPEC.ABNCCEFKMDP = MGDLEBMHPKN.KGALJBGLDHG;
			fBMMGAMDBOK.CNJPLDLMLKO = pBFKEBDAPEC;
			RepeatedField<KJJMGKGAOAK> repeatedField = new RepeatedField<KJJMGKGAOAK>();
			string text = MGDLEBMHPKN.PPADBOIDJJP;
			int num = 0;
			if (num < text.Length)
			{
				text.get_Chars(num);
			}
			int num2 = 0;
			foreach (uint item in MGDLEBMHPKN.PHBCGJMFMLO)
			{
				if (item != 0 && LKPKEOCIFAI.MHDHLOHPKGO.GetDataById(item) != null)
				{
					if (MGDLEBMHPKN.FPDMOACKOBH.Count > num2)
					{
						_ = MGDLEBMHPKN.FPDMOACKOBH[num2];
					}
					num2++;
					KJJMGKGAOAK kJJMGKGAOAK = new KJJMGKGAOAK();
					kJJMGKGAOAK.BJHIGAPDGBP = (uint)num2;
					kJJMGKGAOAK.MCGAGLHLLPG = item;
					repeatedField.Add(kJJMGKGAOAK);
				}
			}
			fBMMGAMDBOK.GLDDEPGHLOH.AddRange(repeatedField);
			DHANAGEHHOM.JPDMBBLKAOK = fBMMGAMDBOK;
		}
		else
		{
			CEAEFDODDFO.HDOKLJCEFMP.FBMMGAMDBOK fBMMGAMDBOK2 = new CEAEFDODDFO.HDOKLJCEFMP.FBMMGAMDBOK();
			PBFKEBDAPEC iMBDBDFDNLH2 = new PBFKEBDAPEC();
			fBMMGAMDBOK2.CNJPLDLMLKO = iMBDBDFDNLH2;
			DHANAGEHHOM.JPDMBBLKAOK = fBMMGAMDBOK2;
		}
		return DHANAGEHHOM;
	}

	public bool GKPPPLJANMI()
	{
		uint aHCNJPPPHFH = GOOJKACKHMK.HGMCBKNLAEM.LIAKJDDNDCD();
		return Singleton<JPNCPBHPNLA>.Instance.GKPPPLJANMI(OMPKIALFHKL, aHCNJPPPHFH);
	}

	public uint EDKEEMMBGJD(uint CLJAGNNBCDP)
	{
		if (DBJNAJKENGE != null)
		{
			return DBJNAJKENGE.Keys.ToList().get_Item((int)(CLJAGNNBCDP - 1));
		}
		return 1u;
	}

	public int FONICOJICOM(string LOFOELMBDBM)
	{
		int num = 0;
		foreach (uint item in FHMDMEONBPO())
		{
			num += DHCBOKOAOOE.ILBMMLIJCGI(item, LOFOELMBDBM);
		}
		return num;
	}

	private void NCCPIOPLKJE()
	{
		if (DINAPPCPLFG == null)
		{
			DINAPPCPLFG = LKPKEOCIFAI.BLIPAEEMCPF(MJIOEDAMNJH.DGPPOOEPCPP);
		}
		if (DINAPPCPLFG == null)
		{
			LoggerHelper.Error("错误的 TemplateData 表格配置 : " + (MJIOEDAMNJH?.DGPPOOEPCPP ?? 0));
			return;
		}
		LDKOMDPEJEA = LKPKEOCIFAI.JIMNOFFHLPD.GetDataById(JJDBINEHHEK);
		if (LDKOMDPEJEA == null)
		{
			LoggerHelper.Error("错误的 gunLevelExpData 表格配置 : " + JJDBINEHHEK);
			return;
		}
		HHJNGINAALA(GOPBIHCCKAD, LDKOMDPEJEA);
		IHNIGJLPCPD = (ushort)KJPIAEMBNHH.FFIDHACCMIF(GOPBIHCCKAD, LDKOMDPEJEA, DevelopProperty.Hit);
		MIDPKGKJFPO = (ushort)KJPIAEMBNHH.FFIDHACCMIF(GOPBIHCCKAD, LDKOMDPEJEA, DevelopProperty.Pow);
		NHOEBIEINHJ = (ushort)KJPIAEMBNHH.FFIDHACCMIF(GOPBIHCCKAD, LDKOMDPEJEA, DevelopProperty.Dodge);
		KAELDLNJCEL = (ushort)KJPIAEMBNHH.FFIDHACCMIF(GOPBIHCCKAD, LDKOMDPEJEA, DevelopProperty.Hit);
		GGBMHHEBOIN = (ushort)KJPIAEMBNHH.FFIDHACCMIF(GOPBIHCCKAD, LDKOMDPEJEA, DevelopProperty.Pow);
		BNMPHOJGPMO = (ushort)KJPIAEMBNHH.FFIDHACCMIF(GOPBIHCCKAD, LDKOMDPEJEA, DevelopProperty.Dodge);
	}

	public void DGHOLEFPGHK(uint MCKNCEFNPOP)
	{
		DHANAGEHHOM.PMLLHAMHPFL = MCKNCEFNPOP;
		PKBKGFGNFBL(DHANAGEHHOM);
	}

	public void ELENAKCGOHK(uint IMBDBDFDNLH)
	{
		if (DHANAGEHHOM != null)
		{
			DHANAGEHHOM.GEHDGIPELJC = IMBDBDFDNLH;
		}
		PKBKGFGNFBL(DHANAGEHHOM);
		LMAOLOGNHKC();
	}

	public void LHPKOLANOMD()
	{
		OKGFFDBFBKB = new List<uint>();
		List<uint> FBCNHAGMOKE = new List<uint>();
		foreach (uint item in LKPKEOCIFAI.NCDFMABLNEI.GetDataById(MFEDIPDEJIO).BJHIGAPDGBP)
		{
			INANBOKMMBD dataById = LKPKEOCIFAI.FGIBHMGMGCN.GetDataById(item);
			foreach (uint item2 in dataById.DOBLPHAOLEE)
			{
				OKGFFDBFBKB.Add(item2);
			}
			foreach (uint item3 in dataById.LPHICCKHLFC)
			{
				FBCNHAGMOKE.Add(item3);
			}
		}
		CDCJFDIKBEF(ref OKGFFDBFBKB, ref FBCNHAGMOKE);
	}

	public void JODOICJKKBF()
	{
		PKBKGFGNFBL(DHANAGEHHOM);
	}

	public int PPABBJACPFG(DevelopProperty PAPJDGEPNMB, bool FFOBODMGLFO = true)
	{
		return PPABBJACPFG(PAPJDGEPNMB.OCIGKCMKFJN(), FFOBODMGLFO);
	}

	public double IHBNBOBPKPL(string PAPJDGEPNMB, int DFPCHKLPDKP = 2)
	{
		DevelopProperty aDDHGEFIMJO = PAPJDGEPNMB.FGGNFGFHFCG();
		int num = EMNGFGABKBF(PAPJDGEPNMB);
		int num2 = PPABBJACPFG(PAPJDGEPNMB, FFOBODMGLFO: false);
		int num3 = NHGMCPFEDDG(PAPJDGEPNMB);
		if (HOMJKCMHFCE.FFGJHANDLLH(aDDHGEFIMJO))
		{
			return num3;
		}
		double value = (float)num + (float)num2 * ((float)num3 / 1000f);
		return double.Parse(Math.Round(value, DFPCHKLPDKP).ToString("F2"));
	}

	public int EMNGFGABKBF(string PAPJDGEPNMB)
	{
		if (string.IsNullOrEmpty(PAPJDGEPNMB))
		{
			return 0;
		}
		if (PAPJDGEPNMB.FOAONKGEGFK(out var EFKLPICPEEE))
		{
			uint dGPPOOEPCPP = OMPKIALFHKL;
			if (DHANAGEHHOM != null && DHANAGEHHOM.LBPJFICJPJO == MEIMFDABNLB.Preset)
			{
				dGPPOOEPCPP = (uint)ABJMLBBDLJF;
			}
			return KJPIAEMBNHH.FFIDHACCMIF((int)dGPPOOEPCPP, JJDBINEHHEK, EFKLPICPEEE);
		}
		Debug.LogError("访问了不支持的属性" + PAPJDGEPNMB + ",请检查相应功能是否过时。");
		return -1;
	}

	public bool ELFJKFACLLH()
	{
		return CKDIADFJJIF != 0;
	}

	public int INKONKDBGHL()
	{
		if (!Singleton<CPEBOKAGMIK>.Instance.PDAIDFFEFFF(OMPKIALFHKL))
		{
			return 0;
		}
		return 1;
	}

	public EGOFILAPJBI EDJNIAMKBHJ(uint DOKMCONFMOD)
	{
		foreach (EGOFILAPJBI item in LNHHKHOKLMH)
		{
			if (item.EJODPIAFEKM == DOKMCONFMOD)
			{
				return item;
			}
		}
		return null;
	}

	public int OEGJEPCBFEE(string LOFOELMBDBM)
	{
		int num = 0;
		if (LNHHKHOKLMH.Count > 0)
		{
			for (int i = 0; i < LNHHKHOKLMH.Count; i++)
			{
				if (LNHHKHOKLMH.get_Item(i).MJIONNECADD <= MCKNCEFNPOP)
				{
					num += DHCBOKOAOOE.ILBMMLIJCGI(LNHHKHOKLMH.get_Item(i).FOFDDIEMHCJ, LOFOELMBDBM);
				}
			}
		}
		return num;
	}

	public FJEPCMPIFJH PANIMMFPKCB(int HIBJHKBGELE)
	{
		uint num = LPLECHGMALC(HIBJHKBGELE);
		if (num == 0)
		{
			return null;
		}
		FJEPCMPIFJH result = null;
		if (HIBJHKBGELE == 7)
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.JBBBFAJFIJB.GetDataById(2L).BJHIGAPDGBP;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				uint num2 = repeatedField[i];
				FJEPCMPIFJH dataById = LKPKEOCIFAI.OHLPHAPBCFE.GetDataById(num2);
				if (dataById.ECNNNCPGHBK == KHPNDKKKENF.FEEFMPNHIOM && num >= dataById.GOLBJICPKEE)
				{
					num -= dataById.GOLBJICPKEE;
					result = dataById;
				}
			}
		}
		else
		{
			RepeatedField<uint> repeatedField2 = LKPKEOCIFAI.JBBBFAJFIJB.GetDataById(1L).BJHIGAPDGBP;
			for (int j = 0; j < repeatedField2.Count; j++)
			{
				uint num3 = repeatedField2[j];
				FJEPCMPIFJH dataById2 = LKPKEOCIFAI.OHLPHAPBCFE.GetDataById(num3);
				if (dataById2.ECNNNCPGHBK == HIBJHKBGELE && num >= dataById2.GOLBJICPKEE)
				{
					num -= dataById2.GOLBJICPKEE;
					result = dataById2;
				}
			}
		}
		return result;
	}

	public double PGNDHODGADP(string PAPJDGEPNMB, int DFPCHKLPDKP = 2)
	{
		DevelopProperty aDDHGEFIMJO = PAPJDGEPNMB.FGGNFGFHFCG();
		int num = IDCFOFEGMJM(PAPJDGEPNMB);
		int num2 = PPABBJACPFG(PAPJDGEPNMB, FFOBODMGLFO: false);
		int num3 = IJFKJADKNMF(PAPJDGEPNMB);
		if (HOMJKCMHFCE.FFGJHANDLLH(aDDHGEFIMJO))
		{
			return num3;
		}
		double value = (float)num + (float)num2 * ((float)num3 / 1000f);
		return double.Parse(Math.Round(value, DFPCHKLPDKP).ToString("F2"));
	}

	public double MKGCPFHEHME(string PAPJDGEPNMB, int DFPCHKLPDKP = 2)
	{
		DevelopProperty developProperty = PAPJDGEPNMB.FGGNFGFHFCG();
		int num = 0;
		int num2 = 0;
		int num3 = EMNGFGABKBF(PAPJDGEPNMB);
		int num4 = OEGJEPCBFEE(PAPJDGEPNMB);
		int num5 = MCJFPEAMKBF(PAPJDGEPNMB);
		int num6 = NPCMEKANPEN(PAPJDGEPNMB);
		int num7 = MNFGFOGAECP(PAPJDGEPNMB);
		int num8 = FONICOJICOM(PAPJDGEPNMB);
		int num9 = CKMLGFHCJMH(PAPJDGEPNMB);
		int num10 = IDCFOFEGMJM(PAPJDGEPNMB);
		int num11 = FEOBPLPBGOM(PAPJDGEPNMB);
		int num12 = AECLPIFOEGN(PAPJDGEPNMB);
		int num13 = LLLBBOFHFDG(PAPJDGEPNMB);
		num = GFMath.CeilToInt(num3 + num4 + num7 + num5 + num6 + num8 + num9 + num10 + num11 + num12 + num13);
		int num14 = NHGMCPFEDDG(PAPJDGEPNMB);
		int num15 = OLJAOBPNKHO(PAPJDGEPNMB);
		int num16 = JBNODCAIOMJ(PAPJDGEPNMB);
		int num17 = DCCDNKGNOIJ(PAPJDGEPNMB);
		int num18 = BEADGDEAFPM(PAPJDGEPNMB);
		int num19 = CDLMNFNJMLL(PAPJDGEPNMB);
		int num20 = LAJLGCGFELC(PAPJDGEPNMB);
		int num21 = IJFKJADKNMF(PAPJDGEPNMB);
		int num22 = JGDIIDIGJPP(PAPJDGEPNMB);
		int num23 = KGBNDOJLJPJ(PAPJDGEPNMB);
		num2 = GFMath.CeilToInt(num14 + num15 + num16 + num17 + num18 + num19 + num20 + num21 + num22 + num23);
		if (HOMJKCMHFCE.FFGJHANDLLH(developProperty))
		{
			return num2;
		}
		double num24 = (float)num * (1f + (float)num2 / 1000f);
		DHBOADAMEPN dataById = LKPKEOCIFAI.JOAPJHAPEFF.GetDataById((long)developProperty);
		if (dataById.OIPKEAMLJCO != 0)
		{
			num24 += MKGCPFHEHME(((DevelopProperty)dataById.OIPKEAMLJCO).OCIGKCMKFJN());
		}
		num24 += (double)NBDALDHOBCH(PAPJDGEPNMB);
		double val = double.Parse(Math.Round(num24, DFPCHKLPDKP).ToString("F2"));
		return Math.Max(0.0, val);
	}

	private int JGBCACJPGAJ(DevelopProperty ADDHGEFIMJO)
	{
		if (BBKPEHMALGK == 0)
		{
			return 0;
		}
		return DHCBOKOAOOE.DBCGCFFKLEO(AEEJHNPJICI.EFKLPICPEEE, ADDHGEFIMJO);
	}

	public int NBMOEGAOIHF(string PAPJDGEPNMB, int CJMOHNKPPKA)
	{
		int num = GPFHFJHECAP(PAPJDGEPNMB, JJDBINEHHEK);
		int num2 = GOOJKACKHMK.DCAFDCDJAIG(PAPJDGEPNMB, (int)GOOJKACKHMK.CBLHHMLLKCE);
		int num3 = MCJFPEAMKBF(PAPJDGEPNMB);
		int val = GFMath.CeilToInt(num + num2 + num3);
		return Math.Max(0, val);
	}

	private static List<EEEDIEHKNPC.BuffDetailInfo> EMDELMPLBIE(uint CMIJCFHPPEM, EEEDIEHKNPC HEPFGNFKAMD)
	{
		List<EEEDIEHKNPC.BuffDetailInfo> list = HEPFGNFKAMD.DAGLMGBFNMC(CMIJCFHPPEM);
		if (list != null)
		{
			return list;
		}
		HEPFGNFKAMD.HFJKIOJDCEP(CMIJCFHPPEM);
		return HEPFGNFKAMD.DAGLMGBFNMC(CMIJCFHPPEM);
	}

	public unsafe void PPIFAANLEEM(int AOOKDDNLFPK, uint ALCLHMKDCHH)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(ushort*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public int JGDIIDIGJPP(string LOFOELMBDBM)
	{
		DevelopProperty pAPJDGEPNMB = DHCBOKOAOOE.ONEGOLPDFIB(LOFOELMBDBM);
		int num = 0;
		for (int i = 0; i <= 7; i++)
		{
			FJEPCMPIFJH fJEPCMPIFJH = HOALGCOJFGI(i);
			if (fJEPCMPIFJH != null)
			{
				num += DHCBOKOAOOE.DBCGCFFKLEO(fJEPCMPIFJH.FOFDDIEMHCJ, pAPJDGEPNMB);
			}
		}
		return num;
	}

	public double HIFGGPMANPE(string PAPJDGEPNMB, int DFPCHKLPDKP = 2)
	{
		DevelopProperty aDDHGEFIMJO = PAPJDGEPNMB.FGGNFGFHFCG();
		int num = MCJFPEAMKBF(PAPJDGEPNMB);
		int num2 = PPABBJACPFG(PAPJDGEPNMB, FFOBODMGLFO: false);
		int num3 = JBNODCAIOMJ(PAPJDGEPNMB);
		if (HOMJKCMHFCE.FFGJHANDLLH(aDDHGEFIMJO))
		{
			return num3;
		}
		double value = (double)num + (double)num2 * ((double)num3 / 1000.0);
		return double.Parse(Math.Round(value, DFPCHKLPDKP).ToString("F2"));
	}

	public FJEPCMPIFJH HOALGCOJFGI(int HIBJHKBGELE)
	{
		uint num = LPLECHGMALC(HIBJHKBGELE);
		if (num == 0)
		{
			return null;
		}
		FJEPCMPIFJH result = null;
		if (HIBJHKBGELE == 7)
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.JBBBFAJFIJB.GetDataById(2L).BJHIGAPDGBP;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				uint num2 = repeatedField[i];
				FJEPCMPIFJH dataById = LKPKEOCIFAI.OHLPHAPBCFE.GetDataById(num2);
				if (dataById.ECNNNCPGHBK == KHPNDKKKENF.FEEFMPNHIOM && num >= dataById.GOLBJICPKEE)
				{
					result = dataById;
					num -= dataById.GOLBJICPKEE;
				}
			}
		}
		else
		{
			RepeatedField<uint> repeatedField2 = LKPKEOCIFAI.JBBBFAJFIJB.GetDataById(1L).BJHIGAPDGBP;
			for (int j = 0; j < repeatedField2.Count; j++)
			{
				uint num3 = repeatedField2[j];
				FJEPCMPIFJH dataById2 = LKPKEOCIFAI.OHLPHAPBCFE.GetDataById(num3);
				if (dataById2.ECNNNCPGHBK == HIBJHKBGELE && num >= dataById2.GOLBJICPKEE)
				{
					result = dataById2;
					num -= dataById2.GOLBJICPKEE;
				}
			}
		}
		return result;
	}

	public double PEFAMNDPANK(string LOFOELMBDBM, int DFPCHKLPDKP = 2)
	{
		DevelopProperty aDDHGEFIMJO = LOFOELMBDBM.FGGNFGFHFCG();
		int num = MNFGFOGAECP(LOFOELMBDBM, GFFCHNPBJLJ: false);
		int num2 = PPABBJACPFG(LOFOELMBDBM, FFOBODMGLFO: false);
		int num3 = BEADGDEAFPM(LOFOELMBDBM, GFFCHNPBJLJ: false);
		if (HOMJKCMHFCE.FFGJHANDLLH(aDDHGEFIMJO))
		{
			return num3;
		}
		double value = (double)num + (double)num2 * ((double)num3 / 1000.0);
		return double.Parse(Math.Round(value, DFPCHKLPDKP).ToString("F2"));
	}

	public void FJMDHKENMKH(FFEFCPKIPME PMGFDNOICDB)
	{
		if (DKNLBJLDEBP == null)
		{
			DKNLBJLDEBP = new DKNLBJLDEBP((uint)IHCHOJFOAAJ, PMGFDNOICDB);
		}
	}

	public uint MIPAGLPKDPC(uint CMIJCFHPPEM)
	{
		if (BKNGDPLPPCJ.FEAMHEABEDL(CMIJCFHPPEM))
		{
			uint num = CMIJCFHPPEM / 100;
			foreach (uint item in IHIJPLFHJGK)
			{
				if (item / 100 == num)
				{
					return item;
				}
			}
			return 0u;
		}
		foreach (uint item2 in FFLLGJCCHOO(CMIJCFHPPEM))
		{
			foreach (uint item3 in OLMGEKNINHE)
			{
				if (item2 == item3)
				{
					return item2;
				}
			}
		}
		return 0u;
	}

	public void IOBHAMHPDID()
	{
		DKNLBJLDEBP?.OFLHPEGFHKI();
		if (DKNLBJLDEBP != null)
		{
			Singleton<LIKELBFEHGG>.Instance.GBBKJAJNKNK(OMPKIALFHKL, DKNLBJLDEBP.FMKFMEAFALO);
		}
		DKNLBJLDEBP = null;
	}

	public bool AEHJFOBNOHA()
	{
		if (AFJBHENALFN)
		{
			return false;
		}
		uint cLEJHENANDK = (uint)HBOMEDFIFIM;
		uint num = GOOJKACKHMK.HGMCBKNLAEM.BJBBGOFLBJE;
		if (num != 0)
		{
			MKMOGDHAEGO dataById = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(num);
			if (dataById != null)
			{
				cLEJHENANDK = ((dataById.CHNGIMPJNKH == 0) ? dataById.IHCHOJFOAAJ : dataById.CHNGIMPJNKH);
			}
		}
		return Singleton<JPNCPBHPNLA>.Instance.FIHAGECDHMC(GOPBIHCCKAD.BJHIGAPDGBP, cLEJHENANDK);
	}

	private void CDCJFDIKBEF(ref List<uint> FBKEOILLGCB, ref List<uint> FBCNHAGMOKE)
	{
		if (DHANAGEHHOM == null)
		{
			return;
		}
		NHOIOIDPKAC.Clear();
		NHOIOIDPKAC.AddRange(FBKEOILLGCB);
		NHOIOIDPKAC.AddRange(FBCNHAGMOKE);
		foreach (uint item in DHANAGEHHOM.IPBAKPFEIOL)
		{
			if (item == 0)
			{
				continue;
			}
			NDODIDCKCDK dataById = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(item);
			if (dataById != null && dataById.OGGEICGJACC == 1)
			{
				DEHPPKFGHFD dataById2 = LKPKEOCIFAI.IIPFHIKAMBB.GetDataById(dataById.NDCKBDPDMNL);
				if (dataById2 != null)
				{
					_ = 0u | (FPMHLCHFNML(ref FBKEOILLGCB, dataById2.CBBBOANKEJM, dataById2.BMELCJGLLJJ) ? 1u : 0u) | (FPMHLCHFNML(ref FBKEOILLGCB, dataById2.BOMHCDPMJLP, dataById2.BLINAFAIFGH) ? 1u : 0u) | (FPMHLCHFNML(ref FBKEOILLGCB, dataById2.INACFAIKMOG, dataById2.PLNOIHCLDIL) ? 1u : 0u);
					FPMHLCHFNML(ref FBKEOILLGCB, dataById2.NAGELPLIGDI, dataById2.FAHOCGENOMC);
				}
			}
		}
		NHOIOIDPKAC.Clear();
	}

	public void PIJGCJOHBDF(uint JACONMNICNN)
	{
		if (JACONMNICNN == 0)
		{
			CKDIADFJJIF = 0u;
			JACONMNICNN = DHANAGEHHOM?.LMDNLBCMGBO ?? KHPNDKKKENF.LOOJIMMPAKK;
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(JACONMNICNN);
			if (dataById != null)
			{
				MBBPEFCLGGF = dataById.MMLHFJHBGHG;
			}
		}
		else
		{
			CKDIADFJJIF = JACONMNICNN;
			OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(JACONMNICNN);
			if (dataById2 != null)
			{
				MBBPEFCLGGF = dataById2.MMLHFJHBGHG;
			}
		}
	}

	private void LMAOLOGNHKC()
	{
		List<uint> list = new List<uint>();
		if (DHANAGEHHOM != null)
		{
			list.AddRange(DHANAGEHHOM.IPBAKPFEIOL);
			list.AddRange(DHANAGEHHOM.FIBMEDLEBAH);
		}
		JGJMBALAEIA = new EEEDIEHKNPC(KKEKLOFIBOE, list, StageSide.Player1, 0L);
	}

	public int IMFKCEDGHFP(uint CLJAGNNBCDP)
	{
		if (DBJNAJKENGE != null)
		{
			return DBJNAJKENGE.Values.ToList().get_Item((int)(CLJAGNNBCDP - 1));
		}
		return 1;
	}

	public IReadOnlyCollection<uint> PCAKOLLKIBN()
	{
		return Singleton<IPOOJMGOLIE>.Instance.GFANLHGPIOO(OMPKIALFHKL)?.MJBDNLBMIKG();
	}

	public int MIHIKCOOMJK(bool EFHMLPBLBNG = true)
	{
		if (GOPBIHCCKAD.BDOACHPHOKE)
		{
			return 0;
		}
		if (AFJBHENALFN)
		{
			return Singleton<JPNCPBHPNLA>.Instance.BDHCIDKGAEF(GOPBIHCCKAD);
		}
		int num = 0;
		num += KBJPAALKACI();
		if (EFHMLPBLBNG && num != 0)
		{
			return num;
		}
		num += FGDKKHBLFHF();
		if (EFHMLPBLBNG && num != 0)
		{
			return num;
		}
		num += CNGDLJMNBHD();
		if (EFHMLPBLBNG && num != 0)
		{
			return num;
		}
		num += JDEEKEHDEKM();
		if (EFHMLPBLBNG && num != 0)
		{
			return num;
		}
		num += INKONKDBGHL();
		if (EFHMLPBLBNG && num != 0)
		{
			return num;
		}
		bool flag = Singleton<HGEHPKLBIDM>.Instance.FLHJDEMNJOP(OMPKIALFHKL) && Singleton<HGEHPKLBIDM>.Instance.IAJEAFBLOHF();
		num += (flag ? 1 : 0);
		if (EFHMLPBLBNG && num != 0)
		{
			return num;
		}
		num += LIICKMIAAHB();
		if (EFHMLPBLBNG && num != 0)
		{
			return num;
		}
		num += (Singleton<CBKFICBBIIB>.Instance.HLIAJLOEGJE(this) ? 1 : 0);
		if (EFHMLPBLBNG && num != 0)
		{
			return num;
		}
		num += (Singleton<JPNCPBHPNLA>.Instance.OBODHGIKNHH(OMPKIALFHKL) ? 1 : 0);
		if (EFHMLPBLBNG)
		{
			return num;
		}
		return num;
	}

	public List<CCLIEPEBJPB> MCNEODGEGIH(List<CCLIEPEBJPB> LKFDPPBGDAJ, ulong EICKOKPLAJM)
	{
		DBJHHBGDOIO CS_0024_003C_003E8__locals5 = new DBJHHBGDOIO();
		LANJBONMIKL(LKFDPPBGDAJ);
		BPKFPDPPKMO dataById = LKPKEOCIFAI.GFBJDMBONNP.GetDataById(OMPKIALFHKL);
		if (dataById == null)
		{
			return LKFDPPBGDAJ;
		}
		List<ILGKLIAGPHP> list = new List<ILGKLIAGPHP>();
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			ILGKLIAGPHP dataById2 = LKPKEOCIFAI.KFHNJOCLGEC.GetDataById(item);
			list.Add(dataById2);
		}
		list = list.OrderBy((ILGKLIAGPHP o) => o.OFEAMDIDEMG).ToList();
		uint num = 2147483647u;
		CS_0024_003C_003E8__locals5.curRank = 0u;
		ILGKLIAGPHP iLGKLIAGPHP = null;
		CCLIEPEBJPB cCLIEPEBJPB = null;
		for (int num2 = 0; num2 < LKFDPPBGDAJ.Count; num2++)
		{
			CCLIEPEBJPB cCLIEPEBJPB2 = LKFDPPBGDAJ.get_Item(num2);
			if (cCLIEPEBJPB2.IHCHOJFOAAJ == EICKOKPLAJM)
			{
				cCLIEPEBJPB = cCLIEPEBJPB2;
			}
			if (CS_0024_003C_003E8__locals5.curRank > cCLIEPEBJPB2.IILPPJKCLIO)
			{
				continue;
			}
			foreach (ILGKLIAGPHP item2 in list)
			{
				if (num < item2.OFEAMDIDEMG)
				{
					break;
				}
				if (num > item2.OFEAMDIDEMG && item2.CHNGIMPJNKH.Contains(cCLIEPEBJPB2.CMJCEJMNODO))
				{
					num = item2.OFEAMDIDEMG;
					CS_0024_003C_003E8__locals5.curRank = cCLIEPEBJPB2.IILPPJKCLIO;
					iLGKLIAGPHP = item2;
					break;
				}
			}
		}
		if (iLGKLIAGPHP != null)
		{
			int index = LKFDPPBGDAJ.FindIndex((CCLIEPEBJPB w) => w.IILPPJKCLIO == CS_0024_003C_003E8__locals5.curRank);
			List<ulong> list2 = new List<ulong>();
			int num3 = LKFDPPBGDAJ.Count - 1;
			while (num3 >= 0)
			{
				CCLIEPEBJPB cCLIEPEBJPB3 = LKFDPPBGDAJ.get_Item(num3);
				if (list2.Contains(cCLIEPEBJPB3.IHCHOJFOAAJ))
				{
					num3--;
					continue;
				}
				list2.Add(cCLIEPEBJPB3.IHCHOJFOAAJ);
				if (cCLIEPEBJPB3.IILPPJKCLIO != CS_0024_003C_003E8__locals5.curRank)
				{
					num3--;
					continue;
				}
				if (!iLGKLIAGPHP.CHNGIMPJNKH.Contains(cCLIEPEBJPB3.CMJCEJMNODO))
				{
					num3--;
					continue;
				}
				cCLIEPEBJPB3.IMCIKEHDNIM = true;
				LKFDPPBGDAJ.Remove(cCLIEPEBJPB3);
				LKFDPPBGDAJ.Insert(index, cCLIEPEBJPB3);
			}
		}
		if (cCLIEPEBJPB != null)
		{
			LKFDPPBGDAJ.Remove(cCLIEPEBJPB);
			LKFDPPBGDAJ.Insert(0, cCLIEPEBJPB);
		}
		return LKFDPPBGDAJ;
	}

	public int KHLPIOCKIOB(string PAPJDGEPNMB)
	{
		DevelopProperty aDDHGEFIMJO = PAPJDGEPNMB.FGGNFGFHFCG();
		int num = FONICOJICOM(PAPJDGEPNMB);
		int num2 = PPABBJACPFG(PAPJDGEPNMB, FFOBODMGLFO: false);
		int num3 = CDLMNFNJMLL(PAPJDGEPNMB);
		if (HOMJKCMHFCE.FFGJHANDLLH(aDDHGEFIMJO))
		{
			return num3;
		}
		return num + GFMath.CeilToInt((float)num2 * ((float)num3 / 1000f));
	}

	public int KGBNDOJLJPJ(string LOFOELMBDBM)
	{
		DevelopProperty pAPJDGEPNMB = DHCBOKOAOOE.ONEGOLPDFIB(LOFOELMBDBM);
		List<uint> list = GGIJFLAKKLC();
		int num = 0;
		foreach (uint item in list)
		{
			num += DHCBOKOAOOE.DBCGCFFKLEO(item, pAPJDGEPNMB);
		}
		return num;
	}

	public double HCICAIBAFJJ(string LOFOELMBDBM)
	{
		DevelopProperty developProperty = LOFOELMBDBM.FGGNFGFHFCG();
		int num = KGBNDOJLJPJ(LOFOELMBDBM);
		int num2 = PPABBJACPFG(LOFOELMBDBM, FFOBODMGLFO: false);
		List<uint> list = GGIJFLAKKLC();
		double num3 = 0.0;
		foreach (uint item in list)
		{
			num3 += (double)DHCBOKOAOOE.ILBMMLIJCGI(item, LOFOELMBDBM);
		}
		if (!HOMJKCMHFCE.FFGJHANDLLH(developProperty))
		{
			num3 += (double)num2 * ((double)num / 1000.0);
		}
		DHBOADAMEPN dataById = LKPKEOCIFAI.JOAPJHAPEFF.GetDataById((long)developProperty);
		if (dataById.OIPKEAMLJCO != 0)
		{
			num3 += HCICAIBAFJJ(((DevelopProperty)dataById.OIPKEAMLJCO).OCIGKCMKFJN());
		}
		return num3;
	}

	public unsafe void NEAIPIDAKNN()
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(ushort*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public static bool OMGACANCKJM(uint LJBBKECGECO, uint NDBPCOODEOP)
	{
		if (LJBBKECGECO == NDBPCOODEOP)
		{
			return true;
		}
		return LKPKEOCIFAI.GJCANLMIECC.GetDataById(LJBBKECGECO).CGICCNONPAJ.Contains(NDBPCOODEOP);
	}

	private EOICOPLMKAL KJFKOMLDANH()
	{
		KKLAAACDPCL(out OLMGEKNINHE, JNBGDIEACLI: true);
		KKLAAACDPCL(out AEHAKNLFPPL, JNBGDIEACLI: false);
		BCFBMJAAEDE();
		KLEHIPDKGHC();
		LHPKOLANOMD();
		NCCPIOPLKJE();
		PGNHOGKAKNK();
		HHKNNFPFNDA();
		KAFLJBGJMBD();
		if (DHANAGEHHOM != null)
		{
			FJMDHKENMKH(DHANAGEHHOM);
		}
		return this;
	}
}
