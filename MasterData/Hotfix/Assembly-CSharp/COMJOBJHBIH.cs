using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF.DarKov.Guide;
using UnityEngine;
using UnityEngine.UI;

public sealed class COMJOBJHBIH : OGCPIJPJHII
{
	private sealed class JIEEGEKNFFP
	{
		public GIIIJJKFICF GGHLAMLOCNK;

		public HDPNPLCJOLL LIJKIBELNEI;

		public bool APHMAHIHFIJ;

		public float LAEIGFKPBNO;

		public RectTransform BLDNPLGLNHE;

		public Image DKMIIODDOMB;

		public CanvasGroup EMNEPDNALGE;

		public OCFIBOPBMCG CKLKMJFIKBK;

		public RectTransform BPCBELDEAMC;

		public Camera IFBCCNLBBAM;

		public bool PLFJOECKCLL;

		public bool KIFMLOPBLHI;

		public bool MNOCEOJEIAE;

		public JIEEGEKNFFP()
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

	private readonly List<JIEEGEKNFFP> EPGBNJAPBAE = new List<JIEEGEKNFFP>();

	private readonly HEEMEPAHHNC FKIMGDGDCMD = new HEEMEPAHHNC
	{
		BNMIMODLHDJ = JLJOHKJLELI.ECJAKAEBFPC
	};

	private PMIHJNFOGCN BFALFNLKLDL;

	private DarKovGuideCanvas NCJNIAKGDKG;

	private RectTransform JKGCGJEILDL;

	private Camera GMAIFLJEGAP;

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

	public int BCCOPBMMCMK => EPGBNJAPBAE.Count;

	private void LGBEEFBMIFF()
	{
		if (!(NCJNIAKGDKG == null) && !(NCJNIAKGDKG.NGKDJOAJPGD == null))
		{
			NCJNIAKGDKG.FPNPPHIPMGF(ECACABAAFDJ: true);
			if (!(JKGCGJEILDL != null))
			{
				JKGCGJEILDL = CNGIIHMCKKL.AFGIMAPGLEJ(NCJNIAKGDKG.NGKDJOAJPGD, "GrpResource");
				CNGIIHMCKKL.CNKNDIFCNKF(JKGCGJEILDL);
				GMAIFLJEGAP = OCGOEMMKCBE(JKGCGJEILDL.GetComponentInParent<Canvas>());
			}
		}
	}

	private void MNBDFECCGCF(uint[] FDHAKJMAHMA)
	{
		if (FDHAKJMAHMA == null)
		{
			return;
		}
		for (int i = 0; i < FDHAKJMAHMA.Length; i++)
		{
			for (int j = 0; j < EPGBNJAPBAE.Count; j++)
			{
				JIEEGEKNFFP jIEEGEKNFFP = EPGBNJAPBAE.get_Item(j);
				if (!jIEEGEKNFFP.KIFMLOPBLHI && !jIEEGEKNFFP.PLFJOECKCLL && jIEEGEKNFFP.GGHLAMLOCNK.BJHCINKIEBB == FDHAKJMAHMA[i])
				{
					FJHOFHFJBCC(jIEEGEKNFFP);
				}
			}
		}
	}

	private bool PANMCPEGIDH(GIIIJJKFICF AKOPIEPIMGE, out Vector3 PLBJLNMMDCI)
	{
		if (AKOPIEPIMGE.HPJHGCMDJAB == IOLJDCILMLN.Trigger)
		{
			INDCODIBHHM iNDCODIBHHM = INDCODIBHHM.CPBCCELOMJJ;
			if (iNDCODIBHHM != null && iNDCODIBHHM.DMKAOIACCIN(AKOPIEPIMGE.NKADKGAMLLJ, out PLBJLNMMDCI))
			{
				return true;
			}
			PLBJLNMMDCI = Vector3.zero;
			return false;
		}
		if (BFALFNLKLDL != null && BFALFNLKLDL.KGDEELJPNKK != null && BFALFNLKLDL.KGDEELJPNKK.LJOPGANNILO(AKOPIEPIMGE.MDLNJHNCODL, out PLBJLNMMDCI))
		{
			return true;
		}
		PLBJLNMMDCI = Vector3.zero;
		return false;
	}

	private void MGPDNLBNCDE(JIEEGEKNFFP EKPMIDOJEFC)
	{
		if (!EKPMIDOJEFC.MNOCEOJEIAE)
		{
			return;
		}
		EKPMIDOJEFC.MNOCEOJEIAE = false;
		PEKGHIGIIFC.MPAKJOFPDHC(EKPMIDOJEFC);
		for (int i = 0; i < EPGBNJAPBAE.Count; i++)
		{
			if (EPGBNJAPBAE.get_Item(i).MNOCEOJEIAE)
			{
				return;
			}
		}
		DMAIBPDOCDD.LCCPIFHCKOI?.IDAOPPGNODN(DCKCNIDNCDF: true);
	}

	private bool OLDLODPGKJM(JIEEGEKNFFP EKPMIDOJEFC)
	{
		if (!EKPMIDOJEFC.GGHLAMLOCNK.PILLIJMCNIG || EKPMIDOJEFC.MNOCEOJEIAE || EKPMIDOJEFC.KIFMLOPBLHI)
		{
			return false;
		}
		PEKGHIGIIFC.IFJHGCHNGMF(EKPMIDOJEFC, 50, FKIMGDGDCMD);
		EKPMIDOJEFC.MNOCEOJEIAE = true;
		return true;
	}

	private static void OJBMNFKFAKI(JIEEGEKNFFP EKPMIDOJEFC, Vector3 MKEMAJFGGCH)
	{
		Camera camera = DMAIBPDOCDD.GOCAFCKIFMO?.BABHLDFLEFC;
		if (camera == null)
		{
			ICGIBJMKKJL.JDBICMFCDPD(string.Format("{0} resource camera unavailable id={1}(主相机不在,该行按降级隐藏处理)", "[DarKovGuide]", EKPMIDOJEFC.GGHLAMLOCNK.BJHIGAPDGBP));
			EKPMIDOJEFC.KIFMLOPBLHI = true;
			return;
		}
		MMFNHIGFJHO mMFNHIGFJHO = DMAIBPDOCDD.DFEEPCCOFGG;
		if (mMFNHIGFJHO == null)
		{
			ICGIBJMKKJL.JDBICMFCDPD(string.Format("{0} resource effect manager unavailable id={1}", "[DarKovGuide]", EKPMIDOJEFC.GGHLAMLOCNK.BJHIGAPDGBP));
			EKPMIDOJEFC.KIFMLOPBLHI = true;
			return;
		}
		Transform transform = camera.transform;
		OCPKMAPNEAI eFKLPICPEEE = OCPKMAPNEAI.CPHAJOBJLKL();
		eFKLPICPEEE.IMJEPJKHLDA = OMJJHMKPEPB.Environment;
		eFKLPICPEEE.LJOKKHADJFE = Singleton<JIHMNDGPNMF>.Instance.BOCLIEFPKMP(EKPMIDOJEFC.GGHLAMLOCNK.LPKNPCOLKDJ);
		eFKLPICPEEE.OPADFCOKLIM = transform.TransformPoint(MKEMAJFGGCH);
		eFKLPICPEEE.LLKOLAIIBDB = transform.rotation;
		eFKLPICPEEE.NLNEEDPPHFH = EKPMIDOJEFC.GGHLAMLOCNK.HBBGDJJBCPH;
		eFKLPICPEEE.GFNPAGLLMBF = transform;
		eFKLPICPEEE.DEPHEPBBEPG = MKEMAJFGGCH;
		HDPNPLCJOLL lIJKIBELNEI = mMFNHIGFJHO.PADJHECFOCO(eFKLPICPEEE);
		if (!lIJKIBELNEI.AFFJPPPMDLD())
		{
			ICGIBJMKKJL.JDBICMFCDPD(string.Format("{0} resource effect spawn failed id={1}", "[DarKovGuide]", EKPMIDOJEFC.GGHLAMLOCNK.BJHIGAPDGBP) + " path=" + EKPMIDOJEFC.GGHLAMLOCNK.LPKNPCOLKDJ + "(资源加载失败,该行按降级隐藏处理)");
			EKPMIDOJEFC.KIFMLOPBLHI = true;
		}
		else
		{
			EKPMIDOJEFC.LIJKIBELNEI = lIJKIBELNEI;
			EKPMIDOJEFC.APHMAHIHFIJ = true;
		}
	}

	private static bool FEPOGPNHNAM(IOLJDCILMLN KAAFGNGLFGL)
	{
		if (KAAFGNGLFGL != IOLJDCILMLN.Anchor)
		{
			return KAAFGNGLFGL == IOLJDCILMLN.Trigger;
		}
		return true;
	}

	private void FJHOFHFJBCC(JIEEGEKNFFP EKPMIDOJEFC)
	{
		if (EKPMIDOJEFC.BLDNPLGLNHE != null)
		{
			EKPMIDOJEFC.PLFJOECKCLL = true;
			return;
		}
		if (EKPMIDOJEFC.APHMAHIHFIJ)
		{
			try
			{
				EKPMIDOJEFC.LIJKIBELNEI.GCOIBHGFMOC();
			}
			catch (Exception arg)
			{
				ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} resource effect release failed id={1} err={2}", "[DarKovGuide]", EKPMIDOJEFC.GGHLAMLOCNK.BJHIGAPDGBP, arg));
			}
		}
		MGPDNLBNCDE(EKPMIDOJEFC);
		EKPMIDOJEFC.KIFMLOPBLHI = true;
	}

	private static void HBLJCLBHFNI(JIEEGEKNFFP EKPMIDOJEFC)
	{
		MMFNHIGFJHO mMFNHIGFJHO = DMAIBPDOCDD.DFEEPCCOFGG;
		if (mMFNHIGFJHO == null)
		{
			ICGIBJMKKJL.JDBICMFCDPD(string.Format("{0} resource effect manager unavailable id={1}", "[DarKovGuide]", EKPMIDOJEFC.GGHLAMLOCNK.BJHIGAPDGBP));
			EKPMIDOJEFC.KIFMLOPBLHI = true;
			return;
		}
		OCPKMAPNEAI eFKLPICPEEE = OCPKMAPNEAI.CPHAJOBJLKL();
		eFKLPICPEEE.IMJEPJKHLDA = OMJJHMKPEPB.Environment;
		eFKLPICPEEE.LJOKKHADJFE = Singleton<JIHMNDGPNMF>.Instance.BOCLIEFPKMP(EKPMIDOJEFC.GGHLAMLOCNK.LPKNPCOLKDJ);
		eFKLPICPEEE.KELOPNCEKHO = 301u;
		eFKLPICPEEE.NLNEEDPPHFH = EKPMIDOJEFC.GGHLAMLOCNK.HBBGDJJBCPH;
		HDPNPLCJOLL lIJKIBELNEI = mMFNHIGFJHO.PADJHECFOCO(eFKLPICPEEE);
		if (!lIJKIBELNEI.AFFJPPPMDLD())
		{
			ICGIBJMKKJL.JDBICMFCDPD(string.Format("{0} resource camera effect spawn failed id={1}", "[DarKovGuide]", EKPMIDOJEFC.GGHLAMLOCNK.BJHIGAPDGBP) + " path=" + EKPMIDOJEFC.GGHLAMLOCNK.LPKNPCOLKDJ + "(主相机特效节点不在或资源加载失败,该行按降级隐藏处理)");
			EKPMIDOJEFC.KIFMLOPBLHI = true;
		}
		else
		{
			EKPMIDOJEFC.LIJKIBELNEI = lIJKIBELNEI;
			EKPMIDOJEFC.APHMAHIHFIJ = true;
		}
	}

	private void LNFFJAEMNND(JIEEGEKNFFP EKPMIDOJEFC)
	{
		MGPDNLBNCDE(EKPMIDOJEFC);
		if (EKPMIDOJEFC.APHMAHIHFIJ)
		{
			try
			{
				EKPMIDOJEFC.LIJKIBELNEI.GCOIBHGFMOC();
			}
			catch (Exception arg)
			{
				ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} resource effect release failed id={1} err={2}", "[DarKovGuide]", EKPMIDOJEFC.GGHLAMLOCNK.BJHIGAPDGBP, arg));
			}
			EKPMIDOJEFC.APHMAHIHFIJ = false;
		}
		if (EKPMIDOJEFC.BLDNPLGLNHE != null)
		{
			UnityEngine.Object.Destroy(EKPMIDOJEFC.BLDNPLGLNHE.gameObject);
			EKPMIDOJEFC.BLDNPLGLNHE = null;
			EKPMIDOJEFC.DKMIIODDOMB = null;
			EKPMIDOJEFC.EMNEPDNALGE = null;
		}
		EKPMIDOJEFC.CKLKMJFIKBK?.GGMBBFPLMHH();
	}

	private bool CEADFADHPOL(Vector2 HOCCILHDMBC, out Vector2 AMKCLACEABL)
	{
		AMKCLACEABL = Vector2.zero;
		if (JKGCGJEILDL == null)
		{
			return false;
		}
		return RectTransformUtility.ScreenPointToLocalPointInRectangle(JKGCGJEILDL, HOCCILHDMBC, GMAIFLJEGAP, out AMKCLACEABL);
	}

	private void EJILAMKNBNK(JIEEGEKNFFP EKPMIDOJEFC)
	{
		if (OLDLODPGKJM(EKPMIDOJEFC))
		{
			DMAIBPDOCDD.LCCPIFHCKOI?.IDAOPPGNODN(DCKCNIDNCDF: false);
		}
	}

	private void LPFOPHNIHNK(GIIIJJKFICF[] IINEHHIDJBB)
	{
		if (IINEHHIDJBB == null)
		{
			return;
		}
		foreach (GIIIJJKFICF gIIIJJKFICF in IINEHHIDJBB)
		{
			if (gIIIJJKFICF == null)
			{
				continue;
			}
			JIEEGEKNFFP jIEEGEKNFFP = ANMJMGIKGLA(gIIIJJKFICF.BJHIGAPDGBP);
			if (jIEEGEKNFFP != null)
			{
				if (jIEEGEKNFFP.PLFJOECKCLL && jIEEGEKNFFP.BLDNPLGLNHE != null)
				{
					jIEEGEKNFFP.PLFJOECKCLL = false;
				}
			}
			else
			{
				JCOAMEFCCJG(gIIIJJKFICF);
			}
		}
	}

	private static Camera OCGOEMMKCBE(Canvas JAOOCHFJHGJ)
	{
		if (JAOOCHFJHGJ == null || JAOOCHFJHGJ.renderMode == RenderMode.ScreenSpaceOverlay)
		{
			return null;
		}
		return JAOOCHFJHGJ.worldCamera;
	}

	private bool MPBLDAPDMMF(JIEEGEKNFFP EKPMIDOJEFC)
	{
		LGBEEFBMIFF();
		if (JKGCGJEILDL == null)
		{
			return false;
		}
		Sprite sprite = HLBHOANMMLK(EKPMIDOJEFC.GGHLAMLOCNK.LPKNPCOLKDJ);
		if (sprite == null)
		{
			ICGIBJMKKJL.JDBICMFCDPD(string.Format("{0} resource sprite load failed id={1}", "[DarKovGuide]", EKPMIDOJEFC.GGHLAMLOCNK.BJHIGAPDGBP) + " path=" + EKPMIDOJEFC.GGHLAMLOCNK.LPKNPCOLKDJ + "(资源加载失败,该行按降级隐藏处理)");
			return false;
		}
		Image image = CNGIIHMCKKL.BPDAEFCNHNN(JKGCGJEILDL, "ImgRes" + EKPMIDOJEFC.GGHLAMLOCNK.BJHIGAPDGBP, OBOAPHGIHHI: false);
		image.sprite = sprite;
		image.SetNativeSize();
		RectTransform rectTransform = image.rectTransform;
		rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
		rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
		rectTransform.pivot = new Vector2(0.5f, 0.5f);
		CanvasGroup canvasGroup = image.gameObject.AddComponent<CanvasGroup>();
		canvasGroup.alpha = ((EKPMIDOJEFC.GGHLAMLOCNK.COLIKCCFHME > 0f) ? 0f : 1f);
		canvasGroup.interactable = false;
		canvasGroup.blocksRaycasts = false;
		EKPMIDOJEFC.BLDNPLGLNHE = rectTransform;
		EKPMIDOJEFC.DKMIIODDOMB = image;
		EKPMIDOJEFC.EMNEPDNALGE = canvasGroup;
		if (EKPMIDOJEFC.GGHLAMLOCNK.HPJHGCMDJAB == IOLJDCILMLN.ScreenPoint)
		{
			if (CEADFADHPOL(EKPMIDOJEFC.GGHLAMLOCNK.JGNGDKJLIDM, out var AMKCLACEABL))
			{
				rectTransform.anchoredPosition = AMKCLACEABL;
			}
		}
		else
		{
			EKPMIDOJEFC.CKLKMJFIKBK = new OCFIBOPBMCG();
			EKPMIDOJEFC.CKLKMJFIKBK.IOHODPBFPGF(EKPMIDOJEFC.GGHLAMLOCNK.LNICIIFNKFK);
			rectTransform.anchoredPosition = new Vector2(100000f, 100000f);
		}
		return true;
	}

	private void JCOAMEFCCJG(GIIIJJKFICF AKOPIEPIMGE)
	{
		JIEEGEKNFFP jIEEGEKNFFP = new JIEEGEKNFFP
		{
			GGHLAMLOCNK = AKOPIEPIMGE
		};
		switch (AKOPIEPIMGE.HPJHGCMDJAB)
		{
		default:
			return;
		case IOLJDCILMLN.World:
			BKBLLFEMBDL(jIEEGEKNFFP, AKOPIEPIMGE.PKGABAEELAA);
			break;
		case IOLJDCILMLN.Camera:
			OJBMNFKFAKI(jIEEGEKNFFP, AKOPIEPIMGE.PKGABAEELAA);
			break;
		case IOLJDCILMLN.CameraEffectRoot:
			HBLJCLBHFNI(jIEEGEKNFFP);
			break;
		case IOLJDCILMLN.Anchor:
		case IOLJDCILMLN.Trigger:
		{
			if (PANMCPEGIDH(AKOPIEPIMGE, out var PLBJLNMMDCI))
			{
				BKBLLFEMBDL(jIEEGEKNFFP, PLBJLNMMDCI);
			}
			break;
		}
		case IOLJDCILMLN.ScreenPoint:
		case IOLJDCILMLN.UiPath:
			if (!MPBLDAPDMMF(jIEEGEKNFFP))
			{
				return;
			}
			break;
		}
		EPGBNJAPBAE.Add(jIEEGEKNFFP);
		EJILAMKNBNK(jIEEGEKNFFP);
	}

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
		if (AGJGCDIDOIH == EDDBFAJMELK.Idle || EPGBNJAPBAE.Count == 0)
		{
			return;
		}
		try
		{
			for (int i = 0; i < EPGBNJAPBAE.Count; i++)
			{
				GJBOHNGLICC(EPGBNJAPBAE.get_Item(i), MDIJHOFAPFM);
			}
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} resource tick failed: {1}", "[DarKovGuide]", arg));
		}
		for (int num = EPGBNJAPBAE.Count - 1; num >= 0; num--)
		{
			if (EPGBNJAPBAE.get_Item(num).KIFMLOPBLHI)
			{
				EPGBNJAPBAE.RemoveAt(num);
			}
		}
	}

	private void GJBOHNGLICC(JIEEGEKNFFP EKPMIDOJEFC, float MDIJHOFAPFM)
	{
		if (EKPMIDOJEFC.KIFMLOPBLHI)
		{
			return;
		}
		if (FEPOGPNHNAM(EKPMIDOJEFC.GGHLAMLOCNK.HPJHGCMDJAB) && !EKPMIDOJEFC.APHMAHIHFIJ && !EKPMIDOJEFC.PLFJOECKCLL)
		{
			EKPMIDOJEFC.LAEIGFKPBNO -= MDIJHOFAPFM;
			if (EKPMIDOJEFC.LAEIGFKPBNO <= 0f)
			{
				EKPMIDOJEFC.LAEIGFKPBNO = 0.5f;
				if (PANMCPEGIDH(EKPMIDOJEFC.GGHLAMLOCNK, out var PLBJLNMMDCI))
				{
					BKBLLFEMBDL(EKPMIDOJEFC, PLBJLNMMDCI);
				}
			}
		}
		else if (!(EKPMIDOJEFC.BLDNPLGLNHE == null))
		{
			if (EKPMIDOJEFC.GGHLAMLOCNK.HPJHGCMDJAB == IOLJDCILMLN.UiPath)
			{
				FODOGHCHAEL(EKPMIDOJEFC, MDIJHOFAPFM);
			}
			IBDKNJGLLEO(EKPMIDOJEFC, MDIJHOFAPFM);
		}
	}

	private static void BKBLLFEMBDL(JIEEGEKNFFP EKPMIDOJEFC, Vector3 OPADFCOKLIM)
	{
		MMFNHIGFJHO mMFNHIGFJHO = DMAIBPDOCDD.DFEEPCCOFGG;
		if (mMFNHIGFJHO == null)
		{
			ICGIBJMKKJL.JDBICMFCDPD(string.Format("{0} resource effect manager unavailable id={1}", "[DarKovGuide]", EKPMIDOJEFC.GGHLAMLOCNK.BJHIGAPDGBP));
			EKPMIDOJEFC.KIFMLOPBLHI = true;
			return;
		}
		OCPKMAPNEAI eFKLPICPEEE = OCPKMAPNEAI.CPHAJOBJLKL();
		eFKLPICPEEE.IMJEPJKHLDA = OMJJHMKPEPB.Environment;
		eFKLPICPEEE.LJOKKHADJFE = Singleton<JIHMNDGPNMF>.Instance.BOCLIEFPKMP(EKPMIDOJEFC.GGHLAMLOCNK.LPKNPCOLKDJ);
		eFKLPICPEEE.OPADFCOKLIM = OPADFCOKLIM;
		eFKLPICPEEE.NLNEEDPPHFH = EKPMIDOJEFC.GGHLAMLOCNK.HBBGDJJBCPH;
		HDPNPLCJOLL lIJKIBELNEI = mMFNHIGFJHO.PADJHECFOCO(eFKLPICPEEE);
		if (!lIJKIBELNEI.AFFJPPPMDLD())
		{
			ICGIBJMKKJL.JDBICMFCDPD(string.Format("{0} resource effect spawn failed id={1}", "[DarKovGuide]", EKPMIDOJEFC.GGHLAMLOCNK.BJHIGAPDGBP) + " path=" + EKPMIDOJEFC.GGHLAMLOCNK.LPKNPCOLKDJ + "(资源加载失败,该行按降级隐藏处理)");
			EKPMIDOJEFC.KIFMLOPBLHI = true;
		}
		else
		{
			EKPMIDOJEFC.LIJKIBELNEI = lIJKIBELNEI;
			EKPMIDOJEFC.APHMAHIHFIJ = true;
		}
	}

	private static Sprite HLBHOANMMLK(string LJOKKHADJFE)
	{
		if (string.IsNullOrEmpty(LJOKKHADJFE))
		{
			return null;
		}
		try
		{
			return PBBDCHLHEGL.EOOJPPCBNLE<Sprite>("Assets/_UI/" + LJOKKHADJFE);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} resource sprite load error path={1} err={2}", "[DarKovGuide]", LJOKKHADJFE, arg));
			return null;
		}
	}

	public bool FJCKNDEFDKB(PMIHJNFOGCN LBAGFFMFJLC, CNDEPAJMCDE FJOHFBDLKDH)
	{
		KNHMBLKFIJM kNHMBLKFIJM = FJOHFBDLKDH as KNHMBLKFIJM;
		if (LBAGFFMFJLC == null || LBAGFFMFJLC.ANHADEMGJGE == null || kNHMBLKFIJM == null)
		{
			AGJGCDIDOIH = EDDBFAJMELK.Failed;
			return false;
		}
		BFALFNLKLDL = LBAGFFMFJLC;
		NCJNIAKGDKG = LBAGFFMFJLC.ANHADEMGJGE;
		try
		{
			MNBDFECCGCF(kNHMBLKFIJM.FAGBCCJCFDE);
			LPFOPHNIHNK(kNHMBLKFIJM.HFFEDMOKFMB);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} resource show failed: {1}", "[DarKovGuide]", arg));
		}
		AGJGCDIDOIH = EDDBFAJMELK.Finished;
		return true;
	}

	private JIEEGEKNFFP ANMJMGIKGLA(uint IHCHOJFOAAJ)
	{
		for (int i = 0; i < EPGBNJAPBAE.Count; i++)
		{
			if (!EPGBNJAPBAE.get_Item(i).KIFMLOPBLHI && EPGBNJAPBAE.get_Item(i).GGHLAMLOCNK.BJHIGAPDGBP == IHCHOJFOAAJ)
			{
				return EPGBNJAPBAE.get_Item(i);
			}
		}
		return null;
	}

	private void FODOGHCHAEL(JIEEGEKNFFP EKPMIDOJEFC, float MDIJHOFAPFM)
	{
		RectTransform rectTransform = ((EKPMIDOJEFC.CKLKMJFIKBK != null) ? EKPMIDOJEFC.CKLKMJFIKBK.JLMICOGNMBA(MDIJHOFAPFM) : null);
		if (rectTransform == null)
		{
			if (EKPMIDOJEFC.DKMIIODDOMB != null && EKPMIDOJEFC.DKMIIODDOMB.enabled)
			{
				EKPMIDOJEFC.DKMIIODDOMB.enabled = false;
			}
			return;
		}
		if ((object)EKPMIDOJEFC.BPCBELDEAMC != rectTransform)
		{
			EKPMIDOJEFC.BPCBELDEAMC = rectTransform;
			EKPMIDOJEFC.IFBCCNLBBAM = OCGOEMMKCBE(rectTransform.GetComponentInParent<Canvas>());
		}
		Vector2 hOCCILHDMBC = RectTransformUtility.WorldToScreenPoint(EKPMIDOJEFC.IFBCCNLBBAM, rectTransform.TransformPoint(rectTransform.rect.center));
		if (CEADFADHPOL(hOCCILHDMBC, out var AMKCLACEABL))
		{
			EKPMIDOJEFC.BLDNPLGLNHE.anchoredPosition = AMKCLACEABL;
			if (EKPMIDOJEFC.DKMIIODDOMB != null && !EKPMIDOJEFC.DKMIIODDOMB.enabled)
			{
				EKPMIDOJEFC.DKMIIODDOMB.enabled = true;
			}
		}
	}

	private void IBDKNJGLLEO(JIEEGEKNFFP EKPMIDOJEFC, float MDIJHOFAPFM)
	{
		if (EKPMIDOJEFC.EMNEPDNALGE == null)
		{
			return;
		}
		if (EKPMIDOJEFC.PLFJOECKCLL)
		{
			float num = EKPMIDOJEFC.GGHLAMLOCNK.HBBGDJJBCPH;
			float num2 = ((num > 0f) ? (EKPMIDOJEFC.EMNEPDNALGE.alpha - MDIJHOFAPFM / num) : 0f);
			if (num2 <= 0f)
			{
				LNFFJAEMNND(EKPMIDOJEFC);
				EKPMIDOJEFC.KIFMLOPBLHI = true;
			}
			else
			{
				EKPMIDOJEFC.EMNEPDNALGE.alpha = num2;
			}
		}
		else if (EKPMIDOJEFC.EMNEPDNALGE.alpha < 1f)
		{
			float num3 = EKPMIDOJEFC.GGHLAMLOCNK.COLIKCCFHME;
			EKPMIDOJEFC.EMNEPDNALGE.alpha = ((num3 > 0f) ? Mathf.Min(1f, EKPMIDOJEFC.EMNEPDNALGE.alpha + MDIJHOFAPFM / num3) : 1f);
		}
	}

	public void BNMIMODLHDJ()
	{
		for (int i = 0; i < EPGBNJAPBAE.Count; i++)
		{
			LNFFJAEMNND(EPGBNJAPBAE.get_Item(i));
		}
		EPGBNJAPBAE.Clear();
		if (JKGCGJEILDL != null)
		{
			UnityEngine.Object.Destroy(JKGCGJEILDL.gameObject);
			JKGCGJEILDL = null;
		}
		GMAIFLJEGAP = null;
		NCJNIAKGDKG = null;
		BFALFNLKLDL = null;
		AGJGCDIDOIH = EDDBFAJMELK.Idle;
	}
}
