using System;
using GF.DarKov.Guide;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public sealed class GJPAKEDJCNC : OGCPIJPJHII, BOAMCAIFKJE
{
	private readonly BNFNAFPNNOK PJDFOMIIDJM;

	private readonly Action GPIPHCCKPAL;

	private readonly Action NNFGHGJIFPI;

	private readonly UnityAction GPABFAMNBKO;

	private readonly UnityAction IHADEHBBJHD;

	private readonly UnityAction AMBOJCJJEOL;

	private readonly BLONIPGIDKA OFEODGCDINA = new BLONIPGIDKA();

	private DarKovGuideCanvas NCJNIAKGDKG;

	private GJPJLHKCKFK[] NKDOGPEDDLI;

	private int OCHHKJBMCHD;

	private EDDBFAJMELK AGJGCDIDOIH;

	public bool FECCJGGOLLC => true;

	public bool PLBOBPNMIIK
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public EDDBFAJMELK BFNMHCFDELN => AGJGCDIDOIH;

	public float NEHFDPJHGJF
	{
		get
		{
			/*Error: stloc 48 (out-of-bounds)*/;
			if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0004: Read out of bounds.*/;
		}
	}

	public int LEFFCBEKPHF => OCHHKJBMCHD;

	public int PEDJCKJMPHJ
	{
		get
		{
			if (NKDOGPEDDLI == null)
			{
				return 0;
			}
			return NKDOGPEDDLI.Length;
		}
	}

	public GJPAKEDJCNC(BNFNAFPNNOK EEAPANEFIJB)
	{
		PJDFOMIIDJM = EEAPANEFIJB;
		GPIPHCCKPAL = LFOBCGNGCPB;
		NNFGHGJIFPI = FBHOLFBOBKB;
		GPABFAMNBKO = GHIGIPFOCGM;
		IHADEHBBJHD = MNMAHLEDPPE;
		AMBOJCJJEOL = IJDFLGMBJDE;
	}

	public bool FJCKNDEFDKB(PMIHJNFOGCN LBAGFFMFJLC, CNDEPAJMCDE FJOHFBDLKDH)
	{
		BNMIMODLHDJ();
		KLODAIDCOGJ kLODAIDCOGJ = FJOHFBDLKDH as KLODAIDCOGJ;
		if (LBAGFFMFJLC == null || LBAGFFMFJLC.ANHADEMGJGE == null || kLODAIDCOGJ == null || kLODAIDCOGJ.NAOOIJHOLAF == null || kLODAIDCOGJ.NAOOIJHOLAF.Length == 0)
		{
			AGJGCDIDOIH = EDDBFAJMELK.Failed;
			return false;
		}
		NCJNIAKGDKG = LBAGFFMFJLC.ANHADEMGJGE;
		NCJNIAKGDKG.FPNPPHIPMGF(ECACABAAFDJ: true);
		if (!OFEODGCDINA.LCDPGLOIAGK(NCJNIAKGDKG.NGKDJOAJPGD, kLODAIDCOGJ.NAOOIJHOLAF.Length, NNFGHGJIFPI))
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} album skin build failed pages={1}", "[DarKovGuide]", kLODAIDCOGJ.NAOOIJHOLAF.Length));
			NCJNIAKGDKG = null;
			AGJGCDIDOIH = EDDBFAJMELK.Failed;
			return false;
		}
		NCJNIAKGDKG.LFAJHPMOEAG(this, 0.6f);
		NKDOGPEDDLI = kLODAIDCOGJ.NAOOIJHOLAF;
		OCHHKJBMCHD = 0;
		JOPOBCPDHCB(OFEODGCDINA.OGGJCIOFPHK, GPABFAMNBKO);
		JOPOBCPDHCB(OFEODGCDINA.BNFCFLKDEGN, IHADEHBBJHD);
		JOPOBCPDHCB(OFEODGCDINA.LAJIBPFOJIJ, AMBOJCJJEOL);
		DOPHOEDGKEC();
		NCJNIAKGDKG.KFEHMMKEJLO(GPIPHCCKPAL);
		AGJGCDIDOIH = EDDBFAJMELK.Showing;
		try
		{
			PJDFOMIIDJM?.KNENHEMPCIB(this);
		}
		catch
		{
			BNMIMODLHDJ();
			throw;
		}
		return true;
	}

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
	}

	public void BNMIMODLHDJ()
	{
		PJDFOMIIDJM?.GCOIBHGFMOC(this);
		if (NCJNIAKGDKG != null)
		{
			NCJNIAKGDKG.AMBEJMCOPND(GPIPHCCKPAL);
		}
		OFEODGCDINA.FKBEHNIDJED();
		NKDOGPEDDLI = null;
		OCHHKJBMCHD = 0;
		if (NCJNIAKGDKG != null)
		{
			NCJNIAKGDKG.FOBJCNDHLHH(this);
		}
		NCJNIAKGDKG = null;
		AGJGCDIDOIH = EDDBFAJMELK.Idle;
	}

	private void DOPHOEDGKEC()
	{
		GJPJLHKCKFK gJPJLHKCKFK = NKDOGPEDDLI[OCHHKJBMCHD];
		Sprite iFECOKPIPNB = ((gJPJLHKCKFK != null) ? PMBJEFKHNDH(gJPJLHKCKFK.EDILFLBBNEL) : null);
		OFEODGCDINA.HCAPFIKDBGJ(OCHHKJBMCHD, NKDOGPEDDLI.Length, gJPJLHKCKFK, iFECOKPIPNB);
	}

	private void LFOBCGNGCPB()
	{
		if (NKDOGPEDDLI == null || AGJGCDIDOIH != EDDBFAJMELK.Showing)
		{
			return;
		}
		if (OCHHKJBMCHD >= NKDOGPEDDLI.Length - 1)
		{
			AGJGCDIDOIH = EDDBFAJMELK.Finished;
			PJDFOMIIDJM?.GCOIBHGFMOC(this);
			return;
		}
		OCHHKJBMCHD++;
		DOPHOEDGKEC();
		if (NCJNIAKGDKG != null)
		{
			NCJNIAKGDKG.KKJIBDODCOB();
		}
	}

	private void GHIGIPFOCGM()
	{
		if (NKDOGPEDDLI != null && AGJGCDIDOIH == EDDBFAJMELK.Showing && OCHHKJBMCHD > 0)
		{
			OCHHKJBMCHD--;
			DOPHOEDGKEC();
		}
	}

	internal static string DGNIDMDJOOO(string NKPEIJLBAJN)
	{
		if (string.IsNullOrEmpty(NKPEIJLBAJN))
		{
			return null;
		}
		if (NKPEIJLBAJN.StartsWith("Assets/", StringComparison.Ordinal))
		{
			return NKPEIJLBAJN;
		}
		return "Assets/_UI/" + NKPEIJLBAJN;
	}

	private void MNMAHLEDPPE()
	{
		if (NKDOGPEDDLI != null && AGJGCDIDOIH == EDDBFAJMELK.Showing && OCHHKJBMCHD < NKDOGPEDDLI.Length - 1)
		{
			OCHHKJBMCHD++;
			DOPHOEDGKEC();
		}
	}

	private void FBHOLFBOBKB()
	{
		if (NKDOGPEDDLI != null && AGJGCDIDOIH == EDDBFAJMELK.Showing && NCJNIAKGDKG != null)
		{
			NCJNIAKGDKG.MBFNDPEFDLD();
		}
	}

	private static Sprite PMBJEFKHNDH(string NKPEIJLBAJN)
	{
		string text = DGNIDMDJOOO(NKPEIJLBAJN);
		if (text == null)
		{
			return null;
		}
		try
		{
			return PBBDCHLHEGL.EOOJPPCBNLE<Sprite>(text);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} album page load failed path={1} err={2}", "[DarKovGuide]", text, arg));
			return null;
		}
	}

	private void IJDFLGMBJDE()
	{
		if (NKDOGPEDDLI != null && OCHHKJBMCHD >= NKDOGPEDDLI.Length - 1)
		{
			FBHOLFBOBKB();
		}
	}

	private static void JOPOBCPDHCB(Button IGFOELMFLOP, UnityAction EKKHGACDHMG)
	{
		if (IGFOELMFLOP != null)
		{
			IGFOELMFLOP.onClick.AddListener(EKKHGACDHMG);
		}
	}
}
