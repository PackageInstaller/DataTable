using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GKDBHGODLOK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private abstract class GDBEKFMANCH
	{
		protected uint FFEKBIMOLKK;

		protected EDMDMPHADHM BLFOEJILJML;

		protected Text IAPMKEEDCFA;

		protected Text HELBENEJFGD;

		protected Button LGIJLGKEHGO;

		protected Animator AMJLOGNJABH;

		protected GameObject JKKICAIJMFE;

		protected Text OKKKBEKNCMN;

		protected abstract void HPOMOPFMMLA();

		public bool HIIEBPJCGFN()
		{
			if (!MGOMLMNJBOA())
			{
				return false;
			}
			if (PlayerPrefs.GetInt(GFCCEGCNCLD()) != 1)
			{
				return true;
			}
			return GMGDHOOCDEN();
		}

		protected abstract void GJBKKHADHDA(out long FEAGEMNHLIM, out long KEBMMDLKJJG);

		public Button MJLBLFMILPK()
		{
			return LGIJLGKEHGO;
		}

		public void LFOBCGNGCPB()
		{
			GJBKKHADHDA(out var FEAGEMNHLIM, out var KEBMMDLKJJG);
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (num < FEAGEMNHLIM)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272000));
				return;
			}
			if (num > KEBMMDLKJJG)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272001));
				return;
			}
			PlayerPrefs.SetInt(GFCCEGCNCLD(), 1);
			HPOMOPFMMLA();
			JKKICAIJMFE.SetActive(HIIEBPJCGFN());
		}

		public bool IOOIJIKCDLO(Text POMFNBJIKHB, Text FEPDMADCGIA, Button ILBHDFODPJI, Animator JEDHEGIGAOL, Transform HDNDPBNGFDI, Text INLCPEBICPJ = null)
		{
			IAPMKEEDCFA = POMFNBJIKHB;
			HELBENEJFGD = FEPDMADCGIA;
			LGIJLGKEHGO = ILBHDFODPJI;
			AMJLOGNJABH = JEDHEGIGAOL;
			JKKICAIJMFE = HDNDPBNGFDI.gameObject;
			OKKKBEKNCMN = INLCPEBICPJ;
			GJBKKHADHDA(out var FEAGEMNHLIM, out var KEBMMDLKJJG);
			if (POMFNBJIKHB != null)
			{
				POMFNBJIKHB.text = OOIIANCJLMP(FEAGEMNHLIM);
			}
			if (FEPDMADCGIA != null)
			{
				FEPDMADCGIA.text = OOIIANCJLMP(KEBMMDLKJJG);
			}
			MHCKECCEIAH.DCCGIKDBLPO(LGIJLGKEHGO).onClick = (GameObject PJIBLJBPEAO) =>
			{
				LFOBCGNGCPB();
			};
			JKKICAIJMFE.SetActive(HIIEBPJCGFN());
			return HPEKGOLDKMC();
		}

		public GameObject MGCOPDABNFO()
		{
			return JKKICAIJMFE;
		}

		[CompilerGenerated]
		private void KKFBAJFFAAC(GameObject PJIBLJBPEAO)
		{
			LFOBCGNGCPB();
		}

		protected string DIOJNKKBDNB()
		{
			return $"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_WelfareItemUnlock_{FFEKBIMOLKK}";
		}

		protected abstract bool HPEKGOLDKMC();

		protected virtual string GFCCEGCNCLD()
		{
			return $"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_WelfareItemClick_{FFEKBIMOLKK}";
		}

		public GDBEKFMANCH(uint IHCHOJFOAAJ)
		{
			FFEKBIMOLKK = IHCHOJFOAAJ;
			BLFOEJILJML = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(IHCHOJFOAAJ);
		}

		protected abstract bool GMGDHOOCDEN();

		public bool MGOMLMNJBOA()
		{
			GJBKKHADHDA(out var FEAGEMNHLIM, out var KEBMMDLKJJG);
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (FEAGEMNHLIM < num)
			{
				return KEBMMDLKJJG > num;
			}
			return false;
		}
	}

	private class OPAGEINDKPL : GDBEKFMANCH
	{
		public AKIKFKDOLOF IMFFABOJCDB;

		public OPAGEINDKPL(uint IHCHOJFOAAJ)
			: base(IHCHOJFOAAJ)
		{
			IMFFABOJCDB = LKPKEOCIFAI.FPMDIMOIMCJ.GetDataById(BLFOEJILJML.IMBDBDFDNLH);
		}

		protected override bool HPEKGOLDKMC()
		{
			AMJLOGNJABH.SetBool("Claimed", HIIEBPJCGFN());
			return false;
		}

		protected override void HPOMOPFMMLA()
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDiscountCouponDialog, BLFOEJILJML.IMBDBDFDNLH);
		}

		protected override bool GMGDHOOCDEN()
		{
			return HGHMECHBDHE.DFMMFMLGDAK(IMFFABOJCDB.OLJNLKIMMFB[0]) == DIOOFOPGADF.CanReceive;
		}

		protected override void GJBKKHADHDA(out long FEAGEMNHLIM, out long KEBMMDLKJJG)
		{
			NJLJGIPKOMP.DGCBFFDIDHM(IMFFABOJCDB.OBEPKIONOOC, out FEAGEMNHLIM, out KEBMMDLKJJG);
		}
	}

	private class FLNBLMPMBOI : GDBEKFMANCH
	{
		public DALANANJKPD CNFBCGDDJPI;

		protected IONLBPFBHCB PIKCELLAMFC;

		protected override void GJBKKHADHDA(out long FEAGEMNHLIM, out long KEBMMDLKJJG)
		{
			NJLJGIPKOMP.DGCBFFDIDHM(LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(CNFBCGDDJPI.DJLAMPPNPGE[0]).JCBIJCJMMHJ, out FEAGEMNHLIM, out KEBMMDLKJJG);
		}

		protected override void HPOMOPFMMLA()
		{
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)BLFOEJILJML.KNEMMMIOCAB);
		}

		protected override bool HPEKGOLDKMC()
		{
			GJBKKHADHDA(out var _, out var KEBMMDLKJJG);
			OKKKBEKNCMN.text = NJLJGIPKOMP.DPNHHMCGAOC(KEBMMDLKJJG);
			return false;
		}

		public FLNBLMPMBOI(uint IHCHOJFOAAJ)
			: base(IHCHOJFOAAJ)
		{
			CNFBCGDDJPI = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(BLFOEJILJML.IMBDBDFDNLH);
		}

		protected override bool GMGDHOOCDEN()
		{
			return Singleton<MGAKAMGODCN>.Instance.JLGFPBMFODC(CNFBCGDDJPI.IHCHOJFOAAJ, 0u);
		}
	}

	private class BEMFMGMINGD : GDBEKFMANCH
	{
		protected IONLBPFBHCB PIKCELLAMFC;

		protected override void HPOMOPFMMLA()
		{
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)BLFOEJILJML.KNEMMMIOCAB);
		}

		protected override bool HPEKGOLDKMC()
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		protected override bool GMGDHOOCDEN()
		{
			return Singleton<AGGGDPHMFMI>.Instance.HIIEBPJCGFN(PIKCELLAMFC.IHCHOJFOAAJ);
		}

		public BEMFMGMINGD(uint IHCHOJFOAAJ)
			: base(IHCHOJFOAAJ)
		{
			PIKCELLAMFC = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BLFOEJILJML.IMBDBDFDNLH);
		}

		protected override void GJBKKHADHDA(out long FEAGEMNHLIM, out long KEBMMDLKJJG)
		{
			FEAGEMNHLIM = PIKCELLAMFC.PJGLDKEOBNI;
			KEBMMDLKJJG = PIKCELLAMFC.DPNEGCDHJHI;
		}
	}

	private class HEAFHCLFPCD : BEMFMGMINGD
	{
		protected override bool HPEKGOLDKMC()
		{
			bool value = Singleton<AGGGDPHMFMI>.Instance.AGANGBMGGCI(PIKCELLAMFC.IHCHOJFOAAJ) || !Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(PIKCELLAMFC.IHCHOJFOAAJ);
			AMJLOGNJABH.SetBool("Finish", value);
			return false;
		}

		protected override void HPOMOPFMMLA()
		{
			if (!Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(PIKCELLAMFC.IHCHOJFOAAJ))
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260172));
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)BLFOEJILJML.KNEMMMIOCAB);
			}
		}

		public HEAFHCLFPCD(uint IHCHOJFOAAJ)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 100;
			/*Error near IL_0004: Unknown opcode: 0xEC*/;
		}
	}

	private class FHNCHMIHAHD : BEMFMGMINGD
	{
		protected override bool HPEKGOLDKMC()
		{
			AMJLOGNJABH.SetBool("Finish", !MGOMLMNJBOA());
			return false;
		}

		public FHNCHMIHAHD(uint IHCHOJFOAAJ)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 100;
			/*Error near IL_0004: Unknown opcode: 0xEC*/;
		}
	}

	private class AJGJCEFGBHL : BEMFMGMINGD
	{
		public AJGJCEFGBHL(uint IHCHOJFOAAJ)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 100;
			/*Error near IL_0004: Unknown opcode: 0xEC*/;
		}

		protected override bool HPEKGOLDKMC()
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
			{
				/*Error near IL_0002: Not a type handle*/;
			}
			if (/*Error near IL_0024: Stack underflow*/ == checked(/*Error near IL_001f: Stack underflow*/ * /*Error near IL_001f: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0025: Stack underflow*/& /*Error near IL_0025: Stack underflow*/;
			/*Error near IL_0025: Unknown opcode: 0xBE*/;
		}
	}

	private class HMJNOOKFKAG : BEMFMGMINGD
	{
		protected override bool HPEKGOLDKMC()
		{
			OKKKBEKNCMN.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260350), Singleton<DPOEAGPDNJG>.Instance.PNIGIDAHIKB(PIKCELLAMFC.IHCHOJFOAAJ));
			return false;
		}

		public HMJNOOKFKAG(uint IHCHOJFOAAJ)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 100;
			/*Error near IL_0004: Unknown opcode: 0xEC*/;
		}
	}

	private class LHCNHEKENFL : BEMFMGMINGD
	{
		public LHCNHEKENFL(uint IHCHOJFOAAJ)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 100;
			/*Error near IL_0004: Unknown opcode: 0xEC*/;
		}

		protected override bool HPEKGOLDKMC()
		{
			AMJLOGNJABH.SetBool("Finish", Singleton<GAGOEMAOEOB>.Instance.MBJDDDOOAKG(uint.Parse(PIKCELLAMFC.NEFPHCKAMHC)));
			return false;
		}
	}

	private class IPFBLHIPMBD : BEMFMGMINGD
	{
		public IPFBLHIPMBD(uint IHCHOJFOAAJ)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 100;
			/*Error near IL_0004: Unknown opcode: 0xEC*/;
		}

		protected override bool HPEKGOLDKMC()
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
			{
				/*Error near IL_0002: Not a type handle*/;
			}
			if (/*Error near IL_0024: Stack underflow*/ == checked(/*Error near IL_001f: Stack underflow*/ * /*Error near IL_001f: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0025: Stack underflow*/& /*Error near IL_0025: Stack underflow*/;
			/*Error near IL_0025: Unknown opcode: 0xBE*/;
		}
	}

	private class BMDMKHKENGO : GDBEKFMANCH
	{
		protected override bool HPEKGOLDKMC()
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		protected override void GJBKKHADHDA(out long FEAGEMNHLIM, out long KEBMMDLKJJG)
		{
			PPFOGGEBJNC dataById = LKPKEOCIFAI.GJLHJFLIMKG.GetDataById(BLFOEJILJML.IMBDBDFDNLH);
			FEAGEMNHLIM = dataById.ACFFDNHHDGH;
			KEBMMDLKJJG = dataById.GINCOJIAGKC;
		}

		protected override void HPOMOPFMMLA()
		{
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)BLFOEJILJML.KNEMMMIOCAB);
		}

		public BMDMKHKENGO(uint IHCHOJFOAAJ)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 116;
			/*Error near IL_0004: Unknown opcode: 0xEC*/;
		}

		protected override bool GMGDHOOCDEN()
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	private class FGABGJICJAA : GDBEKFMANCH
	{
		protected override void GJBKKHADHDA(out long FEAGEMNHLIM, out long KEBMMDLKJJG)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ != (int)(uint)(/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0006: Invalid metadata token*/;
		}

		public FGABGJICJAA(uint IHCHOJFOAAJ)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 116;
			/*Error near IL_0004: Unknown opcode: 0xEC*/;
		}

		protected override bool HPEKGOLDKMC()
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		protected override bool GMGDHOOCDEN()
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		protected override void HPOMOPFMMLA()
		{
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)BLFOEJILJML.KNEMMMIOCAB);
		}
	}

	private class FMMFGJLAMIM : GDBEKFMANCH
	{
		protected IONLBPFBHCB OLONMADBMHF;

		protected IONLBPFBHCB BOOPLDMFHHG;

		protected IONLBPFBHCB MJBFEHJEPDK;

		protected override string GFCCEGCNCLD()
		{
			return base.GFCCEGCNCLD() + ODKMKPEEOKP().IHCHOJFOAAJ;
		}

		protected override void HPOMOPFMMLA()
		{
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)BLFOEJILJML.KNEMMMIOCAB);
		}

		private IONLBPFBHCB ODKMKPEEOKP()
		{
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (OLONMADBMHF.PJGLDKEOBNI < num && OLONMADBMHF.DPNEGCDHJHI > num)
			{
				return OLONMADBMHF;
			}
			if (BOOPLDMFHHG.PJGLDKEOBNI < num && BOOPLDMFHHG.DPNEGCDHJHI > num)
			{
				return BOOPLDMFHHG;
			}
			if (MJBFEHJEPDK.PJGLDKEOBNI < num && MJBFEHJEPDK.DPNEGCDHJHI > num)
			{
				return MJBFEHJEPDK;
			}
			return OLONMADBMHF;
		}

		protected override bool HPEKGOLDKMC()
		{
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (OLONMADBMHF.PJGLDKEOBNI > num)
			{
				AMJLOGNJABH.SetInteger("State", 0);
				OKKKBEKNCMN.text = HOMJKCMHFCE.OEFJKLGKDEC(260391);
			}
			if (OLONMADBMHF.PJGLDKEOBNI < num && OLONMADBMHF.DPNEGCDHJHI > num)
			{
				OKKKBEKNCMN.text = HOMJKCMHFCE.OEFJKLGKDEC(260335);
				if (MGOMLMNJBOA() && PlayerPrefs.GetInt(DIOJNKKBDNB()) != 1)
				{
					PlayerPrefs.SetInt(DIOJNKKBDNB(), 1);
					AMJLOGNJABH.SetInteger("State", 1);
					return true;
				}
				AMJLOGNJABH.SetInteger("State", 2);
			}
			if (BOOPLDMFHHG.PJGLDKEOBNI < num && BOOPLDMFHHG.DPNEGCDHJHI > num)
			{
				OKKKBEKNCMN.text = HOMJKCMHFCE.OEFJKLGKDEC(260336);
				AMJLOGNJABH.SetInteger("State", 3);
			}
			if (MJBFEHJEPDK.PJGLDKEOBNI < num && MJBFEHJEPDK.DPNEGCDHJHI > num)
			{
				OKKKBEKNCMN.text = HOMJKCMHFCE.OEFJKLGKDEC(260337);
				AMJLOGNJABH.SetInteger("State", 4);
			}
			if (MJBFEHJEPDK.DPNEGCDHJHI < num)
			{
				OKKKBEKNCMN.text = HOMJKCMHFCE.OEFJKLGKDEC(260338);
				AMJLOGNJABH.SetInteger("State", 5);
			}
			return false;
		}

		protected override bool GMGDHOOCDEN()
		{
			return Singleton<AGGGDPHMFMI>.Instance.HIIEBPJCGFN(ODKMKPEEOKP().IHCHOJFOAAJ);
		}

		public FMMFGJLAMIM(uint IHCHOJFOAAJ)
			: base(IHCHOJFOAAJ)
		{
			RepeatedField<uint> repeatedField = BLFOEJILJML.KIGFCKJIJIA;
			OLONMADBMHF = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(repeatedField[0]);
			BOOPLDMFHHG = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(repeatedField[1]);
			MJBFEHJEPDK = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(repeatedField[2]);
		}

		protected override void GJBKKHADHDA(out long FEAGEMNHLIM, out long KEBMMDLKJJG)
		{
			FEAGEMNHLIM = OLONMADBMHF.PJGLDKEOBNI;
			KEBMMDLKJJG = MJBFEHJEPDK.DPNEGCDHJHI;
		}
	}

	public static uint OEILEEOHFNO = 104u;

	private static Dictionary<uint, GDBEKFMANCH> IIEGOFLLEDA;

	private Action ANJOHJCAHBJ;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Text IPKKMCNEFKN;

	private Text EGIKCFCIMBD;

	private RectTransform DBLPGCHHCGH;

	private ScrollRect LMENDEHAAFE;

	private RectTransform BPHOHGJFFDP;

	private Text HBKOAFOCGAN;

	private Text ANAIKKDPOBG;

	private GFButton IBDOIFFIJAF;

	private Animator NOBOECMMMON;

	private RectTransform ELKPANCNJII;

	private RectTransform HFGHFMJGDEH;

	private Text JGHDILNDAIK;

	private Text EKBMJNMCACJ;

	private GFButton PGILEMKHJJI;

	private Animator PLELNHNOPCI;

	private RectTransform ICFFMEBDPKD;

	private Text AAFCNJJMODE;

	private Text DLCMBHDFBNI;

	private Text OIEMMDGFIAC;

	private GFButton PIHOEBAIMMJ;

	private Animator DLEPJNBDHCN;

	private RectTransform ACCPNFCKINK;

	private Text JOCHINBFCIC;

	private Text LCEEKNADCEF;

	private GFButton GCEODMCFFBI;

	private Animator ILCPLELFBBE;

	private RectTransform OIAMNLDEBJA;

	private Text NAFMDEMBPDP;

	private Text PJPIDIGGGND;

	private GFButton PDIDFMOMBOA;

	private Animator IMALHPGGJMA;

	private RectTransform NILOPEIGBAL;

	private Text ACDNAOJGJDL;

	private Text OLHMPOEGOOB;

	private GFButton KDLPIOLPJMO;

	private Animator GFMFCELMICP;

	private RectTransform EBNNDFKONAO;

	private Text NEJLJFNHALL;

	private Text AEFPAMKOPHB;

	private GFButton PPJEJIMIMKI;

	private Animator HCKDIECBBHL;

	private RectTransform HJJALFBNGNL;

	private Text FPLKGOLEHLH;

	private Text ANAKPGOAALF;

	private Text CMCABMMICDO;

	private GFButton BAADLNHMKDK;

	private Animator HIKPPJKKOJE;

	private RectTransform CFPIFKFOPEE;

	private Text BEGDDJNPMJH;

	private Text LOPNLJCDAEH;

	private GFButton OJINKHHKIMM;

	private Animator MOJCIGONLPF;

	private RectTransform GOGHILKJFAB;

	private GFButton FCMNOBCFLKI;

	private RectTransform EBGDOPCBJEK;

	private Text HGEPFEJFHFB;

	private Text JNHGLOBGNHH;

	private GFButton OCJAMMINEEM;

	private Animator GHABDNFJLBB;

	private RectTransform JNPGEKKOOEI;

	private GFButton JJLMDICGOGJ;

	private Animator COIEAPIOOBK;

	private Text NALCNMEMAIE;

	private Text MNLNKMJHPAM;

	private RectTransform NNOHABOBNAP;

	private GFButton DHEGCGJFFEH;

	private Animator AOJHAEIMHHO;

	private RectTransform FKBCADKDMOG;

	private RectTransform NKIPNGIMNAI;

	private RectTransform ENBLCMDFKPD;

	private Text OPKNOMLMPDA;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			ANJOHJCAHBJ?.Invoke();
		};
		MHCKECCEIAH.DCCGIKDBLPO(FCMNOBCFLKI).onClick = (GameObject PJIBLJBPEAO) =>
		{
			EBGDOPCBJEK.gameObject.SetActive(!EBGDOPCBJEK.gameObject.activeSelf);
			PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "DailyAnniversary" + OEILEEOHFNO, EBGDOPCBJEK.gameObject.activeSelf ? 1 : 0);
		};
		EBGDOPCBJEK.gameObject.SetActive(PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "DailyAnniversary" + OEILEEOHFNO) == 1);
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "DailyAnniversary", (int)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		OLNBBCAONFF dataById = LKPKEOCIFAI.EGDBLNPADIB.GetDataById(OEILEEOHFNO);
		IPKKMCNEFKN.text = OOIIANCJLMP((uint)dataById.ACFFDNHHDGH);
		EGIKCFCIMBD.text = OOIIANCJLMP((uint)dataById.EIDLLAIHCCC);
	}

	private void OJMJNLKDBKG()
	{
		uint num = 0u;
		if (IIEGOFLLEDA.get_Item(10401u).IOOIJIKCDLO(JGHDILNDAIK, EKBMJNMCACJ, PGILEMKHJJI, PLELNHNOPCI, ICFFMEBDPKD, AAFCNJJMODE))
		{
			num = 10401u;
		}
		if (IIEGOFLLEDA.get_Item(10402u).IOOIJIKCDLO(HBKOAFOCGAN, ANAIKKDPOBG, IBDOIFFIJAF, NOBOECMMMON, ELKPANCNJII))
		{
			num = 10402u;
		}
		if (IIEGOFLLEDA.get_Item(10403u).IOOIJIKCDLO(DLCMBHDFBNI, OIEMMDGFIAC, PIHOEBAIMMJ, DLEPJNBDHCN, ACCPNFCKINK))
		{
			num = 10403u;
		}
		if (IIEGOFLLEDA.get_Item(10404u).IOOIJIKCDLO(JOCHINBFCIC, LCEEKNADCEF, GCEODMCFFBI, ILCPLELFBBE, OIAMNLDEBJA))
		{
			num = 10404u;
		}
		if (IIEGOFLLEDA.get_Item(10405u).IOOIJIKCDLO(NAFMDEMBPDP, PJPIDIGGGND, PDIDFMOMBOA, IMALHPGGJMA, NILOPEIGBAL))
		{
			num = 10405u;
		}
		if (IIEGOFLLEDA.get_Item(10406u).IOOIJIKCDLO(ANAKPGOAALF, CMCABMMICDO, BAADLNHMKDK, HIKPPJKKOJE, CFPIFKFOPEE, OPKNOMLMPDA))
		{
			num = 10406u;
		}
		if (IIEGOFLLEDA.get_Item(10407u).IOOIJIKCDLO(NEJLJFNHALL, AEFPAMKOPHB, PPJEJIMIMKI, HCKDIECBBHL, HJJALFBNGNL, FPLKGOLEHLH))
		{
			num = 10407u;
		}
		if (IIEGOFLLEDA.get_Item(10408u).IOOIJIKCDLO(BEGDDJNPMJH, LOPNLJCDAEH, OJINKHHKIMM, MOJCIGONLPF, GOGHILKJFAB))
		{
			num = 10408u;
		}
		if (IIEGOFLLEDA.get_Item(10409u).IOOIJIKCDLO(HGEPFEJFHFB, JNHGLOBGNHH, OCJAMMINEEM, GHABDNFJLBB, JNPGEKKOOEI))
		{
			num = 10409u;
		}
		if (IIEGOFLLEDA.get_Item(10410u).IOOIJIKCDLO(ACDNAOJGJDL, OLHMPOEGOOB, KDLPIOLPJMO, GFMFCELMICP, EBNNDFKONAO))
		{
			num = 10410u;
		}
		if (IIEGOFLLEDA.get_Item(10411u).IOOIJIKCDLO(NALCNMEMAIE, MNLNKMJHPAM, JJLMDICGOGJ, COIEAPIOOBK, NNOHABOBNAP))
		{
			num = 10411u;
		}
		if (IIEGOFLLEDA.get_Item(10412u).IOOIJIKCDLO(null, null, DHEGCGJFFEH, AOJHAEIMHHO, FKBCADKDMOG))
		{
			num = 10412u;
		}
		if (num != 0)
		{
			GameObject gameObject = IIEGOFLLEDA.get_Item(num).MJLBLFMILPK()?.gameObject;
			if (gameObject != null)
			{
				Vector3 vector = HFGHFMJGDEH.InverseTransformPoint(gameObject.transform.position);
				Vector2 anchoredPosition = HFGHFMJGDEH.anchoredPosition;
				anchoredPosition.x = EANLGNOHIBE.GetComponent<RectTransform>().rect.width / 2f - vector.x;
				anchoredPosition.x = Mathf.Min(anchoredPosition.x, 0f);
				anchoredPosition.x = Mathf.Max(anchoredPosition.x, EANLGNOHIBE.GetComponent<RectTransform>().rect.width - HFGHFMJGDEH.rect.width);
				HFGHFMJGDEH.anchoredPosition = anchoredPosition;
			}
		}
	}

	private static void KPHBBGHKJFB()
	{
		if (IIEGOFLLEDA == null)
		{
			IIEGOFLLEDA = new Dictionary<uint, GDBEKFMANCH>();
			IIEGOFLLEDA.Add(10401u, new FLNBLMPMBOI(10401u));
			IIEGOFLLEDA.Add(10402u, new OPAGEINDKPL(10402u));
			IIEGOFLLEDA.Add(10403u, new BEMFMGMINGD(10403u));
			IIEGOFLLEDA.Add(10404u, new HEAFHCLFPCD(10404u));
			IIEGOFLLEDA.Add(10405u, new FHNCHMIHAHD(10405u));
			IIEGOFLLEDA.Add(10406u, new FMMFGJLAMIM(10406u));
			IIEGOFLLEDA.Add(10407u, new HMJNOOKFKAG(10407u));
			IIEGOFLLEDA.Add(10408u, new LHCNHEKENFL(10408u));
			IIEGOFLLEDA.Add(10409u, new BMDMKHKENGO(10409u));
			IIEGOFLLEDA.Add(10410u, new AJGJCEFGBHL(10410u));
			IIEGOFLLEDA.Add(10411u, new FGABGJICJAA(10411u));
			IIEGOFLLEDA.Add(10412u, new IPFBLHIPMBD(10412u));
		}
	}

	[CompilerGenerated]
	private void ANMEIOMIMLL(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		ANJOHJCAHBJ?.Invoke();
	}

	private static string OOIIANCJLMP(long DJBGJECPPLA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error near IL_0003: Unknown opcode: 0xAD*/;
	}

	public GKDBHGODLOK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null && BLBAOLKJKLI.CEGOMBCLFEM is EOICJMJAIJO eOICJMJAIJO)
		{
			ANJOHJCAHBJ = eOICJMJAIJO.JFPNLPHGMGC;
		}
	}

	protected override void LKOLLIOIEBI()
	{
		bool jLDANEKNAAH = false;
		bool flag = false;
		if (!EANLGNOHIBE || !EANLGNOHIBE.GetComponent<RectTransform>())
		{
			return;
		}
		float width = EANLGNOHIBE.GetComponent<RectTransform>().rect.width;
		foreach (KeyValuePair<uint, GDBEKFMANCH> iIEGOFLLEDum in IIEGOFLLEDA)
		{
			GDBEKFMANCH value = iIEGOFLLEDum.Value;
			if (!value.HIIEBPJCGFN())
			{
				continue;
			}
			GameObject gameObject = value.MGCOPDABNFO();
			if (!(gameObject == null))
			{
				Vector3 vector = EANLGNOHIBE.InverseTransformPoint(gameObject.transform.position);
				if ((double)vector.x + (double)vector.z * 0.5 < (double)((0f - width) / 2f))
				{
					jLDANEKNAAH = true;
				}
				if ((double)vector.x - (double)vector.z * 0.5 > (double)(width / 2f))
				{
					flag = true;
				}
			}
		}
		NKIPNGIMNAI.KJKHOEOBEPE(jLDANEKNAAH);
		ENBLCMDFKPD.KJKHOEOBEPE(flag);
		BPHOHGJFFDP.KJKHOEOBEPE(!flag && HFGHFMJGDEH.anchoredPosition.x + HFGHFMJGDEH.rect.width - 200f > width);
		base.LKOLLIOIEBI();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		KPHBBGHKJFB();
		OJMJNLKDBKG();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		KPHBBGHKJFB();
		OJMJNLKDBKG();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		KPHBBGHKJFB();
		OJMJNLKDBKG();
	}

	public static bool HIIEBPJCGFN()
	{
		KPHBBGHKJFB();
		foreach (KeyValuePair<uint, GDBEKFMANCH> iIEGOFLLEDum in IIEGOFLLEDA)
		{
			if (iIEGOFLLEDum.Value.HIIEBPJCGFN())
			{
				return true;
			}
		}
		return false;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		IPKKMCNEFKN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TimeOpen");
		EGIKCFCIMBD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TimeClose");
		DBLPGCHHCGH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Area");
		LMENDEHAAFE = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpContetnList");
		BPHOHGJFFDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Hint");
		HBKOAFOCGAN = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextOpen_Coupon");
		ANAIKKDPOBG = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextClose_Coupon");
		IBDOIFFIJAF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Coupon");
		NOBOECMMMON = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Coupon");
		ELKPANCNJII = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransRedot_Coupon");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		JGHDILNDAIK = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextOpen_Theme");
		EKBMJNMCACJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextClose_Theme");
		PGILEMKHJJI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Theme");
		PLELNHNOPCI = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Theme");
		ICFFMEBDPKD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransRedot_Theme");
		AAFCNJJMODE = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextTip_Theme");
		DLCMBHDFBNI = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextOpen_10403");
		OIEMMDGFIAC = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextClose_10403");
		PIHOEBAIMMJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_10403");
		DLEPJNBDHCN = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_10403");
		ACCPNFCKINK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransRedot_10403");
		JOCHINBFCIC = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextOpen_10404");
		LCEEKNADCEF = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextClose_10404");
		GCEODMCFFBI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_10404");
		ILCPLELFBBE = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_10404");
		OIAMNLDEBJA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransRedot_10404");
		NAFMDEMBPDP = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextOpen_10405");
		PJPIDIGGGND = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextClose_10405");
		PDIDFMOMBOA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_10405");
		IMALHPGGJMA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_10405");
		NILOPEIGBAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransRedot_10405");
		ACDNAOJGJDL = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextOpen_10410");
		OLHMPOEGOOB = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextClose_10410");
		KDLPIOLPJMO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_10410");
		GFMFCELMICP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_10410");
		EBNNDFKONAO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransRedot_10410");
		NEJLJFNHALL = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextOpen_10407");
		AEFPAMKOPHB = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextClose_10407");
		PPJEJIMIMKI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_10407");
		HCKDIECBBHL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_10407");
		HJJALFBNGNL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransRedot_10407");
		FPLKGOLEHLH = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextTip_10407");
		ANAKPGOAALF = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextOpen_10406");
		CMCABMMICDO = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextClose_10406");
		BAADLNHMKDK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_10406");
		HIKPPJKKOJE = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_10406");
		CFPIFKFOPEE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransRedot_10406");
		BEGDDJNPMJH = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextOpen_10408");
		LOPNLJCDAEH = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextClose_10408");
		OJINKHHKIMM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_10408");
		MOJCIGONLPF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_10408");
		GOGHILKJFAB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransRedot_10408");
		FCMNOBCFLKI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Check");
		EBGDOPCBJEK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OnCheck");
		HGEPFEJFHFB = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextOpen_10409");
		JNHGLOBGNHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextClose_10409");
		OCJAMMINEEM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_10409");
		GHABDNFJLBB = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_10409");
		JNPGEKKOOEI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransRedot_10409");
		JJLMDICGOGJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_10411");
		COIEAPIOOBK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_10411");
		NALCNMEMAIE = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextOpen_10411");
		MNLNKMJHPAM = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextClose_10411");
		NNOHABOBNAP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransRedot_10411");
		DHEGCGJFFEH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_10412");
		AOJHAEIMHHO = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_10412");
		FKBCADKDMOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransRedot_10412");
		NKIPNGIMNAI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointL");
		ENBLCMDFKPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointR");
		OPKNOMLMPDA = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextTip_10406");
	}

	[CompilerGenerated]
	private void LEPCOJGNKGL(GameObject PJIBLJBPEAO)
	{
		EBGDOPCBJEK.gameObject.SetActive(!EBGDOPCBJEK.gameObject.activeSelf);
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "DailyAnniversary" + OEILEEOHFNO, EBGDOPCBJEK.gameObject.activeSelf ? 1 : 0);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
