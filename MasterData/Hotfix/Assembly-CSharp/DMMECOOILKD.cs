using DarKov.UI;

public sealed class DMMECOOILKD : OGCPIJPJHII, BOAMCAIFKJE
{
	private readonly NACICFNIJMH ONHKANOFLEO = new NACICFNIJMH("[DarKovGuide]");

	private uint NGBEEPBMILL;

	private bool MKLBOFHINLP;

	private EDDBFAJMELK AGJGCDIDOIH;

	public bool FECCJGGOLLC => true;

	public bool PLBOBPNMIIK => true;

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

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
		if (AGJGCDIDOIH == EDDBFAJMELK.Showing)
		{
			ONHKANOFLEO.OKLKJLAPMGP(MDIJHOFAPFM);
			if (ONHKANOFLEO.LFCDCINBILJ)
			{
				GHBMOGLGNPK();
			}
		}
	}

	private void MCBAIBBBBGA(bool GKKHOOBOOFO)
	{
		if (GKKHOOBOOFO != MKLBOFHINLP)
		{
			MKLBOFHINLP = GKKHOOBOOFO;
			if (GKKHOOBOOFO)
			{
				DarKovCursor.OCFCFLOIGBC(this, HKELMGOHKCH.UI);
			}
			else
			{
				DarKovCursor.DPFEIGDGFFM(this);
			}
		}
	}

	public bool FJCKNDEFDKB(PMIHJNFOGCN LBAGFFMFJLC, CNDEPAJMCDE FJOHFBDLKDH)
	{
		if (!(FJOHFBDLKDH is PFBEDMMIKKK { DMHCKOJOPNN: not 0u } pFBEDMMIKKK))
		{
			AGJGCDIDOIH = EDDBFAJMELK.Failed;
			return false;
		}
		if (!ONHKANOFLEO.PMEANKAEGJI(pFBEDMMIKKK.DMHCKOJOPNN, out var PGJKIKKCAPJ))
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} avg cue preflight failed id={1}", "[DarKovGuide]", pFBEDMMIKKK.DMHCKOJOPNN) + " err=" + PGJKIKKCAPJ + "(剧情解析不过,本步照常放行)");
			AGJGCDIDOIH = EDDBFAJMELK.Failed;
			return false;
		}
		NGBEEPBMILL = pFBEDMMIKKK.DMHCKOJOPNN;
		AGJGCDIDOIH = EDDBFAJMELK.Showing;
		MCBAIBBBBGA(GKKHOOBOOFO: true);
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide);
		ONHKANOFLEO.PADJHECFOCO(NGBEEPBMILL, LBAGFFMFJLC.GAOCGIAIMNH);
		if (ONHKANOFLEO.LFCDCINBILJ)
		{
			GHBMOGLGNPK();
		}
		return true;
	}

	public void BNMIMODLHDJ()
	{
		if (AGJGCDIDOIH == EDDBFAJMELK.Showing && ONHKANOFLEO.PKDGPAJBEAC)
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide);
		}
		ONHKANOFLEO.GCOIBHGFMOC();
		MCBAIBBBBGA(GKKHOOBOOFO: false);
		AGJGCDIDOIH = EDDBFAJMELK.Idle;
	}

	private void GHBMOGLGNPK()
	{
		MCBAIBBBBGA(GKKHOOBOOFO: false);
		if (ONHKANOFLEO.KMJFHKHIHJC == IHNJFIOKOIH.Error)
		{
			ICGIBJMKKJL.JDBICMFCDPD(string.Format("{0} avg cue failed id={1}", "[DarKovGuide]", NGBEEPBMILL) + " err=" + ONHKANOFLEO.JELGLMDOMKP + "(剧情没播成,本步照常放行)");
			AGJGCDIDOIH = EDDBFAJMELK.Failed;
		}
		else
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide);
			AGJGCDIDOIH = EDDBFAJMELK.Finished;
		}
	}
}
