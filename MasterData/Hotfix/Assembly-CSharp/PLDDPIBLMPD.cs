using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class PLDDPIBLMPD : IOBHBNNDEEP
{
	[CompilerGenerated]
	private bool ILMADCOMAGD__BackingField;

	[CompilerGenerated]
	private static bool NLJGPMDCJPD__BackingField;

	public Action<Vector2> KNPJEMJPDDC;

	private readonly GFButton FEOJMHELFNK;

	private readonly GFButton FHKOEELFANL;

	private readonly RectTransform OOJEOPAIPGP;

	private readonly Canvas NCJNIAKGDKG;

	private readonly RectTransform DDLANKBHOFF;

	private readonly Animator DIDIDMAIKKA;

	private readonly Animator JELFGAPPACH;

	private readonly float ACACAKIHJAK;

	private readonly RectTransform FOGGGCBFMBL;

	private CanvasGroup BCOKJGBIMAB;

	private CanvasGroup LHMIGPMOHOE;

	private Vector2 OMJOHGDLJGJ = Vector2.zero;

	private Vector2 LKEICMGIGCK = Vector2.zero;

	public override string MOLMKCBPIAH
	{
		get
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		}
	}

	public bool PCCLELGJPAD
	{
		[CompilerGenerated]
		get
		{
			return ILMADCOMAGD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ILMADCOMAGD__BackingField = value;
		}
	}

	public static bool ABHPGHMLOBE
	{
		[CompilerGenerated]
		get
		{
			return NLJGPMDCJPD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NLJGPMDCJPD__BackingField = value;
		}
	}

	public Vector2 LLNFIDOBHCG
	{
		get
		{
			if (!(FEOJMHELFNK != null))
			{
				return Vector2.zero;
			}
			return FEOJMHELFNK.transform.position;
		}
	}

	public static event Action CAGAPPFJLPO;

	internal static event Action<GFButton> HPEMNJHMKFH;

	public void FNFLFEOBEIH()
	{
		DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.BLMJNLLLNMN.AELOGIDHABA.FNFLFEOBEIH();
	}

	public override Type OCJLBJGBANC()
	{
		if (NEKPBCOBJIA())
		{
			return typeof(CEENJBNIPCA);
		}
		return typeof(PBHHMHBHOLE);
	}

	public void DMMMKEGBDOD(bool ECACABAAFDJ)
	{
		BCOKJGBIMAB.KJKHOEOBEPE(ECACABAAFDJ && PCCLELGJPAD);
		LHMIGPMOHOE.KJKHOEOBEPE(ECACABAAFDJ && PCCLELGJPAD);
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

	public void MBBHGJPGPBI(bool ABEDAIBILKM)
	{
		PCCLELGJPAD = ABEDAIBILKM;
	}

	public override string[] IIPICIKGKGI()
	{
		/*Error: Read out of bounds.*/;
	}

	public void NKEKNEKMEKA(Vector2 IGMLPMEPABC)
	{
		if (FEOJMHELFNK == null)
		{
			return;
		}
		ALEKCAELCAI aLEKCAELCAI = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL?.GPOLBJDHLIF;
		if (aLEKCAELCAI == null || aLEKCAELCAI.MAGMCNKMKJF.Count <= 0 || aLEKCAELCAI.MAGMCNKMKJF.get_Item(0).OHPDLAHCJOC != DPKLNJOEOHC.Self)
		{
			Vector2 vector = IGMLPMEPABC - OMJOHGDLJGJ;
			Vector2 vector2 = ((ACACAKIHJAK > 0f) ? (vector / ACACAKIHJAK) : Vector2.zero);
			Vector3 vector3 = new Vector3(vector2.x, 0f, vector2.y);
			Camera camera = DMAIBPDOCDD.GOCAFCKIFMO?.BABHLDFLEFC;
			if (camera != null)
			{
				vector3 = Quaternion.Euler(0f, camera.transform.eulerAngles.y, 0f) * vector3;
			}
			Vector2 vector4 = LKEICMGIGCK + new Vector2(vector3.x, vector3.z);
			KNPJEMJPDDC?.Invoke(vector4);
			DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.GNFKCACBMDO?.MLCGIMNDFIA(vector4);
		}
	}

	public bool FOGODEALPCP()
	{
		JKCBIAAHLAO jKCBIAAHLAO = DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.BLMJNLLLNMN.AELOGIDHABA;
		jKCBIAAHLAO.FOGODEALPCP();
		if (!jKCBIAAHLAO.MKPEAIPCDJM)
		{
			return false;
		}
		DMMMKEGBDOD(PCCLELGJPAD);
		return true;
	}

	public void PEIOIKGDDKO()
	{
		PDOCNHDPILG.DDKFNNNCHPN(new KOFFBNHDFKM(new IDFCKGJCCBC
		{
			ENMNKBIPHDM = HOMJKCMHFCE.OEFJKLGKDEC(2003030)
		}));
	}

	public bool MIJNCNAONAN(Vector2 IGMLPMEPABC)
	{
		if (FHKOEELFANL == null)
		{
			return false;
		}
		RectTransform rectTransform = FHKOEELFANL.transform as RectTransform;
		if (rectTransform == null)
		{
			return false;
		}
		Canvas componentInParent = rectTransform.GetComponentInParent<Canvas>();
		Camera cam = ((componentInParent != null) ? componentInParent.worldCamera : null);
		return RectTransformUtility.RectangleContainsScreenPoint(rectTransform, IGMLPMEPABC, cam);
	}

	public void GINHJIMGNKM(Vector2 IGMLPMEPABC)
	{
		if (!(OOJEOPAIPGP == null) && !(DDLANKBHOFF == null))
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(DDLANKBHOFF, IGMLPMEPABC, (NCJNIAKGDKG != null) ? NCJNIAKGDKG.worldCamera : null, out var localPoint);
			localPoint = Vector2.ClampMagnitude(localPoint, DDLANKBHOFF.rect.width * 0.5f);
			OOJEOPAIPGP.localPosition = localPoint;
		}
	}

	public void BGBLOJJIMBM(bool ECACABAAFDJ)
	{
		FOGGGCBFMBL.KJKHOEOBEPE(ECACABAAFDJ);
	}

	public bool NEKPBCOBJIA()
	{
		_ = 6;
		/*Error near IL_0001: Unknown opcode: 0xAE*/;
	}

	public void PMOLEGDAECA()
	{
		DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.BLMJNLLLNMN.AELOGIDHABA.PMOLEGDAECA();
	}

	public bool IJONBLEPPPL()
	{
		GKOADLMBFME gKOADLMBFME = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.GNFKCACBMDO;
		if (gKOADLMBFME == null || !gKOADLMBFME.PGLEJDOCPCA(out var MAFGBGEHLBJ))
		{
			return false;
		}
		LKEICMGIGCK = MAFGBGEHLBJ;
		KNPJEMJPDDC?.Invoke(MAFGBGEHLBJ);
		return true;
	}

	public void LLBICBCKCNI(bool KNFHBMKMKGJ)
	{
		DIDIDMAIKKA?.SetBool("Bool", KNFHBMKMKGJ);
		JELFGAPPACH?.SetBool("Bool", KNFHBMKMKGJ);
		DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.AGKLHECLKBL?.DIMLPEDMIBI?.GNJAEJBHCEL?.LNOMDBNECEG(KNFHBMKMKGJ);
	}

	public void IHLANAMBBKM(bool ECACABAAFDJ)
	{
		OOJEOPAIPGP.KJKHOEOBEPE(ECACABAAFDJ);
	}

	public PLDDPIBLMPD(HCKECMLLILK JHECIMBMKEC, float DBPIOCFDKLB = 300f)
	{
		FEOJMHELFNK = JHECIMBMKEC.ODBAMPINEPF;
		JELFGAPPACH = JHECIMBMKEC.CKJLELCHLCL;
		FHKOEELFANL = JHECIMBMKEC.HLBCLDBCECP;
		OOJEOPAIPGP = JHECIMBMKEC.ENOCCJNCOLM;
		FOGGGCBFMBL = JHECIMBMKEC.IGBBDOHGEAO;
		BCOKJGBIMAB = JHECIMBMKEC.AHACGGHNLIP;
		LHMIGPMOHOE = JHECIMBMKEC.NMOCAIKNJOF;
		ACACAKIHJAK = DBPIOCFDKLB;
		if (OOJEOPAIPGP != null)
		{
			NCJNIAKGDKG = OOJEOPAIPGP.GetComponentInParent<Canvas>();
			DDLANKBHOFF = OOJEOPAIPGP.parent.GetComponent<RectTransform>();
		}
		if (FHKOEELFANL != null)
		{
			DIDIDMAIKKA = FHKOEELFANL.GetComponent<Animator>();
		}
		FHKOEELFANL.KJKHOEOBEPE(JLDANEKNAAH: false);
		JELFGAPPACH?.SetBool("Bool", value: false);
		DMMMKEGBDOD(ECACABAAFDJ: false);
	}

	public void ICJHHCOOIDG(Vector2 HDAOLHHLFKH)
	{
		OMJOHGDLJGJ = HDAOLHHLFKH;
		LKEICMGIGCK = Vector2.zero;
	}

	internal static void AMONICKNONM(bool FBCFODPHHOB)
	{
		if (ABHPGHMLOBE != FBCFODPHHOB)
		{
			ABHPGHMLOBE = FBCFODPHHOB;
			CAGAPPFJLPO?.Invoke();
		}
	}

	public void PKFKKACKIDL(bool ECACABAAFDJ)
	{
		if (ECACABAAFDJ)
		{
			HPEMNJHMKFH?.Invoke(FHKOEELFANL);
		}
		FHKOEELFANL.KJKHOEOBEPE(ECACABAAFDJ);
	}
}
