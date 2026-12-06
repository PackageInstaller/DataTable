using UnityEngine;

public sealed class BPAEIPJEBHG : OGCPIJPJHII
{
	private const float IINOJHJJMLB = 10f;

	private const float LNHJFBPGKNH = 3f;

	private COAILNHLMOA CDMJIOCPNGE;

	private NCLDPPBFPJH GLCPHAIKIEP;

	private Vector3 EGOIEJMOLJG;

	private Vector3 OPLDGHJFHJA;

	private float PMGGMMPCOPJ;

	private float GPKENMOCLLG;

	private float DCBLFDOEMPP;

	private float POOMPAEPAMF;

	private bool ILKBJOILFNA;

	private bool IEPMPLPFHJG;

	private EDDBFAJMELK AGJGCDIDOIH;

	public bool FECCJGGOLLC => true;

	public bool PLBOBPNMIIK => true;

	public EDDBFAJMELK BFNMHCFDELN => AGJGCDIDOIH;

	public bool FJCKNDEFDKB(PMIHJNFOGCN LBAGFFMFJLC, CNDEPAJMCDE FJOHFBDLKDH)
	{
		if (!(FJOHFBDLKDH is LINFIIEGEFD lINFIIEGEFD))
		{
			AGJGCDIDOIH = EDDBFAJMELK.Failed;
			return false;
		}
		NOIBENINIII nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		if (nOIBENINIII == null || nOIBENINIII.PCEENLDJAOB)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarKovGuide] actor turn no master control unit");
			AGJGCDIDOIH = EDDBFAJMELK.Finished;
			return false;
		}
		CDMJIOCPNGE = nOIBENINIII.AAPDEIGHAPB;
		if (CDMJIOCPNGE == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarKovGuide] actor turn comp missing(主控没挂精准转组件,查 CharacterStrategy 的装配)");
			AGJGCDIDOIH = EDDBFAJMELK.Finished;
			return false;
		}
		GLCPHAIKIEP = nOIBENINIII.OONPPDDLLNL;
		GEGBEOJGOOD gEGBEOJGOOD = nOIBENINIII.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Client);
		Vector3 vector = gEGBEOJGOOD.KJHBGFCCFCE;
		vector.y = 0f;
		if (vector.sqrMagnitude < 0.0001f)
		{
			vector = Vector3.forward;
		}
		vector.Normalize();
		Vector3 vector2;
		if (lINFIIEGEFD.HDLGFNKFKNA)
		{
			vector2 = lINFIIEGEFD.CKODOHIKMIF - gEGBEOJGOOD.NNIKPDKALCI;
			vector2.y = 0f;
			if (vector2.sqrMagnitude < 0.0001f)
			{
				IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide);
				AGJGCDIDOIH = EDDBFAJMELK.Finished;
				return true;
			}
			vector2.Normalize();
		}
		else
		{
			vector2 = Quaternion.Euler(0f, lINFIIEGEFD.GIPPKKLFPLN, 0f) * vector;
		}
		EGOIEJMOLJG = gEGBEOJGOOD.NNIKPDKALCI + vector2 * 10f;
		CDMJIOCPNGE.NBDKKFDCFAP();
		GPKENMOCLLG = ((lINFIIEGEFD.EGGNJHAPOBA > 0f) ? lINFIIEGEFD.EGGNJHAPOBA : 3f);
		DCBLFDOEMPP = GPKENMOCLLG;
		POOMPAEPAMF = 0f;
		OPLDGHJFHJA = vector;
		PMGGMMPCOPJ = (lINFIIEGEFD.HDLGFNKFKNA ? Vector3.SignedAngle(vector, vector2, Vector3.up) : lINFIIEGEFD.GIPPKKLFPLN);
		ILKBJOILFNA = false;
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide);
		AGJGCDIDOIH = EDDBFAJMELK.Showing;
		return true;
	}

	public BPAEIPJEBHG()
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

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
		GLCPHAIKIEP?.MPJNAMEADEC();
		if (AGJGCDIDOIH != EDDBFAJMELK.Showing || CDMJIOCPNGE == null)
		{
			return;
		}
		DCBLFDOEMPP -= MDIJHOFAPFM;
		POOMPAEPAMF += MDIJHOFAPFM;
		if (!ILKBJOILFNA)
		{
			CDMJIOCPNGE.CMEHAGHHBEE(EGOIEJMOLJG);
			ILKBJOILFNA = CDMJIOCPNGE.PMKEJAGAGAG;
			if (ILKBJOILFNA)
			{
				IEPMPLPFHJG = true;
				IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide);
			}
			else if (!(DCBLFDOEMPP > 0f))
			{
				ICGIBJMKKJL.JDBICMFCDPD(string.Format("{0} actor turn not accepted request={1:F1}deg", "[DarKovGuide]", PMGGMMPCOPJ) + $" target={EGOIEJMOLJG} waited={POOMPAEPAMF:F2}s" + $" stalled={CDMJIOCPNGE.OJICPHLICCN}(时限内没能起段,本步照常放行)");
				HJHNNCMCBGH(JNLBOCDHMEB: false);
			}
		}
		else if (!CDMJIOCPNGE.PMKEJAGAGAG || !(DCBLFDOEMPP > 0f))
		{
			HJHNNCMCBGH(JNLBOCDHMEB: true);
		}
	}

	private float BAHFGKCOJNO()
	{
		NOIBENINIII nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		if (nOIBENINIII == null)
		{
			return 0f;
		}
		Vector3 to = nOIBENINIII.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Client).KJHBGFCCFCE;
		to.y = 0f;
		if (to.sqrMagnitude < 0.0001f || OPLDGHJFHJA.sqrMagnitude < 0.0001f)
		{
			return 0f;
		}
		return Vector3.SignedAngle(OPLDGHJFHJA, to, Vector3.up);
	}

	public void BNMIMODLHDJ()
	{
		if (IEPMPLPFHJG && AGJGCDIDOIH == EDDBFAJMELK.Showing)
		{
			BDJJOLGPDMD();
		}
		IEPMPLPFHJG = false;
		GLCPHAIKIEP?.CHBDNMMIKHP();
		GLCPHAIKIEP = null;
		CDMJIOCPNGE = null;
		ILKBJOILFNA = false;
		DCBLFDOEMPP = 0f;
		AGJGCDIDOIH = EDDBFAJMELK.Idle;
	}

	private void HJHNNCMCBGH(bool JNLBOCDHMEB)
	{
		if (JNLBOCDHMEB)
		{
			if (CDMJIOCPNGE != null)
			{
				_ = CDMJIOCPNGE.PMKEJAGAGAG;
			}
			else
				_ = 0;
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide);
			BDJJOLGPDMD();
			IEPMPLPFHJG = false;
		}
		CDMJIOCPNGE = null;
		AGJGCDIDOIH = EDDBFAJMELK.Finished;
	}

	private static void BDJJOLGPDMD()
	{
		LGMDKHFJDCH.MIDEFPDEJED(PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL, "[DarKovGuide]");
	}
}
