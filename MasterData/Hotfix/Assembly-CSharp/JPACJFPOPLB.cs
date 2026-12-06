using UnityEngine;

public sealed class JPACJFPOPLB : OGCPIJPJHII
{
	private static readonly object MBJIONPLLMO = new object();

	private ONNIAJEKIOP HJDPACDMPPP;

	private Vector3 MOAOKAFACHJ;

	private Vector3 PHKPCLCBDEL;

	private float POOMPAEPAMF;

	private bool MDBOMGHCFMF;

	private EDDBFAJMELK AGJGCDIDOIH;

	public bool FECCJGGOLLC => true;

	public bool PLBOBPNMIIK => true;

	public EDDBFAJMELK BFNMHCFDELN => AGJGCDIDOIH;

	private void JCOJEOOFMAO()
	{
		if (MDBOMGHCFMF)
		{
			MDBOMGHCFMF = false;
			KKEOKEBKONI.JCOJEOOFMAO(MBJIONPLLMO);
		}
	}

	public bool FJCKNDEFDKB(PMIHJNFOGCN LBAGFFMFJLC, CNDEPAJMCDE FJOHFBDLKDH)
	{
		if (!(FJOHFBDLKDH is BIPGGHKPDIL bIPGGHKPDIL))
		{
			AGJGCDIDOIH = EDDBFAJMELK.Failed;
			return false;
		}
		NOIBENINIII nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		if (nOIBENINIII == null || nOIBENINIII.PCEENLDJAOB)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarKovGuide] actor move no master control unit");
			AGJGCDIDOIH = EDDBFAJMELK.Finished;
			return false;
		}
		Vector3 vector = bIPGGHKPDIL.CKODOHIKMIF;
		CLGJBPHIDFJ EGDBNFCGDDA = CLGJBPHIDFJ.EPBGECLOGCC();
		EGDBNFCGDDA.JPIHHAFHJIN = 0.1f;
		if (bIPGGHKPDIL.EGGNJHAPOBA > 0f)
		{
			EGDBNFCGDDA.MKLMLMEMDEG = bIPGGHKPDIL.EGGNJHAPOBA;
		}
		HJDPACDMPPP = new ONNIAJEKIOP(nOIBENINIII, in EGDBNFCGDDA);
		if (!HJDPACDMPPP.Start(vector))
		{
			ICGIBJMKKJL.JDBICMFCDPD(string.Format("{0} actor move rejected goal={1}", "[DarKovGuide]", vector) + " reason=" + HJDPACDMPPP.EHJKLDLPGOC + "(自动移动令牌被占,本步不等待)");
			HJDPACDMPPP = null;
			AGJGCDIDOIH = EDDBFAJMELK.Finished;
			return false;
		}
		KKEOKEBKONI.LPIICKOJHBH(MBJIONPLLMO);
		MDBOMGHCFMF = true;
		MOAOKAFACHJ = vector;
		PHKPCLCBDEL = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI;
		POOMPAEPAMF = 0f;
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide);
		AGJGCDIDOIH = EDDBFAJMELK.Showing;
		return true;
	}

	public JPACJFPOPLB()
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

	public void BNMIMODLHDJ()
	{
		if (HJDPACDMPPP != null)
		{
			HJDPACDMPPP.OFCHJEBIIKP();
			HJDPACDMPPP = null;
		}
		JCOJEOOFMAO();
		AGJGCDIDOIH = EDDBFAJMELK.Idle;
	}

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
		if (AGJGCDIDOIH != EDDBFAJMELK.Showing || HJDPACDMPPP == null)
		{
			return;
		}
		POOMPAEPAMF += Time.deltaTime;
		IACFAEMGIAP iACFAEMGIAP = HJDPACDMPPP.OKLKJLAPMGP(Time.deltaTime);
		if (iACFAEMGIAP != IACFAEMGIAP.Running && iACFAEMGIAP != IACFAEMGIAP.Suspended)
		{
			Vector3 vector = (PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL)?.COAJIAIFHLN.NNIKPDKALCI ?? PHKPCLCBDEL;
			string text = $" goal={MOAOKAFACHJ} moved={Vector3.Distance(PHKPCLCBDEL, vector):F2}" + $" left={Vector3.Distance(vector, MOAOKAFACHJ):F2} elapsed={POOMPAEPAMF:F2}s" + " reason=" + HJDPACDMPPP.EHJKLDLPGOC;
			if (iACFAEMGIAP == IACFAEMGIAP.Failed)
			{
				ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] actor move failed" + text + "(走不到,本步照常放行)");
			}
			else
			{
				IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide);
			}
			JCOJEOOFMAO();
			HJDPACDMPPP = null;
			AGJGCDIDOIH = EDDBFAJMELK.Finished;
		}
	}
}
