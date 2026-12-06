using System;
using CommonFrameWork;
using Framework.Model;
using SkillTimeline;
using UnityEngine;
using UnityEngine.Playables;

public sealed class FOIAKABDOJG : LFLLPMBIKGI
{
	private readonly FOLIEOFGDCF GIMBHKHPKKH;

	private readonly Action EBKJELAEOFD;

	private readonly Action PFAGMDDMHMD;

	private GameObject JFBLHAEAFBO;

	private PlayableDirector EFNDAKEGJKM;

	private KeyframeEventEmitter IACIHJNKBJE;

	private bool FCMLKMKGMCG;

	public bool LBHBODIGEAD => EFNDAKEGJKM != null;

	public bool MMHJIANMDNN => JFBLHAEAFBO == null;

	public bool GHHJJDGJCKD => BFNMHCFDELN == GEHILKEDDLP.Completed;

	private void ACHBBJFJPAP()
	{
		if (BFNMHCFDELN != GEHILKEDDLP.Completed)
		{
			EBKJELAEOFD?.Invoke();
			MCHDLFOLIFB();
		}
	}

	private void NILLOPJOMCI(PlayableDirector DGHDEHALJAN)
	{
		if (!(DGHDEHALJAN != EFNDAKEGJKM))
		{
			ACHBBJFJPAP();
			MAKBLIBPAKJ();
			PFAGMDDMHMD?.Invoke();
		}
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		MAKBLIBPAKJ();
	}

	private void BJMHHKALLOJ(string DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA == "TimeOver")
		{
			ACHBBJFJPAP();
		}
	}

	private void MAKBLIBPAKJ()
	{
		if (!(JFBLHAEAFBO == null))
		{
			if (EFNDAKEGJKM != null)
			{
				EFNDAKEGJKM.stopped -= NILLOPJOMCI;
			}
			if (IACIHJNKBJE != null)
			{
				IACIHJNKBJE.BJMHHKALLOJ -= BJMHHKALLOJ;
			}
			JFBLHAEAFBO.SetActive(value: false);
			Singleton<BPKKMBMFOFD>.Instance.NPLJHENCKBG(JFBLHAEAFBO);
			JFBLHAEAFBO = null;
			EFNDAKEGJKM = null;
			IACIHJNKBJE = null;
		}
	}

	public override void DGFCIHCNDKP()
	{
		if (!FCMLKMKGMCG && LBHBODIGEAD)
		{
			FCMLKMKGMCG = true;
			if (IACIHJNKBJE != null)
			{
				IACIHJNKBJE.BJMHHKALLOJ += BJMHHKALLOJ;
			}
			JFBLHAEAFBO.SetActive(value: true);
			EFNDAKEGJKM.Play();
		}
	}

	private void LCDPGLOIAGK(HCMEGELGGDA EBMBKEMFICN)
	{
		GEDOJPFMCMG gEDOJPFMCMG = GIMBHKHPKKH as GEDOJPFMCMG;
		if (gEDOJPFMCMG?.AEMIODFJKKJ == null || gEDOJPFMCMG.AEMIODFJKKJ.JLJJLHALGAD == null)
		{
			return;
		}
		HAFCFMEDFKB fJOHFBDLKDH = new HAFCFMEDFKB
		{
			NLCJHAFHLMG = EBMBKEMFICN.FHLLOFEAJDN,
			MGOJBDPJPNK = EBMBKEMFICN.JGBICJPANIC,
			KNIHJDIOJLA = EBMBKEMFICN.HJAMBANEMFE,
			PIPOEJLOHME = true
		};
		JFBLHAEAFBO = Singleton<BPKKMBMFOFD>.Instance.FMIIAEFOBBB(fJOHFBDLKDH, FFCKJDNJJJE: true, GIMBHKHPKKH.GPNEDNDNELJ);
		if (JFBLHAEAFBO == null)
		{
			Debug.LogError($"[VolleySkill] missing skipped ultra timeline for summon {GIMBHKHPKKH.GPNEDNDNELJ}");
			return;
		}
		EFNDAKEGJKM = JFBLHAEAFBO.GetComponentInChildren<PlayableDirector>(includeInactive: true);
		if (EFNDAKEGJKM == null)
		{
			Debug.LogError($"[VolleySkill] invalid skipped ultra timeline for summon {GIMBHKHPKKH.GPNEDNDNELJ}");
			MAKBLIBPAKJ();
			return;
		}
		GameObject iOJPEFJHEJM = gEDOJPFMCMG.AEMIODFJKKJ.JLJJLHALGAD as GameObject;
		SkillTimelineBehaviour.DPBACHHFKKE(EFNDAKEGJKM.gameObject, iOJPEFJHEJM);
		Animator animator = gEDOJPFMCMG.AEMIODFJKKJ.EDKDAPFBELC<Animator>();
		if (animator != null)
		{
			FEBFGMODJPK.MBGPIAIBCJA(EFNDAKEGJKM, animator, "Character_Unique");
			FEBFGMODJPK.MBAGHKDEMIK(EFNDAKEGJKM, animator.gameObject);
		}
		ModelLgpBehaviour modelLgpBehaviour = gEDOJPFMCMG.AEMIODFJKKJ.EDKDAPFBELC<ModelLgpBehaviour>(DEGIKJNDPNE: true);
		if (modelLgpBehaviour != null)
		{
			FEBFGMODJPK.MBGPIAIBCJA(EFNDAKEGJKM, modelLgpBehaviour);
		}
		JFBLHAEAFBO.transform.SetParent(gEDOJPFMCMG.AEMIODFJKKJ.IJEFOGPHPEI);
		JFBLHAEAFBO.transform.localPosition = Vector3.zero;
		JFBLHAEAFBO.transform.localEulerAngles = Vector3.zero;
		JFBLHAEAFBO.SetActive(value: false);
		IACIHJNKBJE = JFBLHAEAFBO.GetComponentInChildren<KeyframeEventEmitter>(includeInactive: true);
		if (IACIHJNKBJE == null)
		{
			Debug.LogWarning(string.Format("[VolleySkill] skipped ultra timeline has no {0} for summon {1}; behaviours will resume when the timeline stops", "KeyframeEventEmitter", GIMBHKHPKKH.GPNEDNDNELJ));
		}
		EFNDAKEGJKM.stopped += NILLOPJOMCI;
	}

	public FOIAKABDOJG(HCMEGELGGDA EBMBKEMFICN, FOLIEOFGDCF EBKKKBACFOI, Action CELCPDAJFDE, Action NNHAHJENFCO)
	{
		GIMBHKHPKKH = EBKKKBACFOI;
		EBKJELAEOFD = CELCPDAJFDE;
		PFAGMDDMHMD = NNHAHJENFCO;
		LCDPGLOIAGK(EBMBKEMFICN);
	}

	protected override void LKOLLIOIEBI(float PBJNMIALFIJ, float BBJGKMCLDNF)
	{
	}
}
