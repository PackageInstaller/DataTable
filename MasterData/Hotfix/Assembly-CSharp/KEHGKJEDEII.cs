using System;
using GF.DarKov.Guide;
using UnityEngine;

public sealed class KEHGKJEDEII : OGCPIJPJHII
{
	private readonly Vector3[] FCALHPLEJPK = new Vector3[4];

	private readonly OCFIBOPBMCG KPFHHJIHAIK = new OCFIBOPBMCG();

	private PMIHJNFOGCN BFALFNLKLDL;

	private DarKovGuideCanvas NCJNIAKGDKG;

	private DJCCKCFLIDA BACABDKMDBB;

	private RectTransform NAEHPACDBPM;

	private DarKovGuideMaskGraphic OGAOHGBIIHH;

	private BGFDOPDAHKD ENECKMLGCIH;

	private Material JFHODMIFPNM;

	private Camera GMAIFLJEGAP;

	private Camera DJMLANPMNJP;

	private RectTransform OBKLMDFILEH;

	private Camera FLHNNDAFAKM;

	private float HFCLBMLLEDB;

	private float BEFGJLKJPDJ;

	private float MNILOOHFNNG;

	private bool BCLONHHDLEF;

	private EDDBFAJMELK AGJGCDIDOIH;

	public bool FECCJGGOLLC
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool PLBOBPNMIIK => true;

	public EDDBFAJMELK BFNMHCFDELN => AGJGCDIDOIH;

	public bool KDNLONEJDBG => BCLONHHDLEF;

	public OCFIBOPBMCG FPBAHCJNFFM => KPFHHJIHAIK;

	private void CFPAHMOOPGL()
	{
		if (JFHODMIFPNM != null)
		{
			UnityEngine.Object.Destroy(JFHODMIFPNM);
			JFHODMIFPNM = null;
		}
	}

	private bool IBGOFPDIIAB()
	{
		if (JFHODMIFPNM != null)
		{
			return true;
		}
		Shader shader = EMAPBEHHEDP();
		if (shader == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarKovGuide] highlight shader not found name=gf_shader/ui/highlight");
			return false;
		}
		JFHODMIFPNM = new Material(shader);
		return true;
	}

	private bool JDBFPBENINC(Vector2 HOCCILHDMBC, out Vector2 AMKCLACEABL)
	{
		AMKCLACEABL = Vector2.zero;
		if (OGAOHGBIIHH == null)
		{
			return false;
		}
		return OGAOHGBIIHH.HIHGCBHBJGH(HOCCILHDMBC, GMAIFLJEGAP, out AMKCLACEABL);
	}

	private static bool MCPLKKGIEAA(AGJEFPGJLMF IEELGIJIDAL)
	{
		if (IEELGIJIDAL != AGJEFPGJLMF.HudElement)
		{
			return IEELGIJIDAL == AGJEFPGJLMF.NodePath;
		}
		return true;
	}

	private bool ECFDDDOEOBK(Vector3 HLGOMBEFJGN, out Vector2 OEKBDIEELED)
	{
		OEKBDIEELED = Vector2.zero;
		Camera camera = FBOIHHNMFLI();
		if (camera == null)
		{
			return false;
		}
		Vector3 vector = camera.WorldToScreenPoint(HLGOMBEFJGN);
		if (vector.z <= 0f)
		{
			return false;
		}
		return JDBFPBENINC(new Vector2(vector.x, vector.y), out OEKBDIEELED);
	}

	private void EBKGNLFKMEI(RectTransform IEELGIJIDAL)
	{
		if ((object)OBKLMDFILEH != IEELGIJIDAL)
		{
			OBKLMDFILEH = IEELGIJIDAL;
			DJMLANPMNJP = ((IEELGIJIDAL != null) ? EFCDNHCAHMA(IEELGIJIDAL.GetComponentInParent<Canvas>()) : null);
		}
	}

	private bool IDFNLFBAGCJ(out Vector2 OEKBDIEELED, out Vector2 MICLJJNHJEA)
	{
		OEKBDIEELED = Vector2.zero;
		MICLJJNHJEA = BACABDKMDBB.OCIPEFDNGOB;
		switch (BACABDKMDBB.KKGEHCPMFDC)
		{
		case AGJEFPGJLMF.UiRect:
			return GOIHNCIHNFH(BACABDKMDBB.EPOKLGPEIFO, out OEKBDIEELED, out MICLJJNHJEA);
		case AGJEFPGJLMF.HudElement:
		case AGJEFPGJLMF.NodePath:
			return GOIHNCIHNFH(KPFHHJIHAIK.JLMICOGNMBA(MNILOOHFNNG), out OEKBDIEELED, out MICLJJNHJEA);
		case AGJEFPGJLMF.World:
			if (ECFDDDOEOBK(BACABDKMDBB.PKGABAEELAA, out OEKBDIEELED))
			{
				return KMHDKDNCBOG(MICLJJNHJEA);
			}
			return false;
		case AGJEFPGJLMF.Anchor:
		{
			if (BFALFNLKLDL == null || BFALFNLKLDL.KGDEELJPNKK == null || !BFALFNLKLDL.KGDEELJPNKK.LJOPGANNILO(BACABDKMDBB.MDLNJHNCODL, out var OPADFCOKLIM))
			{
				return false;
			}
			if (ECFDDDOEOBK(OPADFCOKLIM, out OEKBDIEELED))
			{
				return KMHDKDNCBOG(MICLJJNHJEA);
			}
			return false;
		}
		default:
			return KONANKLMOOC(out OEKBDIEELED, out MICLJJNHJEA);
		}
	}

	private bool GOIHNCIHNFH(RectTransform IEELGIJIDAL, out Vector2 OEKBDIEELED, out Vector2 MICLJJNHJEA)
	{
		OEKBDIEELED = Vector2.zero;
		MICLJJNHJEA = Vector2.zero;
		if (IEELGIJIDAL == null || !IEELGIJIDAL.gameObject.activeInHierarchy)
		{
			EBKGNLFKMEI(null);
			return false;
		}
		EBKGNLFKMEI(IEELGIJIDAL);
		IEELGIJIDAL.GetWorldCorners(FCALHPLEJPK);
		Vector2 vector = new Vector2(float.MaxValue, float.MaxValue);
		Vector2 vector2 = new Vector2(float.MinValue, float.MinValue);
		for (int i = 0; i < FCALHPLEJPK.Length; i++)
		{
			Vector2 hOCCILHDMBC = RectTransformUtility.WorldToScreenPoint(DJMLANPMNJP, FCALHPLEJPK[i]);
			if (!JDBFPBENINC(hOCCILHDMBC, out var AMKCLACEABL))
			{
				return false;
			}
			vector = Vector2.Min(vector, AMKCLACEABL);
			vector2 = Vector2.Max(vector2, AMKCLACEABL);
		}
		OEKBDIEELED = (vector + vector2) * 0.5f;
		MICLJJNHJEA = vector2 - vector;
		return KMHDKDNCBOG(MICLJJNHJEA);
	}

	private void AIDCCKDFNDE(DJCCKCFLIDA FJOHFBDLKDH)
	{
		if (FJOHFBDLKDH.KKGEHCPMFDC == AGJEFPGJLMF.HudElement)
		{
			KPFHHJIHAIK.KIOJCEMKLMO(FJOHFBDLKDH.ICHMKKEHLEI);
		}
		else if (FJOHFBDLKDH.KKGEHCPMFDC == AGJEFPGJLMF.NodePath)
		{
			KPFHHJIHAIK.IOHODPBFPGF(FJOHFBDLKDH.GMAFDLPAJJE);
		}
		else
		{
			KPFHHJIHAIK.GGMBBFPLMHH();
		}
	}

	private static bool KMHDKDNCBOG(Vector2 MICLJJNHJEA)
	{
		if (MICLJJNHJEA.x > 0f)
		{
			return MICLJJNHJEA.y > 0f;
		}
		return false;
	}

	private static Camera EFCDNHCAHMA(Canvas JAOOCHFJHGJ)
	{
		if (JAOOCHFJHGJ == null || JAOOCHFJHGJ.renderMode == RenderMode.ScreenSpaceOverlay)
		{
			return null;
		}
		return JAOOCHFJHGJ.worldCamera;
	}

	public bool FJCKNDEFDKB(PMIHJNFOGCN LBAGFFMFJLC, CNDEPAJMCDE FJOHFBDLKDH)
	{
		DJCCKCFLIDA dJCCKCFLIDA = FJOHFBDLKDH as DJCCKCFLIDA;
		if (LBAGFFMFJLC == null || LBAGFFMFJLC.ANHADEMGJGE == null || dJCCKCFLIDA == null)
		{
			AGJGCDIDOIH = EDDBFAJMELK.Failed;
			return false;
		}
		BFALFNLKLDL = LBAGFFMFJLC;
		NCJNIAKGDKG = LBAGFFMFJLC.ANHADEMGJGE;
		BACABDKMDBB = dJCCKCFLIDA;
		BCLONHHDLEF = false;
		FLHNNDAFAKM = null;
		MNILOOHFNNG = 0f;
		HFCLBMLLEDB = (dJCCKCFLIDA.AOFFDCCIJDM ? dJCCKCFLIDA.EHNHDMMIPKP : 0.6f);
		BEFGJLKJPDJ = ((dJCCKCFLIDA.HHNFJCNFFPH > 0f) ? dJCCKCFLIDA.HHNFJCNFFPH : 24f);
		AIDCCKDFNDE(dJCCKCFLIDA);
		NCJNIAKGDKG.FPNPPHIPMGF(ECACABAAFDJ: true);
		NAEHPACDBPM = NCJNIAKGDKG.FHGMNJFEAMP;
		OGAOHGBIIHH = NCJNIAKGDKG.GDICCENBCMF;
		if (NAEHPACDBPM == null || OGAOHGBIIHH == null || !IBGOFPDIIAB())
		{
			return CAADACBEGBE("挖洞材质不可用");
		}
		JCAGALPPHPH();
		if (dJCCKCFLIDA.FBKDDIAGLDE)
		{
			ENECKMLGCIH = new BGFDOPDAHKD();
			if (!ENECKMLGCIH.LCDPGLOIAGK(NCJNIAKGDKG, dJCCKCFLIDA))
			{
				ENECKMLGCIH = null;
			}
		}
		if (!OOBMAFNFHCM() && !MCPLKKGIEAA(dJCCKCFLIDA.KKGEHCPMFDC))
		{
			return CAADACBEGBE($"target unresolved kind={dJCCKCFLIDA.KKGEHCPMFDC} anchor={dJCCKCFLIDA.MDLNJHNCODL}");
		}
		AGJGCDIDOIH = EDDBFAJMELK.Finished;
		return true;
	}

	private static Shader EMAPBEHHEDP()
	{
		string text = "Assets/ShaderLab/ui/gf_ui_highlight.shader";
		try
		{
			Shader shader = PBBDCHLHEGL.EOOJPPCBNLE<Shader>(text);
			if (shader != null)
			{
				return shader;
			}
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.JDBICMFCDPD(string.Format("{0} highlight shader load failed path={1} err={2}", "[DarKovGuide]", text, arg));
		}
		return Shader.Find("gf_shader/ui/highlight");
	}

	private Camera FBOIHHNMFLI()
	{
		if (FLHNNDAFAKM != null)
		{
			return FLHNNDAFAKM;
		}
		FLHNNDAFAKM = DMAIBPDOCDD.GOCAFCKIFMO?.BABHLDFLEFC;
		if (FLHNNDAFAKM == null)
		{
			FLHNNDAFAKM = Camera.main;
		}
		return FLHNNDAFAKM;
	}

	private void JCAGALPPHPH()
	{
		GMAIFLJEGAP = EFCDNHCAHMA((NAEHPACDBPM != null) ? NAEHPACDBPM.GetComponentInParent<Canvas>() : null);
		EBKGNLFKMEI(BACABDKMDBB.EPOKLGPEIFO);
	}

	private bool CAADACBEGBE(string MOCNOCHBIGD)
	{
		ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] highlight fallback to plain mask: " + MOCNOCHBIGD);
		if (NCJNIAKGDKG != null)
		{
			NCJNIAKGDKG.LFAJHPMOEAG(this, 0f);
		}
		if (ENECKMLGCIH != null)
		{
			ENECKMLGCIH.FKBEHNIDJED();
			ENECKMLGCIH = null;
		}
		CFPAHMOOPGL();
		BCLONHHDLEF = true;
		AGJGCDIDOIH = EDDBFAJMELK.Finished;
		return true;
	}

	private bool OOBMAFNFHCM()
	{
		if (NCJNIAKGDKG == null || JFHODMIFPNM == null || OGAOHGBIIHH == null)
		{
			return false;
		}
		if (!IDFNLFBAGCJ(out var OEKBDIEELED, out var MICLJJNHJEA))
		{
			NCJNIAKGDKG.AJHHGNLJDNP(this, 0f, JFHODMIFPNM, DGHCNMBKEDF.GBAGCEGMLIF);
			ENECKMLGCIH?.FCHGPGONDMM(KGLHBNLBMMA: false);
			return false;
		}
		DGHCNMBKEDF JKDPOBFJOMH = new DGHCNMBKEDF(OEKBDIEELED, MICLJJNHJEA.x + BEFGJLKJPDJ, MICLJJNHJEA.y + BEFGJLKJPDJ, BACABDKMDBB.DOIHBEDFAOC, BACABDKMDBB.AOGCIABPIKF);
		NCJNIAKGDKG.AJHHGNLJDNP(this, HFCLBMLLEDB, JFHODMIFPNM, in JKDPOBFJOMH);
		ENECKMLGCIH?.COLDJCAAFOG(JKDPOBFJOMH.LLNFIDOBHCG, JKDPOBFJOMH.HBGMFPIEBEO, JKDPOBFJOMH.EIDIBPDDAPG);
		return true;
	}

	private bool KONANKLMOOC(out Vector2 OEKBDIEELED, out Vector2 MICLJJNHJEA)
	{
		OEKBDIEELED = Vector2.zero;
		MICLJJNHJEA = Vector2.zero;
		Rect rect = BACABDKMDBB.AFEKPKCJJGM;
		if (rect.width <= 0f || rect.height <= 0f)
		{
			return false;
		}
		if (!JDBFPBENINC(rect.min, out var AMKCLACEABL) || !JDBFPBENINC(rect.max, out var AMKCLACEABL2))
		{
			return false;
		}
		OEKBDIEELED = (AMKCLACEABL + AMKCLACEABL2) * 0.5f;
		MICLJJNHJEA = new Vector2(Mathf.Abs(AMKCLACEABL2.x - AMKCLACEABL.x), Mathf.Abs(AMKCLACEABL2.y - AMKCLACEABL.y));
		return KMHDKDNCBOG(MICLJJNHJEA);
	}

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
		if (!(NCJNIAKGDKG == null) && !BCLONHHDLEF && AGJGCDIDOIH != EDDBFAJMELK.Idle)
		{
			MNILOOHFNNG = MDIJHOFAPFM;
			OOBMAFNFHCM();
		}
	}

	public void BNMIMODLHDJ()
	{
		if (NCJNIAKGDKG != null)
		{
			NCJNIAKGDKG.FOBJCNDHLHH(this);
		}
		if (ENECKMLGCIH != null)
		{
			ENECKMLGCIH.FKBEHNIDJED();
			ENECKMLGCIH = null;
		}
		CFPAHMOOPGL();
		KPFHHJIHAIK.GGMBBFPLMHH();
		NCJNIAKGDKG = null;
		BFALFNLKLDL = null;
		BACABDKMDBB = null;
		NAEHPACDBPM = null;
		OGAOHGBIIHH = null;
		GMAIFLJEGAP = null;
		DJMLANPMNJP = null;
		OBKLMDFILEH = null;
		FLHNNDAFAKM = null;
		MNILOOHFNNG = 0f;
		BCLONHHDLEF = false;
		AGJGCDIDOIH = EDDBFAJMELK.Idle;
	}
}
