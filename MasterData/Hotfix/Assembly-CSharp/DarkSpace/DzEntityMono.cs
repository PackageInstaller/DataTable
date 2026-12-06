using System;
using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;

namespace DarkSpace;

[DisallowMultipleComponent]
public sealed class DzEntityMono : AbsDarkSyncMono
{
	private PHGABEONBPO.FDGKDNOLEMA JEAKEIMBFNN;

	private Action<Animator> NINBGFCGMBP;

	private bool PDKHDGMHHJA;

	[CompilerGenerated]
	private uint LPHIPICEKGA__BackingField;

	[CompilerGenerated]
	private string FLOINOCHMNE__BackingField;

	public uint OBMPCABEPHF
	{
		[CompilerGenerated]
		get
		{
			return LPHIPICEKGA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LPHIPICEKGA__BackingField = value;
		}
	}

	public string AOCIHKENABL
	{
		[CompilerGenerated]
		get
		{
			return FLOINOCHMNE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FLOINOCHMNE__BackingField = value;
		}
	}

	public void PlayStateEffect(int state)
	{
		if (state >= 0)
		{
			JEAKEIMBFNN.AAMLCIDCDHK(JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.AnimatorStateEffect, KBCCFPEPHBO.MEKONCAOKFG(state)));
		}
	}

	public void KEAFIJMCBLI(string LCHEENAAGGA)
	{
		AOCIHKENABL = LCHEENAAGGA;
		JEAKEIMBFNN?.PKHOAFBMKJM(LCHEENAAGGA);
	}

	private void FAAMKLCCCPE()
	{
		if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(OBMPCABEPHF, out var PLJIMODMACH) || DMAIBPDOCDD.LJDOEGJAKGD.ELLHBFLLHDD(OBMPCABEPHF, out PLJIMODMACH))
		{
			DzMonoDebugBase<DebugDzPlayerInput>.IMEHFOJFKKB.dzUnitInfoParse.EIBHFOGAMMM();
			DzMonoDebugBase<DebugDzPlayerInput>.IMEHFOJFKKB.dzUnitInfoParse.BMHNFIHMHCD(PLJIMODMACH);
			LoggerHelper.Error(DzMonoDebugBase<DebugDzPlayerInput>.IMEHFOJFKKB.dzUnitInfoParse.CKJJKFLLPIE());
		}
	}

	protected override void FHCEJPHMDIK()
	{
		JEAKEIMBFNN.CCKPEHNMJFL();
		base.FHCEJPHMDIK();
	}

	private void OnDisable()
	{
		JEAKEIMBFNN.JJENGFGKMEE();
	}

	public void DzAimStop(AnimationEvent evt)
	{
		BDMBBEEBBJP bDMBBEEBBJP = BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL;
		if (bDMBBEEBBJP.MCMNCLPAAAJ.FAOIHCNEGMC)
		{
			bDMBBEEBBJP.DIMLPEDMIBI.KEKHHLLMHOM.DBFNAPFGDDE(HBEDBKCMDME.HBMECHLLBFD(JLLMKKJGKJF.AimStop));
		}
	}

	public void Reset()
	{
		JEAKEIMBFNN.MBJIFOLKHLB.CLKGDNFMIEO();
		NINBGFCGMBP = null;
	}

	public DzEntityMono()
	{
		JEAKEIMBFNN = new PHGABEONBPO.FDGKDNOLEMA(this);
	}

	public void ACHFFPBFLIM(global::EGKIFDODHGM<JHBBJCFBLBE, bool> FKADPIEKGBD)
	{
		JEAKEIMBFNN.MBJIFOLKHLB.BKLNOBHICGJ(FKADPIEKGBD);
	}

	public bool FAFIHCMNGNK<T>(out T EAPNOODLPDG) where T : UnityEngine.Object
	{
		return JEAKEIMBFNN.FAFIHCMNGNK<T>(out EAPNOODLPDG);
	}

	public T DABMFHCKJLB<T>(OJBOOLFJPHN PAPJDGEPNMB) where T : PHGABEONBPO, new()
	{
		return JEAKEIMBFNN.GNMNDAMBMKB<T>(PAPJDGEPNMB);
	}

	public T HELNIJFBFBL<T>(bool GFAMPEJGMOO = false) where T : UnityEngine.Object
	{
		return JEAKEIMBFNN.HELNIJFBFBL<T>(GFAMPEJGMOO);
	}

	public void NPDMGKJOMDO()
	{
		if (!PDKHDGMHHJA)
		{
			JEAKEIMBFNN.NPDMGKJOMDO(AOCIHKENABL);
			JEAKEIMBFNN.ACOFHICLMCP();
			PDKHDGMHHJA = true;
		}
	}

	public void PlayDZEffect(int id)
	{
		if (id > 0)
		{
			JEAKEIMBFNN.AAMLCIDCDHK(JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.AnimatorPlayDzEffect, KBCCFPEPHBO.MEKONCAOKFG(id)));
		}
	}

	public T FLJLBNNPAIP<T>(OJBOOLFJPHN PAPJDGEPNMB) where T : PHGABEONBPO, new()
	{
		return JEAKEIMBFNN.NFNHMOPHAJM<T>(PAPJDGEPNMB);
	}

	public void PKHOAFBMKJM(uint LCHEENAAGGA)
	{
		OBMPCABEPHF = LCHEENAAGGA;
	}

	public void MFHMFNGOOHD<T>() where T : PHGABEONBPO, new()
	{
		JEAKEIMBFNN.MFHMFNGOOHD<T>();
	}

	public void MFBDLKLKIKA(Action<Animator> PMLEMFCPLNB)
	{
		NINBGFCGMBP = PMLEMFCPLNB;
	}

	private void OnAnimatorMove()
	{
		OMBGDGCFJPF oMBGDGCFJPF = JEAKEIMBFNN.GNMNDAMBMKB<OMBGDGCFJPF>(OJBOOLFJPHN.DzAniCtrl);
		if (oMBGDGCFJPF != null && oMBGDGCFJPF.PEOHCJGGPEH && !oMBGDGCFJPF.FKOAAHPLPID)
		{
			if (!DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzBattle) && NINBGFCGMBP != null)
			{
				NINBGFCGMBP(oMBGDGCFJPF.IOLNINABNNA);
			}
			else
			{
				oMBGDGCFJPF.CECKFACCHPL();
			}
		}
	}

	private void PCIMFAFBLGE()
	{
		if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(OBMPCABEPHF, out var PLJIMODMACH))
		{
			PLJIMODMACH.DIMLPEDMIBI.DABMFHCKJLB<NMHIMGJJDFL>()?.DCKJFOOFMOF();
		}
	}
}
