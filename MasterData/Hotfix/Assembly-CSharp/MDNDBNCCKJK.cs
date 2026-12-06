using UnityEngine;
using UnityEngine.UI;

public sealed class MDNDBNCCKJK
{
	private readonly RectTransform JKGCGJEILDL;

	private readonly RectTransform JPNIDHBPECO;

	private readonly RectTransform OCBDJONJEID;

	private readonly RectTransform IDMCHCMPCJL;

	private readonly Image IKGIFCNPOJE;

	private readonly Text CIKKFBCNFEF;

	private readonly Canvas NCJNIAKGDKG;

	private static readonly int MOIFANCFMAF = Animator.StringToHash("FadeIn.FadeIn");

	private static readonly int PMGCBOFDBPB = Animator.StringToHash("FadeIn.FadeOut");

	private static readonly int LEEHFINGAJK = Animator.StringToHash("FadeIn");

	private static readonly int HKDHPAFFEMK = Animator.StringToHash("FadeOut");

	private readonly Animator IOLNINABNNA;

	private bool MDHKHJMLLIM;

	private bool EOKGCPLLCMK;

	private bool DFHHHDHGNII;

	private bool FDLCNIIODPO;

	private GIJCMJPODCC NNPNJFBCFAM;

	private Sprite IHEFDMMKLGE;

	private string FCCNLEPIKPH;

	public void FJCKNDEFDKB(bool IDJOLHPECMD)
	{
		MDHKHJMLLIM = IDJOLHPECMD;
		EOKGCPLLCMK = false;
		FDLCNIIODPO = IDJOLHPECMD;
		if (!IDJOLHPECMD)
		{
			IHEFDMMKLGE = null;
			FCCNLEPIKPH = null;
			NNPNJFBCFAM = default;
		}
		JKGCGJEILDL?.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private bool FCEIKIENMAG()
	{
		if (IOLNINABNNA != null && IOLNINABNNA.isActiveAndEnabled && IOLNINABNNA.runtimeAnimatorController != null && IOLNINABNNA.HasState(0, MOIFANCFMAF))
		{
			return IOLNINABNNA.HasState(0, PMGCBOFDBPB);
		}
		return false;
	}

	private static T INLPAECDCGI<T>(Transform IIHMKDNGOAA, string LJOKKHADJFE) where T : Component
	{
		Transform transform = ((IIHMKDNGOAA != null) ? IIHMKDNGOAA.Find(LJOKKHADJFE) : null);
		if (!(transform != null))
		{
			return null;
		}
		return transform.GetComponent<T>();
	}

	private void GGDJNBLADFD(int DCNCKLOKFJM)
	{
		IOLNINABNNA.ResetTrigger(LEEHFINGAJK);
		IOLNINABNNA.ResetTrigger(HKDHPAFFEMK);
		IOLNINABNNA.Play(DCNCKLOKFJM, 0, 0f);
	}

	public float PGIEBDALOHF()
	{
		if (JKGCGJEILDL == null)
		{
			return 0f;
		}
		float num = ((NCJNIAKGDKG != null) ? Mathf.Max(0.01f, NCJNIAKGDKG.scaleFactor) : 1f);
		return Mathf.Max(JKGCGJEILDL.rect.width, JKGCGJEILDL.rect.height) * 0.5f * num;
	}

	public bool PMHDEDHNNHC(Vector2 HBNPAMGDNCB)
	{
		if (JKGCGJEILDL == null || JPNIDHBPECO == null)
		{
			return false;
		}
		Camera cam = ((NCJNIAKGDKG != null && NCJNIAKGDKG.renderMode != RenderMode.ScreenSpaceOverlay) ? NCJNIAKGDKG.worldCamera : null);
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(JPNIDHBPECO, HBNPAMGDNCB, cam, out var localPoint))
		{
			return false;
		}
		JKGCGJEILDL.anchoredPosition = localPoint;
		return true;
	}

	public void HABJMDCHKBK()
	{
		FDLCNIIODPO = false;
		MHIENOPLABE();
	}

	public void MLMOKDEEFJO(GIJCMJPODCC PJANIOEBMFA, Sprite IFECOKPIPNB, string MEEPBPJJGMN)
	{
		FDLCNIIODPO = true;
		NNPNJFBCFAM = PJANIOEBMFA;
		IHEFDMMKLGE = IFECOKPIPNB;
		FCCNLEPIKPH = MEEPBPJJGMN;
		MHIENOPLABE();
	}

	public MDNDBNCCKJK(Transform IIHMKDNGOAA, RectTransform BGNHEOPBHCD)
	{
		JKGCGJEILDL = (IIHMKDNGOAA as RectTransform) ?? IIHMKDNGOAA?.GetComponent<RectTransform>();
		JPNIDHBPECO = BGNHEOPBHCD ?? (JKGCGJEILDL?.parent as RectTransform);
		OCBDJONJEID = APIBJMFCLDJ(IIHMKDNGOAA, "GrpMark/Icon_ArrowAirection");
		IDMCHCMPCJL = APIBJMFCLDJ(IIHMKDNGOAA, "GrpMark/Trans_Light");
		IKGIFCNPOJE = INLPAECDCGI<Image>(IIHMKDNGOAA, "GrpMark/Icon_Mark1");
		CIKKFBCNFEF = INLPAECDCGI<Text>(IIHMKDNGOAA, "GrpNum/Text_Num");
		NCJNIAKGDKG = ((JKGCGJEILDL != null) ? JKGCGJEILDL.GetComponentInParent<Canvas>() : null);
		IOLNINABNNA = ((JKGCGJEILDL != null) ? JKGCGJEILDL.GetComponent<Animator>() : null);
		if (IOLNINABNNA != null)
		{
			IOLNINABNNA.updateMode = AnimatorUpdateMode.UnscaledTime;
		}
		CanvasGroup canvasGroup = ((JKGCGJEILDL != null) ? JKGCGJEILDL.GetComponent<CanvasGroup>() : null);
		if (canvasGroup != null)
		{
			canvasGroup.interactable = false;
			canvasGroup.blocksRaycasts = false;
		}
		RectTransform oCBDJONJEID = OCBDJONJEID;
		if ((object)oCBDJONJEID != null)
		{
			oCBDJONJEID.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		RectTransform iDMCHCMPCJL = IDMCHCMPCJL;
		if ((object)iDMCHCMPCJL != null)
		{
			iDMCHCMPCJL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
	}

	private void MHIENOPLABE()
	{
		if (JKGCGJEILDL == null)
		{
			return;
		}
		if (EOKGCPLLCMK)
		{
			if (FCEIKIENMAG())
			{
				AnimatorStateInfo currentAnimatorStateInfo = IOLNINABNNA.GetCurrentAnimatorStateInfo(0);
				if (currentAnimatorStateInfo.fullPathHash != PMGCBOFDBPB || currentAnimatorStateInfo.normalizedTime < 1f || IOLNINABNNA.IsInTransition(0))
				{
					return;
				}
			}
			EOKGCPLLCMK = false;
			MDHKHJMLLIM = false;
		}
		if (MDHKHJMLLIM && (!FDLCNIIODPO || DFHHHDHGNII != NNPNJFBCFAM.LNLBNEHOLHJ))
		{
			if (FCEIKIENMAG())
			{
				EOKGCPLLCMK = true;
				GGDJNBLADFD(PMGCBOFDBPB);
				return;
			}
			MDHKHJMLLIM = false;
		}
		if (!FDLCNIIODPO)
		{
			FJCKNDEFDKB(IDJOLHPECMD: false);
			return;
		}
		bool flag = !MDHKHJMLLIM;
		JKGCGJEILDL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		if (!PMHDEDHNNHC(NNPNJFBCFAM.EEPHENCNJJH))
		{
			FJCKNDEFDKB(IDJOLHPECMD: false);
			return;
		}
		DFHHHDHGNII = NNPNJFBCFAM.LNLBNEHOLHJ;
		NLIODEOLIOF(IHEFDMMKLGE, FCCNLEPIKPH);
		if (OCBDJONJEID != null)
		{
			OCBDJONJEID.gameObject.JMHGAPHAOEO(NNPNJFBCFAM.HLKBFNKBIAO);
			OCBDJONJEID.localRotation = Quaternion.Euler(0f, 0f, NNPNJFBCFAM.CDBJPPAJOBB);
		}
		MDHKHJMLLIM = true;
		if (flag && FCEIKIENMAG())
		{
			GGDJNBLADFD(MOIFANCFMAF);
		}
	}

	private static RectTransform APIBJMFCLDJ(Transform IIHMKDNGOAA, string LJOKKHADJFE)
	{
		Transform transform = ((IIHMKDNGOAA != null) ? IIHMKDNGOAA.Find(LJOKKHADJFE) : null);
		object obj = transform as RectTransform;
		if (obj == null)
		{
			if ((object)transform == null)
			{
				return null;
			}
			obj = transform.GetComponent<RectTransform>();
		}
		return (RectTransform)obj;
	}

	public void NLIODEOLIOF(Sprite IFECOKPIPNB, string MEEPBPJJGMN)
	{
		if (IKGIFCNPOJE != null)
		{
			IKGIFCNPOJE.sprite = IFECOKPIPNB;
			IKGIFCNPOJE.gameObject.JMHGAPHAOEO(IFECOKPIPNB != null);
		}
		if (CIKKFBCNFEF != null)
		{
			CIKKFBCNFEF.text = MEEPBPJJGMN ?? string.Empty;
		}
		RectTransform iDMCHCMPCJL = IDMCHCMPCJL;
		if ((object)iDMCHCMPCJL != null)
		{
			iDMCHCMPCJL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
	}
}
