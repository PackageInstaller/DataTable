using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FCBGDDIAMML : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class FHFIFPCCOBI
	{
		public ALFOOBAFOFO PHKHLAHNGKB;

		public int DKGDABDJMHG;

		public FHFIFPCCOBI()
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

	public static int MCGJPCOBOEG = 0;

	public static int ONOMAMFCGBM = 1;

	private int HOHKLGPNKAC = MCGJPCOBOEG;

	private List<DODPENOBKGN> JGAFHOEAMNM = new List<DODPENOBKGN>();

	public int MGCHHDLJIAF;

	private List<HLKFLFOGKJA> JKLDNGDCEBM = new List<HLKFLFOGKJA>();

	private ALFOOBAFOFO DLLEBAHNOFO;

	public int DKGDABDJMHG;

	public float DHMEAPMJOKA = 0.01f;

	private bool OIELBIDIANI;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private ScrollListChild PGDGAFBNIPD;

	private ScrollListChild KOJNJGKDAMI;

	private ScrollListChild FNHFBNNKGDK;

	private TouchPad MOGMAAEJBAB;

	private Animator KNLOEPNJDIK;

	public ALFOOBAFOFO FCGMIKMDMCE
	{
		get
		{
			if (DLLEBAHNOFO != null)
			{
				return DLLEBAHNOFO;
			}
			return Singleton<CHBCOICEBKF>.Instance.DMGLCPKIPOI(MGCHHDLJIAF);
		}
	}

	public bool PPDKKLPAAIC => DLLEBAHNOFO != null;

	private void ALHFLNAKHDI()
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xE4*/;
	}

	protected override void HEIOIBOCHLK()
	{
		PJOKPBJCEIJ.AGLCFCFLHEA();
		OIELBIDIANI = false;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.8f, (object BPNAMLNEDMJ) =>
		{
			OIELBIDIANI = true;
			if (Singleton<KPAPOJAFCEN>.Instance.IHAIMBMHJOG != 0)
			{
				PJOKPBJCEIJ.AGLCFCFLHEA(OIELBIDIANI);
			}
		});
		Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.Barrack);
		if (!PPDKKLPAAIC)
		{
			(JGAFHOEAMNM.get_Item(MCGJPCOBOEG) as OFAPENHNKFF).NCICKHMMJKO();
			(Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE(OPAIOHOAACK.Barrack) as PLDJEJPNAMB)?.FCHGPGONDMM(KGLHBNLBMMA: true, PLDJEJPNAMB.KEFDPJLHFCE.Support);
			if (Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<LAHMFOBEOJH>(LODPNJFOIBN.UIChrPowerUpPanelV3) == null)
			{
				PJOKPBJCEIJ.FIIGFMKMLMK(BBBNMHJHDJO.Base, HPMKKJHLDFO: false);
			}
			else
			{
				OJGBGBJAKBO(DOPNDNCHIAB: false);
			}
		}
		base.HEIOIBOCHLK();
		NFOIIMBNDPP(LDBDNHNOCFN: true);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
		NFOIIMBNDPP(LDBDNHNOCFN: false);
	}

	protected override void HEKGDJBHLCE()
	{
		JGAFHOEAMNM.get_Item(HOHKLGPNKAC).HEKGDJBHLCE();
		JKLDNGDCEBM.get_Item(ONOMAMFCGBM).MAIFJPCNBGP(FCGMIKMDMCE.CGMDPKALIEO());
	}

	public void EIPOHMEKCGC(int IHCHOJFOAAJ)
	{
		MGCHHDLJIAF = IHCHOJFOAAJ;
		ALFOOBAFOFO gBHGCBDFLID = Singleton<CHBCOICEBKF>.Instance.DMGLCPKIPOI(IHCHOJFOAAJ);
		JKLDNGDCEBM.get_Item(ONOMAMFCGBM).NEKENOLFAJM(gBHGCBDFLID.EPHBNLKMEBI() == 0);
		JKLDNGDCEBM.get_Item(ONOMAMFCGBM).MAIFJPCNBGP(gBHGCBDFLID.CGMDPKALIEO());
	}

	protected override float JOAAKFCOFED()
	{
		return DHMEAPMJOKA;
	}

	[CompilerGenerated]
	private void DELEHBGEECF()
	{
		CLHPKCEFGDK(ONOMAMFCGBM);
	}

	[CompilerGenerated]
	private void CMDCNMIHFCH(GameObject BPHHALPPCME)
	{
		if (BarrackHelper.JPDJAOLLJPE.IGCOOBEOBAN())
		{
			OJGBGBJAKBO(DOPNDNCHIAB: false);
			return;
		}
		if (HOHKLGPNKAC == ONOMAMFCGBM && !PPDKKLPAAIC)
		{
			CLHPKCEFGDK(MCGJPCOBOEG);
			return;
		}
		if (Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<LAHMFOBEOJH>(LODPNJFOIBN.UIChrPowerUpPanelV3) != null)
		{
			PJOKPBJCEIJ.MGJHPBMEPGL = true;
		}
		OBBAHOMKLNP();
	}

	[CompilerGenerated]
	private void GLNKDDEFFNI()
	{
		CLHPKCEFGDK(MCGJPCOBOEG);
	}

	private void BFHCPLDPELO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		EIPOHMEKCGC(MGCHHDLJIAF);
	}

	[CompilerGenerated]
	private void NALLGMGIIEK(object BPNAMLNEDMJ)
	{
		OIELBIDIANI = true;
		if (Singleton<KPAPOJAFCEN>.Instance.IHAIMBMHJOG != 0)
		{
			PJOKPBJCEIJ.AGLCFCFLHEA(OIELBIDIANI);
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		PJOKPBJCEIJ.COJICCMNOAF((GameObject PJIBLJBPEAO) =>
		{
			OJGBGBJAKBO(DOPNDNCHIAB: true);
		});
		MOGMAAEJBAB.PointerDownHandler = (PointerEventData e) =>
		{
			_ = 4;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		Singleton<KOOODOBOGBA>.Instance.OFGMEIJKOIF.ENMNOLDJGGF(ALHFLNAKHDI);
		Singleton<KOOODOBOGBA>.Instance.OFGMEIJKOIF.FBPEIJJDBHN(BOIBFCCCPMK);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MMJCJHGDHGJ.ELKJBCBJPNG(MLLNNPOCEDM.transform, "BtnDescription").KJKHOEOBEPE(HFAKLOGEFPC == KOOODOBOGBA.OFPKOLFGBEM.Default);
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = (GameObject BPHHALPPCME) =>
		{
			if (BarrackHelper.JPDJAOLLJPE.IGCOOBEOBAN())
			{
				OJGBGBJAKBO(DOPNDNCHIAB: false);
			}
			else if (HOHKLGPNKAC == ONOMAMFCGBM && !PPDKKLPAAIC)
			{
				CLHPKCEFGDK(MCGJPCOBOEG);
			}
			else
			{
				if (Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<LAHMFOBEOJH>(LODPNJFOIBN.UIChrPowerUpPanelV3) != null)
				{
					PJOKPBJCEIJ.MGJHPBMEPGL = true;
				}
				OBBAHOMKLNP();
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = (GameObject o) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		EOEFCKDNDBN.transform.parent.KJKHOEOBEPE(!PPDKKLPAAIC);
		JKLDNGDCEBM.Add(new HLKFLFOGKJA(PGDGAFBNIPD.GHHMGPGKEBD()));
		JKLDNGDCEBM.Add(new HLKFLFOGKJA(PGDGAFBNIPD.GHHMGPGKEBD()));
		JKLDNGDCEBM.get_Item(MCGJPCOBOEG).PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(820001), () =>
		{
			CLHPKCEFGDK(MCGJPCOBOEG);
		});
		JKLDNGDCEBM.get_Item(ONOMAMFCGBM).PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(820002), () =>
		{
			CLHPKCEFGDK(ONOMAMFCGBM);
		});
		JKLDNGDCEBM.get_Item(MCGJPCOBOEG).NEKENOLFAJM(OLNJLCGMCGL: false);
		JGAFHOEAMNM.Add(new OFAPENHNKFF(FNHFBNNKGDK.GHHMGPGKEBD(), this));
		JGAFHOEAMNM.Add(new GLCHIKBHNDL(KOJNJGKDAMI.GHHMGPGKEBD(), this));
		foreach (DODPENOBKGN item in JGAFHOEAMNM)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		PGDGAFBNIPD.KJKHOEOBEPE(!PPDKKLPAAIC);
		CLHPKCEFGDK(PPDKKLPAAIC ? ONOMAMFCGBM : MCGJPCOBOEG);
		Singleton<MessageSystemEx>.Instance.AddListener(29103u, BFHCPLDPELO);
	}

	private void NFOIIMBNDPP(bool LDBDNHNOCFN)
	{
		if (LDBDNHNOCFN)
		{
			Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA.fieldOfView = 45f;
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA.fieldOfView = 31.5f;
		}
	}

	[CompilerGenerated]
	private void GLEGCHDNACG(GameObject PJIBLJBPEAO)
	{
		OJGBGBJAKBO(DOPNDNCHIAB: true);
	}

	private void BOIBFCCCPMK()
	{
		Singleton<KOOODOBOGBA>.Instance.OFGMEIJKOIF.IEHOBBOACNG();
	}

	public void CLHPKCEFGDK(int GDOKHMHOCKH)
	{
		if (GDOKHMHOCKH == MCGJPCOBOEG)
		{
			NGHOELNANMG = true;
			Singleton<KOOODOBOGBA>.Instance.CFPLPPJHHFG(NMBFAHLNFFF: true);
			DHMEAPMJOKA = 0.01f;
		}
		if (GDOKHMHOCKH == ONOMAMFCGBM && !PPDKKLPAAIC && Singleton<CHBCOICEBKF>.Instance.DMGLCPKIPOI(MGCHHDLJIAF).EPHBNLKMEBI() == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(820012));
			return;
		}
		HOHKLGPNKAC = GDOKHMHOCKH;
		JKLDNGDCEBM.get_Item(MCGJPCOBOEG).NKKEJDKGIKJ(GDOKHMHOCKH == MCGJPCOBOEG);
		JKLDNGDCEBM.get_Item(ONOMAMFCGBM).NKKEJDKGIKJ(GDOKHMHOCKH == ONOMAMFCGBM);
		for (int i = 0; i < JGAFHOEAMNM.Count; i++)
		{
			if (i == GDOKHMHOCKH)
			{
				JGAFHOEAMNM.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: true);
			}
			JGAFHOEAMNM.get_Item(i).NKOFBAOLNLH(i == GDOKHMHOCKH);
			if (GDOKHMHOCKH == i)
			{
				JGAFHOEAMNM.get_Item(i).CPJBEGADIPP();
			}
		}
	}

	protected override void CBNHIAGIGNK()
	{
		JGAFHOEAMNM.get_Item(HOHKLGPNKAC).NKOFBAOLNLH(AMPAPIMMJND: false);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		PGDGAFBNIPD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TopRightBtn");
		KOJNJGKDAMI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Chip");
		FNHFBNNKGDK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Overview");
		MOGMAAEJBAB = EBPOFLJGDIC.GMBACJEEACH<TouchPad>("mTouchPad");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	protected override void CADMIGPKNIM()
	{
		NFOIIMBNDPP(LDBDNHNOCFN: true);
		JGAFHOEAMNM.get_Item(HOHKLGPNKAC).CADMIGPKNIM();
		JKLDNGDCEBM.get_Item(ONOMAMFCGBM).MAIFJPCNBGP(FCGMIKMDMCE.CGMDPKALIEO());
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public FCBGDDIAMML(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is FHFIFPCCOBI fHFIFPCCOBI)
		{
			DLLEBAHNOFO = fHFIFPCCOBI.PHKHLAHNGKB;
			DKGDABDJMHG = fHFIFPCCOBI.DKGDABDJMHG;
		}
		if (Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK == 0)
		{
			Singleton<CDKEAIBCBLG>.Instance.MDLDIHCANJM();
			Singleton<CHBCOICEBKF>.Instance.FCBGOGAEBGB();
		}
	}

	protected override void FALCDMCOLAO()
	{
		for (int i = 0; i < JGAFHOEAMNM.Count; i++)
		{
			JGAFHOEAMNM.get_Item(i).MHEEICBDOEE();
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(29103u, BFHCPLDPELO);
		PJOKPBJCEIJ.COJICCMNOAF(null);
		if (Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<LAHMFOBEOJH>(LODPNJFOIBN.UIChrPowerUpPanelV3) == null)
		{
			Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.HallScene);
		}
		base.FALCDMCOLAO();
	}

	public void OJGBGBJAKBO(bool DOPNDNCHIAB)
	{
		if (Singleton<KPAPOJAFCEN>.Instance.IHAIMBMHJOG != 0)
		{
			MOGMAAEJBAB.KJKHOEOBEPE(DOPNDNCHIAB);
			BarrackHelper.JPDJAOLLJPE.JGILMGLBKIK(DOPNDNCHIAB);
			OFAPENHNKFF oFAPENHNKFF = JGAFHOEAMNM.get_Item(MCGJPCOBOEG) as OFAPENHNKFF;
			if (DOPNDNCHIAB)
			{
				PJOKPBJCEIJ.AGLCFCFLHEA();
				Singleton<KOOODOBOGBA>.Instance.OFGMEIJKOIF.CGCJAJOBDBP();
				BarrackHelper.JPDJAOLLJPE.AAKMHEKKGKH(DOPNDNCHIAB: true);
				KNLOEPNJDIK.SetBool("Visual", value: true);
				oFAPENHNKFF.MODKHCGLMJL(FMDHHEJLPML: true);
			}
			else
			{
				PJOKPBJCEIJ.AGLCFCFLHEA(OIELBIDIANI);
				Singleton<KOOODOBOGBA>.Instance.OFGMEIJKOIF.BEOBMAFHMNH();
				KNLOEPNJDIK.SetBool("Visual", value: false);
				oFAPENHNKFF.MODKHCGLMJL(FMDHHEJLPML: false);
			}
		}
	}
}
