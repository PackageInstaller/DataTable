using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FCIGPKCLNBF : IOBHBNNDEEP
{
	public class PPABDGNCOMK
	{
		[CompilerGenerated]
		private GFButton AGKJADHHONO__BackingField;

		[CompilerGenerated]
		private GFButton FMIEKLAMAOI__BackingField;

		private Animator JBDIPEMKCBH;

		public GFButton LOHCPNIDDDA
		{
			[CompilerGenerated]
			get
			{
				return AGKJADHHONO__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				AGKJADHHONO__BackingField = value;
			}
		}

		public GFButton PAMHEBHMOBE
		{
			[CompilerGenerated]
			get
			{
				return FMIEKLAMAOI__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				FMIEKLAMAOI__BackingField = value;
			}
		}

		public void EPCAKNBHAPH(bool KNFHBMKMKGJ)
		{
			JBDIPEMKCBH?.SetBool("Bool", KNFHBMKMKGJ);
		}

		public void MPBOPJDLGDP(bool ECACABAAFDJ)
		{
			PAMHEBHMOBE.KJKHOEOBEPE(ECACABAAFDJ);
		}

		public bool MIJNCNAONAN(Vector2 IGMLPMEPABC)
		{
			if (LOHCPNIDDDA == null || !LOHCPNIDDDA.gameObject.activeInHierarchy)
			{
				return false;
			}
			RectTransform rectTransform = LOHCPNIDDDA.transform as RectTransform;
			if (rectTransform == null)
			{
				return false;
			}
			Canvas componentInParent = rectTransform.GetComponentInParent<Canvas>();
			Camera cam = ((componentInParent != null) ? componentInParent.worldCamera : null);
			return RectTransformUtility.RectangleContainsScreenPoint(rectTransform, IGMLPMEPABC, cam);
		}

		public PPABDGNCOMK(GFButton NFMCFCNNHEJ, GFButton LNADHCICHNN)
		{
			LOHCPNIDDDA = NFMCFCNNHEJ;
			PAMHEBHMOBE = LNADHCICHNN;
			JBDIPEMKCBH = NFMCFCNNHEJ.GetComponent<Animator>();
		}

		public void AMNFEHEMECD(bool ECACABAAFDJ)
		{
			LOHCPNIDDDA.KJKHOEOBEPE(ECACABAAFDJ);
		}
	}

	public enum KIDCMKEHFCK
	{
		Shoot,
		Throw
	}

	[CompilerGenerated]
	private GOPNNFAAGIA LDDJNDMGPEI__BackingField;

	[CompilerGenerated]
	private bool FMBCNLHFGKI__BackingField;

	[CompilerGenerated]
	private GFButton GDIACMCMDHJ__BackingField;

	private PPABDGNCOMK GNFCOGGNDKE;

	private RectTransform ENOCCJNCOLM;

	private Image GCLAMIDCKEG;

	private Canvas JAOOCHFJHGJ;

	private RectTransform OJHJKIHMHBA;

	private Animator IIELBLPBLKC;

	private RectTransform IGBBDOHGEAO;

	private CanvasGroup AHACGGHNLIP;

	private CanvasGroup NMOCAIKNJOF;

	private bool CDPMGMCEJNF;

	private readonly bool IJBBHALOKKM;

	private DEGGELNAKJC ACBFCBNIPCN = LBKIEKEGODH.LOCLNBBMHPD();

	private bool INIHPLPKLFH;

	private LPJAHLFOKKI BEFHNNLKMMN;

	private KIDCMKEHFCK NMNBBPJFOJE;

	private readonly AHKDBIGJNJH BBBAKDKBJNO;

	private Vector2 BIJAKHBEMGC;

	private float LLEGJPLMJDO;

	private static FCIGPKCLNBF FMLBEICLNJM;

	internal unsafe static LPJAHLFOKKI IDFDBHGFFID
	{
		get
		{
			//IL_0002: Expected F8, but got I4
			//IL_001d: Invalid comparison between Unknown and I4
			//IL_0023: Expected F4, but got I4
			//IL_000e: Invalid comparison between Unknown and I4
			((double[])/*Error near IL_0002: Stack underflow*/)[/*Error near IL_0002: Stack underflow*/] = 8.0;
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
			{
				if (uint.MaxValue != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0010: Stack underflow*/ < 5)
				{
					/*Error: Invalid branch target*/;
				}
				if (unchecked((nint)null) == 3)
				{
					/*Error: Invalid branch target*/;
				}
			}
			_ = *(uint*)(nint)/*Error near IL_0018: Stack underflow*/;
			/*Error near IL_0018: starg 53 (out-of-bounds)*/;
			if (/*Error near IL_001c: Stack underflow*/ <= /*Error near IL_001c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_001f: Stack underflow*/ < 6)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0021: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			*(float*)(nint)/*Error near IL_0023: Stack underflow*/ = 5f;
			/*Error near IL_0023: Unknown opcode: 0xBE*/;
		}
	}

	internal GOPNNFAAGIA PGPGMJELPIJ
	{
		[CompilerGenerated]
		get
		{
			return LDDJNDMGPEI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LDDJNDMGPEI__BackingField = value;
		}
	}

	internal bool JLCEJCMEPCB
	{
		[CompilerGenerated]
		get
		{
			return FMBCNLHFGKI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FMBCNLHFGKI__BackingField = value;
		}
	}

	public override string MOLMKCBPIAH => "Shoot";

	public GFButton KGFGFNJGHEM
	{
		[CompilerGenerated]
		get
		{
			return GDIACMCMDHJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GDIACMCMDHJ__BackingField = value;
		}
	}

	public Vector2 LLNFIDOBHCG => KGFGFNJGHEM.transform.position;

	public bool JGCHOIIHECF => IJBBHALOKKM;

	public bool JKJPIGNMGBG => CDPMGMCEJNF;

	public static bool HDLNEBJJEMJ => FMLBEICLNJM != null;

	public static bool NICFLHDJEOP
	{
		get
		{
			if (FMLBEICLNJM != null)
			{
				return FMLBEICLNJM.IJBBHALOKKM;
			}
			return false;
		}
	}

	public static bool DLBEJIHANBM
	{
		get
		{
			FCIGPKCLNBF fMLBEICLNJM = FMLBEICLNJM;
			if (fMLBEICLNJM == null)
			{
				return false;
			}
			return fMLBEICLNJM.BEFHNNLKMMN?.FFDBFFIJAAC(FMLBEICLNJM) == true;
		}
	}

	internal event Action EAPPKKFDDCO;

	public void CIHMPJEJLKM()
	{
		if (BEFHNNLKMMN != null)
		{
			BEFHNNLKMMN.FNAFFKAEOHB(this);
			BEFHNNLKMMN = null;
			AAMCFMJCDIE();
		}
	}

	public void MPBOPJDLGDP(bool ECACABAAFDJ)
	{
		bool flag = IJBBHALOKKM && !LBKIEKEGODH.COMBIDDODGM();
		GNFCOGGNDKE.MPBOPJDLGDP(ECACABAAFDJ && !flag);
	}

	public void JINJIGPGHJA(bool ECACABAAFDJ)
	{
		KGFGFNJGHEM.KJKHOEOBEPE(ECACABAAFDJ);
	}

	public void PEIOIKGDDKO()
	{
		PDOCNHDPILG.DDKFNNNCHPN(new KOFFBNHDFKM(new IDFCKGJCCBC
		{
			ENMNKBIPHDM = HOMJKCMHFCE.OEFJKLGKDEC(2003027)
		}));
	}

	internal void NAGKAFMJKJA()
	{
		Graphic[] componentsInChildren = AHACGGHNLIP.GetComponentsInChildren<Graphic>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].raycastTarget = false;
		}
		componentsInChildren = NMOCAIKNJOF.GetComponentsInChildren<Graphic>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].raycastTarget = false;
		}
	}

	public void ANGCMEMJBKO(bool GJNDCOKIPLN)
	{
		CDPMGMCEJNF = GJNDCOKIPLN;
		if (GJNDCOKIPLN)
		{
			FMLBEICLNJM = this;
		}
		else if (FMLBEICLNJM == this)
		{
			FMLBEICLNJM = null;
		}
	}

	public void BPPGACJHILD()
	{
		INIHPLPKLFH = false;
		CIHMPJEJLKM();
	}

	public void BGBLOJJIMBM(bool ECACABAAFDJ)
	{
		IGBBDOHGEAO.KJKHOEOBEPE(ECACABAAFDJ);
	}

	public void EPCAKNBHAPH(bool KNFHBMKMKGJ)
	{
		IIELBLPBLKC?.SetBool("Bool", KNFHBMKMKGJ);
		if (!PLDDPIBLMPD.ABHPGHMLOBE)
		{
			GNFCOGGNDKE.EPCAKNBHAPH(KNFHBMKMKGJ);
			DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL?.DIMLPEDMIBI?.GNJAEJBHCEL?.LNOMDBNECEG(KNFHBMKMKGJ);
		}
	}

	public void OAPNNFOLCNF()
	{
		DEGGELNAKJC dEGGELNAKJC = LBKIEKEGODH.LOCLNBBMHPD();
		if (ACBFCBNIPCN != dEGGELNAKJC)
		{
			ACBFCBNIPCN = dEGGELNAKJC;
			BPPGACJHILD();
		}
	}

	public bool PIPGFHFCNDK()
	{
		KKDIJOBHDDC kKDIJOBHDDC = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL?.GOOJKACKHMK?.NBMIGHOOAMB;
		if (kKDIJOBHDDC?.JJJGGHICLLA != null)
		{
			return kKDIJOBHDDC.JJJGGHICLLA.PAPJDGEPNMB == 3;
		}
		return false;
	}

	public FCIGPKCLNBF(GFButton EMINDDLJLFN, PPABDGNCOMK LHCFIIAPLOE, bool BNBBCNIFMFC = true)
	{
		KGFGFNJGHEM = EMINDDLJLFN;
		GNFCOGGNDKE = LHCFIIAPLOE;
		IJBBHALOKKM = BNBBCNIFMFC;
		LuaBindingNew component = EMINDDLJLFN.GetComponent<LuaBindingNew>();
		component.DEEGNNPPAOH<RectTransform>("mTrans_Dot", out ENOCCJNCOLM);
		component.DEEGNNPPAOH<Image>("mImg_Icon", out GCLAMIDCKEG);
		component.DEEGNNPPAOH<Animator>("mAni_Root", out IIELBLPBLKC);
		component.DEEGNNPPAOH<RectTransform>("mTrans_Forbid", out IGBBDOHGEAO);
		component.DEEGNNPPAOH<CanvasGroup>("mCanvasGroup_Area", out AHACGGHNLIP);
		component.DEEGNNPPAOH<CanvasGroup>("mCanvasGroup_AreaBg", out NMOCAIKNJOF);
		JAOOCHFJHGJ = ENOCCJNCOLM.GetComponentInParent<Canvas>();
		OJHJKIHMHBA = ENOCCJNCOLM.parent.GetComponent<RectTransform>();
		OJHJKIHMHBA.KJKHOEOBEPE(JLDANEKNAAH: false);
		BBBAKDKBJNO = new AHKDBIGJNJH(AHACGGHNLIP, NMOCAIKNJOF);
		EKJOHMKHANI(0f);
		if (!BNBBCNIFMFC)
		{
			GCLAMIDCKEG.transform.localScale = new Vector3(-1f, 1f, 1f);
		}
		LLEGJPLMJDO = (NMOCAIKNJOF.transform as RectTransform).rect.width * 0.5f;
	}

	public void EGLJGOFGGEE(Sprite IFECOKPIPNB)
	{
		GCLAMIDCKEG.sprite = IFECOKPIPNB;
	}

	internal void GJDLLAJFPID()
	{
		BBBAKDKBJNO.CIHOBLAFLGL();
	}

	public bool NEKPBCOBJIA()
	{
		_ = 6;
		/*Error near IL_0001: Unknown opcode: 0xAE*/;
	}

	public override string[] IIPICIKGKGI()
	{
		checked
		{
			_ = (uint)/*Error: Stack underflow*/;
			/*Error near IL_0002: Unknown opcode: 0xE1*/;
		}
	}

	public Vector2 MLIONNIEBIE(Vector2 NBIDGFKNOCA)
	{
		if (ENOCCJNCOLM == null)
		{
			return Vector2.zero;
		}
		RectTransformUtility.ScreenPointToLocalPointInRectangle(OJHJKIHMHBA, BIJAKHBEMGC, JAOOCHFJHGJ.worldCamera, out var localPoint);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(OJHJKIHMHBA, NBIDGFKNOCA, JAOOCHFJHGJ.worldCamera, out var localPoint2);
		float lLEGJPLMJDO = LLEGJPLMJDO;
		Vector2 vector = localPoint2 - localPoint;
		ENOCCJNCOLM.localPosition = Vector2.ClampMagnitude(vector, lLEGJPLMJDO);
		if (!(lLEGJPLMJDO > 0f))
		{
			return Vector2.zero;
		}
		return vector / lLEGJPLMJDO;
	}

	public override void JCFOHGPFPIK()
	{
		CIHMPJEJLKM();
		OAPNNFOLCNF();
		INIHPLPKLFH = IJBBHALOKKM && (ACBFCBNIPCN == DEGGELNAKJC.AimRightFireBtn || ACBFCBNIPCN == DEGGELNAKJC.EnableBoth);
	}

	public void CEJLOKCKGEN(KIDCMKEHFCK PAPJDGEPNMB)
	{
		NMNBBPJFOJE = PAPJDGEPNMB;
	}

	public void AAMCFMJCDIE()
	{
		OJHJKIHMHBA.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public bool EEOIFEJCBED()
	{
		if (!INIHPLPKLFH || BEFHNNLKMMN == null)
		{
			return false;
		}
		if (BEFHNNLKMMN != IDFDBHGFFID || !BEFHNNLKMMN.FFDBFFIJAAC(this))
		{
			BPPGACJHILD();
			return false;
		}
		return true;
	}

	public void MCACDMODGOC(Vector2 IGMLPMEPABC)
	{
		if (EEOIFEJCBED())
		{
			BEFHNNLKMMN.MNDAGNFFEAF(this, MLIONNIEBIE(IGMLPMEPABC), (IGMLPMEPABC - BIJAKHBEMGC).magnitude);
		}
	}

	public void AMNFEHEMECD(bool ECACABAAFDJ)
	{
		if (!PLDDPIBLMPD.ABHPGHMLOBE)
		{
			GNFCOGGNDKE.AMNFEHEMECD(ECACABAAFDJ);
		}
	}

	public override MBEJKDHHKPO[] BFKHNNMJJPK()
	{
		//IL_0004: Invalid comparison between I4 and Unknown
		if ((int)checked((short)/*Error near IL_0002: Stack underflow*/) < (int)/*Error near IL_0002: ldarg 22 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0006: starg 32 (out-of-bounds)*/;
		/*Error near IL_0009: Unknown opcode: 0xAE*/;
	}

	public override bool EHICIBDHHFP()
	{
		return true;
	}

	public void CGILBFDAFMG()
	{
		if (INIHPLPKLFH && BIHDECHKAAG.EOAGPJHAOKC)
		{
			LPJAHLFOKKI lPJAHLFOKKI = IDFDBHGFFID;
			if (lPJAHLFOKKI != null && lPJAHLFOKKI.HDHDEBPBKIC(this, LLEGJPLMJDO, NBAGLKOAJLE: true))
			{
				BEFHNNLKMMN = lPJAHLFOKKI;
				HJCLPGKICFO(BIHDECHKAAG.KBKCFMLFFFG);
			}
		}
	}

	public override Type OCJLBJGBANC()
	{
		IKGIAKKDHIC iKGIAKKDHIC = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL?.HPMHAMDGPII?.JMPFMEIHELG;
		if (iKGIAKKDHIC == null)
		{
			return typeof(MIGGNKLKAFO);
		}
		if (PLDDPIBLMPD.ABHPGHMLOBE)
		{
			return typeof(NNPEEDCNAEC);
		}
		if (iKGIAKKDHIC.HMJGALHBBFB("Throwing"))
		{
			if (!IJBBHALOKKM)
			{
				return typeof(MIGGNKLKAFO);
			}
			return typeof(KGMJOKIKPCF);
		}
		if (NEKPBCOBJIA())
		{
			return typeof(NNPEEDCNAEC);
		}
		return typeof(PJBDHGOMGNL);
	}

	public bool MIJNCNAONAN(Vector2 IGMLPMEPABC)
	{
		return GNFCOGGNDKE.MIJNCNAONAN(IGMLPMEPABC);
	}

	public void EKJOHMKHANI(float NCAKKBGLALN)
	{
		AHACGGHNLIP.KJKHOEOBEPE(NCAKKBGLALN == 1f);
		NMOCAIKNJOF.KJKHOEOBEPE(NCAKKBGLALN == 1f);
	}

	internal void HAKNGKCHMOO(GOPNNFAAGIA LBAGFFMFJLC)
	{
		if (PGPGMJELPIJ != LBAGFFMFJLC)
		{
			PGPGMJELPIJ = LBAGFFMFJLC;
			EAPPKKFDDCO?.Invoke();
		}
	}

	public Vector2 HJCLPGKICFO(Vector2 HDAOLHHLFKH)
	{
		BIJAKHBEMGC = HDAOLHHLFKH;
		IDFDBHGFFID?.DNJHHHCFIOA(LLEGJPLMJDO);
		if (ENOCCJNCOLM != null)
		{
			OJHJKIHMHBA.KJKHOEOBEPE(NMNBBPJFOJE == KIDCMKEHFCK.Throw);
			ENOCCJNCOLM.localPosition = Vector2.zero;
		}
		return Vector2.zero;
	}

	internal void MBCDOGBEMLM()
	{
		BBBAKDKBJNO.DPKIFEBIKEK();
	}
}
