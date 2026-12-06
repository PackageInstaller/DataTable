using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using ProtoCsmsg;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CHBKHAOAPLC : MDGFLBGGDFO
{
	public class KMELAIPANJJ
	{
		public uint KPHCPDGPJBC;

		public uint PHFCPKNENHD;

		public List<uint> MBKDIPHKEFF;

		public bool EPDMNIHLPHF;

		public PCOILLAMMGA KKMFANPAHMM;

		public uint NAEJIDJEDKH;

		public bool NBBFFJLIFIC;

		public object[] BOBPDHBCBFJ;

		public KMELAIPANJJ()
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

	[CompilerGenerated]
	private sealed class IILGNKGJPFF
	{
		public IMIPKEGHHMP deadRole;

		internal bool PCHJICMKIKC(HCMEGELGGDA role)
		{
			return role.GPNEDNDNELJ == deadRole.GPNEDNDNELJ;
		}

		public IILGNKGJPFF()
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

	private uint BBADBPKMNDA;

	private uint EMOAEIIAJCD;

	private List<uint> EGEPAPIPAOE = new List<uint>();

	private bool EPDMNIHLPHF;

	private List<MFGDPCEMNDN> KBIBKOEHPIO = new List<MFGDPCEMNDN>();

	private List<MJHJCPICCOD> MKEOLDGOINF = new List<MJHJCPICCOD>();

	private PCOILLAMMGA PLDNADKNAIA;

	private uint NAEJIDJEDKH;

	private bool NBBFFJLIFIC;

	private object[] BOBPDHBCBFJ;

	private bool LEOKDIDKNML;

	private bool HHHFIJPMHIL;

	private bool GMNPFGPPNIC;

	private bool BMCKCAOBKEL;

	private bool BBPGFMJNAAI;

	private bool EKKLIFOIEIL;

	private List<Tuple<IMIPKEGHHMP, EOICOPLMKAL, HAGAKAADOFL, uint>> NCOHNFGLEOG = new List<Tuple<IMIPKEGHHMP, EOICOPLMKAL, HAGAKAADOFL, uint>>();

	private List<HDNNIADDKFP> EBNOAMGDKPN = new List<HDNNIADDKFP>();

	private int LNIHJKNAKPA = 4;

	private const string CLNBDEDJEPN = "UIEndlessTowerSettlementDialogRestart_{0}_";

	private const string AFLGLICHOGL = "UIEndlessTowerSettlementDialogSettle_{0}_";

	private bool NFEFIGBLNDI;

	private AJKNCHEJGEA BCLDMJKKAAD;

	private LuaBindingNew EBPOFLJGDIC;

	private Text KEKJKPILAFG;

	private Button PKFDNBHHLNA;

	private Button AHPKDCHMMLK;

	private Text MDPHBEDHNFI;

	private GFButton EAKKMIPIHLG;

	private Text OEJKEOPKOOK;

	private ScrollListChild FIPPNOKFPGA;

	private ScrollListChild HAFGLLKPLOH;

	private RectTransform NEMLPGJLACK;

	private Animator KNLOEPNJDIK;

	private Text BALPIFAECBK;

	private Text AMFPGGLMNAH;

	private Text INFDEOJJGED;

	private Image MOADEILKMGP;

	private Image AKMOFPMJPGL;

	private RectTransform OLMOINKFOIJ;

	private GFButton EGBNCKMHJHH;

	private Button PGIDJOBPACH;

	private RectTransform LOKOFOAMNAH;

	private void FLOHIFNPDPH()
	{
		OLHHEFFNOKP dataById = LKPKEOCIFAI.OGLFOEJHFBN.GetDataById(EMOAEIIAJCD);
		if (dataById == null)
		{
			return;
		}
		Text aAKDAINNPBB = PKFDNBHHLNA?.transform.Find("Root/GrpText/Text_Name")?.GetComponent<Text>();
		Text aAKDAINNPBB2 = AHPKDCHMMLK?.transform.Find("Root/GrpText/Text_Name")?.GetComponent<Text>();
		if (EPDMNIHLPHF)
		{
			MDPHBEDHNFI.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(597082));
			OEJKEOPKOOK.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(597084));
			aAKDAINNPBB.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(597087));
			aAKDAINNPBB2.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(597088));
			BALPIFAECBK.EJIOKCJNFOL(JMIBAFKJDJF: false);
			NEMLPGJLACK.EJIOKCJNFOL(JMIBAFKJDJF: false);
		}
		else
		{
			MDPHBEDHNFI.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(597092));
			OEJKEOPKOOK.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(597094));
			aAKDAINNPBB.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(597097));
			PCOILLAMMGA pLDNADKNAIA = PLDNADKNAIA;
			aAKDAINNPBB2.IADCEMBKBHK((pLDNADKNAIA != null && pLDNADKNAIA.AKKIOHAPEMJ == EGAHAJMOIEO.Win) ? HOMJKCMHFCE.OEFJKLGKDEC(597099) : HOMJKCMHFCE.OEFJKLGKDEC(597098));
			BALPIFAECBK.EJIOKCJNFOL(JMIBAFKJDJF: true);
			PCOILLAMMGA pLDNADKNAIA2 = PLDNADKNAIA;
			if (pLDNADKNAIA2 != null && pLDNADKNAIA2.AKKIOHAPEMJ == EGAHAJMOIEO.Win)
			{
				uint num = dataById.DLNMMODBIIJ + 1;
				string text = num.ToString();
				if (num < 10)
				{
					text = "0" + num;
				}
				BALPIFAECBK.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(597096, text));
				NEMLPGJLACK.EJIOKCJNFOL(dataById.KKGGKIDOGJK.OMLJOLDNBOE.Count > 0);
			}
			else
			{
				string text2 = dataById.DLNMMODBIIJ.ToString();
				if (dataById.DLNMMODBIIJ < 10)
				{
					text2 = "0" + dataById.DLNMMODBIIJ;
				}
				BALPIFAECBK.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(597093, text2));
				NEMLPGJLACK.EJIOKCJNFOL(JMIBAFKJDJF: false);
			}
		}
		string text3 = dataById.DLNMMODBIIJ.ToString();
		if (dataById.DLNMMODBIIJ < 10)
		{
			text3 = "0" + dataById.DLNMMODBIIJ;
		}
		KEKJKPILAFG.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(597113, text3));
	}

	private void CIKHILHIACA(GameObject BPHHALPPCME)
	{
		if (EPDMNIHLPHF)
		{
			MessageBox.CEBEEOFFCCD("UIEndlessTowerSettlementDialogRestart_{0}_", HOMJKCMHFCE.OEFJKLGKDEC(597089), EKKNAJPIOKN);
			return;
		}
		OBBAHOMKLNP();
		BPCKNBCBGCL();
	}

	protected override void HEIOIBOCHLK()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(101188u, null);
		Singleton<OGNDAJIEOHA>.Instance.KCHPONNKJLN = true;
		BBPGFMJNAAI = false;
		Singleton<MessageSystemEx>.Instance.SendMessage(301039u, JPAPDACHEFJ.PAPJDGEPNMB);
		base.HEIOIBOCHLK();
		bool flag = Singleton<MEGKMIJCAOP>.Instance.FFEOLGCCCBI(PIMBOIHDNAI.BattleListWithdraw, JPAPDACHEFJ);
		int num = Singleton<OGNDAJIEOHA>.Instance.NBKMBLKFDFK;
		ABFHMCKGGAH dataById = LKPKEOCIFAI.MAACPKEGGMM.GetDataById(JPAPDACHEFJ.PAPJDGEPNMB);
		bool flag2 = LKPKEOCIFAI.MBKHPJMFDEC.BKJFPNENMHM == 1 && dataById.PLCMEBDCNEK == 1 && num >= 0;
		bool flag3 = false;
		if ((flag2 & flag) && HHHFIJPMHIL)
		{
			flag3 = Singleton<OGNDAJIEOHA>.Instance.LIPDEGNHBBO() && Singleton<OGNDAJIEOHA>.Instance.MBJDMDONNHL();
		}
		PCOILLAMMGA pLDNADKNAIA = PLDNADKNAIA;
		if ((((pLDNADKNAIA == null || pLDNADKNAIA.AKKIOHAPEMJ != EGAHAJMOIEO.Win) & flag2 & flag) && HHHFIJPMHIL) & flag3)
		{
			LOKOFOAMNAH.EJIOKCJNFOL(JMIBAFKJDJF: true);
			BMCKCAOBKEL = true;
		}
		else
		{
			LOKOFOAMNAH.EJIOKCJNFOL(JMIBAFKJDJF: false);
			BMCKCAOBKEL = false;
		}
		string eFBNCCHMFCE = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(72010), num);
		LOKOFOAMNAH.GetComponent<UIContainer>().MHLFEFBFICI(eFBNCCHMFCE);
		if (num <= 0)
		{
			PGIDJOBPACH.interactable = false;
			BMCKCAOBKEL = false;
		}
		else
		{
			AHPKDCHMMLK.interactable = true;
		}
		OKPAEOMKFCC();
	}

	private unsafe void DHBPKJNOFBJ()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0015: Invalid comparison between F4 and I8
		//IL_0017: Invalid comparison between Unknown and Obj
		//IL_0041->IL0041: Incompatible stack heights: 1 vs 0
		if ((int)/*Error near IL_0005: Stack underflow*/ < (int)(*(short*)(nint)(/*Error near IL_0002: Stack underflow*/ * 3)))
		{
			if (*(float*)825831759 < 3.7503146E+18f)
			{
				/*Error near IL_002b: Invalid field token*/;
			}
			if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0019: Stack underflow*/) >= Unsafe.As<@null, UIntPtr>(ref null))
			{
				_ = 8;
				/*Error near IL_001a: Unknown opcode: 0xFA*/;
			}
			if (/*Error near IL_003a: Stack underflow*/ >= /*Error near IL_003a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_003c: Stack underflow*/ < /*Error near IL_003c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_003e: Stack underflow*/ != /*Error near IL_003e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0040: Stack underflow*/ != /*Error near IL_0040: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 8;
		}
		/*Error near IL_0041: Unknown opcode: 0xBC*/;
	}

	private void EKKNAJPIOKN()
	{
		OBBAHOMKLNP();
		BGJLADJDPDA();
		uint num = 0u;
		PCOILLAMMGA pLDNADKNAIA = PLDNADKNAIA;
		if (pLDNADKNAIA != null && pLDNADKNAIA.AKKIOHAPEMJ == EGAHAJMOIEO.Win)
		{
			num = 1u;
		}
		else
		{
			List<HCMEGELGGDA> list = new List<HCMEGELGGDA>();
			bool flag = true;
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FIODGKHBNAF(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, list);
			for (int num2 = list.Count - 1; num2 >= 0; num2--)
			{
				HCMEGELGGDA hCMEGELGGDA = list.get_Item(num2);
				if (hCMEGELGGDA != null && hCMEGELGGDA is IMIPKEGHHMP && !hCMEGELGGDA.LADOMFNPHAO)
				{
					flag = false;
					break;
				}
			}
			num = ((!flag) ? 3u : 2u);
		}
		Singleton<EFEPLNMFCBB>.Instance.EJIANHIPGMO();
		OIIOOCMHDAO.BHJPHIBLIAB(Singleton<AccountNetCmdHandler>.Instance.GetLevel(), num, 2u, PLDNADKNAIA?.NAEJIDJEDKH ?? NAEJIDJEDKH, EMOAEIIAJCD, BBADBPKMNDA);
	}

	private void IDPLBNHBINH()
	{
		OLHHEFFNOKP dataById = LKPKEOCIFAI.OGLFOEJHFBN.GetDataById(EMOAEIIAJCD);
		if (dataById == null)
		{
			return;
		}
		for (int i = 0; i < EGEPAPIPAOE.Count && i < KBIBKOEHPIO.Count; i++)
		{
			MFGDPCEMNDN mFGDPCEMNDN = KBIBKOEHPIO.get_Item(i);
			if (mFGDPCEMNDN == null)
			{
				continue;
			}
			uint num = EGEPAPIPAOE.get_Item(i);
			EOICOPLMKAL eOICOPLMKAL = null;
			eOICOPLMKAL = ((!dataById.GLCJKBHAMAH.Contains(num)) ? Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num) : EOICOPLMKAL.PGNLCLGAJCO(num));
			if (eOICOPLMKAL != null)
			{
				if (EPDMNIHLPHF)
				{
					int kEMNHGLLPGG = Singleton<EFEPLNMFCBB>.Instance.FGAMJPIOHFI((uint)eOICOPLMKAL.ABJMLBBDLJF, BBADBPKMNDA);
					mFGDPCEMNDN.DOCAPPOAGJN(eOICOPLMKAL, kEMNHGLLPGG);
				}
				else
				{
					int kEMNHGLLPGG2 = Singleton<EFEPLNMFCBB>.Instance.FGAMJPIOHFI((uint)eOICOPLMKAL.ABJMLBBDLJF, BBADBPKMNDA);
					int kFOAFEBBGMM = EFEPLNMFCBB.BECPLPIDOFF((uint)eOICOPLMKAL.ABJMLBBDLJF, BBADBPKMNDA);
					mFGDPCEMNDN.DAKALKDNIBH(eOICOPLMKAL, null, kEMNHGLLPGG2, kFOAFEBBGMM, KNBOFKANDCN: false, FPMEGJKCOPD: false);
				}
			}
		}
	}

	private void DBAJCGGFNIK()
	{
		foreach (MFGDPCEMNDN item2 in KBIBKOEHPIO)
		{
			item2?.MHEEICBDOEE();
		}
		KBIBKOEHPIO.Clear();
		OLHHEFFNOKP dataById = LKPKEOCIFAI.OGLFOEJHFBN.GetDataById(EMOAEIIAJCD);
		if (dataById == null)
		{
			return;
		}
		foreach (uint item3 in EGEPAPIPAOE)
		{
			EOICOPLMKAL eOICOPLMKAL = null;
			eOICOPLMKAL = ((!dataById.GLCJKBHAMAH.Contains(item3)) ? Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(item3) : EOICOPLMKAL.PGNLCLGAJCO(item3));
			if (eOICOPLMKAL != null)
			{
				MFGDPCEMNDN item = new MFGDPCEMNDN(HAFGLLKPLOH.GHHMGPGKEBD());
				KBIBKOEHPIO.Add(item);
			}
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		Singleton<EFEPLNMFCBB>.Instance.GPAMHOCGJKH(BBADBPKMNDA);
	}

	private void IMGDJAFGFMB()
	{
		Singleton<APJIDFBGOHG>.Instance.APKLJBPCBPD(JPAPDACHEFJ.IHCHOJFOAAJ, KPCPKGBJDLD: true, (int JENJHNLHGFO) =>
		{
			if (JENJHNLHGFO != -1000001)
			{
				OBBAHOMKLNP();
				BPCKNBCBGCL();
			}
			else
			{
				EPDMNIHLPHF = false;
				BLNADMDHGNK();
				KBFPKFGJILJ();
				OLMOINKFOIJ.EJIOKCJNFOL(LEOKDIDKNML);
				Singleton<EFEPLNMFCBB>.Instance.MFPPEPOBNFP(EMOAEIIAJCD, BAPMBEOFPLN: true);
				OLMOINKFOIJ.EJIOKCJNFOL(LEOKDIDKNML);
			}
		});
		Singleton<EFEPLNMFCBB>.Instance.EJIANHIPGMO();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
		if (EKKLIFOIEIL)
		{
			DHBPKJNOFBJ();
			Singleton<OGNDAJIEOHA>.Instance.ENGPICKCHCL.MAAJHBOBOGI(IMBDBDFDNLH: false);
			Singleton<KOOODOBOGBA>.Instance.OPHLBDJCJNL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			EKKLIFOIEIL = false;
			Singleton<OGNDAJIEOHA>.Instance.KCHPONNKJLN = false;
			Singleton<OGNDAJIEOHA>.Instance.JLJGFBOEFOD = false;
		}
	}

	private void PADAIIIMJNB(GameObject ILBHDFODPJI)
	{
		MIKMBBAMGJK.CPCIMECABIO cPCIMECABIO = new MIKMBBAMGJK.CPCIMECABIO
		{
			KKMKCKCBHEN = new List<MIKMBBAMGJK.OMIENPJFNGL>(),
			DOJOJIEAMOI = EPDMNIHLPHF
		};
		HDNNIADDKFP ePECFMKCCGA = Singleton<OGNDAJIEOHA>.Instance.EPECFMKCCGA;
		if (ePECFMKCCGA != null)
		{
			foreach (KeyValuePair<uint, HDNNIADDKFP.BJNMEKJOMEP> item in ePECFMKCCGA.FPGADNOMKNJ)
			{
				if (item.Value.BBMCDCFNJII != 0 && item.Value.JJAHBJMFAGF != null)
				{
					MIKMBBAMGJK.OMIENPJFNGL oMIENPJFNGL = new MIKMBBAMGJK.OMIENPJFNGL();
					oMIENPJFNGL.MMAIMBFFEIL = item.Value.BBMCDCFNJII;
					oMIENPJFNGL.DMNFLGOJGPC = item.Value.JJAHBJMFAGF.IKOCPECAIFO;
					oMIENPJFNGL.GNNMEHDEDEC = item.Value.JJAHBJMFAGF.BJHIGAPDGBP;
					cPCIMECABIO.KKMKCKCBHEN.Add(oMIENPJFNGL);
				}
			}
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISettlementSupportAmmoDialog, cPCIMECABIO);
	}

	private void LBFGGNCIMLG(GameObject BPHHALPPCME)
	{
		if (!BBPGFMJNAAI)
		{
			OBBAHOMKLNP();
			EKKLIFOIEIL = true;
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		BLNADMDHGNK();
	}

	private void OKPAEOMKFCC()
	{
		bool lEOKDIDKNML = false;
		HDNNIADDKFP ePECFMKCCGA = Singleton<OGNDAJIEOHA>.Instance.EPECFMKCCGA;
		if (ePECFMKCCGA != null)
		{
			foreach (KeyValuePair<uint, HDNNIADDKFP.BJNMEKJOMEP> item in ePECFMKCCGA.FPGADNOMKNJ)
			{
				if (item.Value.BBMCDCFNJII != 0 && item.Value.JJAHBJMFAGF != null)
				{
					lEOKDIDKNML = true;
				}
			}
		}
		LEOKDIDKNML = lEOKDIDKNML;
		OLMOINKFOIJ.EJIOKCJNFOL(JMIBAFKJDJF: false);
	}

	private void BLNADMDHGNK()
	{
		FLOHIFNPDPH();
		IDPLBNHBINH();
		IENHJLMKDOE();
	}

	[CompilerGenerated]
	private void PGJDJOJJFKJ(int ACLKPJIAEPK)
	{
		if (ACLKPJIAEPK.PDGJBGCPCDD())
		{
			Singleton<MessageSystemEx>.Instance.AddListener(601u, CPBMNOHGBKN);
			return;
		}
		OBBAHOMKLNP();
		BPCKNBCBGCL();
	}

	private int OKNCAGENOGL(Tuple<IMIPKEGHHMP, EOICOPLMKAL, HAGAKAADOFL, uint> ACCGGGPIHAM, Tuple<IMIPKEGHHMP, EOICOPLMKAL, HAGAKAADOFL, uint> FMDHHEJLPML)
	{
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Not a type handle*/;
		}
		_ = 2536680202169823515L;
		_ = 33;
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	private uint OIKKCBJGPPP()
	{
		NAEJIDJEDKH = Math.Max(NAEJIDJEDKH, Singleton<EFEPLNMFCBB>.Instance.DJHFLPMBLCJ());
		return Math.Max(PLDNADKNAIA?.NAEJIDJEDKH ?? 0, NAEJIDJEDKH);
	}

	private void GKBFEECGCKB()
	{
		foreach (MJHJCPICCOD item in MKEOLDGOINF)
		{
			item?.MHEEICBDOEE();
		}
		MKEOLDGOINF.Clear();
		OLHHEFFNOKP dataById = LKPKEOCIFAI.OGLFOEJHFBN.GetDataById(EMOAEIIAJCD);
		if (dataById != null)
		{
			for (int i = 0; i < dataById.KKGGKIDOGJK.OMLJOLDNBOE.Count; i++)
			{
				uint iHCHOJFOAAJ = dataById.KKGGKIDOGJK.OMLJOLDNBOE[i];
				uint iNBEPFFJIJG = dataById.KKGGKIDOGJK.DNKINNAGKKE[i];
				MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(FIPPNOKFPGA.GHHMGPGKEBD());
				mJHJCPICCOD.OEFDOBHINHI(iHCHOJFOAAJ, (int)iNBEPFFJIJG, 0L);
				mJHJCPICCOD.EJPEDHAFEKI(LDIKKALICGJ: true);
				MKEOLDGOINF.Add(mJHJCPICCOD);
			}
		}
	}

	private void KBFPKFGJILJ()
	{
		OLHHEFFNOKP dataById = LKPKEOCIFAI.OGLFOEJHFBN.GetDataById(EMOAEIIAJCD);
		if (dataById == null)
		{
			return;
		}
		if (PLDNADKNAIA != null && PLDNADKNAIA.AKKIOHAPEMJ == EGAHAJMOIEO.Win && dataById.KKGGKIDOGJK.OMLJOLDNBOE.Count > 0)
		{
			KNLOEPNJDIK.SetTrigger("Settlement_2");
		}
		else
		{
			KNLOEPNJDIK.SetTrigger("Settlement_1");
		}
		foreach (MFGDPCEMNDN item in KBIBKOEHPIO)
		{
			item?.HGKNDBJHIFP();
		}
	}

	[CompilerGenerated]
	private void DAIABJNGAEF(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO != -1000001)
		{
			OBBAHOMKLNP();
			BPCKNBCBGCL();
			return;
		}
		EPDMNIHLPHF = false;
		BLNADMDHGNK();
		KBFPKFGJILJ();
		OLMOINKFOIJ.EJIOKCJNFOL(LEOKDIDKNML);
		Singleton<EFEPLNMFCBB>.Instance.MFPPEPOBNFP(EMOAEIIAJCD, BAPMBEOFPLN: true);
		OLMOINKFOIJ.EJIOKCJNFOL(LEOKDIDKNML);
	}

	private void IENHJLMKDOE(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		HMGNKIMGGFL hMGNKIMGGFL = Singleton<EFEPLNMFCBB>.Instance.FEDCHJEMBIF(BBADBPKMNDA);
		if (hMGNKIMGGFL == null)
		{
			return;
		}
		uint num = OIKKCBJGPPP();
		AMFPGGLMNAH.text = $"{num}%";
		uint num2 = 0u;
		if (hMGNKIMGGFL.KNGCLOMJAEB != null)
		{
			num2 = hMGNKIMGGFL.KNGCLOMJAEB.NAEJIDJEDKH;
		}
		if (EPDMNIHLPHF)
		{
			INFDEOJJGED.EJIOKCJNFOL(JMIBAFKJDJF: true);
			uint num3 = 0u;
			if (num2 < num)
			{
				num3 = num - num2;
			}
			INFDEOJJGED.text = "+" + num3 + "%";
			AKMOFPMJPGL.EJIOKCJNFOL(JMIBAFKJDJF: true);
			MOADEILKMGP.fillAmount = (float)num / 100f;
			AKMOFPMJPGL.fillAmount = (float)num2 / 100f;
		}
		else
		{
			INFDEOJJGED.EJIOKCJNFOL(JMIBAFKJDJF: false);
			AKMOFPMJPGL.EJIOKCJNFOL(JMIBAFKJDJF: false);
			MOADEILKMGP.fillAmount = (float)num / 100f;
		}
	}

	private void IGMKLIGDHMA()
	{
		List<HCMEGELGGDA> list = new List<HCMEGELGGDA>();
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FIODGKHBNAF(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, list);
		IReadOnlyList<IMIPKEGHHMP> readOnlyList = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.CGJHIIJCHAI();
		list.RemoveAll((HCMEGELGGDA x) => !(x is IMIPKEGHHMP));
		using (IEnumerator<IMIPKEGHHMP> enumerator = readOnlyList.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				IILGNKGJPFF CS_0024_003C_003E8__locals3 = new IILGNKGJPFF();
				CS_0024_003C_003E8__locals3.deadRole = enumerator.Current;
				if (!list.Exists((HCMEGELGGDA role) => role.GPNEDNDNELJ == CS_0024_003C_003E8__locals3.deadRole.GPNEDNDNELJ))
				{
					list.Add(CS_0024_003C_003E8__locals3.deadRole);
				}
			}
		}
		int num = Math.Max(list.Count, LNIHJKNAKPA);
		for (int num2 = 0; num2 < num; num2++)
		{
			HCMEGELGGDA hCMEGELGGDA = ((num2 < list.Count) ? list.get_Item(num2) : null);
			HAGAKAADOFL item = null;
			uint item2 = 0u;
			EOICOPLMKAL eOICOPLMKAL = null;
			IMIPKEGHHMP iMIPKEGHHMP = hCMEGELGGDA as IMIPKEGHHMP;
			if (iMIPKEGHHMP != null)
			{
				if (iMIPKEGHHMP.DDOHNMDHHDA != null)
				{
					item = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(iMIPKEGHHMP.DDOHNMDHHDA.IHCHOJFOAAJ);
					item2 = iMIPKEGHHMP.FHLLOFEAJDN;
				}
				else
				{
					eOICOPLMKAL = Singleton<PDAFHONNGIH>.Instance.GGMBJMLIHEO(hCMEGELGGDA.IPNFGGCODCH, (int)hCMEGELGGDA.MCGAGLHLLPG);
					if (eOICOPLMKAL == null)
					{
						eOICOPLMKAL = new EOICOPLMKAL();
						CEAEFDODDFO aHIMLLJCLLP = JJIHCAPFEHO.MNKPJLOHFJL(iMIPKEGHHMP);
						eOICOPLMKAL.PKBKGFGNFBL(aHIMLLJCLLP);
					}
				}
			}
			if (num2 == 0 && iMIPKEGHHMP == null)
			{
				eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(1017L);
			}
			Tuple<IMIPKEGHHMP, EOICOPLMKAL, HAGAKAADOFL, uint> item3 = Tuple.Create(iMIPKEGHHMP, eOICOPLMKAL, item, item2);
			NCOHNFGLEOG.Add(item3);
		}
		NCOHNFGLEOG.Sort(OKNCAGENOGL);
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.KAMNDFIFBOF(EBNOAMGDKPN);
	}

	private void CPBMNOHGBKN(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(601u, CPBMNOHGBKN);
		IMGDJAFGFMB();
	}

	protected override void FALCDMCOLAO()
	{
		foreach (MFGDPCEMNDN item in KBIBKOEHPIO)
		{
			item?.MHEEICBDOEE();
		}
		KBIBKOEHPIO.Clear();
		foreach (MJHJCPICCOD item2 in MKEOLDGOINF)
		{
			item2?.MHEEICBDOEE();
		}
		MKEOLDGOINF.Clear();
		Singleton<MessageSystemEx>.Instance.RemoveListener(601u, CPBMNOHGBKN);
		Singleton<OGNDAJIEOHA>.Instance.KCHPONNKJLN = false;
		BCLDMJKKAAD?.OFCHJEBIIKP();
		BCLDMJKKAAD = null;
		base.FALCDMCOLAO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KEKJKPILAFG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Layer");
		PKFDNBHHLNA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnRestart");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		EAKKMIPIHLG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Statistics ");
		OEJKEOPKOOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DownTitle");
		FIPPNOKFPGA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_RewardList");
		HAFGLLKPLOH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ChrList");
		NEMLPGJLACK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRewardItem");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		INFDEOJJGED = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UpNum");
		MOADEILKMGP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Add");
		AKMOFPMJPGL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Now");
		OLMOINKFOIJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBtnAmmo");
		EGBNCKMHJHH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Ammo");
		PGIDJOBPACH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReplay");
		LOKOFOAMNAH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnReplay");
	}

	private void LBCBDIDCKLN()
	{
		NCOHNFGLEOG.Clear();
		EBNOAMGDKPN.Clear();
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.KAMNDFIFBOF(EBNOAMGDKPN);
		IGMKLIGDHMA();
	}

	protected override void DLMJPLHAHOP(bool LFAFCNAEHPO = true, object[] NOKFLIKKJAF = null)
	{
		AHGGIFMAKAB();
	}

	private void DLOFEACKEEJ()
	{
		LBCBDIDCKLN();
		MHCKECCEIAH.DCCGIKDBLPO(PKFDNBHHLNA).onClick = CIKHILHIACA;
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = OPFHLPJJPHI;
		MHCKECCEIAH.DCCGIKDBLPO(EAKKMIPIHLG).onClick = FFICIPDOINB;
		MHCKECCEIAH.DCCGIKDBLPO(EGBNCKMHJHH).onClick = PADAIIIMJNB;
		MHCKECCEIAH.DCCGIKDBLPO(PGIDJOBPACH).onClick = LBFGGNCIMLG;
	}

	private void OBHDEJPIIHL()
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		PCOILLAMMGA pLDNADKNAIA = PLDNADKNAIA;
		if (pLDNADKNAIA == null || pLDNADKNAIA.AKKIOHAPEMJ != EGAHAJMOIEO.Win)
		{
			if (BOBPDHBCBFJ != null && BOBPDHBCBFJ.Length == 6)
			{
				NFEFIGBLNDI = true;
				BCLDMJKKAAD?.OFCHJEBIIKP();
				BCLDMJKKAAD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(10f, (object BPHHALPPCME) =>
				{
					NFEFIGBLNDI = false;
				});
				Singleton<MFLIDGNAOFD>.Instance.EGHACGOKGOJ((EDJAKPLCBOF)BOBPDHBCBFJ[0], (StageSide)BOBPDHBCBFJ[1], (uint)BOBPDHBCBFJ[2], (bool)BOBPDHBCBFJ[3], (JPKGADFIJAC)BOBPDHBCBFJ[4], (uint)BOBPDHBCBFJ[5], (int ACLKPJIAEPK) =>
				{
					if (ACLKPJIAEPK.PDGJBGCPCDD())
					{
						Singleton<MessageSystemEx>.Instance.AddListener(601u, CPBMNOHGBKN);
					}
					else
					{
						OBBAHOMKLNP();
						BPCKNBCBGCL();
					}
				});
			}
		}
		else
		{
			IMGDJAFGFMB();
		}
		LOKOFOAMNAH.EJIOKCJNFOL(JMIBAFKJDJF: false);
	}

	private void FFICIPDOINB(GameObject BPHHALPPCME)
	{
		bool fGNIEEDGJLO = PLDNADKNAIA?.HANLLKICLBO?.HeroChapter?.BMHJNOCAMED ?? NBBFFJLIFIC;
		bool flag = !EPDMNIHLPHF;
		PCOILLAMMGA pLDNADKNAIA = PLDNADKNAIA;
		bool hLCMJPCBOAN = (pLDNADKNAIA != null && pLDNADKNAIA.AKKIOHAPEMJ == EGAHAJMOIEO.Win) & flag;
		CHCOKJOHHDB.PONMGHEPLAJ pONMGHEPLAJ = CHCOKJOHHDB.PONMGHEPLAJ.MKJHMCAJFIM(NCOHNFGLEOG, JPAPDACHEFJ.IHCHOJFOAAJ, fGNIEEDGJLO, EBNOAMGDKPN, hLCMJPCBOAN);
		pONMGHEPLAJ.OONDKLOOFHB = PLDNADKNAIA;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISettlementStatisticsDialog, pONMGHEPLAJ);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public CHBKHAOAPLC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is object[] array && array.Length != 0 && array[array.Length - 1] != null && array[array.Length - 1] is KMELAIPANJJ kMELAIPANJJ)
		{
			BBADBPKMNDA = kMELAIPANJJ.KPHCPDGPJBC;
			EMOAEIIAJCD = kMELAIPANJJ.PHFCPKNENHD;
			EPDMNIHLPHF = kMELAIPANJJ.EPDMNIHLPHF;
			PLDNADKNAIA = kMELAIPANJJ.KKMFANPAHMM;
			if (kMELAIPANJJ.MBKDIPHKEFF != null)
			{
				EGEPAPIPAOE.AddRange(kMELAIPANJJ.MBKDIPHKEFF);
			}
			NAEJIDJEDKH = kMELAIPANJJ.NAEJIDJEDKH;
			NBBFFJLIFIC = kMELAIPANJJ.NBBFFJLIFIC;
			BOBPDHBCBFJ = kMELAIPANJJ.BOBPDHBCBFJ;
			GMNPFGPPNIC = !EPDMNIHLPHF;
		}
	}

	[CompilerGenerated]
	private void LINOLPAAFAF(object BPHHALPPCME)
	{
		NFEFIGBLNDI = false;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DLOFEACKEEJ();
		DBAJCGGFNIK();
		GKBFEECGCKB();
		MLMKNPCIAIB(42254u, IENHJLMKDOE);
		HHHFIJPMHIL = !GMNPFGPPNIC && JPAPDACHEFJ.PFIHIPFBJPN == 1 && JPAPDACHEFJ.NLCEOGLCJCH != 20;
	}

	private void OPFHLPJJPHI(GameObject BPHHALPPCME)
	{
		if (EPDMNIHLPHF)
		{
			MessageBox.CEBEEOFFCCD("UIEndlessTowerSettlementDialogSettle_{0}_", HOMJKCMHFCE.OEFJKLGKDEC(597090), OBHDEJPIIHL);
			return;
		}
		PCOILLAMMGA pLDNADKNAIA = PLDNADKNAIA;
		if (pLDNADKNAIA == null || pLDNADKNAIA.AKKIOHAPEMJ != EGAHAJMOIEO.Win)
		{
			OBBAHOMKLNP();
			BGJLADJDPDA();
			return;
		}
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return;
		}
		CNPODNALAPB dataById2 = LKPKEOCIFAI.OICNMJGBONB.GetDataById(dataById.CIJCPACCDMD.KBPCOLMMOPB());
		if (dataById2 == null)
		{
			return;
		}
		OLHHEFFNOKP dataById3 = LKPKEOCIFAI.OGLFOEJHFBN.GetDataById(EMOAEIIAJCD);
		if (dataById3 == null)
		{
			return;
		}
		long num = EFEPLNMFCBB.OIDKLDBLBPD(BBADBPKMNDA, dataById3.DLNMMODBIIJ + 1);
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < num)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(597028, NJLJGIPKOMP.DPNHHMCGAOC(num)));
			return;
		}
		OLHHEFFNOKP oLHHEFFNOKP = EFEPLNMFCBB.BFGEOBCILMO(dataById2.FKFPPADFNOP, dataById3.DLNMMODBIIJ + 1);
		if (oLHHEFFNOKP != null)
		{
			HNOIJIAPLAD dataById4 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(oLHHEFFNOKP.GICFPAGICGE);
			if (dataById4 != null)
			{
				StageOther stageOther = new StageOther();
				stageOther.EndlessTower = new EINNGOPADBF
				{
					KPHCPDGPJBC = BBADBPKMNDA,
					PHFCPKNENHD = oLHHEFFNOKP.BJHIGAPDGBP
				};
				Singleton<FBMILMFLJFI>.Instance.NEKNNKFCHEE(dataById4, 0u, GOLHHIBEAII: false, stageOther);
			}
		}
	}
}
