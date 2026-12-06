using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MECHCKFJFIH
{
	private static readonly int DKLDMOIJKBG = Animator.StringToHash("Bool");

	private static readonly int GMAAODLDPNI = Animator.StringToHash("Lock");

	[CompilerGenerated]
	private BIEKJCNGBCH HFPMHBCALEG__BackingField;

	[CompilerGenerated]
	private LPOKFKHMMPO MOMKIBKLNPP__BackingField;

	[CompilerGenerated]
	private bool KFGFMMMCKFD__BackingField;

	[CompilerGenerated]
	private uint DCCAGLPDOAI__BackingField;

	[CompilerGenerated]
	private bool PODBEMDDDMB__BackingField;

	[CompilerGenerated]
	private uint EPJNCHEPLLP__BackingField;

	private KIFAHDCJPML LDOLAPGHMPH;

	private HEGCPBKNPCI HLBOGPEBPFM;

	private MMOPEINPKMF FODLEALCPJJ;

	public bool OCPCPAPOHFG;

	private Action<MECHCKFJFIH> FMHLMEGIBLL;

	private Action<MECHCKFJFIH> DBGJGMABHCA;

	private Action<MECHCKFJFIH> GLPDPPNHOGE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton KLGEDIKDDBE;

	private GFButton MPIKDNHMHID;

	private GFButton NHGHBCEEKGL;

	private ScrollListChild HKDMMOINGKK;

	private RectTransform JFCHIAMFGCI;

	private RectTransform DGPGLIIBGBJ;

	private Image LBHEJMDLBEI;

	private RectTransform OBOEPKHJEBJ;

	private RectTransform MPIJNJIAOMB;

	private RectTransform IODLNKPODAF;

	private Animator CHDCGKBFHLF;

	private RectTransform PMGIGMFDFMD;

	private RectTransform HCCCMKBBEIF;

	private ScrollListChild ALKLMFDPMFL;

	private RectTransform LNMBAIFCPNO;

	private RectTransform FCHECHBNPFB;

	private RectTransform FOFJOEKMLMH;

	private RectTransform FLCJLKDFMEP;

	private RectTransform OJOGHOOAEBM;

	private Animator BEDKDCCAMJP;

	private RectTransform CENKDKHBEEL;

	private Image GCLAMIDCKEG;

	private bool ELMDOAJLKMH;

	private bool HJEMLJEODFO = true;

	private RectTransform KOAFODFJEIG;

	private Image KNCPNOLPKOJ;

	private Action<Vector3, EOICOPLMKAL> BPALNHIKEMM;

	private bool KBMILBEPOAE;

	public BIEKJCNGBCH BIEKJCNGBCH
	{
		[CompilerGenerated]
		get
		{
			return HFPMHBCALEG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HFPMHBCALEG__BackingField = value;
		}
	}

	public LPOKFKHMMPO ODIOMGCMBHK
	{
		[CompilerGenerated]
		get
		{
			return MOMKIBKLNPP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MOMKIBKLNPP__BackingField = value;
		}
	}

	public bool NKCBFDFCGKK
	{
		[CompilerGenerated]
		get
		{
			return KFGFMMMCKFD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KFGFMMMCKFD__BackingField = value;
		}
	}

	public uint IEFEGJGGKMH
	{
		[CompilerGenerated]
		get
		{
			return DCCAGLPDOAI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DCCAGLPDOAI__BackingField = value;
		}
	}

	public bool OMOJNEPHHAJ
	{
		[CompilerGenerated]
		get
		{
			return PODBEMDDDMB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PODBEMDDDMB__BackingField = value;
		}
	}

	public uint CCDBPPIJCDF
	{
		[CompilerGenerated]
		get
		{
			return EPJNCHEPLLP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EPJNCHEPLLP__BackingField = value;
		}
	}

	public EOICOPLMKAL EOICOPLMKAL => BIEKJCNGBCH?.EOICOPLMKAL;

	public void PMIBPHFKOAG(bool NMBFAHLNFFF)
	{
		KLGEDIKDDBE.enabled = NMBFAHLNFFF;
	}

	private void BONEDDNPILJ(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
	{
		if (KBMILBEPOAE && DMLAAAJAFLL.pointerId >= -1 && !ELMDOAJLKMH)
		{
			KNCPNOLPKOJ.sprite = APCFNMEIDEM.BFPDFLJOIIE(EOICOPLMKAL.DDPHOIPCKLG);
			ELMDOAJLKMH = false;
			if (HJEMLJEODFO && EOICOPLMKAL != null)
			{
				ELMDOAJLKMH = true;
				BAEHFPKOGMA(ELMDOAJLKMH);
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void OnDrag(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
	{
		if (KBMILBEPOAE && ELMDOAJLKMH)
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(KOAFODFJEIG.parent.GetComponent<RectTransform>(), GPAMMKPMLML, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var localPoint);
			KOAFODFJEIG.transform.localPosition = localPoint;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KLGEDIKDDBE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LobbyFleetChrSkinItem");
		MPIKDNHMHID = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SpecialPlace");
		NHGHBCEEKGL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SkinChangeInfo");
		HKDMMOINGKK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_DormLoveVow");
		JFCHIAMFGCI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpecialPlace");
		DGPGLIIBGBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SkinChangeInfo");
		LBHEJMDLBEI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Chr");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		MPIJNJIAOMB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Add");
		IODLNKPODAF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Avater");
		CHDCGKBFHLF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_SpecialPlace");
		PMGIGMFDFMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Selected");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		ALKLMFDPMFL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_VowProgress");
		LNMBAIFCPNO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Remind");
		FCHECHBNPFB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgChr");
		FOFJOEKMLMH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CouplesInteractState");
		FLCJLKDFMEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Activate");
		OJOGHOOAEBM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UnActivate");
		BEDKDCCAMJP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_LobbyFleetChrSkinItem");
		CENKDKHBEEL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lcok");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	private void BAEHFPKOGMA(bool IDJOLHPECMD)
	{
		KOAFODFJEIG.anchoredPosition = new Vector2(-1000f, -1000f);
		KOAFODFJEIG.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public void EPNKNGFAKEE(BIEKJCNGBCH FDGJBKFAAHI, uint GHBFIPLHELO = 0u, bool ENHCHJKENIG = false)
	{
		IEFEGJGGKMH = GHBFIPLHELO;
		BIEKJCNGBCH = FDGJBKFAAHI;
		NKCBFDFCGKK = ENHCHJKENIG;
		OMOJNEPHHAJ = false;
		if (GHBFIPLHELO != 0)
		{
			LDOLAPGHMPH = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(GHBFIPLHELO);
			OMOJNEPHHAJ = BNBIEELLEML.BAPPFLKMIFO(LDOLAPGHMPH).IndexOf(601u) > -1;
			CCDBPPIJCDF = BNBIEELLEML.HHDLIAPMGCE(LDOLAPGHMPH, KLDJMLMACHB.IsoDualInteraction);
			if (OMOJNEPHHAJ)
			{
				bool flag = Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(LDOLAPGHMPH.PMCABJDFNDH);
				NEKENOLFAJM(!flag);
			}
		}
		JFCHIAMFGCI.KJKHOEOBEPE(OMOJNEPHHAJ);
		if (OMOJNEPHHAJ && LDOLAPGHMPH != null)
		{
			LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(LDOLAPGHMPH.PMCABJDFNDH);
			if (dataById != null)
			{
				IOFINNGBLAP dataById2 = LKPKEOCIFAI.ADAJHHOHGNK.GetDataById(dataById.LEJCBAAFINL);
				if (dataById2 != null)
				{
					GCLAMIDCKEG.sprite = APCFNMEIDEM.HGJMPLEJCPI(dataById2.DLCFPCGIAJA);
				}
			}
		}
		FCHECHBNPFB.KJKHOEOBEPE(FDGJBKFAAHI != null);
		FOFJOEKMLMH.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (FDGJBKFAAHI == null)
		{
			OBOEPKHJEBJ.KJKHOEOBEPE(ENHCHJKENIG);
			MPIJNJIAOMB.KJKHOEOBEPE(!ENHCHJKENIG);
			IODLNKPODAF.KJKHOEOBEPE(JLDANEKNAAH: false);
			DGPGLIIBGBJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			LNMBAIFCPNO.KJKHOEOBEPE(JLDANEKNAAH: false);
			HCCCMKBBEIF.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			ODIOMGCMBHK = null;
			BIEKJCNGBCH = null;
		}
		else
		{
			PJBKOJGDLMI(FDGJBKFAAHI.ODIOMGCMBHK);
		}
		PBAPOINLKED(AEGBDPPNNHC: false);
		MAIFJPCNBGP();
	}

	public void MHEEICBDOEE()
	{
	}

	public void PJBKOJGDLMI(LPOKFKHMMPO MPCMIJFOGPI)
	{
		ODIOMGCMBHK = MPCMIJFOGPI;
		FCHECHBNPFB.KJKHOEOBEPE(ODIOMGCMBHK != null);
		OBOEPKHJEBJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		MPIJNJIAOMB.KJKHOEOBEPE(JLDANEKNAAH: false);
		CENKDKHBEEL.KJKHOEOBEPE(JLDANEKNAAH: false);
		IODLNKPODAF.KJKHOEOBEPE(JLDANEKNAAH: true);
		DGPGLIIBGBJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (HKDMMOINGKK.transform.childCount > 0)
		{
			HLBOGPEBPFM = new HEGCPBKNPCI(HKDMMOINGKK.transform.GetChild(0));
		}
		else
		{
			HLBOGPEBPFM = new HEGCPBKNPCI(HKDMMOINGKK.GHHMGPGKEBD());
		}
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(MPCMIJFOGPI.OMPKIALFHKL);
		HLBOGPEBPFM.PKBKGFGNFBL(eOICOPLMKAL);
		if (ALKLMFDPMFL.transform.childCount > 0)
		{
			FODLEALCPJJ = new MMOPEINPKMF(ALKLMFDPMFL.transform.GetChild(0));
		}
		else
		{
			FODLEALCPJJ = new MMOPEINPKMF(ALKLMFDPMFL.GHHMGPGKEBD());
		}
		FODLEALCPJJ.PKBKGFGNFBL(eOICOPLMKAL.OMPKIALFHKL);
		LNMBAIFCPNO.KJKHOEOBEPE(Singleton<CBKFICBBIIB>.Instance.JILOHLPEJEL(eOICOPLMKAL.OMPKIALFHKL));
		LBHEJMDLBEI.sprite = APCFNMEIDEM.NNFENNMHJME("Avatar", "Gacha", eOICOPLMKAL.KHPNDKKKENF.BJHIGAPDGBP, MPCMIJFOGPI.DJJLILLNKDF);
		MAIFJPCNBGP();
		NLFABHABGPJ();
		if (!OMOJNEPHHAJ)
		{
			return;
		}
		FOFJOEKMLMH.KJKHOEOBEPE(JLDANEKNAAH: true);
		bool flag = false;
		uint num = BNBIEELLEML.HHDLIAPMGCE(LKPKEOCIFAI.GCCFAOAADKO.GetDataById(IEFEGJGGKMH), KLDJMLMACHB.IsoDualInteraction);
		foreach (uint item in LKPKEOCIFAI.LJMKHFNPJBI.GetDataById(num).BJHIGAPDGBP)
		{
			NOIEPNFADMM dataById = LKPKEOCIFAI.HNDHGACNFMG.GetDataById(item);
			if (dataById.PFGFLECNPJF != MPCMIJFOGPI.OMPKIALFHKL)
			{
				continue;
			}
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(dataById.PKKACPLBJDE);
			if (oIJFLKHENML != null)
			{
				int num2 = oIJFLKHENML.FJOHFBDLKDH[0];
				bool flag2 = Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF((uint)num2);
				bool flag3 = MPCMIJFOGPI.DJJLILLNKDF == num2;
				bool flag4 = Singleton<ELCLECKEIGP>.Instance.OHFGAHAMAPN(dataById.NONLFBHJEGI);
				if (flag2 && flag3 && flag4)
				{
					flag = true;
					break;
				}
			}
		}
		FLCJLKDFMEP.KJKHOEOBEPE(flag);
		OJOGHOOAEBM.KJKHOEOBEPE(!flag);
		CHDCGKBFHLF.SetBool(DKLDMOIJKBG, flag);
	}

	public void NEKENOLFAJM(bool OLNJLCGMCGL)
	{
		BEDKDCCAMJP.SetInteger(GMAAODLDPNI, (!OLNJLCGMCGL) ? 2 : 0);
		if (OLNJLCGMCGL)
		{
			OBOEPKHJEBJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			MPIJNJIAOMB.KJKHOEOBEPE(JLDANEKNAAH: false);
			IODLNKPODAF.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		OCPCPAPOHFG = OLNJLCGMCGL;
		CENKDKHBEEL.KJKHOEOBEPE(OLNJLCGMCGL);
	}

	public void ADJNHKNABFA(RectTransform IIPBKOPNJCI, Image KNCPNOLPKOJ, Action<Vector3, EOICOPLMKAL> KJGAILHNPNC)
	{
		KOAFODFJEIG = IIPBKOPNJCI;
		this.KNCPNOLPKOJ = KNCPNOLPKOJ;
		ScrollRectDragHelper scrollRectDragHelper = ScrollRectDragHelper.GMBACJEEACH(IIOABMACGMK.gameObject);
		scrollRectDragHelper.onBeginDrag = BONEDDNPILJ;
		scrollRectDragHelper.onDrag = OnDrag;
		scrollRectDragHelper.onEndDrag = DIHJNMIPNJM;
		scrollRectDragHelper.onCancelDrag = CJFFHFJDNJJ;
		BPALNHIKEMM = KJGAILHNPNC;
	}

	private void CJFFHFJDNJJ()
	{
		if (KBMILBEPOAE)
		{
			BAEHFPKOGMA(IDJOLHPECMD: false);
		}
	}

	public MECHCKFJFIH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		BEDKDCCAMJP.keepAnimatorControllerStateOnDisable = true;
	}

	private void NLFABHABGPJ()
	{
		KLGEDIKDDBE.ABKMCKCGHPF(() =>
		{
			if (OCPCPAPOHFG)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(810090));
			}
			else
			{
				FMHLMEGIBLL?.Invoke(this);
			}
		});
		MPIKDNHMHID.KJKHOEOBEPE(DBGJGMABHCA != null);
		MPIKDNHMHID.ABKMCKCGHPF(() =>
		{
			DBGJGMABHCA?.Invoke(this);
		});
		NHGHBCEEKGL.KJKHOEOBEPE(GLPDPPNHOGE != null);
		NHGHBCEEKGL.ABKMCKCGHPF(() =>
		{
			GLPDPPNHOGE?.Invoke(this);
		});
	}

	public void NNJFNJKBGOO()
	{
		BEDKDCCAMJP.SetInteger(GMAAODLDPNI, 0);
		BEDKDCCAMJP.SetInteger(GMAAODLDPNI, 1);
	}

	public void MAIFJPCNBGP()
	{
		if (OCPCPAPOHFG)
		{
			HCCCMKBBEIF.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		bool jLDANEKNAAH = Singleton<ELCLECKEIGP>.Instance.DKALHHEDHPA(IEFEGJGGKMH);
		HCCCMKBBEIF.transform.parent.KJKHOEOBEPE(jLDANEKNAAH);
	}

	public void PPCLPDHBEPJ(Action<MECHCKFJFIH> FMHLMEGIBLL, Action<MECHCKFJFIH> DBGJGMABHCA = null, Action<MECHCKFJFIH> GLPDPPNHOGE = null)
	{
		this.FMHLMEGIBLL = FMHLMEGIBLL;
		this.DBGJGMABHCA = DBGJGMABHCA;
		this.GLPDPPNHOGE = GLPDPPNHOGE;
		NLFABHABGPJ();
	}

	public void CBIPHMHCHHI(bool AEGBDPPNNHC)
	{
		KLGEDIKDDBE.interactable = !AEGBDPPNNHC;
	}

	public void HEIACFGNOGO(bool MLDKGCMNLKA)
	{
		KBMILBEPOAE = MLDKGCMNLKA;
	}

	[CompilerGenerated]
	private void BJGHLAHFNCJ()
	{
		GLPDPPNHOGE?.Invoke(this);
	}

	public void PBAPOINLKED(bool AEGBDPPNNHC)
	{
		PMGIGMFDFMD.KJKHOEOBEPE(AEGBDPPNNHC);
	}

	private void DIHJNMIPNJM(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
	{
		if (KBMILBEPOAE && ELMDOAJLKMH && EOICOPLMKAL != null)
		{
			ELMDOAJLKMH = false;
			BAEHFPKOGMA(ELMDOAJLKMH);
			BPALNHIKEMM?.Invoke(GPAMMKPMLML, EOICOPLMKAL);
		}
	}

	[CompilerGenerated]
	private void LOGODINJBBP()
	{
		DBGJGMABHCA?.Invoke(this);
	}

	[CompilerGenerated]
	private void LPDENIANGEB()
	{
		if (OCPCPAPOHFG)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(810090));
		}
		else
		{
			FMHLMEGIBLL?.Invoke(this);
		}
	}

	public void CNPLCCPGEFL(bool IDJOLHPECMD)
	{
		DGPGLIIBGBJ.KJKHOEOBEPE(IDJOLHPECMD);
	}
}
