using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FNIENPFMBKI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum ENKONENCINO
	{
		STORY = 1,
		SIM_COMBAT,
		HARD,
		SIM_RESOURCES,
		BRANCH_STORY
	}

	public uint CBKPFODNJLH;

	public uint DCBAFAHAPCG;

	private PICGKEGKANA CIBFPLOCPAO;

	private bool AIKOMDLFPDE;

	private bool CANMNNMCEIC;

	private CPJGAJOAHIG[] GBLGNOBFEOG = new CPJGAJOAHIG[6];

	private IKGAFMPCJGI[] HAKKFGLFCCN = new IKGAFMPCJGI[6];

	private bool FFLOBPPFHPI;

	private HEEAAELOLBA DEFNLMOENAH;

	private AIODFFIGFJO DELAEOJNCNC;

	private BOIOMFAEHMF KMPNHAFLGJH;

	private PPCJGBJJCPG EPBJHODMAFA;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild DLEMIHAKPLF;

	private ScrollListChild JMGBGOAPCOP;

	private ScrollListChild OJKAONPCBKH;

	private ScrollListChild DBEFEIAACAJ;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private RectTransform HFGHFMJGDEH;

	private Animator KNLOEPNJDIK;

	private ScrollListChild BAELEOIGFOD;

	private RectTransform BJAOFFDKHPN;

	private RectTransform GHLFGOJPAMB;

	private RectTransform IHEMHNDKOEI;

	private RectTransform MCENDLAJANA;

	private bool BACGNEOEOPF => !AIKOMDLFPDE;

	private new void BLCJCOKPOPD()
	{
		LABJEPJAKJB.ELMDJKCIPFN = CBKPFODNJLH;
		MHEEICBDOEE();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		CBKPFODNJLH = 0u;
		Singleton<MessageSystemEx>.Instance.RemoveListener(1428u, BEDKAEJCCOG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1104u, PDIGEDCHIOB);
		for (int i = 0; i < GBLGNOBFEOG.Length; i++)
		{
			if (GBLGNOBFEOG[i] != null)
			{
				GBLGNOBFEOG[i].MHEEICBDOEE();
			}
		}
		GBLGNOBFEOG = null;
		DEFNLMOENAH.FALCDMCOLAO();
		DELAEOJNCNC?.FALCDMCOLAO();
		KMPNHAFLGJH?.MHEEICBDOEE();
		if (EPBJHODMAFA != null)
		{
			EPBJHODMAFA.MHEEICBDOEE();
			EPBJHODMAFA = null;
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DEFNLMOENAH = new HEEAAELOLBA(DLEMIHAKPLF.GHHMGPGKEBD(), this);
		if (CIBFPLOCPAO == null)
		{
			DCBAFAHAPCG = Singleton<ANLAMDLLMCM>.Instance.KHHHDNEHNGH(1L).DDEBGGPJONC;
		}
		else
		{
			if (CIBFPLOCPAO.DDAFKJLJKMB != 0)
			{
				DCBAFAHAPCG = CIBFPLOCPAO.DDAFKJLJKMB;
			}
			else
			{
				DCBAFAHAPCG = Singleton<ANLAMDLLMCM>.Instance.KHHHDNEHNGH(1L).DDEBGGPJONC;
			}
			if (CIBFPLOCPAO.DEJHKFNMLIE != 0)
			{
				CBKPFODNJLH = CIBFPLOCPAO.DEJHKFNMLIE;
			}
			else
			{
				CBKPFODNJLH = 1u;
			}
			if (CIBFPLOCPAO.EANJAPGEDGE)
			{
				CBKPFODNJLH = 4u;
			}
		}
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = NNHIIEKMBGE;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = FFIHABJCMFF;
		Singleton<MessageSystemEx>.Instance.AddListener(1428u, BEDKAEJCCOG);
		Singleton<MessageSystemEx>.Instance.AddListener(1104u, PDIGEDCHIOB);
		if (DCBAFAHAPCG != 0 && DCBAFAHAPCG == Singleton<ANLAMDLLMCM>.Instance.MPGNKLKLAMD)
		{
			DCBAFAHAPCG--;
		}
		if (DCBAFAHAPCG != 0 && DCBAFAHAPCG == 0)
		{
			DCBAFAHAPCG = 1u;
		}
		NHIDMODEPAJ();
		CFJPEJPFAOH();
		EBPOFLJGDIC.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LB, IHEMHNDKOEI, () =>
		{
			OHPKHBHGJLG(OMLFMDLIAEA: false);
		});
		EBPOFLJGDIC.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RB, MCENDLAJANA, () =>
		{
			OHPKHBHGJLG(OMLFMDLIAEA: true);
		});
		EBPOFLJGDIC.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Options, GHLFGOJPAMB, DODMBCNMHCC);
	}

	private void PDIGEDCHIOB(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	private void FNEBKCHNJBJ()
	{
		MHDNJPPHIBD(ENKONENCINO.BRANCH_STORY);
	}

	private void GPADAAILLFG()
	{
		bool flag = Singleton<ELCLECKEIGP>.Instance.PEHFMEODGDJ;
		if (BJAOFFDKHPN != null)
		{
			ScrollListChild component = BJAOFFDKHPN.GetComponent<ScrollListChild>();
			component.PNIJEOPHBEE();
			Transform transform = component.JBJILGPFMHJ();
			LuaBindingNew component2 = transform.GetComponent<LuaBindingNew>();
			transform.GetComponent<GFButton>().ABKMCKCGHPF(DODMBCNMHCC);
			bool jLDANEKNAAH = Singleton<ELCLECKEIGP>.Instance.MAEHBIDPLCO;
			component2.GMBACJEEACH<Transform>("mTrans_IconNo").KJKHOEOBEPE(!flag);
			component2.GMBACJEEACH<Transform>("mTrans_IconEffect").KJKHOEOBEPE(flag);
			component2.GMBACJEEACH<Transform>("mTrans_RedPoint").KJKHOEOBEPE(jLDANEKNAAH);
			HNPDKPBBNJF.EJIOKCJNFOL(BJAOFFDKHPN, Singleton<BMBOLPLPHGK>.Instance.ONDEGGJDBLH());
		}
	}

	protected override bool HCDKEKMLENA()
	{
		if (CBKPFODNJLH == 1)
		{
			return DEFNLMOENAH.INENOKDFMBI();
		}
		return true;
	}

	[CompilerGenerated]
	private void EJHLIKALICH()
	{
		OHPKHBHGJLG(OMLFMDLIAEA: false);
	}

	private void FFIHABJCMFF(GameObject PJIBLJBPEAO)
	{
		CBKPFODNJLH = 0u;
		LABJEPJAKJB.IDCPGGDODCJ = 0u;
		EPBJHODMAFA?.FALCDMCOLAO();
		HLKODPCMKNO.CCBBBNMKEPO(0u);
		Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		for (int i = 0; i < GBLGNOBFEOG.Length; i++)
		{
			if (GBLGNOBFEOG[i] != null)
			{
				CHBJAOKEJFG(i, GBLGNOBFEOG[i], HAKKFGLFCCN[i]);
			}
		}
		if (KMPNHAFLGJH != null)
		{
			KMPNHAFLGJH.AGJAEHJDOFL();
		}
		if (!FFLOBPPFHPI)
		{
			if (CBKPFODNJLH == 1)
			{
				DEFNLMOENAH?.HEIOIBOCHLK();
			}
			if (CBKPFODNJLH == 4 && DELAEOJNCNC != null)
			{
				DELAEOJNCNC.HEIOIBOCHLK();
			}
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (CBKPFODNJLH == 1)
		{
			DEFNLMOENAH.ALOHINJCNFG();
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		for (int i = 0; i < GBLGNOBFEOG.Length; i++)
		{
			if (GBLGNOBFEOG[i] != null)
			{
				CHBJAOKEJFG(i, GBLGNOBFEOG[i], HAKKFGLFCCN[i]);
			}
		}
		KMPNHAFLGJH?.AGJAEHJDOFL();
		if (CBKPFODNJLH == 1)
		{
			DEFNLMOENAH?.CADMIGPKNIM();
		}
		if (EPBJHODMAFA != null)
		{
			EPBJHODMAFA?.CADMIGPKNIM();
		}
		if (CBKPFODNJLH == 4)
		{
			DELAEOJNCNC?.CADMIGPKNIM();
		}
		if (CBKPFODNJLH == 2)
		{
			KMPNHAFLGJH?.CADMIGPKNIM();
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DLEMIHAKPLF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_Story");
		JMGBGOAPCOP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_SimResources");
		OJKAONPCBKH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_SimCombat");
		DBEFEIAACAJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_GrpBranch");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		BAELEOIGFOD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Content");
		BJAOFFDKHPN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LobbyBuff");
		GHLFGOJPAMB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtnLobbyBuff_PS");
		IHEMHNDKOEI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtnTabL_PS");
		MCENDLAJANA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtnTabR_PS");
	}

	private void DKNCPILNNDB()
	{
		MHDNJPPHIBD(ENKONENCINO.SIM_COMBAT);
	}

	private void FBNBHLIMPPK()
	{
		MHDNJPPHIBD(ENKONENCINO.SIM_RESOURCES);
	}

	[CompilerGenerated]
	private void HHJLLHBLJCF()
	{
		OHPKHBHGJLG(OMLFMDLIAEA: true);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void BEDKAEJCCOG(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	private void PCPGHMANPCC()
	{
	}

	private void OHPKHBHGJLG(bool OMLFMDLIAEA)
	{
		int num = GALHNBBOIJC();
		int num2 = num;
		int num3 = 4;
		ENKONENCINO eNKONENCINO;
		do
		{
			num2 = (num2 + (OMLFMDLIAEA ? 1 : (-1 + num3))) % num3;
			if (num2 == num)
			{
				return;
			}
			eNKONENCINO = CJPFCBPEEOF(num2);
			if (eNKONENCINO == ENKONENCINO.HARD)
			{
				eNKONENCINO = ENKONENCINO.STORY;
			}
		}
		while ((eNKONENCINO == ENKONENCINO.BRANCH_STORY && !BACGNEOEOPF) || (GBLGNOBFEOG[(int)eNKONENCINO].CJDBGAAANPA && HAKKFGLFCCN[(int)eNKONENCINO].AKJFLNJEBCF != 0));
		ENKONENCINO jFDBEBMJNEE = eNKONENCINO;
		NOPMBLMMANO((int)jFDBEBMJNEE);
	}

	private void NNHIIEKMBGE(GameObject PJIBLJBPEAO)
	{
		CBKPFODNJLH = 0u;
		LABJEPJAKJB.IDCPGGDODCJ = 0u;
		EPBJHODMAFA?.FALCDMCOLAO();
		HLKODPCMKNO.CCBBBNMKEPO(0u);
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.QuickLogInButton))
		{
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
		}
		else
		{
			ENGADFKMDHK();
		}
	}

	public FNIENPFMBKI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is int || BLBAOLKJKLI.CEGOMBCLFEM is uint)
		{
			CIBFPLOCPAO = new PICGKEGKANA();
			CIBFPLOCPAO.DEJHKFNMLIE = (uint)BLBAOLKJKLI.CEGOMBCLFEM;
		}
		else if (BLBAOLKJKLI.CEGOMBCLFEM is int[] || BLBAOLKJKLI.CEGOMBCLFEM is uint[])
		{
			CIBFPLOCPAO = new PICGKEGKANA();
			uint[] obj = BLBAOLKJKLI.CEGOMBCLFEM as uint[];
			if (obj.Length >= 1)
			{
				CIBFPLOCPAO.DEJHKFNMLIE = (BLBAOLKJKLI.CEGOMBCLFEM as uint[])[0];
			}
			if (obj.Length >= 2)
			{
				CIBFPLOCPAO.DDAFKJLJKMB = (BLBAOLKJKLI.CEGOMBCLFEM as uint[])[1];
			}
		}
		else
		{
			CIBFPLOCPAO = BLBAOLKJKLI.CEGOMBCLFEM as PICGKEGKANA;
		}
	}

	private ENKONENCINO CJPFCBPEEOF(int JFDBEBMJNEE)
	{
		return JFDBEBMJNEE switch
		{
			0 => ENKONENCINO.STORY, 
			1 => ENKONENCINO.BRANCH_STORY, 
			2 => ENKONENCINO.SIM_RESOURCES, 
			3 => ENKONENCINO.SIM_COMBAT, 
			_ => ENKONENCINO.STORY, 
		};
	}

	public Animator BPBFBBLPMDN()
	{
		return KNLOEPNJDIK;
	}

	private void DODMBCNMHCC()
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	private void BODGBPLMPNI()
	{
		MHDNJPPHIBD(ENKONENCINO.STORY);
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		DEFNLMOENAH?.MHEEICBDOEE();
		DELAEOJNCNC?.MHEEICBDOEE();
	}

	private void CHBJAOKEJFG(int JFDBEBMJNEE, CPJGAJOAHIG OIAPNLFMIFI, IKGAFMPCJGI DMLAAAJAFLL)
	{
		bool flag = false;
		GlobalTab globalTab = OIAPNLFMIFI.IIOABMACGMK.GGIKAPJFCNL<GlobalTab>();
		globalTab.LMHPHFOAOAJ(DMLAAAJAFLL.JBALMEAODIK, DMLAAAJAFLL.IDHNKHMOEHN);
		OIAPNLFMIFI.LDHOJBIGGDF(globalTab);
		GPADAAILLFG();
		if (DMLAAAJAFLL.AKJFLNJEBCF != 0)
		{
			flag = !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(DMLAAAJAFLL.AKJFLNJEBCF);
		}
		if (DMLAAAJAFLL.IHCHOJFOAAJ == 2)
		{
			bool flag2 = false;
			List<AMHABFANAKA> list = HOMJKCMHFCE.JCHDCDNMEND();
			for (int i = 0; i < list.Count; i++)
			{
				uint num = list.get_Item(i).IHCHOJFOAAJ;
				flag2 = flag2 || Singleton<ANLAMDLLMCM>.Instance.IFFCBAACGOF(num) != 0 || Singleton<KILGDGPEMBF>.Instance.PMNKEIMHDFI(num) || Singleton<ANLAMDLLMCM>.Instance.DAKEIJFBBBD(num);
			}
			bool flag3 = Singleton<ANLAMDLLMCM>.Instance.HNBBJMBNEAE();
			bool flag4 = Singleton<KILGDGPEMBF>.Instance.LGKGBIEGBOA();
			bool flag5 = Singleton<HNKJJLDNLFI>.Instance.NJDMPAIDLJC() || Singleton<LMKIDGKIIJK>.Instance.NJDMPAIDLJC();
			bool flag6 = Singleton<KILGDGPEMBF>.Instance.OAOMEHOOOPF() != 0;
			bool flag7 = Singleton<KILGDGPEMBF>.Instance.IEIIONMPAGP() != 0;
			bool flag8 = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.UniteBattle);
			bool mDILLKKOJDO = !flag && (((Singleton<IPEDFCLPJCD>.Instance.AMDDGFJPBCD() != 0) | flag5 | flag2 | flag4) || !flag3 || (flag8 && (flag6 | flag7)));
			OIAPNLFMIFI.OHCIPMJEGKO(mDILLKKOJDO);
		}
		else if (DMLAAAJAFLL.IHCHOJFOAAJ == 3)
		{
			bool flag9 = false;
			List<AAINJJBBNDM> list2 = HOMJKCMHFCE.ILEKNGDBEPF();
			for (int j = 0; j < list2.Count; j++)
			{
				if (list2.get_Item(j) != null)
				{
					flag9 = flag9 || Singleton<ANLAMDLLMCM>.Instance.JDOCHIBBGDP(list2.get_Item(j).IHCHOJFOAAJ) != 0;
				}
			}
			OIAPNLFMIFI.OHCIPMJEGKO(flag9);
		}
		else if (DMLAAAJAFLL.IHCHOJFOAAJ == 1)
		{
			bool flag10 = false;
			List<AAINJJBBNDM> list3 = HOMJKCMHFCE.PNJEHNMBAKO();
			for (int k = 0; k < list3.Count; k++)
			{
				if (list3.get_Item(k) != null)
				{
					flag10 = flag10 || Singleton<ANLAMDLLMCM>.Instance.JDOCHIBBGDP(list3.get_Item(k).IHCHOJFOAAJ) != 0;
				}
			}
			bool mDILLKKOJDO2 = flag10 || Singleton<KILGDGPEMBF>.Instance.ANIMFDKLFLF() || Singleton<KILGDGPEMBF>.Instance.HCFDCLNFDFI() || Singleton<KILGDGPEMBF>.Instance.GPGELEJNFHM() || Singleton<KILGDGPEMBF>.Instance.PDGBNAGGECM() || Singleton<MNCPMBBNIBD>.Instance.FIHBBJAHPIM();
			OIAPNLFMIFI.OHCIPMJEGKO(mDILLKKOJDO2);
		}
		else if (DMLAAAJAFLL.IHCHOJFOAAJ == 4)
		{
			bool mDILLKKOJDO3 = Singleton<KILGDGPEMBF>.Instance.PCIKJIPJHFM(DMLAAAJAFLL.IHCHOJFOAAJ);
			OIAPNLFMIFI.OHCIPMJEGKO(mDILLKKOJDO3);
		}
		else if (DMLAAAJAFLL.IHCHOJFOAAJ == 5)
		{
			flag = AIKOMDLFPDE || !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(DMLAAAJAFLL.AKJFLNJEBCF);
			if (flag)
			{
				OIAPNLFMIFI.OHCIPMJEGKO(MDILLKKOJDO: false);
			}
			else
			{
				OIAPNLFMIFI.FNHOIPPPNIL("Main/Battle/PastEvent");
			}
		}
		OIAPNLFMIFI.ILNKJDLPCLL(flag);
		OIAPNLFMIFI.LINKDLNDCCP(JFDBEBMJNEE, DMLAAAJAFLL.LOFOELMBDBM.EFBNCCHMFCE, NOPMBLMMANO);
	}

	private void NHIDMODEPAJ()
	{
		AIKOMDLFPDE = true;
		int num = 0;
		IKGAFMPCJGI dataById = LKPKEOCIFAI.FAANMFFIKHM.GetDataById(5L);
		if (dataById != null && dataById.GILKJABBCCK.Count > 0)
		{
			for (int i = 0; i < dataById.GILKJABBCCK.Count; i++)
			{
				AAINJJBBNDM dataById2 = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(dataById.GILKJABBCCK[i]);
				if (dataById2 == null)
				{
					continue;
				}
				FIIHKPPPKLA dataById3 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById2.JCBIJCJMMHJ, ignoreEmpty: true);
				if (dataById3 != null && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById3.PJGLDKEOBNI && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < dataById3.DPNEGCDHJHI)
				{
					AIKOMDLFPDE = false;
				}
				for (int j = 0; j < dataById2.AKJFLNJEBCF.Count; j++)
				{
					if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(dataById2.AKJFLNJEBCF[j]))
					{
						num++;
						break;
					}
				}
			}
		}
		CANMNNMCEIC = num > 0;
		if (BACGNEOEOPF && CANMNNMCEIC && EPBJHODMAFA == null)
		{
			EPBJHODMAFA = new PPCJGBJJCPG(DBEFEIAACAJ.GHHMGPGKEBD());
		}
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		uint num = LABJEPJAKJB.ELMDJKCIPFN;
		if (num == 0)
		{
			num = CBKPFODNJLH;
		}
		NOPMBLMMANO((int)num);
		FFLOBPPFHPI = true;
		HEIOIBOCHLK();
		FFLOBPPFHPI = false;
		DEFNLMOENAH?.IMMBAAMFMKB();
		if (CBKPFODNJLH == 4)
		{
			DELAEOJNCNC?.IMMBAAMFMKB();
		}
		CADMIGPKNIM();
	}

	private int GALHNBBOIJC()
	{
		return CBKPFODNJLH switch
		{
			1u => 0, 
			2u => 3, 
			3u => 0, 
			4u => 2, 
			5u => 1, 
			_ => 0, 
		};
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		if (CBKPFODNJLH == 1)
		{
			DEFNLMOENAH.CBNHIAGIGNK();
		}
	}

	private void NOPMBLMMANO(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE == 3)
		{
			JFDBEBMJNEE = 1;
		}
		if (JFDBEBMJNEE == 5 && !BACGNEOEOPF)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(210005));
			Singleton<MessageSystemEx>.Instance.SendMessage(301084u, null);
			return;
		}
		if (GBLGNOBFEOG[JFDBEBMJNEE].CJDBGAAANPA && HAKKFGLFCCN[JFDBEBMJNEE].AKJFLNJEBCF != 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(MHCKECCEIAH.HIGIFJNJEGD(LKPKEOCIFAI.KLJENOKHPAH.GetDataById(HAKKFGLFCCN[JFDBEBMJNEE].AKJFLNJEBCF)));
			Singleton<MessageSystemEx>.Instance.SendMessage(301084u, null);
			return;
		}
		CBKPFODNJLH = (uint)JFDBEBMJNEE;
		for (int i = 0; i < GBLGNOBFEOG.Length; i++)
		{
			if (GBLGNOBFEOG[i] != null)
			{
				GBLGNOBFEOG[i].NKKEJDKGIKJ(i == JFDBEBMJNEE);
			}
		}
		switch (JFDBEBMJNEE)
		{
		case 1:
			KNLOEPNJDIK.SetInteger("SwitchTab", 0);
			break;
		case 3:
			KNLOEPNJDIK.SetInteger("SwitchTab", 1);
			break;
		case 2:
			KNLOEPNJDIK.SetInteger("SwitchTab", 2);
			break;
		case 4:
			KNLOEPNJDIK.SetInteger("SwitchTab", 3);
			break;
		case 5:
			KNLOEPNJDIK.SetInteger("SwitchTab", 4);
			break;
		}
		DLEMIHAKPLF.gameObject.JMHGAPHAOEO(JFDBEBMJNEE == 1);
		OJKAONPCBKH.gameObject.JMHGAPHAOEO(JFDBEBMJNEE == 2);
		JMGBGOAPCOP.gameObject.JMHGAPHAOEO(JFDBEBMJNEE == 4);
		DBEFEIAACAJ.gameObject.JMHGAPHAOEO(JFDBEBMJNEE == 5);
		switch (JFDBEBMJNEE)
		{
		case 4:
			if (DELAEOJNCNC == null)
			{
				DELAEOJNCNC = new AIODFFIGFJO(JMGBGOAPCOP.GHHMGPGKEBD());
			}
			DELAEOJNCNC.HEIOIBOCHLK();
			break;
		case 1:
			DEFNLMOENAH?.OOBMAFNFHCM();
			DEFNLMOENAH?.NGKIBOGMKOK();
			break;
		case 2:
			if (KMPNHAFLGJH == null)
			{
				KMPNHAFLGJH = (KMPNHAFLGJH = new BOIOMFAEHMF(OJKAONPCBKH.GHHMGPGKEBD()));
			}
			KMPNHAFLGJH.OOBMAFNFHCM();
			break;
		}
		if (JFDBEBMJNEE == 3)
		{
			KNLOEPNJDIK.SetTrigger("FX");
		}
		LABJEPJAKJB.IDCPGGDODCJ = (uint)JFDBEBMJNEE;
		Singleton<MessageSystemEx>.Instance.SendMessage(301083u, LODPNJFOIBN.UIBattleIndexPanel, GBLGNOBFEOG[JFDBEBMJNEE].BNMGLCDJFAD());
	}

	private void ENGADFKMDHK()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIBattleIndexPanel);
	}

	private void CFJPEJPFAOH()
	{
		BODGBPLMPNI();
		if (!HHAPOIFGEMN.NCICHELCNFC())
		{
			FNEBKCHNJBJ();
		}
		PCPGHMANPCC();
		FBNBHLIMPPK();
		DKNCPILNNDB();
		if (CBKPFODNJLH != 0)
		{
			NOPMBLMMANO((int)CBKPFODNJLH);
		}
		else if (LABJEPJAKJB.IDCPGGDODCJ != 0)
		{
			NOPMBLMMANO((int)LABJEPJAKJB.IDCPGGDODCJ);
		}
		else
		{
			NOPMBLMMANO(1);
		}
	}

	private void MHDNJPPHIBD(ENKONENCINO HFBHECCHPEO)
	{
		CPJGAJOAHIG cPJGAJOAHIG;
		IKGAFMPCJGI iKGAFMPCJGI;
		if (GBLGNOBFEOG[(int)HFBHECCHPEO] == null)
		{
			cPJGAJOAHIG = new CPJGAJOAHIG(BAELEOIGFOD.GHHMGPGKEBD());
			GBLGNOBFEOG[(int)HFBHECCHPEO] = cPJGAJOAHIG;
			iKGAFMPCJGI = LKPKEOCIFAI.FAANMFFIKHM.GetDataById((long)HFBHECCHPEO);
			HAKKFGLFCCN[(int)HFBHECCHPEO] = iKGAFMPCJGI;
		}
		else
		{
			cPJGAJOAHIG = GBLGNOBFEOG[(int)HFBHECCHPEO];
			iKGAFMPCJGI = HAKKFGLFCCN[(int)HFBHECCHPEO];
		}
		CHBJAOKEJFG((int)HFBHECCHPEO, cPJGAJOAHIG, iKGAFMPCJGI);
	}
}
