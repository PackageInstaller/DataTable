using GF.DarKov.Guide;
using UnityEngine;
using UnityEngine.UI;

public sealed class NCLLAEIPADJ : OGCPIJPJHII
{
	private DarKovGuideCanvas NCJNIAKGDKG;

	private RectTransform JKGCGJEILDL;

	private Text HKALECDKCIC;

	private float FNPFBMCAIHG;

	private float APMIMDDJENN;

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

	public NCLLAEIPADJ()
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

	private static string PHKJAHIJIFJ(CEGEECEJBAA FJOHFBDLKDH)
	{
		if (FJOHFBDLKDH.MOMEFAKPFBL > 0 && HOMJKCMHFCE.IIJOLHNKJPO(FJOHFBDLKDH.MOMEFAKPFBL, out var PLDNADKNAIA))
		{
			return PLDNADKNAIA;
		}
		return FJOHFBDLKDH.BMNDAMFPHHE;
	}

	private void LFOFMFNJGGH()
	{
		if (JKGCGJEILDL != null)
		{
			Object.Destroy(JKGCGJEILDL.gameObject);
			JKGCGJEILDL = null;
		}
		HKALECDKCIC = null;
	}

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
		if (AGJGCDIDOIH == EDDBFAJMELK.Showing)
		{
			APMIMDDJENN += MDIJHOFAPFM;
			if (!(APMIMDDJENN < FNPFBMCAIHG))
			{
				LFOFMFNJGGH();
				AGJGCDIDOIH = EDDBFAJMELK.Finished;
			}
		}
	}

	private void BMMHOPGLOLO()
	{
		if (!(JKGCGJEILDL != null))
		{
			JKGCGJEILDL = CNGIIHMCKKL.AFGIMAPGLEJ(NCJNIAKGDKG.NGKDJOAJPGD, "GrpDescribe");
			Vector2 vector = new Vector2(0.5f, 0.72f);
			JKGCGJEILDL.anchorMin = vector;
			JKGCGJEILDL.anchorMax = vector;
			JKGCGJEILDL.pivot = new Vector2(0.5f, 0.5f);
			JKGCGJEILDL.anchoredPosition = Vector2.zero;
			JKGCGJEILDL.sizeDelta = new Vector2(760f, 76f);
			Image image = CNGIIHMCKKL.BPDAEFCNHNN(JKGCGJEILDL, "ImgBg", OBOAPHGIHHI: false);
			image.color = new Color(0f, 0f, 0f, 0.6f);
			CNGIIHMCKKL.CNKNDIFCNKF(image.rectTransform);
			HKALECDKCIC = CNGIIHMCKKL.PKDAKJPLAOJ(JKGCGJEILDL, "Text_Details", 26, TextAnchor.MiddleCenter);
			CNGIIHMCKKL.CNKNDIFCNKF(HKALECDKCIC.rectTransform);
			CNGIIHMCKKL.HHNFJCNFFPH(HKALECDKCIC.rectTransform, 16f);
		}
	}

	public void BNMIMODLHDJ()
	{
		LFOFMFNJGGH();
		NCJNIAKGDKG = null;
		AGJGCDIDOIH = EDDBFAJMELK.Idle;
	}

	public bool FJCKNDEFDKB(PMIHJNFOGCN LBAGFFMFJLC, CNDEPAJMCDE FJOHFBDLKDH)
	{
		CEGEECEJBAA cEGEECEJBAA = FJOHFBDLKDH as CEGEECEJBAA;
		if (LBAGFFMFJLC == null || LBAGFFMFJLC.ANHADEMGJGE == null || cEGEECEJBAA == null)
		{
			AGJGCDIDOIH = EDDBFAJMELK.Failed;
			return false;
		}
		string text = PHKJAHIJIFJ(cEGEECEJBAA);
		if (string.IsNullOrEmpty(text))
		{
			AGJGCDIDOIH = EDDBFAJMELK.Failed;
			return false;
		}
		NCJNIAKGDKG = LBAGFFMFJLC.ANHADEMGJGE;
		NCJNIAKGDKG.FPNPPHIPMGF(ECACABAAFDJ: true);
		BMMHOPGLOLO();
		HKALECDKCIC.text = text;
		FNPFBMCAIHG = cEGEECEJBAA.KMFCLAKKFKB;
		APMIMDDJENN = 0f;
		AGJGCDIDOIH = ((FNPFBMCAIHG > 0f) ? EDDBFAJMELK.Showing : EDDBFAJMELK.Finished);
		return true;
	}
}
