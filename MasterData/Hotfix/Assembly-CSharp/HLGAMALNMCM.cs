using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using Lobby.World;
using SuperScrollView;
using UI.GFUIHelper;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HLGAMALNMCM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class PMNJELMKOPG
	{
		public bool GJKJMMODDDK;

		public bool PGNKHAHKBGE;

		public RepeatedField<FAKAOGGEFPN.CGIHJFDIONO.BCMCNDKBOEL> GEAIOJGLFHB;

		public Action APOCDIBOIOH;

		public Action EMOJCKDNPPK;

		public PMNJELMKOPG()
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
	private sealed class BLCKGPFAMPD
	{
		public HLGAMALNMCM _003C_003E4__this;

		public Action confirmAction;

		public Action _003C_003E9__2;

		public BLCKGPFAMPD()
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

		internal void DIKIMPMDPON()
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(410008));
			confirmAction?.Invoke();
		}

		internal void HOINMJEHBOF(object o)
		{
			_003C_003E4__this.BENKMFNBOKJ(() =>
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(410008));
				confirmAction?.Invoke();
			});
		}

		internal void FJFFEIDJHGO(object o)
		{
			MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.APNFKIFDOAA();
			Singleton<JAFOLEPKFME>.Instance.OIKMAGHHLPJ();
			confirmAction?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class MNAKKNKPEKP
	{
		public int type;

		public MNAKKNKPEKP()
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

		internal bool BMFKDIBIPPG(CCLIEPEBJPB w)
		{
			return w.NLCEOGLCJCH == type;
		}
	}

	[CompilerGenerated]
	private sealed class JIKJOJJCBNL
	{
		public HLGAMALNMCM _003C_003E4__this;

		public List<ulong> curWeaponShowRoomIds;

		public Action callback;

		public JIKJOJJCBNL()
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

		internal void OBNHONKPEKP()
		{
			_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
			_003C_003E4__this.PKBKGFGNFBL();
		}

		internal void OOONEIJDOKC()
		{
			_003C_003E4__this.ELFDKAEJHDM = curWeaponShowRoomIds;
			callback?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class PCJPGFBPAFA
	{
		public HLGAMALNMCM _003C_003E4__this;

		public Action DoChangeWeapon;

		internal void EKFADHGDJJD()
		{
			CCLIEPEBJPB cCLIEPEBJPB = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(_003C_003E4__this.AIPKKKOBJHP);
			if (_003C_003E4__this.CDCDKCBJPGI != null)
			{
				MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.JJEMIAOJEJL(_003C_003E4__this.AIPKKKOBJHP, out var JFDBEBMJNEE);
				if (JFDBEBMJNEE > -1)
				{
					MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.OJKBDANOAGH(JFDBEBMJNEE, _003C_003E4__this.CDCDKCBJPGI.HGMCBKNLAEM, _003C_003E4__this.CDCDKCBJPGI.ANDKGHBJPCN, _003C_003E4__this.CDCDKCBJPGI.IHCHOJFOAAJ);
				}
			}
			MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.OJKBDANOAGH(_003C_003E4__this.HDFCFPPIEMC, cCLIEPEBJPB.HGMCBKNLAEM, cCLIEPEBJPB.ANDKGHBJPCN, cCLIEPEBJPB.IHCHOJFOAAJ, FJLFIANPFOD: true);
			_003C_003E4__this.ELFDKAEJHDM = MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.HJEOJPFJABM();
			_003C_003E4__this.FCBCEFFGOPJ(cCLIEPEBJPB);
			_003C_003E4__this.BBCGCIGEHLG();
			_003C_003E4__this.IMGHLAAAHKD();
			_003C_003E4__this.PKBKGFGNFBL();
		}

		internal void EODJCAEBLFB()
		{
			Singleton<JAFOLEPKFME>.Instance.ANAEMPFJBPE(_003C_003E4__this.AIPKKKOBJHP);
			DoChangeWeapon?.Invoke();
		}

		public PCJPGFBPAFA()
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

	private LIMDADPLOGM LGJPFAMKFDH;

	private bool IGGCIEAEPMC;

	private bool KKBKDPLJJCG;

	private RepeatedField<FAKAOGGEFPN.CGIHJFDIONO.BCMCNDKBOEL> BKLMBGBHHKI;

	private List<CCLIEPEBJPB> EFFHJMDBPBN;

	private IBBDIFOJNDG EFEOOOPJFAL;

	private IBBDIFOJNDG MLHDFKGMIKM;

	private ulong AIPKKKOBJHP;

	private List<ulong> ELFDKAEJHDM;

	private bool NFKEFMKKHBF;

	private static readonly int IOEBDFDDFKH = Animator.StringToHash("Edit");

	private CCLIEPEBJPB CDCDKCBJPGI;

	private BKHADHNCDGC OLGLJFHNFDL;

	private int HDFCFPPIEMC = -1;

	private Action JHGIJIEJKGJ;

	private Action INOMDPPDDKI;

	private ComScreenItemV2Weapon PADBMGPLEPK;

	private IMAPLBEMNJN JHLPAPKEKJK;

	private bool ELMDOAJLKMH;

	private bool HJEMLJEODFO = true;

	private ulong OHJFLAOCEGJ;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private GFButton ACMEHDJELIO;

	private GFButton MJJFIFEMOPC;

	private GFButton PBBPMAPEJMO;

	private GFButton FDAJBDADMMM;

	private GFButton GFCOJNEHEOH;

	private GFButton LGABHCHHAKH;

	private Animator KOOFJIAGBEM;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private RectTransform HCCCMKBBEIF;

	private RectTransform HLCPHHNFPDO;

	private RectTransform PPJLLJAAKJN;

	private RectTransform LAJMPDNBNJG;

	private ScrollListChild EIOLKJPFNDD;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController OHLGHBMPEHA;

	private Animator KNLOEPNJDIK;

	private RectTransform KFNGKILPOML;

	private Text ODBKPPCJABF;

	private RectTransform ABDALNLHEPI;

	private GFUIGroupList HGPJJAHIAAA;

	private RectTransform FPKBBHPOEKB;

	private RectTransform KPLAIOCGLAI;

	private RectTransform EDMAPOIILFE;

	private GFButton IGFEIKOHBKA;

	private GFButton BOKOFGADOFM;

	private uint HBLILACAHLE => LKPKEOCIFAI.BJMMMPMHJKI.IGGMNNILBPO;

	private void BDKNOKGCHKB()
	{
		IFKFMAKFBGJ();
	}

	private void IMEGMNLEKDE(LoopGridViewItem FJBGLHBOJJI)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void NHCPMPCKLPE(GameObject PJIBLJBPEAO)
	{
		JLILKAELKPE(() =>
		{
			if (NFKEFMKKHBF)
			{
				IOEGLIMLEIC(HAGLNLAFGNA: false);
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIWeaponShowPanel);
			}
		});
	}

	private void FCBCEFFGOPJ(CCLIEPEBJPB GCJKPDLBMCJ)
	{
		OLGLJFHNFDL = null;
		CDCDKCBJPGI = GCJKPDLBMCJ;
		if (CDCDKCBJPGI != null)
		{
			BKHADHNCDGC bKHADHNCDGC = MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.JJEMIAOJEJL(CDCDKCBJPGI.IHCHOJFOAAJ, out HDFCFPPIEMC);
			if (bKHADHNCDGC != null)
			{
				OLGLJFHNFDL = bKHADHNCDGC;
			}
		}
		HFNKGIHHGAO(AEGBDPPNNHC: true);
	}

	private void DMBBHJKBDHM()
	{
		ELFDKAEJHDM = MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.HJEOJPFJABM();
		if (EFEOOOPJFAL != null)
		{
			CCLIEPEBJPB cCLIEPEBJPB = EFEOOOPJFAL.CCLIEPEBJPB;
			bool flag = ELFDKAEJHDM != null && ELFDKAEJHDM.Contains(cCLIEPEBJPB.IHCHOJFOAAJ);
			EFEOOOPJFAL.MOCACBMMNKC(flag);
			if (!flag)
			{
				EFEOOOPJFAL.CBIPHMHCHHI(HAGLNLAFGNA: false);
				EFEOOOPJFAL = null;
			}
		}
		if (MLHDFKGMIKM != null)
		{
			CCLIEPEBJPB cCLIEPEBJPB2 = MLHDFKGMIKM.CCLIEPEBJPB;
			bool flag2 = ELFDKAEJHDM != null && ELFDKAEJHDM.Contains(cCLIEPEBJPB2.IHCHOJFOAAJ);
			MLHDFKGMIKM.MOCACBMMNKC(flag2);
			if (!flag2)
			{
				MLHDFKGMIKM.NBICJHNMCEH(HAGLNLAFGNA: false);
				MLHDFKGMIKM = null;
			}
		}
	}

	private void CFHIPHDPNFF(IBBDIFOJNDG DMLAAAJAFLL)
	{
		EFEOOOPJFAL?.CBIPHMHCHHI(HAGLNLAFGNA: false);
		EFEOOOPJFAL = DMLAAAJAFLL;
		EFEOOOPJFAL?.CBIPHMHCHHI(HAGLNLAFGNA: true);
		if (OLGLJFHNFDL == null && HDFCFPPIEMC == -1)
		{
			HFNKGIHHGAO(AEGBDPPNNHC: false);
			FCBCEFFGOPJ(DMLAAAJAFLL.CCLIEPEBJPB);
			if (OLGLJFHNFDL != null)
			{
				PLEEANOEIII(DMLAAAJAFLL);
			}
		}
		AIPKKKOBJHP = DMLAAAJAFLL.CCLIEPEBJPB.IHCHOJFOAAJ;
		IMGHLAAAHKD();
	}

	public void ADJNHKNABFA(IMAPLBEMNJN OCJGCICHDJA)
	{
		JHLPAPKEKJK = OCJGCICHDJA;
		WeaponShowUIDragHelper weaponShowUIDragHelper = WeaponShowUIDragHelper.GMBACJEEACH(FPKBBHPOEKB.gameObject);
		weaponShowUIDragHelper.FreeDrag = false;
		weaponShowUIDragHelper.onBeginDrag = BONEDDNPILJ;
		weaponShowUIDragHelper.onDrag = OnDrag;
		weaponShowUIDragHelper.onEndDrag = DIHJNMIPNJM;
		weaponShowUIDragHelper.onMouseClick = MHFAEFGINLG;
		weaponShowUIDragHelper.onCancelDrag = CJFFHFJDNJJ;
	}

	private void PLEEANOEIII(IBBDIFOJNDG DMLAAAJAFLL)
	{
		MLHDFKGMIKM?.NBICJHNMCEH(HAGLNLAFGNA: false);
		MLHDFKGMIKM = DMLAAAJAFLL;
		MLHDFKGMIKM?.NBICJHNMCEH(HAGLNLAFGNA: true);
	}

	private void IBKHNIKNMJB(int LMOJOLOLOCJ, LoopGridViewItem FJBGLHBOJJI)
	{
		IBBDIFOJNDG iBBDIFOJNDG = FJBGLHBOJJI.DMLAAAJAFLL as IBBDIFOJNDG;
		CCLIEPEBJPB cCLIEPEBJPB = EFFHJMDBPBN.get_Item(LMOJOLOLOCJ);
		if (iBBDIFOJNDG != null)
		{
			iBBDIFOJNDG.HGPHAOJIIHC(null, cCLIEPEBJPB, CFHIPHDPNFF, GIPKNPHAONB: false, AECNFHNBKEM: false);
			iBBDIFOJNDG.DINIBOOBFFP(HAGLNLAFGNA: false);
			iBBDIFOJNDG.AKCEPPFHPDC(HAGLNLAFGNA: true);
			iBBDIFOJNDG.ADJNHKNABFA(LGJPFAMKFDH);
			iBBDIFOJNDG.NBICJHNMCEH(HAGLNLAFGNA: false);
			if (OLGLJFHNFDL != null && OLGLJFHNFDL.HOHEFNPLCLH == cCLIEPEBJPB.IHCHOJFOAAJ)
			{
				PLEEANOEIII(iBBDIFOJNDG);
			}
			iBBDIFOJNDG.CBIPHMHCHHI(cCLIEPEBJPB.IHCHOJFOAAJ == AIPKKKOBJHP);
			if (cCLIEPEBJPB.IHCHOJFOAAJ == AIPKKKOBJHP)
			{
				EFEOOOPJFAL = iBBDIFOJNDG;
			}
			iBBDIFOJNDG.MOCACBMMNKC(ELFDKAEJHDM != null && ELFDKAEJHDM.Contains(cCLIEPEBJPB.IHCHOJFOAAJ));
			bool hAGLNLAFGNA = Singleton<JAFOLEPKFME>.Instance.EEAFBDOGEIN(cCLIEPEBJPB.IHCHOJFOAAJ);
			iBBDIFOJNDG.LLODGMLHPIE(hAGLNLAFGNA);
		}
	}

	private void OKFJEDEPODP()
	{
		LGJPFAMKFDH = new LIMDADPLOGM();
		ADJNHKNABFA(LGJPFAMKFDH);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		ACMEHDJELIO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Placement");
		MJJFIFEMOPC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Edit");
		PBBPMAPEJMO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Put");
		FDAJBDADMMM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Remove");
		GFCOJNEHEOH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnJump");
		LGABHCHHAKH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnSave");
		KOOFJIAGBEM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_BtnSave");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		HLCPHHNFPDO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_1");
		PPJLLJAAKJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_2");
		LAJMPDNBNJG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_3");
		EIOLKJPFNDD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpScreen");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		OHLGHBMPEHA = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpWeaponList");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		KFNGKILPOML = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Weapon");
		ODBKPPCJABF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tips");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		HGPJJAHIAAA = EBPOFLJGDIC.GMBACJEEACH<GFUIGroupList>("mGFUIGroupList_WeaponShowPanel");
		FPKBBHPOEKB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TouchPad");
		KPLAIOCGLAI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Clear");
		EDMAPOIILFE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Put");
		IGFEIKOHBKA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Clear");
		BOKOFGADOFM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Put1");
	}

	private void CEDLMOICCLK(BKHADHNCDGC PNHHFDBHCHG)
	{
		CDCDKCBJPGI = null;
		OLGLJFHNFDL = PNHHFDBHCHG;
		if (PNHHFDBHCHG != null && PNHHFDBHCHG.HOHEFNPLCLH != 0L)
		{
			CDCDKCBJPGI = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(PNHHFDBHCHG.HOHEFNPLCLH);
		}
		HFNKGIHHGAO(AEGBDPPNNHC: true);
	}

	private void BONEDDNPILJ(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
	{
		if (DMLAAAJAFLL.pointerId < -1 || ELMDOAJLKMH)
		{
			return;
		}
		ELMDOAJLKMH = false;
		BKHADHNCDGC bKHADHNCDGC = MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.PNCLPLCGAAG(GPAMMKPMLML);
		if (bKHADHNCDGC != null)
		{
			OHJFLAOCEGJ = bKHADHNCDGC.HOHEFNPLCLH;
			if (HJEMLJEODFO && OHJFLAOCEGJ != 0L)
			{
				ELMDOAJLKMH = JHLPAPKEKJK.LPKLMNDLCLL(GPAMMKPMLML, OHJFLAOCEGJ);
			}
		}
	}

	private void FBCLGCEMDDG()
	{
		if (OLGLJFHNFDL == null)
		{
			Debug.LogError("mylog:错误下架");
			return;
		}
		MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.LELBAINCEDC(HDFCFPPIEMC);
		ELFDKAEJHDM = MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.HJEOJPFJABM();
		CDCDKCBJPGI = null;
		OLGLJFHNFDL = null;
		DMBBHJKBDHM();
		IMGHLAAAHKD();
		PKBKGFGNFBL();
	}

	[CompilerGenerated]
	private int LGOHHJEKMDC(CCLIEPEBJPB BPHHALPPCME)
	{
		int result = 1;
		if (ELFDKAEJHDM.Contains(BPHHALPPCME.IHCHOJFOAAJ))
		{
			result = 0;
		}
		else if (Singleton<JAFOLEPKFME>.Instance.KIJAKJIHCGP.Contains(BPHHALPPCME.IHCHOJFOAAJ))
		{
			result = 2;
		}
		else if (Singleton<JAFOLEPKFME>.Instance.EEAFBDOGEIN(BPHHALPPCME.IHCHOJFOAAJ))
		{
			result = 3;
		}
		return result;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		BKLNOBHICGJ();
		CABFAEFNFJI();
		PCPANOLKFGF();
		EKIFFOHJCLB();
		LDHEBOHNDDC();
		OKFJEDEPODP();
		Singleton<DMDCDBLCFBL>.Instance.MJGFGIMNBEI(1u, BMOEECKFJAJ.WorldBossWeaponRoom);
	}

	[CompilerGenerated]
	private void MBEOJKIEPDF(GameObject PJIBLJBPEAO)
	{
		KJHPHBPJJDL();
	}

	private void LDHEBOHNDDC()
	{
		PADBMGPLEPK = Singleton<NNHAJKKJGGJ>.Instance.GIPMDINICKO(EIOLKJPFNDD.gameObject, EFFHJMDBPBN, BDKNOKGCHKB) as ComScreenItemV2Weapon;
		if (PADBMGPLEPK != null)
		{
			PADBMGPLEPK.IsDown = false;
		}
	}

	private void KJHPHBPJJDL(bool AKEFPIDCNDD = true)
	{
		List<ulong> list = MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.HJEOJPFJABM();
		List<CCLIEPEBJPB> list2 = new List<CCLIEPEBJPB>();
		List<CCLIEPEBJPB> list3 = Singleton<KOBBPNOHLFJ>.Instance.EMGAKHHAMOA();
		for (int i = 0; i < list3.Count; i++)
		{
			CCLIEPEBJPB cCLIEPEBJPB = list3.get_Item(i);
			if (!Singleton<JAFOLEPKFME>.Instance.EEAFBDOGEIN(cCLIEPEBJPB.IHCHOJFOAAJ))
			{
				list2.Add(cCLIEPEBJPB);
			}
		}
		RepeatedField<ulong> repeatedField = new RepeatedField<ulong>();
		for (int j = 0; j < list.Count; j++)
		{
			CCLIEPEBJPB cCLIEPEBJPB2 = null;
			ulong num = list.get_Item(j);
			if (num != 0L)
			{
				cCLIEPEBJPB2 = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(num);
			}
			repeatedField.Add(cCLIEPEBJPB2?.IHCHOJFOAAJ ?? 0);
		}
		uint num2 = list2.Max((CCLIEPEBJPB w) => w.NLCEOGLCJCH);
		foreach (KeyValuePair<uint, List<CCLIEPEBJPB>> item in ((IEnumerable<IGrouping<uint, CCLIEPEBJPB>>)(from w in list2
			group w by w.IILPPJKCLIO).OrderByDescending((Func<IGrouping<uint, CCLIEPEBJPB>, uint>)((IGrouping<uint, CCLIEPEBJPB> g) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xC1*/;
		}))).ToDictionary((Func<IGrouping<uint, CCLIEPEBJPB>, uint>)((IGrouping<uint, CCLIEPEBJPB> g) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xC1*/;
		}), (Func<IGrouping<uint, CCLIEPEBJPB>, List<CCLIEPEBJPB>>)((IGrouping<uint, CCLIEPEBJPB> g) => g.ToList())))
		{
			List<CCLIEPEBJPB> value = item.Value;
			int num3 = repeatedField.IndexOf(0uL);
			while (value.Any() && num3 > -1)
			{
				MNAKKNKPEKP CS_0024_003C_003E8__locals4 = new MNAKKNKPEKP();
				CS_0024_003C_003E8__locals4.type = 1;
				while (CS_0024_003C_003E8__locals4.type <= num2 && num3 > -1 && value.Any())
				{
					CCLIEPEBJPB cCLIEPEBJPB3 = value.FirstOrDefault((CCLIEPEBJPB w) => w.NLCEOGLCJCH == CS_0024_003C_003E8__locals4.type);
					if (cCLIEPEBJPB3 != null)
					{
						if (repeatedField.Contains(cCLIEPEBJPB3.IHCHOJFOAAJ))
						{
							value.Remove(cCLIEPEBJPB3);
						}
						else
						{
							repeatedField[num3] = cCLIEPEBJPB3.IHCHOJFOAAJ;
							value.Remove(cCLIEPEBJPB3);
							num3 = repeatedField.IndexOf(0uL);
						}
					}
					CS_0024_003C_003E8__locals4.type++;
				}
			}
			if (num3 == -1)
			{
				break;
			}
		}
		for (int num4 = repeatedField.Count; num4 < HBLILACAHLE; num4++)
		{
			repeatedField.Add(0uL);
		}
		MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.LHMGIHOPGHN(repeatedField);
		if (AKEFPIDCNDD)
		{
			BENKMFNBOKJ(() =>
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(410021));
				HIEEPMPIBJD();
				PKBKGFGNFBL();
				IFKFMAKFBGJ();
			});
		}
		else
		{
			HIEEPMPIBJD();
			PKBKGFGNFBL();
			IFKFMAKFBGJ();
		}
	}

	private void JBAINLCLPCO()
	{
		Vector3 gPAMMKPMLML;
		if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC)
		{
			gPAMMKPMLML = GFInput.mousePosition;
		}
		else
		{
			if (GFInput.touchCount <= 0)
			{
				return;
			}
			gPAMMKPMLML = GFInput.GetTouch(0).position;
		}
		MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.NKAPFFHCDMG(gPAMMKPMLML);
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			JLILKAELKPE(() =>
			{
				if (NFKEFMKKHBF)
				{
					IOEGLIMLEIC(HAGLNLAFGNA: false);
				}
				else
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIWeaponShowPanel);
				}
			});
		};
		ButtonEventTriggerListener.GMBACJEEACH(MKFMPMFFOLA.gameObject).onClick = (GameObject go) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(ACMEHDJELIO.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			KJHPHBPJJDL();
		};
		ButtonEventTriggerListener.GMBACJEEACH(MJJFIFEMOPC.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			IOEGLIMLEIC(HAGLNLAFGNA: true);
		};
		ButtonEventTriggerListener.GMBACJEEACH(LGABHCHHAKH.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			APHPBDLDLBC();
		};
		ButtonEventTriggerListener.GMBACJEEACH(GFCOJNEHEOH.gameObject).onClick = (GameObject go) =>
		{
			/*Error near IL_0001: Not a type handle*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(FDAJBDADMMM.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			FBCLGCEMDDG();
		};
		ButtonEventTriggerListener.GMBACJEEACH(PBBPMAPEJMO.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			DOJDCCFPOAI();
		};
		ButtonEventTriggerListener.GMBACJEEACH(BOKOFGADOFM.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			KJHPHBPJJDL(AKEFPIDCNDD: false);
		};
		ButtonEventTriggerListener.GMBACJEEACH(IGFEIKOHBKA.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			APGNPNOHENC();
		};
	}

	private void BCJKKFCJPLA(bool DOPNDNCHIAB)
	{
		FPKBBHPOEKB.gameObject.KJKHOEOBEPE(DOPNDNCHIAB);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MODICEEOPPK();
		HIEEPMPIBJD();
		MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.GCOIBHGFMOC();
		if (KKBKDPLJJCG)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.MKDIAKHFBIM();
		}
		if (null != PADBMGPLEPK)
		{
			PADBMGPLEPK.MHEEICBDOEE();
		}
		JHGIJIEJKGJ?.Invoke();
	}

	[CompilerGenerated]
	private void DAMDMDHGHLE()
	{
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(410008));
		PKBKGFGNFBL();
	}

	private void PKBKGFGNFBL()
	{
		List<ulong> list = MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.HJEOJPFJABM();
		KOOFJIAGBEM.SetBool("Save", NFKEFMKKHBF && PDOHBMDKNGL && !list.SequenceEqual(Singleton<JAFOLEPKFME>.Instance.KIJAKJIHCGP));
		int num = 0;
		if (list != null && list.Count > 0)
		{
			num += Enumerable.Count(list, (ulong controlRoomExhibition) => controlRoomExhibition != 0);
		}
		ODBKPPCJABF.text = HOMJKCMHFCE.OEFJKLGKDEC(600004, num, HBLILACAHLE);
	}

	[CompilerGenerated]
	private void OEEMCJOJJCB()
	{
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(410021));
		HIEEPMPIBJD();
		PKBKGFGNFBL();
		IFKFMAKFBGJ();
	}

	private void DIHJNMIPNJM(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
	{
		if (OHJFLAOCEGJ != 0L)
		{
			if (ELMDOAJLKMH)
			{
				JHLPAPKEKJK.EOGHFFGOFGL(GPAMMKPMLML, OHJFLAOCEGJ);
				ELMDOAJLKMH = false;
			}
			OHJFLAOCEGJ = 0uL;
		}
	}

	private void OnDrag(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
	{
		if (ELMDOAJLKMH)
		{
			JHLPAPKEKJK.HJLOFIINCIN(GPAMMKPMLML);
		}
	}

	private void HIEEPMPIBJD()
	{
		HFNKGIHHGAO(AEGBDPPNNHC: false);
		EFEOOOPJFAL?.CBIPHMHCHHI(HAGLNLAFGNA: false);
		EFEOOOPJFAL = null;
		MLHDFKGMIKM?.NBICJHNMCEH(HAGLNLAFGNA: false);
		MLHDFKGMIKM = null;
		AIPKKKOBJHP = 0uL;
		CDCDKCBJPGI = null;
		OLGLJFHNFDL = null;
		HDFCFPPIEMC = -1;
	}

	[CompilerGenerated]
	private void MAFPJPDODBL(GameObject PJIBLJBPEAO)
	{
		APGNPNOHENC();
	}

	[CompilerGenerated]
	private void POHAJBFPIHM(GameObject PJIBLJBPEAO)
	{
		FBCLGCEMDDG();
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		IOEGLIMLEIC(HAGLNLAFGNA: false, POGNGHDMJAO: true);
		DNOKEFJFPGD();
		INOMDPPDDKI?.Invoke();
	}

	[CompilerGenerated]
	private void MFAPMBJMHOB(GameObject PJIBLJBPEAO)
	{
		KJHPHBPJJDL(AKEFPIDCNDD: false);
	}

	private void CJFFHFJDNJJ()
	{
		JHLPAPKEKJK.AIJNCAPLLCJ();
	}

	private void DNOKEFJFPGD()
	{
		HGPJJAHIAAA.DMHJACHPEIC("Friend", !IGGCIEAEPMC);
		if (IGGCIEAEPMC)
		{
			MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.HNBBHDAONJD(BKLMBGBHHKI);
			return;
		}
		RepeatedField<ulong> kIJAKJIHCGP = Singleton<JAFOLEPKFME>.Instance.KIJAKJIHCGP;
		MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.LHMGIHOPGHN(kIJAKJIHCGP);
		PKBKGFGNFBL();
		IFKFMAKFBGJ();
	}

	private void BBCGCIGEHLG()
	{
		if (CDCDKCBJPGI == null)
		{
			CDCDKCBJPGI = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(AIPKKKOBJHP);
		}
		IDKBJKLADCA();
		if (CDCDKCBJPGI == null)
		{
			return;
		}
		AIPKKKOBJHP = CDCDKCBJPGI.IHCHOJFOAAJ;
		int num = EFFHJMDBPBN.IndexOf(CDCDKCBJPGI);
		if (num >= 0)
		{
			LoopGridViewItem loopGridViewItem = OHLGHBMPEHA.LKJODPPBHEN(num);
			if (null == loopGridViewItem)
			{
				OHLGHBMPEHA.CHMBEHKCGJE(num);
			}
			else
			{
				OHLGHBMPEHA.HDEDIAFPEKN(num);
			}
			OHLGHBMPEHA.FFBODONHIOJ();
			loopGridViewItem = OHLGHBMPEHA.LKJODPPBHEN(num);
			if (!(null == loopGridViewItem))
			{
				EFEOOOPJFAL = loopGridViewItem.DMLAAAJAFLL as IBBDIFOJNDG;
				MLHDFKGMIKM = EFEOOOPJFAL;
				EFEOOOPJFAL?.CBIPHMHCHHI(HAGLNLAFGNA: true);
				MLHDFKGMIKM?.NBICJHNMCEH(HAGLNLAFGNA: true);
			}
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (BFNMHCFDELN == APPKLJPNHMB.Show && NFKEFMKKHBF)
		{
			JBAINLCLPCO();
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		IOEGLIMLEIC(NFKEFMKKHBF, POGNGHDMJAO: true);
	}

	private void APGNPNOHENC()
	{
		MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.LCGMMCEOHKG();
		HIEEPMPIBJD();
		PKBKGFGNFBL();
		IFKFMAKFBGJ();
	}

	[CompilerGenerated]
	private void GKNEHDLANGA(GameObject PJIBLJBPEAO)
	{
		APHPBDLDLBC();
	}

	[CompilerGenerated]
	private void PKLCAOOHMMI()
	{
		if (NFKEFMKKHBF)
		{
			IOEGLIMLEIC(HAGLNLAFGNA: false);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIWeaponShowPanel);
		}
	}

	private void IOEGLIMLEIC(bool HAGLNLAFGNA, bool POGNGHDMJAO = false)
	{
		BCJKKFCJPLA(HAGLNLAFGNA);
		if (!NFKEFMKKHBF.Equals(HAGLNLAFGNA) || POGNGHDMJAO)
		{
			NFKEFMKKHBF = HAGLNLAFGNA;
			KNLOEPNJDIK.SetBool(IOEBDFDDFKH, NFKEFMKKHBF);
			if (NFKEFMKKHBF)
			{
				IFKFMAKFBGJ();
			}
			LGABHCHHAKH.KJKHOEOBEPE(NFKEFMKKHBF);
			GFCOJNEHEOH.KJKHOEOBEPE(!NFKEFMKKHBF);
			KFNGKILPOML.KJKHOEOBEPE(NFKEFMKKHBF);
			KPLAIOCGLAI.KJKHOEOBEPE(NFKEFMKKHBF);
			EDMAPOIILFE.KJKHOEOBEPE(NFKEFMKKHBF);
			MKFMPMFFOLA.KJKHOEOBEPE(!NFKEFMKKHBF);
			MDPHBEDHNFI.text = (NFKEFMKKHBF ? HOMJKCMHFCE.OEFJKLGKDEC(410020) : HOMJKCMHFCE.OEFJKLGKDEC(410003));
			if (null != MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB)
			{
				MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.EDOPBEOOPNE.PKMCADKMLAF((!NFKEFMKKHBF) ? WeaponShowRoomCameraManager.MJANEJMEDFA.Preview : WeaponShowRoomCameraManager.MJANEJMEDFA.Edit);
			}
			MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.IHEHCKLEJGP(NFKEFMKKHBF);
			PKBKGFGNFBL();
			HIEEPMPIBJD();
			IMGHLAAAHKD();
		}
	}

	private void APHPBDLDLBC()
	{
		BENKMFNBOKJ(() =>
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(410008));
			PKBKGFGNFBL();
		});
	}

	private void BENKMFNBOKJ(Action JJKNCOLEFOO)
	{
		JIKJOJJCBNL CS_0024_003C_003E8__locals14 = new JIKJOJJCBNL();
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		CS_0024_003C_003E8__locals14.callback = JJKNCOLEFOO;
		Dictionary<uint, ulong> dictionary = new Dictionary<uint, ulong>();
		CS_0024_003C_003E8__locals14.curWeaponShowRoomIds = MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.HJEOJPFJABM();
		RepeatedField<ulong> kIJAKJIHCGP = Singleton<JAFOLEPKFME>.Instance.KIJAKJIHCGP;
		if (CS_0024_003C_003E8__locals14.curWeaponShowRoomIds.SequenceEqual(kIJAKJIHCGP))
		{
			CS_0024_003C_003E8__locals14.callback?.Invoke();
			return;
		}
		for (int i = 0; i < CS_0024_003C_003E8__locals14.curWeaponShowRoomIds.Count; i++)
		{
			if (CS_0024_003C_003E8__locals14.curWeaponShowRoomIds.get_Item(i) != 0L)
			{
				dictionary.Add((uint)i, CS_0024_003C_003E8__locals14.curWeaponShowRoomIds.get_Item(i));
			}
			Singleton<JAFOLEPKFME>.Instance.IHMDJEHCIBP(CS_0024_003C_003E8__locals14.curWeaponShowRoomIds.get_Item(i), i);
		}
		DLODMMBEMDK(NGADOECMJMP: false);
		KOOFJIAGBEM.SetBool("Save", value: false);
		Singleton<JAFOLEPKFME>.Instance.AGBCJFGLIMO(0u, () =>
		{
			CS_0024_003C_003E8__locals14._003C_003E4__this.ELFDKAEJHDM = CS_0024_003C_003E8__locals14.curWeaponShowRoomIds;
			CS_0024_003C_003E8__locals14.callback?.Invoke();
		}, () =>
		{
			CS_0024_003C_003E8__locals14._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
			CS_0024_003C_003E8__locals14._003C_003E4__this.PKBKGFGNFBL();
		});
	}

	private void MOMFCLMLONJ(Vector3 GPAMMKPMLML, bool LFKBMKFDGGJ = false)
	{
		ELFDKAEJHDM = MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.HJEOJPFJABM();
		HFNKGIHHGAO(AEGBDPPNNHC: false);
		HDFCFPPIEMC = MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.DOHCIBHOFFI(GPAMMKPMLML);
		BKHADHNCDGC bKHADHNCDGC = MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.PNCLPLCGAAG(GPAMMKPMLML);
		AIPKKKOBJHP = bKHADHNCDGC?.HOHEFNPLCLH ?? 0;
		CEDLMOICCLK(bKHADHNCDGC);
		if ((HDFCFPPIEMC >= 0) & LFKBMKFDGGJ)
		{
			CGBMGEDJEOK.GIHGGCIHBLK(1020106);
		}
		BBCGCIGEHLG();
		IMGHLAAAHKD();
	}

	private void HFNKGIHHGAO(bool AEGBDPPNNHC)
	{
		if (HDFCFPPIEMC >= 0)
		{
			MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.JFBMHIMNPIM(HDFCFPPIEMC, AEGBDPPNNHC);
		}
		if (!AEGBDPPNNHC)
		{
			HDFCFPPIEMC = -1;
		}
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(HNINAMFNFNN.WeaponRoomDragEnd, PNDKIECHLHH);
	}

	private void IDKBJKLADCA()
	{
		if (MLHDFKGMIKM != null)
		{
			bool hAGLNLAFGNA = ELFDKAEJHDM != null && ELFDKAEJHDM.Contains(MLHDFKGMIKM.CCLIEPEBJPB.IHCHOJFOAAJ);
			MLHDFKGMIKM.NBICJHNMCEH(HAGLNLAFGNA: false);
			MLHDFKGMIKM.MOCACBMMNKC(hAGLNLAFGNA);
			MLHDFKGMIKM = null;
		}
		if (EFEOOOPJFAL != null)
		{
			bool hAGLNLAFGNA2 = ELFDKAEJHDM != null && ELFDKAEJHDM.Contains(EFEOOOPJFAL.CCLIEPEBJPB.IHCHOJFOAAJ);
			EFEOOOPJFAL.CBIPHMHCHHI(HAGLNLAFGNA: false);
			EFEOOOPJFAL.MOCACBMMNKC(hAGLNLAFGNA2);
			EFEOOOPJFAL = null;
		}
		AIPKKKOBJHP = 0uL;
	}

	private void JLILKAELKPE(Action DMMDHLCMGFG)
	{
		BLCKGPFAMPD CS_0024_003C_003E8__locals7 = new BLCKGPFAMPD();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.confirmAction = DMMDHLCMGFG;
		if (NFKEFMKKHBF)
		{
			List<ulong> first = MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.HJEOJPFJABM();
			RepeatedField<ulong> kIJAKJIHCGP = Singleton<JAFOLEPKFME>.Instance.KIJAKJIHCGP;
			if (first.SequenceEqual(kIJAKJIHCGP))
			{
				CS_0024_003C_003E8__locals7.confirmAction?.Invoke();
				return;
			}
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(410007), (object o) =>
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.BENKMFNBOKJ(() =>
				{
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(410008));
					CS_0024_003C_003E8__locals7.confirmAction?.Invoke();
				});
			}, (object o) =>
			{
				MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.APNFKIFDOAA();
				Singleton<JAFOLEPKFME>.Instance.OIKMAGHHLPJ();
				CS_0024_003C_003E8__locals7.confirmAction?.Invoke();
			});
		}
		else
		{
			CS_0024_003C_003E8__locals7.confirmAction?.Invoke();
		}
	}

	private void EKIFFOHJCLB()
	{
		EFFHJMDBPBN?.Clear();
		EFFHJMDBPBN = new List<CCLIEPEBJPB>(Singleton<KOBBPNOHLFJ>.Instance.EMGAKHHAMOA());
		OHLGHBMPEHA.FNDPOPNPFMI = IMEGMNLEKDE;
		OHLGHBMPEHA.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	public HLGAMALNMCM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null && BLBAOLKJKLI.CEGOMBCLFEM is PMNJELMKOPG pMNJELMKOPG)
		{
			IGGCIEAEPMC = pMNJELMKOPG.GJKJMMODDDK;
			KKBKDPLJJCG = pMNJELMKOPG.PGNKHAHKBGE;
			BKLMBGBHHKI = pMNJELMKOPG.GEAIOJGLFHB;
			JHGIJIEJKGJ = pMNJELMKOPG.APOCDIBOIOH;
			INOMDPPDDKI = pMNJELMKOPG.EMOJCKDNPPK;
		}
	}

	[CompilerGenerated]
	private void HGNJJLMMCFN(GameObject PJIBLJBPEAO)
	{
		IOEGLIMLEIC(HAGLNLAFGNA: true);
	}

	private void PNDKIECHLHH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Vector3 gPAMMKPMLML = (Vector3)DKMPBDOFJNA.PGLIFEADPLM;
		MOMFCLMLONJ(gPAMMKPMLML);
		PKBKGFGNFBL();
		OHLGHBMPEHA.FFBODONHIOJ();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void MADKFIAOELI(GameObject PJIBLJBPEAO)
	{
		DOJDCCFPOAI();
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(HNINAMFNFNN.WeaponRoomDragEnd, PNDKIECHLHH);
	}

	private void DOJDCCFPOAI()
	{
		PCJPGFBPAFA CS_0024_003C_003E8__locals17 = new PCJPGFBPAFA();
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		if (AIPKKKOBJHP == 0L)
		{
			Debug.LogError("mylog:错误摆放");
			return;
		}
		CS_0024_003C_003E8__locals17.DoChangeWeapon = () =>
		{
			CCLIEPEBJPB cCLIEPEBJPB = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(CS_0024_003C_003E8__locals17._003C_003E4__this.AIPKKKOBJHP);
			if (CS_0024_003C_003E8__locals17._003C_003E4__this.CDCDKCBJPGI != null)
			{
				MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.JJEMIAOJEJL(CS_0024_003C_003E8__locals17._003C_003E4__this.AIPKKKOBJHP, out var JFDBEBMJNEE);
				if (JFDBEBMJNEE > -1)
				{
					MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.OJKBDANOAGH(JFDBEBMJNEE, CS_0024_003C_003E8__locals17._003C_003E4__this.CDCDKCBJPGI.HGMCBKNLAEM, CS_0024_003C_003E8__locals17._003C_003E4__this.CDCDKCBJPGI.ANDKGHBJPCN, CS_0024_003C_003E8__locals17._003C_003E4__this.CDCDKCBJPGI.IHCHOJFOAAJ);
				}
			}
			MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.OJKBDANOAGH(CS_0024_003C_003E8__locals17._003C_003E4__this.HDFCFPPIEMC, cCLIEPEBJPB.HGMCBKNLAEM, cCLIEPEBJPB.ANDKGHBJPCN, cCLIEPEBJPB.IHCHOJFOAAJ, FJLFIANPFOD: true);
			CS_0024_003C_003E8__locals17._003C_003E4__this.ELFDKAEJHDM = MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.HJEOJPFJABM();
			CS_0024_003C_003E8__locals17._003C_003E4__this.FCBCEFFGOPJ(cCLIEPEBJPB);
			CS_0024_003C_003E8__locals17._003C_003E4__this.BBCGCIGEHLG();
			CS_0024_003C_003E8__locals17._003C_003E4__this.IMGHLAAAHKD();
			CS_0024_003C_003E8__locals17._003C_003E4__this.PKBKGFGNFBL();
		};
		if (Singleton<JAFOLEPKFME>.Instance.EEAFBDOGEIN(AIPKKKOBJHP))
		{
			LobbyHelper.PEPIOKPKPDH(AIPKKKOBJHP, () =>
			{
				Singleton<JAFOLEPKFME>.Instance.ANAEMPFJBPE(CS_0024_003C_003E8__locals17._003C_003E4__this.AIPKKKOBJHP);
				CS_0024_003C_003E8__locals17.DoChangeWeapon?.Invoke();
			});
		}
		else
		{
			CS_0024_003C_003E8__locals17.DoChangeWeapon?.Invoke();
		}
	}

	private void IMGHLAAAHKD()
	{
		if (EFEOOOPJFAL == null)
		{
			FDAJBDADMMM.KJKHOEOBEPE(JLDANEKNAAH: false);
			PBBPMAPEJMO.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		bool flag = HDFCFPPIEMC > -1 && OLGLJFHNFDL == null && EFEOOOPJFAL != null;
		bool flag2 = HDFCFPPIEMC > -1 && OLGLJFHNFDL != null && EFEOOOPJFAL != null && OLGLJFHNFDL.HOHEFNPLCLH != AIPKKKOBJHP;
		bool jLDANEKNAAH = OLGLJFHNFDL != null && EFEOOOPJFAL != null && OLGLJFHNFDL.HOHEFNPLCLH == AIPKKKOBJHP;
		PBBPMAPEJMO.KJKHOEOBEPE(flag | flag2);
		FDAJBDADMMM.KJKHOEOBEPE(jLDANEKNAAH);
	}

	private void MHFAEFGINLG(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
	{
		MOMFCLMLONJ(GPAMMKPMLML, LFKBMKFDGGJ: true);
	}

	private void IFKFMAKFBGJ()
	{
		EFFHJMDBPBN.Clear();
		if (PADBMGPLEPK.FNOOFEDENDP() is List<CCLIEPEBJPB> collection)
		{
			EFFHJMDBPBN.AddRange(collection);
		}
		ELFDKAEJHDM = MonoSingleton<WeaponShowRoomHelper>.IMEHFOJFKKB.AIGJMLJONFH.HJEOJPFJABM();
		EFFHJMDBPBN = EFFHJMDBPBN.OrderBy((CCLIEPEBJPB BPHHALPPCME) =>
		{
			int result = 1;
			if (ELFDKAEJHDM.Contains(BPHHALPPCME.IHCHOJFOAAJ))
			{
				result = 0;
			}
			else if (Singleton<JAFOLEPKFME>.Instance.KIJAKJIHCGP.Contains(BPHHALPPCME.IHCHOJFOAAJ))
			{
				result = 2;
			}
			else if (Singleton<JAFOLEPKFME>.Instance.EEAFBDOGEIN(BPHHALPPCME.IHCHOJFOAAJ))
			{
				result = 3;
			}
			return result;
		}).ToList();
		int count = EFFHJMDBPBN.Count;
		OHLGHBMPEHA.NDHGHLJMJKB = count;
		OHLGHBMPEHA.OOBMAFNFHCM();
		OHLGHBMPEHA.PMJBFFBCHJI = 0f;
		ABDALNLHEPI.KJKHOEOBEPE(count == 0);
		IMGHLAAAHKD();
	}
}
