using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class AEGHHLFOEFN : MDGFLBGGDFO
{
	private static List<IPJEBGDPLAL> INALPJEBBJH = new List<IPJEBGDPLAL>
	{
		IPJEBGDPLAL.CashStage,
		IPJEBGDPLAL.ExpStage,
		IPJEBGDPLAL.DailyStage,
		IPJEBGDPLAL.WeaponExpStage,
		IPJEBGDPLAL.TutorialStage,
		IPJEBGDPLAL.NormalStage,
		IPJEBGDPLAL.EventStage,
		IPJEBGDPLAL.DifficultStage,
		IPJEBGDPLAL.SequenceStage,
		IPJEBGDPLAL.EventActivityStage,
		IPJEBGDPLAL.MythicStage,
		IPJEBGDPLAL.EventPazzleStage,
		IPJEBGDPLAL.ExpandStage,
		IPJEBGDPLAL.RogueStage,
		IPJEBGDPLAL.RougeStageV2,
		IPJEBGDPLAL.StakeScoreStage,
		IPJEBGDPLAL.ExStage,
		IPJEBGDPLAL.MythicHardStage,
		IPJEBGDPLAL.PartyStage
	};

	private IFEMKPCGONP JHCEICKGPPH;

	private JPKGADFIJAC GJLEPOGNBNM;

	private uint CAOHDDBHFNL;

	private int BDIIBKLCCHJ = -1;

	private readonly List<MJHJCPICCOD> OEBGDILGMMH = new List<MJHJCPICCOD>();

	private bool HHHFIJPMHIL;

	private bool BMCKCAOBKEL;

	private bool BBPGFMJNAAI;

	private bool EKKLIFOIEIL;

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(677u, DJKCDPAEFGC);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		GJLEPOGNBNM = (JPKGADFIJAC)MMDHPEANCCK[5];
		CAOHDDBHFNL = (uint)MMDHPEANCCK[3];
		JHCEICKGPPH = new IFEMKPCGONP(KMJIHGABOMM);
		HHHFIJPMHIL = JPAPDACHEFJ.PFIHIPFBJPN == 1 && JPAPDACHEFJ.NLCEOGLCJCH != 20;
		BFLAOFCAKID();
		BKLNOBHICGJ();
	}

	public AEGHHLFOEFN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
	}

	private void BFLAOFCAKID()
	{
		JHCEICKGPPH.KPPAFEFDIFG.onClick.AddListener(CIKHILHIACA);
		JHCEICKGPPH.GHHOGAGJKKM.onClick.AddListener(NPEOKMCCAMM);
		JHCEICKGPPH.ODMDJJGEFML.onClick.AddListener(LBFGGNCIMLG);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int num = OEBGDILGMMH.Count - 1; num >= 0; num--)
		{
			OEBGDILGMMH.get_Item(num).MHEEICBDOEE();
		}
		OEBGDILGMMH.Clear();
		IFGLBGHNPMM();
		Singleton<OGNDAJIEOHA>.Instance.KCHPONNKJLN = false;
		MODICEEOPPK();
	}

	protected override void DLMJPLHAHOP(bool LFAFCNAEHPO = true, object[] NOKFLIKKJAF = null)
	{
		Dictionary<IPJEBGDPLAL, Action> dictionary = NAEHDEKEFAB();
		if (dictionary.ContainsKey((IPJEBGDPLAL)JPAPDACHEFJ.PAPJDGEPNMB))
		{
			dictionary.get_Item((IPJEBGDPLAL)JPAPDACHEFJ.PAPJDGEPNMB)();
		}
		else if (!NDLNKDOMKAG(LFAFCNAEHPO, NOKFLIKKJAF))
		{
			AHGGIFMAKAB();
		}
	}

	private void IFGLBGHNPMM()
	{
		JHCEICKGPPH.KPPAFEFDIFG.onClick.RemoveListener(CIKHILHIACA);
		JHCEICKGPPH.GHHOGAGJKKM.onClick.RemoveListener(NPEOKMCCAMM);
		JHCEICKGPPH.ODMDJJGEFML.onClick.RemoveListener(LBFGGNCIMLG);
	}

	public void DJKCDPAEFGC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (HHHFIJPMHIL)
		{
			if (BDIIBKLCCHJ == 1)
			{
				BGJLADJDPDA();
			}
			else if (BDIIBKLCCHJ == 2)
			{
				BPCKNBCBGCL();
			}
			Singleton<KOOODOBOGBA>.Instance.OPHLBDJCJNL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			if (!new List<IPJEBGDPLAL>
			{
				IPJEBGDPLAL.RogueStage,
				IPJEBGDPLAL.RougeStageV2
			}.Contains(CECJHNFPEKF))
			{
				Singleton<KOOODOBOGBA>.Instance.GCMPDPMGDHN(7, HFAKLOGEFPC);
			}
		}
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

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(677u, DJKCDPAEFGC);
	}

	public bool HIIKHBFFKEP()
	{
		if (CECJHNFPEKF == IPJEBGDPLAL.EventScoreStage && Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is OFFJEHPJNCP { KNJHDJNCIJH: IOPFGAFMMPO iOPFGAFMMPO })
		{
			uint num = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.INKNNNMLPBK.EFFKJEBPFLI;
			uint num2 = (uint)Singleton<KCNFHMGJJHM>.Instance.CBKDIOFPHAA(iOPFGAFMMPO.NNBEKCIJEKK);
			if (num < num2)
			{
				return true;
			}
		}
		return false;
	}

	[CompilerGenerated]
	private void HJIJFAGDJLI(object BPNAMLNEDMJ)
	{
		MessageBox.ShowMidBtn(HOMJKCMHFCE.OEFJKLGKDEC(393019), HOMJKCMHFCE.OEFJKLGKDEC(393023), (object DMLAAAJAFLL) =>
		{
			if (HHHFIJPMHIL)
			{
				BBPGFMJNAAI = true;
				Singleton<MessageSystemEx>.Instance.SendMessage(675u, false);
				BDIIBKLCCHJ = 2;
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
			}
		});
	}

	private void FOODOIGPGNC()
	{
		if (HHHFIJPMHIL)
		{
			BBPGFMJNAAI = true;
			Singleton<MessageSystemEx>.Instance.SendMessage(675u, false);
			BDIIBKLCCHJ = 2;
		}
		else
		{
			BPCKNBCBGCL();
		}
	}

	public void NPEOKMCCAMM()
	{
		if (BBPGFMJNAAI)
		{
			return;
		}
		if (JPAPDACHEFJ.PAPJDGEPNMB == 58 || JPAPDACHEFJ.PAPJDGEPNMB == 66)
		{
			MessageBox.DAMHDGAOLMP(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(381036), null, (object DMLAAAJAFLL) =>
			{
				FOODOIGPGNC();
			}, (object data) =>
			{
			}, KOOODOBOGBA.OFPKOLFGBEM.Default);
		}
		else
		{
			FOODOIGPGNC();
		}
	}

	protected override void HEIOIBOCHLK()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(101188u, null);
		Singleton<OGNDAJIEOHA>.Instance.KCHPONNKJLN = true;
		BBPGFMJNAAI = false;
		BDIIBKLCCHJ = -1;
		Singleton<MessageSystemEx>.Instance.SendMessage(301039u, JPAPDACHEFJ.PAPJDGEPNMB);
		base.HEIOIBOCHLK();
		MAFFLMBCKEJ = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB;
		DLAJMFAFJKI();
		JHCEICKGPPH.PMPPIENCOIJ.text = HOMJKCMHFCE.OEFJKLGKDEC(80063);
		JHCEICKGPPH.AOGLMLLNCLI.text = HOMJKCMHFCE.OEFJKLGKDEC(80064);
		JHCEICKGPPH.JCJJOAEKCGH.text = HOMJKCMHFCE.OEFJKLGKDEC(80065);
		JHCEICKGPPH.PICPIOIIJDN.text = JPAPDACHEFJ.CLPIBAHMDDP + " " + JPKBLHJDOAI.MEKONCAOKFG(JPAPDACHEFJ.LOFOELMBDBM);
		CNIHEGJDDHA dataById = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(PKBCIIPGKJG, ignoreEmpty: true);
		if (dataById != null)
		{
			AAINJJBBNDM dataById2 = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(dataById.DDEBGGPJONC);
			if (dataById2.LLCFCPHDLLG == 2)
			{
				if (dataById2.NLCEOGLCJCH == 3 || dataById2.NLCEOGLCJCH == 4)
				{
					JHCEICKGPPH.PICPIOIIJDN.text = JPAPDACHEFJ.CLPIBAHMDDP + " " + JPKBLHJDOAI.MEKONCAOKFG(JPAPDACHEFJ.LOFOELMBDBM) + string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192091), HOMJKCMHFCE.OEFJKLGKDEC(274014));
				}
				else
				{
					JHCEICKGPPH.PICPIOIIJDN.text = JPAPDACHEFJ.CLPIBAHMDDP + " " + JPKBLHJDOAI.MEKONCAOKFG(JPAPDACHEFJ.LOFOELMBDBM) + string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192091), HOMJKCMHFCE.OEFJKLGKDEC(103202));
				}
			}
			else if (dataById2.LLCFCPHDLLG == 3)
			{
				JHCEICKGPPH.PICPIOIIJDN.text = JPAPDACHEFJ.CLPIBAHMDDP + " " + JPKBLHJDOAI.MEKONCAOKFG(JPAPDACHEFJ.LOFOELMBDBM) + string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192091), HOMJKCMHFCE.OEFJKLGKDEC(103203));
			}
		}
		bool flag = JAGHLMJJMLJ(CECJHNFPEKF, PKBCIIPGKJG);
		bool flag2 = HIIKHBFFKEP();
		JHCEICKGPPH.KPPAFEFDIFG.transform.parent.gameObject.EJIOKCJNFOL(flag2 | flag);
		switch (GJLEPOGNBNM)
		{
		case JPKGADFIJAC.RoundOver:
			JHCEICKGPPH.LJLBPLNFPDO.text = HOMJKCMHFCE.OEFJKLGKDEC(3014);
			break;
		case JPKGADFIJAC.TimeOver:
			JHCEICKGPPH.LJLBPLNFPDO.text = HOMJKCMHFCE.OEFJKLGKDEC(3015);
			break;
		default:
			if (CAOHDDBHFNL == 0)
			{
				JHCEICKGPPH.LJLBPLNFPDO.text = HOMJKCMHFCE.OEFJKLGKDEC(70008);
			}
			else
			{
				JHCEICKGPPH.LJLBPLNFPDO.text = HOMJKCMHFCE.OEFJKLGKDEC((int)CAOHDDBHFNL);
			}
			break;
		}
		int num = Singleton<OGNDAJIEOHA>.Instance.NBKMBLKFDFK;
		bool flag3 = Singleton<MEGKMIJCAOP>.Instance.FFEOLGCCCBI(PIMBOIHDNAI.BattleListWithdraw, JPAPDACHEFJ);
		ABFHMCKGGAH dataById3 = LKPKEOCIFAI.MAACPKEGGMM.GetDataById(JPAPDACHEFJ.PAPJDGEPNMB);
		bool num2 = LKPKEOCIFAI.MBKHPJMFDEC.BKJFPNENMHM == 1 && dataById3.PLCMEBDCNEK == 1 && num >= 0;
		Transform parent = JHCEICKGPPH.ODMDJJGEFML.transform.parent;
		bool flag4 = false;
		if ((num2 & flag3) && HHHFIJPMHIL)
		{
			flag4 = Singleton<OGNDAJIEOHA>.Instance.LIPDEGNHBBO() && Singleton<OGNDAJIEOHA>.Instance.MBJDMDONNHL();
		}
		if (((num2 & flag3) && HHHFIJPMHIL) & flag4)
		{
			parent.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
			BMCKCAOBKEL = true;
		}
		else
		{
			parent.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
			BMCKCAOBKEL = false;
		}
		string text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(72010), num);
		parent.GetComponent<UIContainer>().MHLFEFBFICI(text);
		if (JHCEICKGPPH.EMGMCLDNNHL != null)
		{
			JHCEICKGPPH.EMGMCLDNNHL.DMHCGNACDFI(text, HOGGEDBAGDI: true);
		}
		if (num <= 0)
		{
			JHCEICKGPPH.ODMDJJGEFML.interactable = false;
			BMCKCAOBKEL = false;
		}
		else
		{
			JHCEICKGPPH.GHHOGAGJKKM.interactable = true;
		}
	}

	[CompilerGenerated]
	private void POHFNHBOHJB(object DMLAAAJAFLL)
	{
		if (HHHFIJPMHIL)
		{
			BBPGFMJNAAI = true;
			Singleton<MessageSystemEx>.Instance.SendMessage(675u, false);
			BDIIBKLCCHJ = 2;
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
		}
	}

	private static bool JAGHLMJJMLJ(IPJEBGDPLAL FHHHHHIMABG, uint IPOPMAMCKGL)
	{
		return INALPJEBBJH.Contains(FHHHHHIMABG);
	}

	[CompilerGenerated]
	private void KJGAFFCMLJD(object DMLAAAJAFLL)
	{
		FOODOIGPGNC();
	}

	private void CIKHILHIACA()
	{
		if (!BBPGFMJNAAI)
		{
			if (HHHFIJPMHIL && CECJHNFPEKF != IPJEBGDPLAL.RougeStageV2)
			{
				BBPGFMJNAAI = true;
				Singleton<MessageSystemEx>.Instance.SendMessage(675u, true);
				BDIIBKLCCHJ = 1;
			}
			else
			{
				BGJLADJDPDA();
			}
		}
	}

	private void DLAJMFAFJKI()
	{
		JHCEICKGPPH.PHBEMNHAMJL.KJKHOEOBEPE(JLDANEKNAAH: true);
		JHCEICKGPPH.NNEKOHGNLJN.KJKHOEOBEPE(JLDANEKNAAH: true);
		JHCEICKGPPH.OFKNJMCOOJN.KJKHOEOBEPE(JLDANEKNAAH: true);
		JHCEICKGPPH.MHBPPKMCCLO.KJKHOEOBEPE(JLDANEKNAAH: true);
		JHCEICKGPPH.PLJBPGHCCPJ.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	protected override void NOICDENFELJ()
	{
		if (PCKJPNMNFNA != null)
		{
			PCKJPNMNFNA.OFCHJEBIIKP();
			PCKJPNMNFNA = null;
		}
		if (CECJHNFPEKF != IPJEBGDPLAL.ExpandStage || !(MAFFLMBCKEJ is BOMIGPKFMMI bOMIGPKFMMI))
		{
			return;
		}
		JDENBPILABA value = null;
		Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN.TryGetValue(bOMIGPKFMMI.JFHENJJPPGE, out value);
		int num = 0;
		if (value == null)
		{
			num = 0;
		}
		else
		{
			long num2 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(value.PFINJNBFBFG)?.DPNEGCDHJHI ?? 0;
			if (num2 <= 0)
			{
				num = 0;
			}
			else
			{
				num = (int)(num2 - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
				if (num <= 0)
				{
					num = 0;
				}
			}
		}
		PCKJPNMNFNA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num, (object BPNAMLNEDMJ) =>
		{
			MessageBox.ShowMidBtn(HOMJKCMHFCE.OEFJKLGKDEC(393019), HOMJKCMHFCE.OEFJKLGKDEC(393023), (object DMLAAAJAFLL) =>
			{
				if (HHHFIJPMHIL)
				{
					BBPGFMJNAAI = true;
					Singleton<MessageSystemEx>.Instance.SendMessage(675u, false);
					BDIIBKLCCHJ = 2;
				}
				else
				{
					Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
				}
			});
		});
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

	private void LBFGGNCIMLG()
	{
		if (!BBPGFMJNAAI)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(7, HFAKLOGEFPC);
			EKKLIFOIEIL = true;
		}
	}
}
