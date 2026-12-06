using UnityEngine;

public sealed class GBLGKCLMOEK : OGCPIJPJHII
{
	private readonly OCFIBOPBMCG PMCINMLJINB = new OCFIBOPBMCG();

	private RectTransform JKGCGJEILDL;

	private Transform GKALHOKINIG;

	private Transform JOPBGNNICOI;

	private Transform ILKJMGLLLAJ;

	private bool HHGCGLIGGDE;

	private bool LJEKFGBFABE;

	private Quaternion JAJKFCAADMC;

	private float KLKFDOIGEPM;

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

	public void BNMIMODLHDJ()
	{
		ODBBJHEMLLC();
		PMCINMLJINB.GGMBBFPLMHH();
		AGJGCDIDOIH = EDDBFAJMELK.Idle;
	}

	public bool FJCKNDEFDKB(PMIHJNFOGCN LBAGFFMFJLC, CNDEPAJMCDE FJOHFBDLKDH)
	{
		BNMIMODLHDJ();
		IFIENEKGPMG iFIENEKGPMG = FJOHFBDLKDH as IFIENEKGPMG;
		if (LBAGFFMFJLC == null || iFIENEKGPMG == null || float.IsNaN(iFIENEKGPMG.IONGNCKDGBP) || float.IsInfinity(iFIENEKGPMG.IONGNCKDGBP))
		{
			AGJGCDIDOIH = EDDBFAJMELK.Failed;
			return false;
		}
		KLKFDOIGEPM = iFIENEKGPMG.IONGNCKDGBP;
		PMCINMLJINB.KIOJCEMKLMO(LECJFHMHIPM.MoveStick);
		PMCINMLJINB.ALEHMCKKKPN = true;
		AGJGCDIDOIH = EDDBFAJMELK.Finished;
		OKLKJLAPMGP(0f);
		return true;
	}

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
		if (AGJGCDIDOIH != EDDBFAJMELK.Finished)
		{
			return;
		}
		RectTransform rectTransform = PMCINMLJINB.JLMICOGNMBA(MDIJHOFAPFM);
		if (JKGCGJEILDL == rectTransform)
		{
			return;
		}
		ODBBJHEMLLC();
		JKGCGJEILDL = rectTransform;
		if (!(JKGCGJEILDL == null))
		{
			Transform transform = JKGCGJEILDL.Find("BtnMove");
			Transform transform2 = JKGCGJEILDL.Find("MoveGuide");
			Transform transform3 = ((transform2 != null) ? transform2.Find("Root/GrpArea") : null);
			if (transform == null || transform2 == null || transform3 == null)
			{
				ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] move stick hint nodes missing root=" + JKGCGJEILDL.name);
				return;
			}
			GKALHOKINIG = transform;
			JOPBGNNICOI = transform2;
			ILKJMGLLLAJ = transform3;
			HHGCGLIGGDE = GKALHOKINIG.gameObject.activeSelf;
			LJEKFGBFABE = JOPBGNNICOI.gameObject.activeSelf;
			JAJKFCAADMC = ILKJMGLLLAJ.localRotation;
			ILKJMGLLLAJ.localRotation = Quaternion.Euler(0f, 0f, KLKFDOIGEPM);
			GKALHOKINIG.gameObject.SetActive(value: false);
			JOPBGNNICOI.gameObject.SetActive(value: true);
		}
	}

	private void ODBBJHEMLLC()
	{
		if (ILKJMGLLLAJ != null)
		{
			ILKJMGLLLAJ.localRotation = JAJKFCAADMC;
		}
		if (JOPBGNNICOI != null)
		{
			JOPBGNNICOI.gameObject.SetActive(LJEKFGBFABE);
		}
		if (GKALHOKINIG != null)
		{
			GKALHOKINIG.gameObject.SetActive(HHGCGLIGGDE);
		}
		JKGCGJEILDL = null;
		GKALHOKINIG = null;
		JOPBGNNICOI = null;
		ILKJMGLLLAJ = null;
	}
}
