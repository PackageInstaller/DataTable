using System;
using UnityEngine;

internal sealed class OACAODPHMGP : FNPDOFBLAOC
{
	private readonly NOIBENINIII DOELOLPEPAN;

	private readonly int FCJGAJJLPCL;

	private ONNIAJEKIOP DOJJILJKMKB;

	private Action OEILCGGNEPP;

	private KPNIDJECOML BHDBOEHGFGI;

	private bool GHPAPFIKLAP;

	public bool IFAEGHIGJOI
	{
		get
		{
			if (DOJJILJKMKB != null)
			{
				return DOJJILJKMKB.PKDGPAJBEAC;
			}
			return false;
		}
	}

	private void IIENHFAAIGG()
	{
		NFACFGGFIMP();
		Action oEILCGGNEPP = OEILCGGNEPP;
		OEILCGGNEPP = null;
		oEILCGGNEPP?.Invoke();
	}

	public void OFCHJEBIIKP()
	{
		if (DOJJILJKMKB != null && DOJJILJKMKB.PKDGPAJBEAC)
		{
			DOJJILJKMKB.OFCHJEBIIKP();
			IIENHFAAIGG();
		}
	}

	public bool Start(Vector3 IEELGIJIDAL, float GMLNMKJCLGK, int AAJMLJNPOFE, Action MNPGOAFAJIL)
	{
		NOIBENINIII nOIBENINIII = ((PHLALMOHEID.NJDAHKKCOKB != null) ? PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL : null);
		if (nOIBENINIII == null || nOIBENINIII != DOELOLPEPAN)
		{
			return false;
		}
		if (DOJJILJKMKB == null)
		{
			CLGJBPHIDFJ EGDBNFCGDDA = CLGJBPHIDFJ.EPBGECLOGCC();
			EGDBNFCGDDA.JPIHHAFHJIN = 0.1f;
			DOJJILJKMKB = new ONNIAJEKIOP(DOELOLPEPAN, in EGDBNFCGDDA);
		}
		INAEPJGHPKI(AAJMLJNPOFE);
		if (!DOJJILJKMKB.Start(IEELGIJIDAL))
		{
			NFACFGGFIMP();
			ICGIBJMKKJL.JDBICMFCDPD($"[Cutscene] scene actor auto move rejected castId={FCJGAJJLPCL} reason={DOJJILJKMKB.EHJKLDLPGOC}");
			return false;
		}
		OEILCGGNEPP = MNPGOAFAJIL;
		return true;
	}

	private void INAEPJGHPKI(int AAJMLJNPOFE)
	{
		NFACFGGFIMP();
		switch (AAJMLJNPOFE)
		{
		default:
			return;
		case 1:
			BHDBOEHGFGI = KPNIDJECOML.AimWalkSpeed;
			break;
		case 2:
			BHDBOEHGFGI = KPNIDJECOML.HipFireMoveSpeed;
			break;
		}
		if (DOELOLPEPAN != null && DOELOLPEPAN.JOHAFKBDFPB != null)
		{
			DOELOLPEPAN.JOHAFKBDFPB.HHMAJHLPDKB(BHDBOEHGFGI);
			GHPAPFIKLAP = true;
		}
	}

	public void OOAKAOGIKNM()
	{
		if (DOJJILJKMKB != null && DOJJILJKMKB.PKDGPAJBEAC)
		{
			DOJJILJKMKB.OFCHJEBIIKP();
		}
		NFACFGGFIMP();
		OEILCGGNEPP = null;
	}

	public void OKLKJLAPMGP(float PHLIBECGKMO)
	{
		if (DOJJILJKMKB != null && DOJJILJKMKB.PKDGPAJBEAC)
		{
			switch (DOJJILJKMKB.OKLKJLAPMGP(PHLIBECGKMO))
			{
			case IACFAEMGIAP.Running:
			case IACFAEMGIAP.Suspended:
				return;
			case IACFAEMGIAP.Failed:
				ICGIBJMKKJL.JDBICMFCDPD($"[Cutscene] scene actor move failed castId={FCJGAJJLPCL} reason={DOJJILJKMKB.EHJKLDLPGOC}");
				break;
			}
			IIENHFAAIGG();
		}
	}

	private void NFACFGGFIMP()
	{
		if (GHPAPFIKLAP)
		{
			GHPAPFIKLAP = false;
			if (DOELOLPEPAN != null && DOELOLPEPAN.JOHAFKBDFPB != null)
			{
				DOELOLPEPAN.JOHAFKBDFPB.DDFFPKBKAHM(BHDBOEHGFGI);
			}
		}
	}

	public OACAODPHMGP(NOIBENINIII DKCCIKDMMLJ, int PPOBNPLCMNF)
	{
		DOELOLPEPAN = DKCCIKDMMLJ;
		FCJGAJJLPCL = PPOBNPLCMNF;
	}
}
