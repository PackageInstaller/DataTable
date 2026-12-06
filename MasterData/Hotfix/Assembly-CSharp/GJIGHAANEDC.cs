using System;
using CommonFrameWork;
using GF.DarKov.Guide;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public sealed class GJIGHAANEDC : OGCPIJPJHII
{
	private readonly UnityAction EKDHFGPFOMF;

	private DarKovGuideCanvas NCJNIAKGDKG;

	private CIFENBBPDJJ OFEODGCDINA;

	private RectTransform JKGCGJEILDL;

	private Text CANLNAKPCAN;

	private Text PJGJNOKEFIO;

	private EDDBFAJMELK AGJGCDIDOIH;

	private float DKANPONMJKG;

	private float JOKLDLKLBHI;

	private bool GKOKELELNBM;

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

	public bool PCDHFGOPLKG => OFEODGCDINA != null;

	private void AJCEECIBNMD()
	{
		GameObject gameObject = null;
		if (OFEODGCDINA != null)
		{
			if (OFEODGCDINA.JPMDJNHLIAF != null)
			{
				OFEODGCDINA.JPMDJNHLIAF.onClick.RemoveListener(EKDHFGPFOMF);
			}
			gameObject = OFEODGCDINA.PIAGODDNFLK();
			OFEODGCDINA = null;
		}
		if (JKGCGJEILDL != null)
		{
			gameObject = JKGCGJEILDL.gameObject;
			JKGCGJEILDL = null;
		}
		CANLNAKPCAN = null;
		PJGJNOKEFIO = null;
		if (NCJNIAKGDKG != null)
		{
			NCJNIAKGDKG.FOBJCNDHLHH(this);
			if (gameObject != null)
			{
				NCJNIAKGDKG.ENKMJPOLGHA(gameObject);
				gameObject = null;
			}
		}
		if (gameObject != null)
		{
			UnityEngine.Object.Destroy(gameObject);
		}
		NCJNIAKGDKG = null;
	}

	private void CEPEEOHBLIK(NMGHKCGJHOH FJOHFBDLKDH)
	{
		string text = PDHLMMDNIAL(FJOHFBDLKDH);
		bool flag = !string.IsNullOrEmpty(text);
		if (OFEODGCDINA.FOLOIMILFNF != null)
		{
			OFEODGCDINA.FOLOIMILFNF.gameObject.SetActive(flag);
		}
		if (flag && !(OFEODGCDINA.FIDECDNDMFM == null))
		{
			Sprite sprite = null;
			try
			{
				sprite = APCFNMEIDEM.AFDBCCAENOM(text);
			}
			catch (Exception arg)
			{
				ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} avatar load failed name={1} err={2}", "[DarKovGuide]", text, arg));
			}
			OFEODGCDINA.FIDECDNDMFM.sprite = sprite;
			OFEODGCDINA.FIDECDNDMFM.enabled = sprite != null;
		}
	}

	private void COEKGEBHDMD(NMGHKCGJHOH FJOHFBDLKDH, string FCMKJABEDAA)
	{
		string text = FJOHFBDLKDH.GDOAHCCCLBN;
		CANLNAKPCAN.text = text ?? string.Empty;
		CANLNAKPCAN.gameObject.SetActive(!string.IsNullOrEmpty(text));
		PJGJNOKEFIO.text = FCMKJABEDAA;
	}

	private static string PDHLMMDNIAL(NMGHKCGJHOH FJOHFBDLKDH)
	{
		bool flag = Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Female;
		string text = (flag ? FJOHFBDLKDH.FOBAMNDJMAL : FJOHFBDLKDH.FJFJHNBDGDA);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		if (!flag)
		{
			return FJOHFBDLKDH.FOBAMNDJMAL;
		}
		return FJOHFBDLKDH.FJFJHNBDGDA;
	}

	private void BMMHOPGLOLO()
	{
		if ((OFEODGCDINA != null && OFEODGCDINA.AFFJPPPMDLD) || JKGCGJEILDL != null)
		{
			return;
		}
		CIFENBBPDJJ cIFENBBPDJJ = new CIFENBBPDJJ();
		if (cIFENBBPDJJ.LCDPGLOIAGK(NCJNIAKGDKG.NGKDJOAJPGD, GPIJIHNFMFL.DGFNHEKFACP))
		{
			OFEODGCDINA = cIFENBBPDJJ;
			if (OFEODGCDINA.JPMDJNHLIAF != null)
			{
				OFEODGCDINA.JPMDJNHLIAF.onClick.AddListener(EKDHFGPFOMF);
			}
		}
		else
		{
			cIFENBBPDJJ.FKBEHNIDJED();
			IAPDLBLAFNA();
		}
	}

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
		if (!(DKANPONMJKG <= 0f) && !GKOKELELNBM && AGJGCDIDOIH == EDDBFAJMELK.Finished)
		{
			JOKLDLKLBHI += MDIJHOFAPFM;
			if (!(JOKLDLKLBHI < DKANPONMJKG))
			{
				GKOKELELNBM = true;
				IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide);
				AJCEECIBNMD();
			}
		}
	}

	private void PBIKIAHCHJG()
	{
		GPIJIHNFMFL.FGEDLNOCGCM();
	}

	private void FHAMHHPJMPE(NMGHKCGJHOH FJOHFBDLKDH, string FCMKJABEDAA)
	{
		if (OFEODGCDINA.HJOJMEPFFPM != null)
		{
			OFEODGCDINA.HJOJMEPFFPM.text = FCMKJABEDAA;
		}
		string text = FJOHFBDLKDH.GDOAHCCCLBN;
		if (OFEODGCDINA.IDBHMFEEAAF != null)
		{
			OFEODGCDINA.IDBHMFEEAAF.text = text ?? string.Empty;
		}
		if (OFEODGCDINA.PHCPLBIGLIO != null)
		{
			OFEODGCDINA.PHCPLBIGLIO.gameObject.SetActive(!string.IsNullOrEmpty(text));
		}
		CEPEEOHBLIK(FJOHFBDLKDH);
		HJNOBEBNBDC(FJOHFBDLKDH.HOBPOADFJMG, FJOHFBDLKDH.LMJOECIGCGG);
	}

	private void OCGGENLDJMN(int EDKFLBJHOEB)
	{
		switch (EDKFLBJHOEB)
		{
		case 0:
			KEBCONEIJJI(OFEODGCDINA.FOLOIMILFNF, 92f);
			KEBCONEIJJI(OFEODGCDINA.PHCPLBIGLIO, 206f);
			break;
		case 2:
			KEBCONEIJJI(OFEODGCDINA.FOLOIMILFNF, 974f);
			KEBCONEIJJI(OFEODGCDINA.PHCPLBIGLIO, 702f);
			break;
		}
	}

	public void BNMIMODLHDJ()
	{
		AJCEECIBNMD();
		AGJGCDIDOIH = EDDBFAJMELK.Idle;
	}

	public GJIGHAANEDC()
	{
		EKDHFGPFOMF = PBIKIAHCHJG;
	}

	private void IAPDLBLAFNA()
	{
		if (!(JKGCGJEILDL != null))
		{
			JKGCGJEILDL = CNGIIHMCKKL.AFGIMAPGLEJ(NCJNIAKGDKG.NGKDJOAJPGD, "GrpDescribe");
			CNGIIHMCKKL.FENHPJDONND(JKGCGJEILDL, 0.28f);
			Image image = CNGIIHMCKKL.BPDAEFCNHNN(JKGCGJEILDL, "ImgBg", OBOAPHGIHHI: false);
			image.color = new Color(0f, 0f, 0f, 0.6f);
			CNGIIHMCKKL.CNKNDIFCNKF(image.rectTransform);
			RectTransform rectTransform = CNGIIHMCKKL.AFGIMAPGLEJ(JKGCGJEILDL, "Root");
			CNGIIHMCKKL.CNKNDIFCNKF(rectTransform);
			CNGIIHMCKKL.HHNFJCNFFPH(rectTransform, 48f);
			CANLNAKPCAN = CNGIIHMCKKL.PKDAKJPLAOJ(rectTransform, "Text_Name", 34, TextAnchor.UpperLeft);
			CANLNAKPCAN.rectTransform.anchorMin = new Vector2(0f, 1f);
			CANLNAKPCAN.rectTransform.anchorMax = new Vector2(1f, 1f);
			CANLNAKPCAN.rectTransform.pivot = new Vector2(0f, 1f);
			CANLNAKPCAN.rectTransform.anchoredPosition = Vector2.zero;
			CANLNAKPCAN.rectTransform.sizeDelta = new Vector2(0f, 47.6f);
			PJGJNOKEFIO = CNGIIHMCKKL.PKDAKJPLAOJ(rectTransform, "Text_Details", 30, TextAnchor.UpperLeft);
			CNGIIHMCKKL.CNKNDIFCNKF(PJGJNOKEFIO.rectTransform);
			PJGJNOKEFIO.rectTransform.offsetMax = new Vector2(0f, -54.4f);
			Text text = CNGIIHMCKKL.PKDAKJPLAOJ(rectTransform, "NextScreen", 22, TextAnchor.LowerRight);
			CNGIIHMCKKL.CNKNDIFCNKF(text.rectTransform);
			text.text = "点击继续";
		}
	}

	private static string PHKJAHIJIFJ(NMGHKCGJHOH FJOHFBDLKDH)
	{
		if (FJOHFBDLKDH.MOMEFAKPFBL > 0 && HOMJKCMHFCE.IIJOLHNKJPO(FJOHFBDLKDH.MOMEFAKPFBL, out var PLDNADKNAIA))
		{
			return PLDNADKNAIA;
		}
		return BJPEHEHHEIP(FJOHFBDLKDH);
	}

	private static string BJPEHEHHEIP(NMGHKCGJHOH FJOHFBDLKDH)
	{
		bool flag = Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Female;
		string text = (flag ? FJOHFBDLKDH.MGPAHGGLNIK : FJOHFBDLKDH.BMNDAMFPHHE);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		string text2 = (flag ? FJOHFBDLKDH.BMNDAMFPHHE : FJOHFBDLKDH.MGPAHGGLNIK);
		if (!string.IsNullOrEmpty(text2))
		{
			return text2;
		}
		return string.Empty;
	}

	public bool FJCKNDEFDKB(PMIHJNFOGCN LBAGFFMFJLC, CNDEPAJMCDE FJOHFBDLKDH)
	{
		NMGHKCGJHOH nMGHKCGJHOH = FJOHFBDLKDH as NMGHKCGJHOH;
		if (LBAGFFMFJLC == null || LBAGFFMFJLC.ANHADEMGJGE == null || nMGHKCGJHOH == null)
		{
			AGJGCDIDOIH = EDDBFAJMELK.Failed;
			return false;
		}
		NCJNIAKGDKG = LBAGFFMFJLC.ANHADEMGJGE;
		NCJNIAKGDKG.FPNPPHIPMGF(ECACABAAFDJ: true);
		DKANPONMJKG = nMGHKCGJHOH.LDFPBKEOBLJ;
		JOKLDLKLBHI = 0f;
		GKOKELELNBM = false;
		NCJNIAKGDKG.LFAJHPMOEAG(this, nMGHKCGJHOH.AOFFDCCIJDM ? nMGHKCGJHOH.EHNHDMMIPKP : 0.6f);
		BMMHOPGLOLO();
		string fCMKJABEDAA = PHKJAHIJIFJ(nMGHKCGJHOH);
		if (OFEODGCDINA != null)
		{
			bool kJJHANHNNLG = GPIJIHNFMFL.DGFNHEKFACP;
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide);
			OFEODGCDINA.FPMHIPCAFID(kJJHANHNNLG);
			FHAMHHPJMPE(nMGHKCGJHOH, fCMKJABEDAA);
		}
		else
		{
			COEKGEBHDMD(nMGHKCGJHOH, fCMKJABEDAA);
		}
		AGJGCDIDOIH = EDDBFAJMELK.Finished;
		return true;
	}

	private static void KEBCONEIJJI(RectTransform ODKMBEEDKME, float MDLJCPCEJCM)
	{
		if (!(ODKMBEEDKME == null))
		{
			ODKMBEEDKME.anchoredPosition = new Vector2(MDLJCPCEJCM, 0f);
		}
	}

	private void HJNOBEBNBDC(int BFJLIJLCNDM, Vector2 MKEMAJFGGCH)
	{
		RectTransform rectTransform = OFEODGCDINA.MOAOKKHEJPD;
		if (!(rectTransform == null) && BFJLIJLCNDM >= 1 && BFJLIJLCNDM <= 9)
		{
			int num = (BFJLIJLCNDM - 1) % 3;
			int num2 = (BFJLIJLCNDM - 1) / 3;
			Vector2 anchorMax = (rectTransform.anchorMin = new Vector2(0.5f * (float)num, 0.5f * (float)num2));
			rectTransform.anchorMax = anchorMax;
			if (BFJLIJLCNDM == 2 && MKEMAJFGGCH == Vector2.zero)
			{
				rectTransform.anchoredPosition = new Vector2(-380f, 50f);
			}
			else
			{
				rectTransform.anchoredPosition = MKEMAJFGGCH;
			}
			OCGGENLDJMN(num);
		}
	}
}
