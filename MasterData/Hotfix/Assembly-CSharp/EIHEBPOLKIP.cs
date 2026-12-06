using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class EIHEBPOLKIP
{
	[CompilerGenerated]
	private readonly Transform EIJPCJIILFC__BackingField;

	private uint AAEKHAGJFJO;

	private Transform IDELFCKBPKD;

	private Transform LKMCJFIIIBO;

	private Transform DLILBPMFEJL;

	private GFButton CNKAEFOLLGB;

	private bool KFBHFMMNNBA;

	private Animator IOLNINABNNA;

	private bool HJCAIFMCLNM;

	private static readonly int JOHKNLBLFCB = Animator.StringToHash("Highlighted");

	private static readonly int FKEOEKIOIKN = Animator.StringToHash("Normal");

	public Transform MEEDMDMIPFM
	{
		[CompilerGenerated]
		get
		{
			return EIJPCJIILFC__BackingField;
		}
	}

	public void AEBPGIHNDFO(bool HAGLNLAFGNA)
	{
		if (!(null == DLILBPMFEJL))
		{
			DLILBPMFEJL.KJKHOEOBEPE(JLDANEKNAAH: false);
			DLILBPMFEJL.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	public void BODIFNDGEAL(bool JMIBAFKJDJF)
	{
		MEEDMDMIPFM.KJKHOEOBEPE(JMIBAFKJDJF);
	}

	public void JDNEABLJOJE(bool LFKAGEDLIID)
	{
		if (KFBHFMMNNBA && HJCAIFMCLNM != LFKAGEDLIID)
		{
			HJCAIFMCLNM = LFKAGEDLIID;
			if (!LFKAGEDLIID)
			{
				IOLNINABNNA.ResetTrigger(FKEOEKIOIKN);
				IOLNINABNNA.SetTrigger(FKEOEKIOIKN);
			}
			else
			{
				IOLNINABNNA.ResetTrigger(JOHKNLBLFCB);
				IOLNINABNNA.SetTrigger(JOHKNLBLFCB);
			}
		}
	}

	public EIHEBPOLKIP(Transform IIHMKDNGOAA)
	{
		EIJPCJIILFC__BackingField = IIHMKDNGOAA;
		CNKAEFOLLGB = IIHMKDNGOAA.GetComponent<GFButton>();
		KFBHFMMNNBA = CNKAEFOLLGB.interactable;
		IOLNINABNNA = IIHMKDNGOAA.GetComponent<Animator>();
		DLILBPMFEJL = IIHMKDNGOAA.Find("BarrackFX_weapon_switch002");
		if (null != DLILBPMFEJL)
		{
			DLILBPMFEJL.GGIKAPJFCNL<AutoCloseParticle>();
			DLILBPMFEJL.SetParent(MEEDMDMIPFM.parent);
			DLILBPMFEJL.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		KFBHFMMNNBA = !AEGBDPPNNHC;
		CNKAEFOLLGB.interactable = !AEGBDPPNNHC;
	}
}
