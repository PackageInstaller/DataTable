using System;
using DarkSpace;
using UnityEngine;

namespace GF.DarKov.ECS;

[DisallowMultipleComponent]
public sealed class DarKovEntityMono : AbsDarkSyncMono
{
	private KAPHADNMBFM.IMELKADGDBF JEAKEIMBFNN;

	private Action<Animator> NINBGFCGMBP;

	private bool PDKHDGMHHJA;

	private Transform[] NMPLKCPEMGO;

	private bool[] AGFHHKFMNBI;

	private void OnAnimatorMove()
	{
		BAGDELDIAIK bAGDELDIAIK = JEAKEIMBFNN.GNMNDAMBMKB<BAGDELDIAIK>(EFJLNFIEACH.DarKovAniCtrl);
		if (bAGDELDIAIK != null && bAGDELDIAIK.PEOHCJGGPEH && !bAGDELDIAIK.FKOAAHPLPID)
		{
			bAGDELDIAIK.CECKFACCHPL();
		}
	}

	public void PlayStateEffect(int state)
	{
		if (state >= 0)
		{
			JEAKEIMBFNN.AAMLCIDCDHK(JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.AnimatorStateEffect, KBCCFPEPHBO.MEKONCAOKFG(state)));
		}
	}

	public void EPLBBKJENOF()
	{
		if (NMPLKCPEMGO == null)
		{
			NMPLKCPEMGO = GetComponentsInChildren<Transform>(includeInactive: true);
			AGFHHKFMNBI = new bool[NMPLKCPEMGO.Length];
			for (int i = 0; i < NMPLKCPEMGO.Length; i++)
			{
				AGFHHKFMNBI[i] = NMPLKCPEMGO[i].gameObject.activeSelf;
			}
		}
	}

	public void MFHMFNGOOHD<T>() where T : KAPHADNMBFM, new()
	{
		JEAKEIMBFNN.MFHMFNGOOHD<T>();
	}

	public DarKovEntityMono()
	{
		JEAKEIMBFNN = new KAPHADNMBFM.IMELKADGDBF(this);
	}

	protected override void FHCEJPHMDIK()
	{
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Entity);
		JEAKEIMBFNN.CCKPEHNMJFL();
		base.FHCEJPHMDIK();
	}

	public void NPDMGKJOMDO(ONLHGOEEJGA MHGGLJELOJH)
	{
		if (!PDKHDGMHHJA)
		{
			JEAKEIMBFNN.NPDMGKJOMDO(MHGGLJELOJH);
			JEAKEIMBFNN.ACOFHICLMCP();
			PDKHDGMHHJA = true;
		}
	}

	public T FLJLBNNPAIP<T>(EFJLNFIEACH PAPJDGEPNMB) where T : KAPHADNMBFM, new()
	{
		return JEAKEIMBFNN.NFNHMOPHAJM<T>(PAPJDGEPNMB);
	}

	public void MFBDLKLKIKA(Action<Animator> PMLEMFCPLNB)
	{
		NINBGFCGMBP = PMLEMFCPLNB;
	}

	public void PlayDarKovEffect(int id)
	{
		if (id > 0)
		{
			JEAKEIMBFNN.AAMLCIDCDHK(JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.AnimatorPlayDzEffect, KBCCFPEPHBO.MEKONCAOKFG(id)));
		}
	}

	private void OnDisable()
	{
		JEAKEIMBFNN.JJENGFGKMEE();
	}

	public void ADHBEFBCJOE()
	{
		if (NMPLKCPEMGO == null)
		{
			return;
		}
		for (int i = 0; i < NMPLKCPEMGO.Length; i++)
		{
			Transform transform = NMPLKCPEMGO[i];
			if (!(transform == null) && transform.gameObject.activeSelf != AGFHHKFMNBI[i])
			{
				transform.gameObject.SetActive(AGFHHKFMNBI[i]);
			}
		}
	}

	public void Reset()
	{
		JEAKEIMBFNN.MBJIFOLKHLB.CLKGDNFMIEO();
		NINBGFCGMBP = null;
	}

	public T OOILMIGAKAN<T>(bool GFAMPEJGMOO = false) where T : UnityEngine.Object
	{
		return JEAKEIMBFNN.OOILMIGAKAN<T>(GFAMPEJGMOO);
	}

	public bool LOMCKNMCJFI<T>(out T EAPNOODLPDG) where T : UnityEngine.Object
	{
		return JEAKEIMBFNN.LOMCKNMCJFI<T>(out EAPNOODLPDG);
	}

	public void ACHFFPBFLIM(global::EGKIFDODHGM<JHBBJCFBLBE, bool> FKADPIEKGBD)
	{
		JEAKEIMBFNN.MBJIFOLKHLB.BKLNOBHICGJ(FKADPIEKGBD);
	}

	public T DABMFHCKJLB<T>(EFJLNFIEACH PAPJDGEPNMB) where T : KAPHADNMBFM, new()
	{
		return JEAKEIMBFNN.GNMNDAMBMKB<T>(PAPJDGEPNMB);
	}
}
