using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.SDK;
using MICASDK;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JFIAGDEEAHJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class BCFDFDAPEEL : ODBPJMAPHKG
	{
		public AOOKEDKHHNE FHONBALIKOL;

		public int GOCHLPJNPIF;

		public int EMJFPDEDCPB
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public void LKOLLIOIEBI()
		{
		}

		public BCFDFDAPEEL()
		{
			FHONBALIKOL = new AOOKEDKHHNE();
		}
	}

	public class DADIHMHMHHH
	{
		private Animator EOBHELMIIEL;

		private RectTransform DLKGNKNFGEA;

		private RectTransform HDNOCBKKKCH;

		private Button LGIJLGKEHGO;

		private Action BBOLIGLOAOC;

		public void LIECKMJFODD(bool IDJOLHPECMD)
		{
			HDNOCBKKKCH.gameObject.SetActive(IDJOLHPECMD);
		}

		public void MPJLIKCKPBC(Action JJKNCOLEFOO)
		{
			BBOLIGLOAOC = JJKNCOLEFOO;
		}

		public void OCJHPGDFPFE(bool IMBDBDFDNLH)
		{
			LGIJLGKEHGO.interactable = !IMBDBDFDNLH;
		}

		public DADIHMHMHHH(RectTransform IIHMKDNGOAA)
		{
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			EOBHELMIIEL = component.GMBACJEEACH<Animator>("mAnimator");
			DLKGNKNFGEA = component.GMBACJEEACH<RectTransform>("mTrans_Lock");
			HDNOCBKKKCH = component.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
			LGIJLGKEHGO = component.GMBACJEEACH<Button>("mBtn");
			MHCKECCEIAH.DCCGIKDBLPO(LGIJLGKEHGO).onClick = LFOBCGNGCPB;
		}

		public void NEKENOLFAJM(bool OLNJLCGMCGL)
		{
			EOBHELMIIEL.SetBool("Finished", OLNJLCGMCGL);
		}

		private void LFOBCGNGCPB(GameObject PJIBLJBPEAO)
		{
			BBOLIGLOAOC?.Invoke();
		}
	}

	private const string FKEOEKIOIKN = "Normal";

	private const string JGOECKFMOCM = "Special";

	private const string NBKCGOFIDFA = "FadeIn";

	private const string EBLMLGOHBEC = "Special_FadeIn";

	private const string JFDGPGHLCKL = "FadeOut";

	private const string NFCMAIHOBCB = "{0}HiddenStageNum";

	public static int CKKLHAOPHDE;

	private HashSet<CIDNGOOOIHJ> BKNECLLDAJE = new HashSet<CIDNGOOOIHJ>();

	private AJKNCHEJGEA KCKBIHDBPNP;

	private BCFDFDAPEEL NEEBPPIPBBP;

	private int COCPLENIMBF;

	private bool MDHLCNLCEPN;

	private bool GGPCNLGBNII;

	private AJKNCHEJGEA OHDNNBONEFL;

	public Animator CPDJGDLPEBI;

	private Button MOFEFLINFOM;

	private Button IBPODNEBMIE;

	private Button IGHCNAFBNOO;

	private Transform MBMCIEDOFJP;

	private Transform AAJEJMHBIDJ;

	private Transform HOLHMFNBPMM;

	private DADIHMHMHHH JNIDLOGLOLH;

	private DADIHMHMHHH JFAECAIIHPF;

	public JFIAGDEEAHJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NEEBPPIPBBP = MMCIMBBDCPD.CEGOMBCLFEM as BCFDFDAPEEL;
		if (NEEBPPIPBBP == null)
		{
			NEEBPPIPBBP = new BCFDFDAPEEL();
		}
		if (MMCIMBBDCPD.CEGOMBCLFEM is int gOCHLPJNPIF)
		{
			NEEBPPIPBBP.GOCHLPJNPIF = gOCHLPJNPIF;
		}
		else if (MMCIMBBDCPD.CEGOMBCLFEM is uint gOCHLPJNPIF2)
		{
			NEEBPPIPBBP.GOCHLPJNPIF = (int)gOCHLPJNPIF2;
		}
		else if (MMCIMBBDCPD.CEGOMBCLFEM is int[] array)
		{
			NEEBPPIPBBP.GOCHLPJNPIF = array[0];
		}
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AOODLEDJNDD>(AFKDMDMGOAJ.MsgScDarkZoneGetWeeklyInfo, KILDIOKLBLJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GPGKABODLDN>(AFKDMDMGOAJ.MsgScDarkZoneGetEthnicInfo, AJJAJOINGOI);
		LOKPLGAEFFD();
		if (KBEBLHEANKM.LHPJEEKKJCE())
		{
			string[] param = new string[1] { Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString() };
			if (!KBEBLHEANKM.OKNPILEHHAG())
			{
				Singlet<PlatformLoginManager>.Instance.StatsEvent("boundary_push", param);
			}
		}
	}

	private void NDNDAJGPFHG(object DMLAAAJAFLL)
	{
		if (!Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIDarkzoneEthnicHiddenStagePanel))
		{
			MessageBox.ShowMidBtn("", HOMJKCMHFCE.OEFJKLGKDEC(540055), (object o) =>
			{
				_ = 3;
				/*Error near IL_0001: Unknown opcode: 0xEC*/;
			});
		}
	}

	private void ELDHMIGPKDC()
	{
		NEEBPPIPBBP.FHONBALIKOL.PKBKGFGNFBL();
		foreach (CIDNGOOOIHJ item in BKNECLLDAJE)
		{
			item.CNOJEBGJKCK(NEEBPPIPBBP);
		}
		if (PNOCAGFGFKB.GLINGIBLADB())
		{
			JNIDLOGLOLH.LIECKMJFODD(NGEOBPPFDKF());
			if (PNOCAGFGFKB.HLDLKPANENH() && PNOCAGFGFKB.ENNNDELGEJD())
			{
				JFAECAIIHPF.NEKENOLFAJM(OLNJLCGMCGL: false);
				JFAECAIIHPF.LIECKMJFODD(OPFNEKPMPDE());
			}
		}
	}

	private void IIAICJBBMBE()
	{
		COCPLENIMBF = 0;
		JFAECAIIHPF.OCJHPGDFPFE(IMBDBDFDNLH: false);
		JNIDLOGLOLH.OCJHPGDFPFE(IMBDBDFDNLH: true);
		CPDJGDLPEBI.SetTrigger("Normal");
	}

	private void EJBHOKODKFL()
	{
		if (!PNOCAGFGFKB.HLDLKPANENH())
		{
			string text = HOMJKCMHFCE.MLEHGIHHCMN(PIMBOIHDNAI.Darkzone11);
			if (!string.IsNullOrEmpty(text))
			{
				PDOCNHDPILG.DLPJCGHFIBL(text);
			}
		}
		else if (!PNOCAGFGFKB.ENNNDELGEJD())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272000));
		}
		else
		{
			COCPLENIMBF = 1;
			JNIDLOGLOLH.OCJHPGDFPFE(IMBDBDFDNLH: false);
			JFAECAIIHPF.OCJHPGDFPFE(IMBDBDFDNLH: true);
			CPDJGDLPEBI.SetTrigger("Special");
			BFDKDDABPGJ();
		}
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		if (CKKLHAOPHDE == 0)
		{
			COCPLENIMBF = 0;
			JFAECAIIHPF.OCJHPGDFPFE(IMBDBDFDNLH: false);
			JNIDLOGLOLH.OCJHPGDFPFE(IMBDBDFDNLH: true);
			CPDJGDLPEBI.SetTrigger("FadeIn");
		}
		else
		{
			COCPLENIMBF = 1;
			JFAECAIIHPF.OCJHPGDFPFE(IMBDBDFDNLH: true);
			JNIDLOGLOLH.OCJHPGDFPFE(IMBDBDFDNLH: false);
			CPDJGDLPEBI.SetTrigger("Special_FadeIn");
			BFDKDDABPGJ();
		}
		LOKPLGAEFFD();
	}

	private void KILDIOKLBLJ(AOODLEDJNDD BPNAMLNEDMJ)
	{
		EJJKNHGDALD eJJKNHGDALD = DMAIBPDOCDD.IDLJLMKJJJA.ODCBCLAGCEA<EJJKNHGDALD>();
		eJJKNHGDALD.NOCHNMCGDKC();
		eJJKNHGDALD.CMPLKIJAOKF();
		DPCGEKEMIFL();
	}

	protected unsafe override void EOOJECNCONI(IMHOCDOPHBO MKNJOJLENFF, bool LNNJAJPDCIK)
	{
		//IL_0006: Invalid comparison between Unknown and Obj
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			if ((object)/*Error near IL_0008: Stack underflow*/ != ((object[])/*Error near IL_0006: Stack underflow*/)[(object)this])
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_0008: ldloc 65 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0011: Stack underflow*/ >= /*Error near IL_0011: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0011: stloc 3 (out-of-bounds)*/;
			if (/*Error near IL_0014: Stack underflow*/ > /*Error near IL_0014: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(long*)(nint)/*Error near IL_0015: Stack underflow*/;
			/*Error near IL_0015: Not a type handle*/;
		}
		if (/*Error near IL_0024: Stack underflow*/ < /*Error near IL_0024: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		ELDHMIGPKDC();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		foreach (CIDNGOOOIHJ item in BKNECLLDAJE)
		{
			if (item is AEHKKEFNDLB aEHKKEFNDLB)
			{
				aEHKKEFNDLB.CFHCDPHLFGL();
			}
		}
		JGAKJGGFCBN();
	}

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		LuaBindingNew component = MLLNNPOCEDM.GetComponent<LuaBindingNew>();
		component.DEEGNNPPAOH<Animator>("mAnimator", out CPDJGDLPEBI);
		component.DEEGNNPPAOH<Button>("Btn_Back", out MOFEFLINFOM);
		component.DEEGNNPPAOH<Button>("Btn_Home", out IBPODNEBMIE);
		component.DEEGNNPPAOH<Button>("Btn_Description", out IGHCNAFBNOO);
		component.DEEGNNPPAOH<Transform>("mTrans_Normal", out MBMCIEDOFJP);
		component.DEEGNNPPAOH<Transform>("mTrans_Ethnic", out AAJEJMHBIDJ);
		component.DEEGNNPPAOH<Transform>("mTrans_Tab", out HOLHMFNBPMM);
		HOLHMFNBPMM.gameObject.SetActive(PNOCAGFGFKB.GLINGIBLADB());
		JNIDLOGLOLH = new DADIHMHMHHH(component.GMBACJEEACH<RectTransform>("mItem_Normal"));
		JNIDLOGLOLH.MPJLIKCKPBC(IIAICJBBMBE);
		JFAECAIIHPF = new DADIHMHMHHH(component.GMBACJEEACH<RectTransform>("mItem_Ethnic"));
		JFAECAIIHPF.MPJLIKCKPBC(EJBHOKODKFL);
	}

	private bool NGEOBPPFDKF()
	{
		if (!DMAIBPDOCDD.IDLJLMKJJJA.ODCBCLAGCEA<EJJKNHGDALD>().OGDJIMCAEFE() && !EJJKNHGDALD.PCDIPCMPDIF())
		{
			return EJJKNHGDALD.IFDONNGMDAB;
		}
		return true;
	}

	private void MGCJCFBHKOM(object GACKLBCIBDH)
	{
		if (Singleton<LCHCJLPEHJI>.Instance.PHJINAIHFOK(1001))
		{
			KCKBIHDBPNP?.OFCHJEBIIKP();
			KCKBIHDBPNP = null;
			string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(195001);
			string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(272001);
			MessageBox.FJCKNDEFDKB(fGEANDDHBBM, fCMKJABEDAA, null, (object obj2) =>
			{
				_ = 3;
				/*Error near IL_0001: Unknown opcode: 0xEC*/;
			}, KOOODOBOGBA.OFPKOLFGBEM.Default);
		}
	}

	private void DPCGEKEMIFL()
	{
		MDHLCNLCEPN = true;
		if (GGPCNLGBNII)
		{
			ELDHMIGPKDC();
		}
	}

	private void LOKPLGAEFFD()
	{
		CBAMBAGDPDF.IGIJEFOCMAC();
		LJAOKMABFOB.JJKJAPKCPBF();
	}

	private void AJJAJOINGOI(GPGKABODLDN BPNAMLNEDMJ)
	{
		DPCGEKEMIFL();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<AOODLEDJNDD>(AFKDMDMGOAJ.MsgScDarkZoneGetWeeklyInfo, KILDIOKLBLJ);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GPGKABODLDN>(AFKDMDMGOAJ.MsgScDarkZoneGetEthnicInfo, AJJAJOINGOI);
		AGAKLCLLJEN.IHDPIKDLLLP(MOFEFLINFOM, NNHIIEKMBGE);
		foreach (CIDNGOOOIHJ item in BKNECLLDAJE)
		{
			item.FALCDMCOLAO(KOIOGLNOFPH: true);
		}
		HBOFFMCBFLO(KeyCode.Escape);
		KCKBIHDBPNP?.OFCHJEBIIKP();
		KCKBIHDBPNP = null;
		OHDNNBONEFL?.OFCHJEBIIKP();
		OHDNNBONEFL = null;
		GGPCNLGBNII = false;
		MDHLCNLCEPN = false;
	}

	private bool OPFNEKPMPDE()
	{
		if (!PNOCAGFGFKB.FHBMIDFGNJK() && !PNOCAGFGFKB.KACFJACJEFK())
		{
			return PNOCAGFGFKB.PLFFGBENOPN();
		}
		return true;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		AGAKLCLLJEN.IBMAIAPBOFM(MOFEFLINFOM, NNHIIEKMBGE);
		BKNECLLDAJE.Add(new MPGHMCEEGFL());
		BKNECLLDAJE.Add(new AEHKKEFNDLB(this));
		if (PNOCAGFGFKB.GLINGIBLADB())
		{
			BKNECLLDAJE.Add(new CANMOMCEMFN(this));
		}
		foreach (CIDNGOOOIHJ item in BKNECLLDAJE)
		{
			item.GDCNKNLNPAN(MLLNNPOCEDM.GetComponent<LuaBindingNew>());
			item.MPCNKJNKGOL(NEEBPPIPBBP);
		}
		KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, () =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		});
		KCKBIHDBPNP = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, MGCJCFBHKOM, null, -1);
		if (OHDNNBONEFL != null)
		{
			OHDNNBONEFL.OFCHJEBIIKP();
			OHDNNBONEFL = null;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		long num2 = PNOCAGFGFKB.DKNOJKBIKOB() - num;
		OHDNNBONEFL = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(num2, NDNDAJGPFHG);
		GGPCNLGBNII = true;
		if (MDHLCNLCEPN)
		{
			ELDHMIGPKDC();
		}
		if (!PNOCAGFGFKB.GLINGIBLADB())
		{
			return;
		}
		if (PNOCAGFGFKB.HLDLKPANENH() && PNOCAGFGFKB.ENNNDELGEJD())
		{
			JFAECAIIHPF.NEKENOLFAJM(OLNJLCGMCGL: false);
			if (NEEBPPIPBBP.GOCHLPJNPIF == 0)
			{
				IIAICJBBMBE();
			}
			else
			{
				EJBHOKODKFL();
			}
		}
		else
		{
			JFAECAIIHPF.NEKENOLFAJM(OLNJLCGMCGL: true);
			IIAICJBBMBE();
		}
	}

	private void JGAKJGGFCBN()
	{
		_ = 6;
		/*Error near IL_0001: Read out of bounds.*/;
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		ELDHMIGPKDC();
		if (COCPLENIMBF == 0)
		{
			CPDJGDLPEBI.SetTrigger("FadeIn");
		}
		else
		{
			CPDJGDLPEBI.SetTrigger("Special_FadeIn");
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (COCPLENIMBF == 0)
		{
			CPDJGDLPEBI.SetTrigger("FadeIn");
		}
		else
		{
			CPDJGDLPEBI.SetTrigger("Special_FadeIn");
		}
	}

	private void NNHIIEKMBGE()
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xE6*/;
	}

	private void BFDKDDABPGJ()
	{
		List<uint> PLDNADKNAIA = null;
		EDHAMJHELMD.IMEHFOJFKKB.KCBEOPNLMND(ref PLDNADKNAIA);
		int count = PLDNADKNAIA.Count;
		int num = PGCDLFJOLEL.OOCOIBFDPPE("{0}HiddenStageNum");
		if (count > num)
		{
			PGCDLFJOLEL.JLMFMPLFJFL("{0}HiddenStageNum", count);
			PDOCNHDPILG.LKIEPGNONHF(HOMJKCMHFCE.OEFJKLGKDEC(540073));
		}
	}
}
