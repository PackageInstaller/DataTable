using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NIKMKOBNCJD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class PMKBABBEOLF : BDFKKLCPFGI
	{
		public JJKDCPJIBFE FHONBALIKOL;

		public int GOCHLPJNPIF;

		public int EMJFPDEDCPB
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public PMKBABBEOLF()
		{
			FHONBALIKOL = new JJKDCPJIBFE();
		}

		public void LKOLLIOIEBI()
		{
		}
	}

	public class PPCMHONKKBL
	{
		private Animator EOBHELMIIEL;

		private RectTransform DLKGNKNFGEA;

		private RectTransform HDNOCBKKKCH;

		private Button LGIJLGKEHGO;

		private Action BBOLIGLOAOC;

		private void LFOBCGNGCPB(GameObject PJIBLJBPEAO)
		{
			BBOLIGLOAOC?.Invoke();
		}

		public PPCMHONKKBL(RectTransform IIHMKDNGOAA)
		{
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			EOBHELMIIEL = component.GMBACJEEACH<Animator>("mAnimator");
			DLKGNKNFGEA = component.GMBACJEEACH<RectTransform>("mTrans_Lock");
			HDNOCBKKKCH = component.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
			LGIJLGKEHGO = component.GMBACJEEACH<Button>("mBtn");
			MHCKECCEIAH.DCCGIKDBLPO(LGIJLGKEHGO).onClick = LFOBCGNGCPB;
		}

		public void MPJLIKCKPBC(Action JJKNCOLEFOO)
		{
			BBOLIGLOAOC = JJKNCOLEFOO;
		}

		public void LIECKMJFODD(bool IDJOLHPECMD)
		{
			HDNOCBKKKCH.gameObject.SetActive(IDJOLHPECMD);
		}

		public void NEKENOLFAJM(bool OLNJLCGMCGL)
		{
			EOBHELMIIEL.SetBool("Finished", OLNJLCGMCGL);
		}

		public void OCJHPGDFPFE(bool IMBDBDFDNLH)
		{
			LGIJLGKEHGO.interactable = !IMBDBDFDNLH;
		}
	}

	private const string FKEOEKIOIKN = "Normal";

	private const string JGOECKFMOCM = "Special";

	private const string NBKCGOFIDFA = "FadeIn";

	private const string EBLMLGOHBEC = "Special_FadeIn";

	private const string JFDGPGHLCKL = "FadeOut";

	private const string NFCMAIHOBCB = "{0}HiddenStageNum";

	public static int CKKLHAOPHDE;

	private HashSet<OMJIMOMDHDO> BKNECLLDAJE = new HashSet<OMJIMOMDHDO>();

	private AJKNCHEJGEA KCKBIHDBPNP;

	private PMKBABBEOLF NEEBPPIPBBP;

	private int COCPLENIMBF;

	private bool MDHLCNLCEPN;

	private bool GGPCNLGBNII;

	private AJKNCHEJGEA OHDNNBONEFL;

	public Animator CPDJGDLPEBI;

	private Button MOFEFLINFOM;

	private Button IBPODNEBMIE;

	private Button IGHCNAFBNOO;

	private Transform MBMCIEDOFJP;

	private Transform HOLHMFNBPMM;

	private PPCMHONKKBL JNIDLOGLOLH;

	private PPCMHONKKBL JFAECAIIHPF;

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

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		LuaBindingNew component = MLLNNPOCEDM.GetComponent<LuaBindingNew>();
		component.DEEGNNPPAOH<Animator>("mAnimator", out CPDJGDLPEBI);
		component.DEEGNNPPAOH<Button>("Btn_Back", out MOFEFLINFOM);
		component.DEEGNNPPAOH<Button>("Btn_Home", out IBPODNEBMIE);
		component.DEEGNNPPAOH<Button>("Btn_Description", out IGHCNAFBNOO);
		component.DEEGNNPPAOH<Transform>("mTrans_Normal", out MBMCIEDOFJP);
		component.DEEGNNPPAOH<Transform>("mTrans_Tab", out HOLHMFNBPMM);
		HOLHMFNBPMM.gameObject.SetActive(PNOCAGFGFKB.GLINGIBLADB());
		JNIDLOGLOLH = new PPCMHONKKBL(component.GMBACJEEACH<RectTransform>("mItem_Normal"));
		JNIDLOGLOLH.MPJLIKCKPBC(IIAICJBBMBE);
		JFAECAIIHPF = new PPCMHONKKBL(component.GMBACJEEACH<RectTransform>("mItem_Ethnic"));
		JFAECAIIHPF.MPJLIKCKPBC(EJBHOKODKFL);
	}

	private void DPCGEKEMIFL()
	{
		MDHLCNLCEPN = true;
		if (GGPCNLGBNII)
		{
			ELDHMIGPKDC();
		}
	}

	private void IIAICJBBMBE()
	{
		COCPLENIMBF = 0;
		JFAECAIIHPF.OCJHPGDFPFE(IMBDBDFDNLH: false);
		JNIDLOGLOLH.OCJHPGDFPFE(IMBDBDFDNLH: true);
		CPDJGDLPEBI.SetTrigger("Normal");
	}

	public NIKMKOBNCJD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NEEBPPIPBBP = MMCIMBBDCPD.CEGOMBCLFEM as PMKBABBEOLF;
		if (NEEBPPIPBBP == null)
		{
			NEEBPPIPBBP = new PMKBABBEOLF();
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
	}

	private void ELDHMIGPKDC()
	{
		NEEBPPIPBBP.FHONBALIKOL.PKBKGFGNFBL();
		foreach (OMJIMOMDHDO item in BKNECLLDAJE)
		{
			item.CNOJEBGJKCK(NEEBPPIPBBP);
		}
		JNIDLOGLOLH.LIECKMJFODD(IDJOLHPECMD: false);
		JFAECAIIHPF.NEKENOLFAJM(OLNJLCGMCGL: false);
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		NEEBPPIPBBP.FHONBALIKOL.LPLAGLBCMKM.MODICEEOPPK(GGONAMOIAMC);
		AGAKLCLLJEN.IHDPIKDLLLP(MOFEFLINFOM, NNHIIEKMBGE);
		foreach (OMJIMOMDHDO item in BKNECLLDAJE)
		{
			item.FALCDMCOLAO(KOIOGLNOFPH: true);
		}
		HBOFFMCBFLO(KeyCode.Escape);
		GGPCNLGBNII = false;
		MDHLCNLCEPN = false;
	}

	private void EJBHOKODKFL()
	{
		COCPLENIMBF = 1;
		JNIDLOGLOLH.OCJHPGDFPFE(IMBDBDFDNLH: false);
		JFAECAIIHPF.OCJHPGDFPFE(IMBDBDFDNLH: true);
		CPDJGDLPEBI.SetTrigger("Special");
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
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		foreach (OMJIMOMDHDO item in BKNECLLDAJE)
		{
			if (item is PJMOLOHOKKN pJMOLOHOKKN)
			{
				pJMOLOHOKKN.CFHCDPHLFGL();
			}
		}
		JGAKJGGFCBN();
	}

	public void GGONAMOIAMC(uint DHIALHLNLFH)
	{
		foreach (OMJIMOMDHDO item in BKNECLLDAJE)
		{
			if (item is KIGECPKDJKK kIGECPKDJKK)
			{
				kIGECPKDJKK.NLAGBDOLLEK(DHIALHLNLFH);
			}
		}
	}

	private void JGAKJGGFCBN()
	{
		_ = 6;
		/*Error near IL_0001: Read out of bounds.*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		AGAKLCLLJEN.IBMAIAPBOFM(MOFEFLINFOM, NNHIIEKMBGE);
		NEEBPPIPBBP.FHONBALIKOL.LPLAGLBCMKM.BKLNOBHICGJ(GGONAMOIAMC);
		BKNECLLDAJE.Add(new FLFOOOPOFEP());
		BKNECLLDAJE.Add(new PJMOLOHOKKN(this));
		foreach (OMJIMOMDHDO item in BKNECLLDAJE)
		{
			item.GDCNKNLNPAN(MLLNNPOCEDM.GetComponent<LuaBindingNew>());
			item.MPCNKJNKGOL(NEEBPPIPBBP);
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		PNOCAGFGFKB.DKNOJKBIKOB();
		GGPCNLGBNII = true;
		ELDHMIGPKDC();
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

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		ELDHMIGPKDC();
	}

	private void NNHIIEKMBGE()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDarKovEntrancePanel);
	}
}
