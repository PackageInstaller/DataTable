using System.Runtime.CompilerServices;
using UnityEngine;

public class JACOKDCNGBO
{
	private static readonly int JFDGPGHLCKL = Animator.StringToHash("FadeOut");

	private static readonly int DNNNKNKAEEC = Animator.StringToHash("HighLight");

	private static readonly int FKEOEKIOIKN = Animator.StringToHash("Normal");

	private readonly Animator IOLNINABNNA;

	private bool MDHKHJMLLIM;

	private bool DFLMGNDCGMC;

	private bool AKNKGDBACHD;

	[CompilerGenerated]
	private readonly Transform EIJPCJIILFC__BackingField;

	public Transform MEEDMDMIPFM
	{
		[CompilerGenerated]
		get
		{
			return EIJPCJIILFC__BackingField;
		}
	}

	public JACOKDCNGBO(Transform IIHMKDNGOAA)
	{
		EIJPCJIILFC__BackingField = IIHMKDNGOAA;
		IOLNINABNNA = IIHMKDNGOAA.GetComponent<Animator>();
	}

	public void DNIOJKPPCDI(bool CJKGLABBHBE)
	{
		if (MDHKHJMLLIM && DFLMGNDCGMC != CJKGLABBHBE)
		{
			DFLMGNDCGMC = CJKGLABBHBE;
			JIAGOAIIOPK(CJKGLABBHBE ? DNNNKNKAEEC : FKEOEKIOIKN);
		}
	}

	private void JIAGOAIIOPK(int MGECHKNIMJO)
	{
		IOLNINABNNA.ResetTrigger(JFDGPGHLCKL);
		IOLNINABNNA.ResetTrigger(DNNNKNKAEEC);
		IOLNINABNNA.ResetTrigger(FKEOEKIOIKN);
		IOLNINABNNA.SetTrigger(MGECHKNIMJO);
	}

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		if (!AKNKGDBACHD || MDHKHJMLLIM != KGLHBNLBMMA)
		{
			AKNKGDBACHD = true;
			MDHKHJMLLIM = KGLHBNLBMMA;
			DFLMGNDCGMC = false;
			JIAGOAIIOPK(KGLHBNLBMMA ? FKEOEKIOIKN : JFDGPGHLCKL);
		}
	}
}
